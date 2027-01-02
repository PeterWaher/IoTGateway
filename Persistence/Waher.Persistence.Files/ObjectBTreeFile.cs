#define ASSERT_LOCKS

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Events;
using Waher.Persistence.Exceptions;
using Waher.Persistence.Files.Statistics;
using Waher.Persistence.Files.Storage;
using Waher.Persistence.Files.Storage.PrimaryKeys;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.Profiling;
using Waher.Runtime.Threading;

namespace Waher.Persistence.Files
{
	/// <summary>
	/// This class manages a binary file where objects are persisted in a B-tree.
	/// </summary>
	[DebuggerDisplay("{CollectionName}, Searches: {nrSearches}, Block Loads: {nrBlockLoads}, Block Saves: {nrBlockSaves}")]
	public class ObjectBTreeFile : IDisposable
	{
		internal const int BlockHeaderSize = 14;
		private const int MinObjectSize = 22;     // Block link (4), Object ID (16), length (1) and contents (1).

		internal readonly MultiReadSingleWriteObject fileAccess;
		private IndexBTreeFile[] indices = Array.Empty<IndexBTreeFile>();
		private ChunkedList<IndexBTreeFile> indexList = new ChunkedList<IndexBTreeFile>();
		private SortedDictionary<uint, bool> emptyBlocks = null;
		private readonly GenericObjectSerializer genericSerializer;
		private readonly FilesProvider provider;
		private readonly FileOfBlocks file;
		private readonly FileOfBlocks blobFile;
		private readonly Encoding encoding;
		private SortedDictionary<uint, byte[]> blocksToSave = null;
		private ChunkedList<SaveRec> objectsToSave = null;
		private ChunkedList<ObjectBTreeFile> filesToCheck = null;
		private readonly object synchObject = new object();
		private readonly IRecordHandler recordHandler;
		private long lockToken = long.MinValue;
		private ulong nrFullFileScans = 0;
		private ulong nrSearches = 0;
		private uint blocksAdded = 0;
		private ulong nrBlockLoads = 0;
		private ulong nrCacheLoads = 0;
		private ulong nrBlockSaves = 0;
		private ulong nrBlobBlockLoads = 0;
		private ulong nrBlobBlockSaves = 0;
		private ulong blockUpdateCounter = 0;
		private readonly string fileName;
		private readonly string collectionName;
		private readonly string blobFileName;
		private readonly int blockSize;
		private readonly int blobBlockSize;
		private readonly int inlineObjectSizeLimit;
		private readonly int timeoutMilliseconds;
		private readonly int id;
		private uint blockLimit;
		private uint blobBlockLimit;
		private bool emptyRoot = false;
		private Aes aes;
		private byte[] aesKey;
		private byte[] ivSeed;
		private int ivSeedLen;
		private readonly bool encrypted;
		private readonly bool mainSynch;
		private readonly bool isGetPayloadSizeAsync;

		private enum WriteOp
		{
			Insert,
			Update,
			Delete,
			FindDelete
		}

		private class SaveRec
		{
			public object Object;
			public ObjectSerializer Serializer;
			public WriteOp Operation;
			public ObjectCallback ObjectCallback;
			public ObjectsCallback ObjectsCallback;
			public IEnumerable<object> Affected;
			public Exception Error;

			public void Raise()
			{
				if (!(this.ObjectCallback is null))
				{
					foreach (object Object in this.Affected)
						this.ObjectCallback(Object);
				}
				else if (!(this.ObjectsCallback is null))
					this.ObjectsCallback(this.Affected);
			}
		}

		/// <summary>
		/// Deserializes contents that may be damaged. Such contents can look like arrays in arrays, or objects in objects, to any
		/// depth. An exception is thrown in such cases, instead of crashing the process.
		/// </summary>
		private class StackSafeDeserializer : BinaryDeserializer, IDeserializer
		{
			public StackSafeDeserializer(string CollectionName, Encoding Encoding, byte[] Data, uint BlockLimit, int Offset)
				: base(CollectionName, Encoding, Data, BlockLimit, Offset)
			{
			}

			// The type of each field, and of the elements of each array, is read using this method.

			uint IDeserializer.ReadBits(int NrBits)
			{
				RuntimeHelpers.EnsureSufficientExecutionStack();
				return this.ReadBits(NrBits);
			}
		}

		private ObjectBTreeFile(string FileName, string CollectionName, string BlobFileName, int BlockSize,
			int BlobBlockSize, FilesProvider Provider, Encoding Encoding, int TimeoutMilliseconds, bool Encrypted,
			IRecordHandler RecordHandler, MultiReadSingleWriteObject FileAccess)
		{
			this.provider = Provider;
			this.id = Provider.GetNewFileId();
			this.fileName = Path.GetFullPath(FileName);
			this.collectionName = CollectionName;
			this.blobFileName = string.IsNullOrEmpty(BlobFileName) ? string.Empty : Path.GetFullPath(BlobFileName);
			this.blockSize = BlockSize;
			this.blobBlockSize = BlobBlockSize;
			this.inlineObjectSizeLimit = (BlockSize - BlockHeaderSize) / 2 - 4;
			this.encoding = Encoding;
			this.timeoutMilliseconds = TimeoutMilliseconds;
			this.genericSerializer = new GenericObjectSerializer(Provider);
			this.encrypted = Encrypted;
			this.mainSynch = FileAccess is null;
			this.fileAccess = FileAccess ?? new MultiReadSingleWriteObject(this, false);

			if (RecordHandler is null)
				this.recordHandler = new PrimaryRecords(this.inlineObjectSizeLimit);
			else
				this.recordHandler = RecordHandler;

			this.isGetPayloadSizeAsync = this.recordHandler.IsGetPayloadSizeAsync;

			if (this.encrypted)
			{
				this.aes = Aes.Create();
				this.aes.BlockSize = 128;
				this.aes.KeySize = 256;
				this.aes.Mode = CipherMode.CBC;
				this.aes.Padding = PaddingMode.None;
			}

			this.file = new FileOfBlocks(this.collectionName, FileName, this.blockSize);

			if (string.IsNullOrEmpty(this.blobFileName))
			{
				this.blobFile = null;
				this.blobBlockLimit = 0;
			}
			else
			{
				this.blobFile = new FileOfBlocks(this.collectionName, this.blobFileName, this.blobBlockSize);
				this.blobBlockLimit = this.blobFile.BlockLimit;
			}
		}

		/// <summary>
		/// This class manages a binary file where objects are persisted in a B-tree.
		/// </summary>
		/// <param name="FileName">Name of binary file. File will be created if it does not exist. The class will require
		/// unique read/write access to the file.</param>
		/// <param name="CollectionName">Name of collection corresponding to the file.</param>
		/// <param name="BlobFileName">Name of file in which BLOBs are stored.</param>
		/// <param name="BlockSize">Size of a block in the B-tree. The size must be a power of two, and should be at least the same
		/// size as a sector on the storage device. Smaller block sizes (2, 4 kB) are suitable for online transaction processing, where
		/// a lot of updates to the database occurs. Larger block sizes (8, 16, 32 kB) are suitable for decision support systems.
		/// The block sizes also limit the size of objects stored directly in the file. Objects larger than
		/// <see cref="InlineObjectSizeLimit"/> bytes will be stored as BLOBs.</param>
		/// <param name="BlobBlockSize">Size of a block in the BLOB file. The size must be a power of two. The BLOB file will consist
		/// of a doubly linked list of blocks of this size.</param>
		/// <param name="Provider">Reference to the files provider.</param>
		/// <param name="Encoding">Encoding to use for text properties.</param>
		/// <param name="TimeoutMilliseconds">Timeout, in milliseconds, to wait for access to the database layer.</param>
		/// <param name="Encrypted">If the files should be encrypted or not.</param>
		internal static Task<ObjectBTreeFile> Create(string FileName, string CollectionName, string BlobFileName, int BlockSize, int BlobBlockSize,
			FilesProvider Provider, Encoding Encoding, int TimeoutMilliseconds, bool Encrypted)
		{
			return Create(FileName, CollectionName, BlobFileName, BlockSize, BlobBlockSize, Provider, Encoding, TimeoutMilliseconds, Encrypted, null, null);
		}

		/// <summary>
		/// This class manages a binary file where objects are persisted in a B-tree.
		/// </summary>
		/// <param name="FileName">Name of binary file. File will be created if it does not exist. The class will require
		/// unique read/write access to the file.</param>
		/// <param name="CollectionName">Name of collection corresponding to the file.</param>
		/// <param name="BlobFileName">Name of file in which BLOBs are stored.</param>
		/// <param name="BlockSize">Size of a block in the B-tree. The size must be a power of two, and should be at least the same
		/// size as a sector on the storage device. Smaller block sizes (2, 4 kB) are suitable for online transaction processing, where
		/// a lot of updates to the database occurs. Larger block sizes (8, 16, 32 kB) are suitable for decision support systems.
		/// The block sizes also limit the size of objects stored directly in the file. Objects larger than
		/// <see cref="InlineObjectSizeLimit"/> bytes will be stored as BLOBs.</param>
		/// <param name="BlobBlockSize">Size of a block in the BLOB file. The size must be a power of two. The BLOB file will consist
		/// of a doubly linked list of blocks of this size.</param>
		/// <param name="Provider">Reference to the files provider.</param>
		/// <param name="Encoding">Encoding to use for text properties.</param>
		/// <param name="TimeoutMilliseconds">Timeout, in milliseconds, to wait for access to the database layer.</param>
		/// <param name="Encrypted">If the files should be encrypted or not.</param>
		/// <param name="RecordHandler">Record handler to use.</param>
		/// <param name="FileAccess">File Access synchronization object.</param>
		internal static async Task<ObjectBTreeFile> Create(string FileName, string CollectionName, string BlobFileName, int BlockSize,
			int BlobBlockSize, FilesProvider Provider, Encoding Encoding, int TimeoutMilliseconds, bool Encrypted,
			IRecordHandler RecordHandler, MultiReadSingleWriteObject FileAccess)
		{
			FileOfBlocks.CheckBlockSize(BlockSize);
			FileOfBlocks.CheckBlockSize(BlobBlockSize);

			if (TimeoutMilliseconds <= 0)
				throw new ArgumentOutOfRangeException("The timeout must be positive.", nameof(TimeoutMilliseconds));

			ObjectBTreeFile Result = new ObjectBTreeFile(FileName, CollectionName, BlobFileName, BlockSize, BlobBlockSize, Provider,
				Encoding, TimeoutMilliseconds, Encrypted, RecordHandler, FileAccess);

			if (Result.encrypted)
				await Result.EnsureKeys();

			if (!Result.file.FilePreExisting || Result.file.Length == 0)
				await Result.CreateFirstBlock();

			Result.blockLimit = Result.file.BlockLimit + Result.blocksAdded;

			return Result;
		}

		/// <summary>
		/// Ensures cryptographic keys are loaded.
		/// </summary>
		internal async Task EnsureKeys()
		{
			if (this.aesKey is null || this.ivSeed is null)
			{
				KeyValuePair<byte[], byte[]> P = await this.provider.GetKeys(this.fileName, this.file.FilePreExisting);
				this.aesKey = P.Key;
				this.ivSeed = P.Value;
				this.ivSeedLen = this.ivSeed.Length;
			}

			if (this.aes is null)
			{
				this.aes = Aes.Create();
				this.aes.BlockSize = 128;
				this.aes.KeySize = 256;
				this.aes.Mode = CipherMode.CBC;
				this.aes.Padding = PaddingMode.None;
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			this.file?.Dispose();

			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile IndexFile in this.indices)
					IndexFile.Dispose();

				this.indices = null;
				this.indexList = null;
			}

			this.blobFile?.Dispose();

			this.provider.RemoveBlocks(this.id);

			if (this.mainSynch && !this.fileAccess.Disposed)    // Object shared between object file and index files.
				this.fileAccess.Dispose();
		}

		internal IRecordHandler RecordHandler => this.recordHandler;
		internal bool IsGetPayloadSizeAsync => this.isGetPayloadSizeAsync;
		internal GenericObjectSerializer GenericSerializer => this.genericSerializer;
		internal MultiReadSingleWriteObject FileAccess => this.fileAccess;
		internal bool Disposed => this.fileAccess.Disposed;
		internal long FileSizeBytesLocked => this.file.Length;
		internal long BlobFileSizeBytesLocked => this.blobFile.Length;

		/// <summary>
		/// Identifier of the file.
		/// </summary>
		public int Id => this.id;

		/// <summary>
		/// Reference to files provider.
		/// </summary>
		public FilesProvider Provider => this.provider;

		/// <summary>
		/// Name of binary file.
		/// </summary>
		public string FileName => this.fileName;

		/// <summary>
		/// Name of corresponding collection name.
		/// </summary>
		public string CollectionName => this.collectionName;

		/// <summary>
		/// Name of file in which BLOBs are stored.
		/// </summary>
		public string BlobFileName => this.blobFileName;

		/// <summary>
		/// Encoding to use for text properties.
		/// </summary>
		public Encoding Encoding => this.encoding;

		/// <summary>
		/// Size of a block in the B-tree. The size must be a power of two, and should be at least the same
		/// size as a sector on the storage device. Smaller block sizes (2, 4 kB) are suitable for online transaction processing, where
		/// a lot of updates to the database occurs. Larger block sizes (8, 16, 32 kB) are suitable for decision support systems.
		/// The block sizes also limit the size of objects stored directly in the file. Objects larger than
		/// <see cref="InlineObjectSizeLimit"/> will be persisted as BLOBs, with the bulk of the object stored as separate files. 
		/// Smallest block size = 1024, largest block size = 65536.
		/// </summary>
		public int BlockSize => this.blockSize;

		/// <summary>
		/// Size of a block in the BLOB file. The size must be a power of two. The BLOB file will consist
		/// of a doubly linked list of blocks of this size.
		/// </summary>
		public int BlobBlockSize => this.blobBlockSize;

		/// <summary>
		/// Maximum size of objects that are stored in-line. Larger objects will be stored as BLOBs.
		/// </summary>
		public int InlineObjectSizeLimit => this.inlineObjectSizeLimit;

		/// <summary>
		/// Timeout, in milliseconds, for database operations.
		/// </summary>
		public int TimeoutMilliseconds => this.timeoutMilliseconds;

		/// <summary>
		/// If the files should be encrypted or not.
		/// </summary>
		public bool Encrypted => this.encrypted;

		internal GenericObjectSerializer GenericObjectSerializer => this.genericSerializer;

		/// <summary>
		/// Block limit
		/// </summary>
		internal uint BlockLimit => this.blockLimit;

		/// <summary>
		/// BLOB Block Limit
		/// </summary>
		internal uint BlobBlockLimit => this.blobBlockLimit;

		/// <summary>
		/// If the file is the main synchronization file of a collection (true) or a secondary file (false).
		/// </summary>
		internal bool MainSynch => this.mainSynch;

		#region GUIDs for databases

		/// <summary>
		/// Creates a new GUID suitable for use in databases.
		/// </summary>
		/// <returns>New GUID.</returns>
		public static Guid CreateDatabaseGUID()
		{
			return guidGenerator.CreateGuid();
		}

		private readonly static SequentialGuidGenerator guidGenerator = new SequentialGuidGenerator();

		#endregion

		#region Locks

		/// <summary>
		/// Waits until object ready for reading.
		/// Each call to <see cref="BeginRead"/> must be followed by exactly one call to <see cref="EndRead"/>.
		/// </summary>
		/// <exception cref="TimeoutException">If read access could not be given within the <see cref="TimeoutMilliseconds"/> time.</exception>
		/// <exception cref="ObjectDisposedException">If the file has been closed, or the collection dropped.</exception>
		public async Task BeginRead()
		{
			if (this.mainSynch)
			{
				if (!await this.fileAccess.TryBeginRead(this.timeoutMilliseconds))
					throw this.AccessNotGiven("read");

				await this.AccessGiven();
			}
			else
				throw new InvalidOperationException("Secondary files are automatically locked with the primary file.");
		}

		/// <summary>
		/// Waits, at most <paramref name="Timeout"/> milliseconds, until object ready for reading.
		/// Each successful call to <see cref="TryBeginRead"/> must be followed by exactly one call to <see cref="EndRead"/>.
		/// </summary>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		public async Task<bool> TryBeginRead(int Timeout)
		{
			if (this.mainSynch)
			{
				bool Result = await this.fileAccess.TryBeginRead(Timeout);

				if (Result)
					await this.AccessGiven();

				return Result;
			}
			else
				throw new InvalidOperationException("Secondary files are automatically locked with the primary file.");
		}

		/// <summary>
		/// Waits until object ready for writing.
		/// Each call to <see cref="BeginWrite"/> must be followed by exactly one call to <see cref="EndWrite"/>.
		/// </summary>
		/// <exception cref="TimeoutException">If write access could not be given within the <see cref="TimeoutMilliseconds"/> time.</exception>
		/// <exception cref="ObjectDisposedException">If the file has been closed, or the collection dropped.</exception>
		public async Task BeginWrite()
		{
			if (this.mainSynch)
			{
				if (!await this.fileAccess.TryBeginWrite(this.timeoutMilliseconds))
					throw this.AccessNotGiven("write");

				await this.AccessGiven();
			}
			else
				throw new InvalidOperationException("Secondary files are automatically locked with the primary file.");
		}

		/// <summary>
		/// Waits, at most <paramref name="Timeout"/> milliseconds, until object ready for writing.
		/// Each successful call to <see cref="TryBeginWrite"/> must be followed by exactly one call to <see cref="EndWrite"/>.
		/// </summary>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		public async Task<bool> TryBeginWrite(int Timeout)
		{
			if (this.mainSynch)
			{
				bool Result = await this.fileAccess.TryBeginWrite(Timeout);

				if (Result)
					await this.AccessGiven();

				return Result;
			}
			else
				throw new InvalidOperationException("Secondary files are automatically locked with the primary file.");
		}

		/// <summary>
		/// Ends a reading session of the object.
		/// Must be called once for each call to <see cref="MultiReadSingleWriteObject.BeginRead"/> or successful call to 
		/// <see cref="MultiReadSingleWriteObject.TryBeginRead(int)"/>.
		/// </summary>
		/// <returns>Number of concurrent readers when returning from locked section of call.</returns>
		public async Task<int> EndRead()
		{
			if (this.mainSynch)
			{
				int Result = await this.fileAccess.EndRead();

				if (Result == 0)
					await this.CheckPending();

				return Result;
			}
			else
				throw new InvalidOperationException("Secondary files are automatically locked with the primary file.");
		}

		/// <summary>
		/// Ends a writing session of the object.
		/// Must be called once for each call to <see cref="MultiReadSingleWriteObject.BeginWrite"/> or successful call to 
		/// <see cref="MultiReadSingleWriteObject.TryBeginWrite(int)"/>.
		/// </summary>
		public async Task EndWrite()
		{
			if (!this.mainSynch)
				throw new InvalidOperationException("Secondary files are automatically locked with the primary file.");

			await this.SavePendingAndEndWrite();
			await this.CheckPending();
		}

		/// <summary>
		/// Called when access to the file has been given.
		/// </summary>
		/// <exception cref="ObjectDisposedException">If the file was closed in the meantime.</exception>
		private async Task AccessGiven()
		{
			if (this.fileAccess.Disposed)
			{
				await this.fileAccess.Unlock();  // Access cannot be returned, and other operations might be waiting for it.
				throw new ObjectDisposedException(this.collectionName);
			}

			this.lockToken = this.fileAccess.Token;
		}

		/// <summary>
		/// Creates an exception, when access to the file could not be given.
		/// </summary>
		/// <param name="Access">Type of access.</param>
		/// <returns>Exception object.</returns>
		internal Exception AccessNotGiven(string Access)
		{
			if (this.fileAccess.Disposed)
				return new ObjectDisposedException(this.collectionName);
			else
				return new TimeoutException("Unable to get " + Access + " access to " + this.collectionName);
		}

		/// <summary>
		/// If there are operations waiting for access to the file.
		/// </summary>
		internal bool HasPending
		{
			get
			{
				lock (this.synchObject)
				{
					return !(this.objectsToSave is null);
				}
			}
		}

		internal async Task CheckPending()
		{
			ChunkedList<ObjectBTreeFile> Files;

			while (this.HasPending && await this.TryBeginWrite(0))
				await this.SavePendingAndEndWrite();

			lock (this.synchObject)
			{
				Files = this.filesToCheck;
				this.filesToCheck = null;
			}

			await ReferenceLocks.CheckPending(Files);
		}

		/// <summary>
		/// Performs operations waiting for other files, when this file is unlocked. They might need this file.
		/// </summary>
		/// <param name="Files">Files that have been unlocked, or null if none.</param>
		internal void CheckPendingLater(ChunkedList<ObjectBTreeFile> Files)
		{
			if (!(Files is null))
			{
				lock (this.synchObject)
				{
					if (this.filesToCheck is null)
						this.filesToCheck = Files;
					else
						this.filesToCheck.AddRange(Files);
				}
			}
		}

		/// <summary>
		/// Performs lazy operations that could not be performed when they were requested, because the file was locked. Then ends the
		/// writing session.
		///
		/// The operations are performed while the file is still locked. When the lock ends, it is given directly to the next in line.
		/// As long as others are waiting, the file is never free, and lazy operations do not wait in line.
		/// </summary>
		private async Task SavePendingAndEndWrite()
		{
			ChunkedList<SaveRec> Saved = await this.SavePendingLocked();

			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile Index in this.indices)
					await Index.EndWritePriv();
			}

			await this.EndWritePriv();

			if (!(Saved is null))
			{
				foreach (SaveRec Rec in Saved)
				{
					if (Rec.Error is null)
						Rec.Raise();
					else
						Log.Exception(Rec.Error, this.collectionName);
				}
			}
		}

		/// <summary>
		/// Performs lazy operations that could not be performed when they were requested, because the file was locked.
		/// </summary>
		/// <returns>Operations performed, or null if there were none.</returns>
		private async Task<ChunkedList<SaveRec>> SavePendingLocked()
		{
			ChunkedList<SaveRec> ToSave;

			lock (this.synchObject)
			{
				ToSave = this.objectsToSave;
				this.objectsToSave = null;
			}

			if (ToSave is null)
				return null;

			foreach (SaveRec Rec in ToSave)
			{
				try
				{
					await ReferenceLocks.WriteLocked(this, () => this.SavePendingLocked(Rec));
				}
				catch (Exception ex)
				{
					Rec.Error = ex;		// The one ending the lock is not the one that requested the operation.
				}
			}

			return ToSave;
		}

		private async Task SavePendingLocked(SaveRec Rec)
		{
			Rec.Affected = new object[] { Rec.Object };

			switch (Rec.Operation)
			{
				case WriteOp.Insert:
					await this.SaveNewObjectLocked(Rec.Object, Rec.Serializer, NestedLocks.CreateIfNested(this, true, Rec.Serializer));
					break;

				case WriteOp.Update:
					await this.UpdateObjectLocked(Rec.Object, Rec.Serializer);
					break;

				case WriteOp.Delete:
					await this.DeleteObjectLocked(Rec.Object, Rec.Serializer);
					break;

				case WriteOp.FindDelete:
					FindDeleteLazyRec Find = (FindDeleteLazyRec)Rec.Object;

					if (Find.Serializer is null)
						Rec.Affected = await this.FindDeleteLocked(Find.Offset, Find.MaxCount, Find.Filter, Find.SortOrder);
					else
					{
						Rec.Affected = await this.FindDeleteLocked(Find.T, Find.Offset, Find.MaxCount, Find.Filter,
							Find.Serializer, Find.SortOrder);
					}
					break;
			}
		}

		internal async Task EndWritePriv()
		{
			bool EmptyBlocks = !(this.emptyBlocks is null) || this.emptyRoot;
			bool SaveBlocks = !(this.blocksToSave is null) && this.blocksToSave.Count > 0 && !this.provider.InBulkMode(this);

			if (this.emptyRoot || EmptyBlocks || SaveBlocks)
			{
				try
				{
					if (this.emptyRoot)
					{
						this.emptyRoot = false;

						byte[] Block = await this.LoadBlockLocked(0, true);
						BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
						BlockHeader Header = new BlockHeader(Reader);
						uint BlockIndex;

						while (Header.BytesUsed == 0 && (BlockIndex = Header.LastBlockIndex) != 0)
						{
							Block = await this.LoadBlockLocked(BlockIndex, true);
							Reader.Restart(Block, 0);
							Header = new BlockHeader(Reader);

							this.RegisterEmptyBlockLocked(BlockIndex);
						}

						Array.Clear(Block, 10, 4);
						this.QueueSaveBlockLocked(0, Block);

						await this.UpdateParentLinksLocked(0, Block);
					}

					if (EmptyBlocks)
						await this.RemoveEmptyBlocksLocked();

					if (SaveBlocks)
						await this.SaveUnsavedLocked();
				}
				finally
				{
					if (this.mainSynch)
						await this.fileAccess.EndWrite();
				}
			}
			else if (this.mainSynch)
				await this.fileAccess.EndWrite();
		}

		/// <summary>
		/// If there is unsaved data in the file, or in its indices.
		/// </summary>
		internal bool HasUnsavedDataLocked
		{
			get
			{
				if (!(this.blocksToSave is null) && this.blocksToSave.Count > 0)
					return true;

				if (!(this.indices is null))
				{
					foreach (IndexBTreeFile Index in this.indices)
					{
						if (Index.IndexFileLocked.HasUnsavedDataLocked)
							return true;
					}
				}

				return false;
			}
		}

		/// <summary>
		/// Saves unsaved data in the file, and in its indices. The file remains locked.
		/// </summary>
		internal async Task SaveAllUnsavedLocked()
		{
			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile Index in this.indices)
					await Index.IndexFileLocked.SaveUnsavedLocked();
			}

			await this.SaveUnsavedLocked();
		}

		private async Task SaveUnsavedLocked()
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (!(this.blocksToSave is null))
			{
				bool Changed = false;

				foreach (KeyValuePair<uint, byte[]> Rec in this.blocksToSave)
				{
					await this.DoSaveBlockLocked(Rec.Key, Rec.Value);
					Changed = true;
				}

				if (Changed)
				{
					this.blocksToSave.Clear();
					this.blocksAdded = 0;
					this.blockLimit = this.file.BlockLimit;
					await this.file.FlushAsync();
				}
			}
		}

		#endregion

		#region Blocks

		private Task<Tuple<uint, byte[]>> CreateNewBlockLocked()
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Block = null;
			uint BlockIndex = uint.MaxValue;

			if (!(this.emptyBlocks is null))
			{
				foreach (uint BlockIndex2 in this.emptyBlocks.Keys)
				{
					this.emptyBlocks.Remove(BlockIndex2);
					if (this.emptyBlocks.Count == 0)
						this.emptyBlocks = null;

					Block = new byte[this.blockSize];   // The previous array might be in use by another block.
					BlockIndex = BlockIndex2;

					break;
				}
			}

			if (Block is null)
			{
				Block = new byte[this.blockSize];
				BlockIndex = this.blockLimit;

				this.blocksAdded++;
				this.blockLimit++;
			}

			this.QueueSaveBlockLocked(BlockIndex, Block);

			return Task.FromResult(new Tuple<uint, byte[]>(BlockIndex, Block));
		}

		private async Task CreateFirstBlock()
		{
			if (this.mainSynch)
				await this.BeginWrite();

			try
			{
				await this.CreateNewBlockLocked();
			}
			finally
			{
				if (this.mainSynch)
					await this.EndWrite();
			}
		}

		/// <summary>
		/// Clears the internal memory cache.
		/// </summary>
		public void ClearCache()
		{
			this.provider.RemoveBlocks(this.id);
		}

		/// <summary>
		/// Loads a block from the file.
		/// </summary>
		/// <param name="BlockIndex">Index of block to load.</param>
		/// <returns>Loaded block.</returns>
		public async Task<byte[]> LoadBlock(uint BlockIndex)
		{
			bool NeedLock = this.lockToken != this.fileAccess.Token;

			if (NeedLock)
				await this.BeginRead();
			try
			{
				return await this.LoadBlockLocked(BlockIndex, true);
			}
			finally
			{
				if (NeedLock)
					await this.EndRead();
			}
		}

		internal async Task<byte[]> LoadBlockLocked(uint BlockIndex, bool AddToCache)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			if (this.provider.TryGetBlock(this.id, BlockIndex, out byte[] Block))
			{
				this.nrCacheLoads++;
				return Block;
			}

			if (!(this.blocksToSave is null) && this.blocksToSave.TryGetValue(BlockIndex, out Block))
			{
				this.nrCacheLoads++;
				return Block;
			}

			Block = await this.file.LoadBlock(BlockIndex);
			this.nrBlockLoads++;

			if (this.encrypted)
			{
				using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)BlockIndex) * this.blockSize)))
				{
					Block = Aes.TransformFinalBlock(Block, 0, Block.Length);
				}
			}

			if (AddToCache)
				this.provider.AddBlockToCache(this.id, BlockIndex, Block);

			return Block;
		}

		/// <summary>
		/// Saves a block to the file.
		/// </summary>
		/// <param name="BlockIndex">Block index of block in file.</param>
		/// <param name="Block">Block to save.</param>
		/// <returns>Block to save.</returns>
		public async Task SaveBlock(uint BlockIndex, byte[] Block)
		{
			await this.BeginWrite();
			try
			{
				this.QueueSaveBlockLocked(BlockIndex, Block);
			}
			finally
			{
				await this.EndWrite();
			}
		}

		internal void QueueSaveBlockLocked(uint BlockIndex, byte[] Block)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (Block is null || Block.Length != this.blockSize)
				throw Database.FlagForRepair(this.collectionName, "Block not of the correct block size.");

			if (this.provider.TryGetBlock(this.id, BlockIndex, out byte[] PrevBlock) &&
				PrevBlock != Block)
			{
#if WINDOWS_UWP
				if (AreEqual(PrevBlock, Block))
#else
				if (PrevBlock.AsSpan().SequenceEqual(Block))
#endif
				{
					this.provider.AddBlockToCache(this.id, BlockIndex, Block);   // Update to new reference.
					return;     // No need to save.
				}
			}

			if (this.blocksToSave is null)
				this.blocksToSave = new SortedDictionary<uint, byte[]>();

			this.blocksToSave[BlockIndex] = Block;
			this.blockUpdateCounter++;

			this.provider.AddBlockToCache(this.id, BlockIndex, Block);
		}

#if WINDOWS_UWP
		private static bool AreEqual(byte[] A, byte[] B)
		{
			int i, c = A.Length;

			if (B.Length != c)
				return false;

			for (i = 0; i < c; i++)
			{
				if (A[i] != B[i])
					return false;
			}

			return true;
		}

#endif
		/// <summary>
		/// This counter gets updated each time a block is updated in the file.
		/// </summary>
		internal ulong BlockUpdateCounter => this.blockUpdateCounter;

		internal async Task DoSaveBlockLocked(uint BlockIndex, byte[] Block)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] EncryptedBlock;

			if (this.encrypted)
			{
				using (ICryptoTransform Aes = this.aes.CreateEncryptor(this.aesKey, this.GetIV(((long)BlockIndex) * this.blockSize)))
				{
					EncryptedBlock = Aes.TransformFinalBlock(Block, 0, Block.Length);
				}
			}
			else
				EncryptedBlock = (byte[])Block.Clone();

			await this.file.SaveBlock(BlockIndex, EncryptedBlock);

			this.nrBlockSaves++;
		}

		private byte[] GetIV(long Position)
		{
			byte[] Input = new byte[this.ivSeedLen + 8];
			Buffer.BlockCopy(this.ivSeed, 0, Input, 0, this.ivSeedLen);
			Buffer.BlockCopy(BitConverter.GetBytes(Position), 0, Input, this.ivSeedLen, 8);
			byte[] Hash;

			using (SHA1 Sha1 = SHA1.Create())
			{
				Hash = Sha1.ComputeHash(Input);
			}

			Array.Resize(ref Hash, 16);

			return Hash;
		}

		private void RegisterEmptyBlockLocked(uint Block)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (this.emptyBlocks is null)
				this.emptyBlocks = new SortedDictionary<uint, bool>(new ReverseOrder());

			this.emptyBlocks[Block] = true;
		}

		private class ReverseOrder : IComparer<uint>
		{
			public int Compare(uint x, uint y)
			{
				return y.CompareTo(x);
			}
		}

		private async Task RemoveEmptyBlocksLocked()
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (!(this.emptyBlocks is null))
			{
				BinaryDeserializer Reader;
				BlockHeader Header;
				uint DestinationIndex;
				uint SourceIndex;
				byte[] Block;
				uint PrevBlockIndex;
				uint ParentBlockIndex;

				foreach (uint BlockIndex in this.emptyBlocks.Keys)
				{
					DestinationIndex = BlockIndex;
					SourceIndex = (uint)(this.file.BlockLimit + this.blocksAdded - 1);

					if (DestinationIndex < SourceIndex)
					{
						PrevBlockIndex = SourceIndex;

						Block = await this.LoadBlockLocked(SourceIndex, false);

						this.blocksToSave?.Remove(SourceIndex);
						this.provider.RemoveBlock(this.id, SourceIndex);

						this.QueueSaveBlockLocked(DestinationIndex, Block);
						await this.UpdateParentLinksLocked(BlockIndex, Block);

						ParentBlockIndex = BitConverter.ToUInt32(Block, 10);
						SourceIndex = ParentBlockIndex;
						Block = await this.LoadBlockLocked(SourceIndex, true);
						Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
						Header = new BlockHeader(Reader);

						if (Header.LastBlockIndex == PrevBlockIndex)
							Buffer.BlockCopy(BitConverter.GetBytes(BlockIndex), 0, Block, 6, 4);
						else
						{
							await this.ForEachObject(Block, (Link, ObjectId, Pos, Len) =>
							{
								if (Link == PrevBlockIndex)
								{
									Buffer.BlockCopy(BitConverter.GetBytes(BlockIndex), 0, Block, Pos - 4, 4);
									return false;
								}
								else
									return true;
							});
						}

						this.QueueSaveBlockLocked(SourceIndex, Block);
					}
					else
					{
						this.blocksToSave?.Remove(DestinationIndex);
						this.provider.RemoveBlock(this.id, DestinationIndex);

						if (SourceIndex != DestinationIndex)
						{
							this.blocksToSave?.Remove(SourceIndex);
							this.provider.RemoveBlock(this.id, SourceIndex);
						}
					}

					if (this.blocksAdded > 0)
						this.blocksAdded--;
					else
						await this.file.Truncate(this.file.BlockLimit - 1);

					this.blockLimit--;
				}

				this.emptyBlocks = null;
			}
		}

		#endregion

		#region BLOBs

		internal async Task<byte[]> SaveBlobLocked(byte[] Bin)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (this.blobFile is null)
				throw new FileException("BLOBs not supported in this file.", this.fileName, this.collectionName);

			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Bin, this.blockLimit);
			this.recordHandler.SkipKey(Reader);
			int KeySize = Reader.Position;
			int Len = this.isGetPayloadSizeAsync
				? (int)await this.recordHandler.GetFullPayloadSizeAsync(Reader)
				: (int)this.recordHandler.GetFullPayloadSize(Reader);
			int HeaderSize = Reader.Position;

			if (Len != Bin.Length - Reader.Position)
				throw Database.FlagForRepair(this.collectionName, "Invalid serialization of object");

			this.blobBlockLimit = this.blobFile.BlockLimit;

			byte[] Result = new byte[HeaderSize + 4];
			byte[] EncryptedBlock;
			Buffer.BlockCopy(Bin, 0, Result, 0, HeaderSize);
			Buffer.BlockCopy(BitConverter.GetBytes(this.blobBlockLimit), 0, Result, HeaderSize, 4);
			byte[] Block = new byte[this.blobBlockSize];
			int Left;
			uint Prev = uint.MaxValue;
			int Limit = this.blobBlockSize - KeySize - 8;
			int Pos = HeaderSize;
			uint BlobBlockIndex = this.blobFile.BlockLimit;

			Buffer.BlockCopy(Bin, 0, Block, 0, KeySize);

			Len += HeaderSize;
			while (Pos < Len)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(Prev), 0, Block, KeySize, 4);
				Prev = this.blobBlockLimit;

				Left = Len - Pos;
				if (Left <= Limit)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(uint.MaxValue), 0, Block, KeySize + 4, 4);
					Buffer.BlockCopy(Bin, Pos, Block, KeySize + 8, Left);
					if (Left < Limit)
						Array.Clear(Block, (int)(KeySize + 8 + Left), (int)(Limit - Left));

					Pos += Left;
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(++this.blobBlockLimit), 0, Block, KeySize + 4, 4);
					Buffer.BlockCopy(Bin, Pos, Block, KeySize + 8, Limit);
					Pos += Limit;
				}

				if (this.encrypted)
				{
					using (ICryptoTransform Aes = this.aes.CreateEncryptor(this.aesKey, this.GetIV(((long)BlobBlockIndex) * this.blobBlockSize)))
					{
						EncryptedBlock = Aes.TransformFinalBlock(Block, 0, Block.Length);
					}
				}
				else
					EncryptedBlock = (byte[])Block.Clone();

				await this.blobFile.SaveBlock(BlobBlockIndex++, EncryptedBlock);
				this.nrBlobBlockSaves++;
			}

			return Result;
		}

		internal async Task<BinaryDeserializer> LoadBlobLocked(byte[] Block, int Pos, BitArray BlobBlocksReferenced, FileStatistics Statistics)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			if (this.blobFile is null)
				throw new FileException("BLOBs not supported in this file.", this.fileName, this.collectionName);

			try
			{
				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit, Pos);
				IPrimaryKey PrimaryKey = this.recordHandler.ReadPrimaryKey(Reader);
				IPrimaryKey PrimaryKey2 = this.recordHandler.CreateKey();
				int KeySize = Reader.Position - Pos;
				uint Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetFullPayloadSizeAsync(Reader)
					: this.recordHandler.GetFullPayloadSize(Reader);

				if (Len > this.blobFile.Length)
				{
					throw Database.FlagForRepair(this.collectionName, "BLOB " + PrimaryKey.ToString() +
						" is larger than the BLOB file.");
				}

				int Bookmark = Reader.Position - Pos;
				uint BlobBlockIndex = Reader.ReadUInt32();
				uint ExpectedPrev = uint.MaxValue;
				uint Prev;
				byte[] Result = new byte[Bookmark + Len];
				byte[] BlobBlock = new byte[this.blobBlockSize];
				byte[] DecryptedBlock;
				int i = Bookmark;
				int NrRead;
				bool ChainError = false;

				Buffer.BlockCopy(Block, Pos, Result, 0, Bookmark);
				Len += (uint)Bookmark;

				while (i < Len)
				{
					if (BlobBlockIndex == uint.MaxValue)
					{
						throw Database.FlagForRepair(this.collectionName, "BLOB " +
							PrimaryKey.ToString() + " ended prematurely.");
					}

					await this.blobFile.LoadBlock(BlobBlockIndex, BlobBlock);
					this.nrBlobBlockLoads++;

					if (this.encrypted)
					{
						using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)BlobBlockIndex) * this.blobBlockSize)))
						{
							DecryptedBlock = Aes.TransformFinalBlock(BlobBlock, 0, BlobBlock.Length);
						}
					}
					else
						DecryptedBlock = (byte[])BlobBlock.Clone();

					Reader.Restart(DecryptedBlock, 0);
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);
					if (PrimaryKey2.Empty || PrimaryKey2.CompareTo(PrimaryKey) != 0)
					{
						throw Database.FlagForRepair(this.collectionName, "Block linked to by BLOB " +
							PrimaryKey.ToString() + " (" + this.collectionName +
							") was actually marked as " + PrimaryKey2.ToString() + ".");
					}

					Prev = Reader.ReadUInt32();
					if (Prev != ExpectedPrev)
						ChainError = true;

					ExpectedPrev = BlobBlockIndex;

					if (!(BlobBlocksReferenced is null))
						BlobBlocksReferenced[(int)BlobBlockIndex] = true;

					BlobBlockIndex = Reader.ReadUInt32();

					NrRead = Math.Min(this.blobBlockSize - KeySize - 8, (int)(Len - i));

					Buffer.BlockCopy(DecryptedBlock, KeySize + 8, Result, i, NrRead);
					i += NrRead;

					Statistics?.ReportBlobBlockStatistics((uint)(KeySize + 8 + NrRead), (uint)(this.blobBlockSize - NrRead - KeySize - 8));
				}

				if (BlobBlockIndex != uint.MaxValue)
				{
					throw Database.FlagForRepair(this.collectionName, "BLOB " + PrimaryKey.ToString() +
						" did not end when expected.");
				}

				if (!(BlobBlocksReferenced is null) && ChainError)
				{
					throw Database.FlagForRepair(this.collectionName, "Doubly linked list for BLOB " +
						PrimaryKey.ToString() + " is corrupt.");
				}

				Reader.Restart(Result, Bookmark);

				return Reader;
			}
			catch (OutOfMemoryException ex)
			{
				throw Database.FlagForRepair(this.collectionName, ex.Message);
			}
		}

		internal async Task DeleteBlobLocked(byte[] Bin, int Offset)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (this.blobFile is null)
				throw new FileException("BLOBs not supported in this file.", this.fileName, this.collectionName);

			this.provider.DisableBlockCachePruning();
			try
			{
				SortedDictionary<uint, bool> BlocksToRemoveSorted = new SortedDictionary<uint, bool>();
				ChunkedList<Tuple<uint, int, byte[]>> ReplacementBlocks = new ChunkedList<Tuple<uint, int, byte[]>>();
				Dictionary<uint, uint> TranslationFromTo = new Dictionary<uint, uint>();
				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Bin, this.blobBlockLimit, Offset);
				uint[] BlocksToRemove;
				byte[] BlobBlock = new byte[this.blobBlockSize];
				byte[] DecryptedBlock;
				byte[] DecryptedBlock2;
				byte[] EncryptedBlock;
				IPrimaryKey PrimaryKey = this.recordHandler.ReadPrimaryKey(Reader);
				IPrimaryKey PrimaryKey2 = this.recordHandler.CreateKey();
				IPrimaryKey PrimaryKey3 = this.recordHandler.CreateKey();
				BlockInfo Info;
				uint BlobBlockIndex;
				uint Index, Prev, Next, To, Len;
				int i, c;
				int KeySize1 = Reader.Position - Offset;
				int KeySize2;

				if (this.isGetPayloadSizeAsync)
					await this.recordHandler.GetFullPayloadSizeAsync(Reader);
				else
					this.recordHandler.GetFullPayloadSize(Reader);

				BlobBlockIndex = Reader.ReadUInt32();

				while (BlobBlockIndex != uint.MaxValue)
				{
					await this.blobFile.LoadBlock(BlobBlockIndex, BlobBlock);
					this.nrBlockLoads++;

					if (this.encrypted)
					{
						using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)BlobBlockIndex) * this.blobBlockSize)))
						{
							DecryptedBlock = Aes.TransformFinalBlock(BlobBlock, 0, BlobBlock.Length);
						}
					}
					else
						DecryptedBlock = (byte[])BlobBlock.Clone();

					Reader.Restart(DecryptedBlock, 0);
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);
					if (PrimaryKey2.Empty || PrimaryKey2.CompareTo(PrimaryKey) != 0)
						break;

					BlocksToRemoveSorted[BlobBlockIndex] = true;

					BlobBlockIndex = BitConverter.ToUInt32(DecryptedBlock, KeySize1 + 4);
				}

				c = BlocksToRemoveSorted.Count;
				BlocksToRemove = new uint[c];
				BlocksToRemoveSorted.Keys.CopyTo(BlocksToRemove, 0);

				BlobBlockIndex = this.blobFile.BlockLimit;

				for (i = c - 1; i >= 0; i--)
				{
					if (BlobBlockIndex == 0)
						break;

					BlobBlockIndex--;
					await this.blobFile.LoadBlock(BlobBlockIndex, BlobBlock);
					this.nrBlockLoads++;

					if (this.encrypted)
					{
						using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)BlobBlockIndex) * this.blobBlockSize)))
						{
							DecryptedBlock = Aes.TransformFinalBlock(BlobBlock, 0, BlobBlock.Length);
						}
					}
					else
						DecryptedBlock = (byte[])BlobBlock.Clone();

					Reader.Restart(DecryptedBlock, 0);
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);
					if (PrimaryKey2.Empty || PrimaryKey2.CompareTo(PrimaryKey) != 0)
						ReplacementBlocks.AddFirstItem(new Tuple<uint, int, byte[]>(BlobBlockIndex, Reader.Position, DecryptedBlock));
				}

				i = 0;
				foreach (Tuple<uint, int, byte[]> ReplacementBlock in ReplacementBlocks)
				{
					BlobBlockIndex = BlocksToRemove[i++];   // To
					Index = ReplacementBlock.Item1;         // From

					TranslationFromTo[Index] = BlobBlockIndex;
				}

				i = 0;
				foreach (Tuple<uint, int, byte[]> ReplacementBlock in ReplacementBlocks)
				{
					BlobBlockIndex = BlocksToRemove[i++];   // To

					Index = ReplacementBlock.Item1;           // From
					KeySize2 = ReplacementBlock.Item2;
					DecryptedBlock = ReplacementBlock.Item3;

					Prev = BitConverter.ToUInt32(DecryptedBlock, KeySize2);
					Next = BitConverter.ToUInt32(DecryptedBlock, KeySize2 + 4);

					if (Prev == uint.MaxValue)
					{
						Reader.Restart(DecryptedBlock, 0);
						this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);

						Info = await this.FindNodeLocked(PrimaryKey2, false);
						if (!(Info is null))
						{
							Reader.Restart(Info.Block, Info.InternalPosition + 4);
							this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey3);
							if (PrimaryKey2.CompareTo(PrimaryKey3) == 0)
							{
								Len = this.isGetPayloadSizeAsync
									? await this.recordHandler.GetFullPayloadSizeAsync(Reader)
									: this.recordHandler.GetFullPayloadSize(Reader);

								if (Reader.Position - Info.InternalPosition - 4 + Len > this.inlineObjectSizeLimit)
								{
									Buffer.BlockCopy(BitConverter.GetBytes(BlobBlockIndex), 0, Info.Block, Reader.Position, 4);
									this.QueueSaveBlockLocked(Info.BlockIndex, Info.Block);
								}
							}
						}
					}
					else if (TranslationFromTo.TryGetValue(Prev, out To))
						Buffer.BlockCopy(BitConverter.GetBytes(To), 0, DecryptedBlock, KeySize2, 4);
					else
					{
						await this.blobFile.LoadBlock(Prev, BlobBlock);
						this.nrBlockLoads++;

						if (this.encrypted)
						{
							using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)Prev) * this.blobBlockSize)))
							{
								DecryptedBlock2 = Aes.TransformFinalBlock(BlobBlock, 0, BlobBlock.Length);
							}
						}
						else
							DecryptedBlock2 = BlobBlock;

						Buffer.BlockCopy(BitConverter.GetBytes(BlobBlockIndex), 0, DecryptedBlock2, KeySize2 + 4, 4);

						if (this.encrypted)
						{
							using (ICryptoTransform Aes = this.aes.CreateEncryptor(this.aesKey, this.GetIV(((long)Prev) * this.blobBlockSize)))
							{
								EncryptedBlock = Aes.TransformFinalBlock(DecryptedBlock2, 0, DecryptedBlock2.Length);
							}
						}
						else
							EncryptedBlock = (byte[])DecryptedBlock2.Clone();

						await this.blobFile.SaveBlock(Prev, EncryptedBlock);
						this.nrBlockSaves++;
					}

					if (TranslationFromTo.TryGetValue(Next, out To))
						Buffer.BlockCopy(BitConverter.GetBytes(To), 0, DecryptedBlock, KeySize2 + 4, 4);
					else if (Next != uint.MaxValue)
					{
						await this.blobFile.LoadBlock(Next, BlobBlock);
						this.nrBlockLoads++;

						if (this.encrypted)
						{
							using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)Next) * this.blobBlockSize)))
							{
								DecryptedBlock2 = Aes.TransformFinalBlock(BlobBlock, 0, BlobBlock.Length);
							}
						}
						else
							DecryptedBlock2 = BlobBlock;

						Buffer.BlockCopy(BitConverter.GetBytes(BlobBlockIndex), 0, DecryptedBlock2, KeySize2, 4);

						if (this.encrypted)
						{
							using (ICryptoTransform Aes = this.aes.CreateEncryptor(this.aesKey, this.GetIV(((long)Next) * this.blobBlockSize)))
							{
								EncryptedBlock = Aes.TransformFinalBlock(DecryptedBlock2, 0, DecryptedBlock2.Length);
							}
						}
						else
							EncryptedBlock = (byte[])DecryptedBlock2.Clone();

						await this.blobFile.SaveBlock(Next, EncryptedBlock);
						this.nrBlockSaves++;
					}

					if (this.encrypted)
					{
						using (ICryptoTransform Aes = this.aes.CreateEncryptor(this.aesKey, this.GetIV(((long)BlobBlockIndex) * this.blobBlockSize)))
						{
							EncryptedBlock = Aes.TransformFinalBlock(DecryptedBlock, 0, DecryptedBlock.Length);
						}
					}
					else
						EncryptedBlock = (byte[])DecryptedBlock.Clone();

					await this.blobFile.SaveBlock(BlobBlockIndex, EncryptedBlock);
					this.nrBlockSaves++;
				}

				await this.blobFile.Truncate((uint)(this.blobFile.BlockLimit - BlocksToRemove.Length));
				this.blobBlockLimit = this.blobFile.BlockLimit;
			}
			finally
			{
				this.provider.EnableBlockCachePruning();
			}
		}

		#endregion

		#region Save new objects

		/// <summary>
		/// Saves a new object to the file.
		/// </summary>
		/// <param name="Object">Object to persist.</param>
		/// <param name="Lazy">If Lazy insert is used, i.e. sufficiant that object is inserted at next opportuity.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <returns>Primary key to the object saved.</returns>
		public async Task<IPrimaryKey> SaveNewObject(object Object, bool Lazy, ObjectCallback Callback)
		{
			Type ObjectType = Object.GetType();
			ObjectSerializer Serializer = await this.provider.GetObjectSerializerEx(ObjectType);

			return await this.SaveNewObject(Object, Serializer, Lazy, Callback);
		}

		/// <summary>
		/// Saves a new object to the file.
		/// </summary>
		/// <param name="Object">Object to persist.</param>
		/// <param name="Serializer">Object serializer. If not provided, the serializer registered for the corresponding type will be used.</param>
		/// <param name="Lazy">If Lazy insert is used, i.e. sufficiant that object is inserted at next opportuity.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <returns>Primary key of object saved.</returns>
		public async Task<IPrimaryKey> SaveNewObject(object Object, ObjectSerializer Serializer, bool Lazy, ObjectCallback Callback)
		{
			GuidPrimaryKey PrimaryKey;

			if (Lazy)
			{
				if (await this.TryBeginWrite(0))
				{
					try
					{
						PrimaryKey = await this.SaveNewObjectLocked(Object, Serializer, NestedLocks.CreateIfNested(this, true, Serializer));
					}
					finally
					{
						await this.EndWrite();
					}
				}
				else
				{
					this.QueueForSave(Object, Serializer, Callback, WriteOp.Insert);
					return new GuidPrimaryKey();
				}
			}
			else
			{
				await this.BeginWrite();
				try
				{
					PrimaryKey = await this.SaveNewObjectLocked(Object, Serializer, NestedLocks.CreateIfNested(this, true, Serializer));
				}
				finally
				{
					await this.EndWrite();
				}
			}

			if (!(Callback is null))
				Callback(Object);

			return PrimaryKey;
		}

		/// <summary>
		/// Saves a new object to the file (which is locked).
		/// </summary>
		/// <param name="Object">Object to persist.</param>
		/// <param name="State">State object, passed on in recursive calls.</param>
		internal async Task<Guid> SaveNewObjectLocked(object Object, object State)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			Type ObjectType = Object.GetType();
			ObjectSerializer Serializer = await this.provider.GetObjectSerializerEx(ObjectType);

			return (await this.SaveNewObjectLocked(Object, Serializer, State)).Value;
		}

		/// <summary>
		/// Saves a new set of objects to the file.
		/// </summary>
		/// <param name="Objects">Objects to persist.</param>
		/// <param name="Serializer">Object serializer. If not provided, the serializer registered for the corresponding type will be used.</param>
		/// <param name="Lazy">If Lazy insert is used, i.e. sufficiant that object is inserted at next opportuity.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		public async Task SaveNewObjects(IEnumerable<object> Objects, ObjectSerializer Serializer, bool Lazy, ObjectsCallback Callback)
		{
			ChunkedList<Guid> ObjectIds = new ChunkedList<Guid>();

			if (Lazy)
			{
				if (await this.TryBeginWrite(0))
				{
					NestedLocks State = NestedLocks.CreateIfNested(this, true, Serializer);

					try
					{
						foreach (object Object in Objects)
							await this.SaveNewObjectLocked(Object, Serializer, State);
					}
					finally
					{
						await this.EndWrite();
					}
				}
				else
				{
					this.QueueForSave(Objects, Serializer, Callback, WriteOp.Insert);
					return;
				}
			}
			else
			{
				await this.BeginWrite();
				try
				{
					NestedLocks State = NestedLocks.CreateIfNested(this, true, Serializer);

					foreach (object Object in Objects)
						ObjectIds.Add((await this.SaveNewObjectLocked(Object, Serializer, State)).Value);
				}
				finally
				{
					await this.EndWrite();
				}
			}

			if (!(Callback is null))
				Callback(Objects);
		}

		internal async Task<GuidPrimaryKey> SaveNewObjectLocked(object Object, ObjectSerializer Serializer, object State)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			BinarySerializer Writer;
			GuidPrimaryKey ObjectId;
			byte[] Bin;

			Tuple<GuidPrimaryKey, BlockInfo> Rec = await this.PrepareObjectIdForSaveLocked(Object, Serializer);
			ObjectId = Rec.Item1;
			BlockInfo Leaf = Rec.Item2;
			bool Nested = Serializer.HasByReference;

			if (Nested && State is null)
				State = NestedLocks.CreateIfNested(this, true, Serializer);

			Writer = new BinarySerializer(this.collectionName, this.encoding);
			await Serializer.Serialize(Writer, false, false, Object, State);
			Bin = Writer.GetSerialization();

			if (Serializer.HasByReference && State is NestedLocks Locks && Locks.HasBeenTouched(this))
				Leaf = await this.FindLeafNodeLocked(ObjectId);

			await this.SaveNewObjectLocked(Bin, Leaf);

			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile Index in this.indices)
					await Index.SaveNewObjectLocked(ObjectId.Value, Object, Serializer);
			}

			return ObjectId;
		}

		internal async Task SaveNewObjectLocked(byte[] Bin, BlockInfo Info)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (Bin.Length > this.inlineObjectSizeLimit)
			{
				byte[] BlobReference = await this.SaveBlobLocked(Bin);
				BlobReference = this.recordHandler.EncodeBlobReference(BlobReference, Bin);

				if (BlobReference.Length > this.inlineObjectSizeLimit)
				{
					await this.DeleteBlobLocked(BlobReference, 0);
					throw new ArgumentException("Key too long.");
				}

				Bin = BlobReference;
			}

			await this.InsertObjectLocked(Info.BlockIndex, Info.Header, Info.Block,
				Bin, Bin.Length, Info.InternalPosition, 0, 0, true, Info.LastObject);
		}

		private void QueueForSave(object Object, ObjectSerializer Serializer, ObjectCallback Callback, WriteOp Operation)
		{
			lock (this.synchObject)
			{
				if (this.objectsToSave is null)
					this.objectsToSave = new ChunkedList<SaveRec>();

				this.objectsToSave.Add(new SaveRec()
				{
					Object = Object,
					Serializer = Serializer,
					Operation = Operation,
					ObjectCallback = Callback
				});
			}
		}

		private void QueueForSave(IEnumerable<object> Objects, ObjectSerializer Serializer, ObjectsCallback Callback, WriteOp Operation)
		{
			lock (this.synchObject)
			{
				if (this.objectsToSave is null)
					this.objectsToSave = new ChunkedList<SaveRec>();

				foreach (object Object in Objects)
				{
					this.objectsToSave.Add(new SaveRec()
					{
						Object = Object,
						Serializer = Serializer,
						Operation = Operation,
						ObjectsCallback = Callback
					});
				}
			}
		}

		private void QueueForSave(FindDeleteLazyRec Rec, ObjectSerializer Serializer, ObjectsCallback Callback, WriteOp Operation)
		{
			lock (this.synchObject)
			{
				if (this.objectsToSave is null)
					this.objectsToSave = new ChunkedList<SaveRec>();

				this.objectsToSave.Add(new SaveRec()
				{
					Object = Rec,
					Serializer = Serializer,
					Operation = Operation,
					ObjectsCallback = Callback
				});
			}
		}

		private async Task<Tuple<GuidPrimaryKey, BlockInfo>> PrepareObjectIdForSaveLocked(object Object, ObjectSerializer Serializer)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			bool HasObjectId = await Serializer.HasObjectId(Object);
			BlockInfo Leaf;
			GuidPrimaryKey ObjectId;

			if (HasObjectId)
			{
				ObjectId = new GuidPrimaryKey(await Serializer.GetObjectId(Object, false, NestedLocks.CreateIfNested(this, true, Serializer)));
				Leaf = await this.FindLeafNodeLocked(ObjectId);

				if (Leaf is null)
					throw new KeyAlreadyExistsException("Object with same Object ID already exists.", this.collectionName);
			}
			else
			{
				do
				{
					ObjectId = new GuidPrimaryKey(CreateDatabaseGUID());
				}
				while ((Leaf = await this.FindLeafNodeLocked(ObjectId)) is null);

				if (!await Serializer.TrySetObjectId(Object, ObjectId.Value))
					throw new NotSupportedException("Unable to set Object ID.");
			}

			return new Tuple<GuidPrimaryKey, BlockInfo>(ObjectId, Leaf);
		}

		internal async Task InsertObjectLocked(uint BlockIndex, BlockHeader Header,
			byte[] Block, byte[] Data, int DataLen, int InsertAt, uint ChildRightLink,
			uint ChildRightLinkSize, bool IncSize, bool LastObject)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			int Used = Header.BytesUsed;
			int PayloadSize = Used + 4 + DataLen;

			if (BlockHeaderSize + PayloadSize <= this.blockSize)      // Add object to current node
			{
				if (InsertAt < BlockHeaderSize + Used)
				{
					InsertAt += 4;
					Buffer.BlockCopy(Block, InsertAt, Block, InsertAt + 4 + DataLen, BlockHeaderSize + Used - InsertAt);
					Buffer.BlockCopy(Data, 0, Block, InsertAt, DataLen);
					InsertAt += DataLen;
					Buffer.BlockCopy(BitConverter.GetBytes(ChildRightLink), 0, Block, InsertAt, 4);
				}
				else
				{
					Buffer.BlockCopy(Block, 6, Block, InsertAt, 4);   // Last block link
					InsertAt += 4;
					Buffer.BlockCopy(Data, 0, Block, InsertAt, DataLen);
					Buffer.BlockCopy(BitConverter.GetBytes(ChildRightLink), 0, Block, 6, 4);  // New last block link
				}

				Header.BytesUsed += (ushort)(4 + DataLen);
				Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);

				if (IncSize && Header.SizeSubtree < uint.MaxValue)
				{
					Header.SizeSubtree++;
					Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);
				}

				this.QueueSaveBlockLocked(BlockIndex, Block);

				if (IncSize)
				{
					while (BlockIndex != 0)
					{
						BlockIndex = Header.ParentBlockIndex;

						Block = await this.LoadBlockLocked(BlockIndex, true);
						BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
						Header = new BlockHeader(Reader);

						if (Header.SizeSubtree >= uint.MaxValue)
							break;

						Header.SizeSubtree++;

						Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);
						this.QueueSaveBlockLocked(BlockIndex, Block);
					}
				}
			}
			else                                                                    // Split node.
			{
				BlockSplitter Splitter;

				if (LastObject)
					Splitter = new BlockSplitterLast(this.blockSize);
				else
					Splitter = new BlockSplitterMiddle(PayloadSize);

				Tuple<uint, byte[]> Left;
				Tuple<uint, byte[]> Right = await this.CreateNewBlockLocked();
				uint LeftLink;
				uint RightLink = Right.Item1;
				bool CheckParentLinksLeft = false;
				bool CheckParentLinksRight = true;

				Splitter.RightBlock = Right.Item2;

				if (BlockIndex == 0)   // Create new root
				{
					Left = await this.CreateNewBlockLocked();
					LeftLink = Left.Item1;
					Splitter.LeftBlock = Left.Item2;
					CheckParentLinksLeft = true;
				}
				else                        // Reuse current node for new left node.
				{
					LeftLink = BlockIndex;
					Splitter.LeftBlock = new byte[this.blockSize];
				}

				int Len;
				int Pos;
				int c;
				uint BlockLink;
				uint ChildSize;
				bool Leaf = true;
				IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();

				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit, BlockHeaderSize);

				do
				{
					Pos = Reader.Position;

					BlockLink = Reader.ReadBlockLink();                  // Block link.
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
					if (PrimaryKey.Empty)
						break;

					if (BlockLink != 0)
					{
						Leaf = false;
						ChildSize = await this.GetObjectSizeOfBlockLocked(BlockLink);
					}
					else
						ChildSize = 0;

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					c = Reader.Position - Pos + Len;

					if (Pos == InsertAt)
					{
						Splitter.NextBlock(BlockLink, Data, 0, DataLen, ChildSize);
						Splitter.NextBlock(ChildRightLink, Block, Pos + 4, c - 4, ChildRightLinkSize);
					}
					else
						Splitter.NextBlock(BlockLink, Block, Pos + 4, c - 4, ChildSize);

					Reader.Position += Len;
				}
				while (Reader.BytesLeft >= 4);

				if (!PrimaryKey.Empty)
					Pos = Reader.Position;

				if (Pos == InsertAt)
				{
					BlockLink = BitConverter.ToUInt32(Block, 6);
					ChildSize = BlockLink == 0 ? 0 : await this.GetObjectSizeOfBlockLocked(BlockLink);
					Splitter.NextBlock(BlockLink, Data, 0, DataLen, ChildSize);

					Splitter.RightLastBlockIndex = ChildRightLink;
					if (ChildRightLink != 0)
						Splitter.RightSizeSubtree += ChildRightLinkSize;
				}
				else
				{
					BlockLink = BitConverter.ToUInt32(Block, 6);
					Splitter.RightLastBlockIndex = BlockLink;
					if (BlockLink != 0)
						Splitter.RightSizeSubtree += await this.GetObjectSizeOfBlockLocked(BlockLink);
				}

				ushort LeftBytesUsed = (ushort)(Splitter.LeftPos - BlockHeaderSize);
				ushort RightBytesUsed = (ushort)(Splitter.RightPos - BlockHeaderSize);

				uint ParentLink = BlockIndex == 0 ? 0 : Header.ParentBlockIndex;

				Buffer.BlockCopy(BitConverter.GetBytes(LeftBytesUsed), 0, Splitter.LeftBlock, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(Splitter.LeftSizeSubtree), 0, Splitter.LeftBlock, 2, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(ParentLink), 0, Splitter.LeftBlock, 10, 4);

				Buffer.BlockCopy(BitConverter.GetBytes(RightBytesUsed), 0, Splitter.RightBlock, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(Splitter.RightSizeSubtree), 0, Splitter.RightBlock, 2, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(ParentLink), 0, Splitter.RightBlock, 10, 4);

				this.QueueSaveBlockLocked(LeftLink, Splitter.LeftBlock);
				this.QueueSaveBlockLocked(RightLink, Splitter.RightBlock);

				if (BlockIndex == 0)
				{
					ushort NewParentBytesUsed = (ushort)(4 + Splitter.ParentObject.Length);
					uint NewParentSizeSubtree = 1 + Splitter.LeftSizeSubtree + Splitter.RightSizeSubtree;
					byte[] NewParentBlock = new byte[this.blockSize];

					if (NewParentSizeSubtree <= Splitter.LeftSizeSubtree || NewParentSizeSubtree <= Splitter.RightSizeSubtree)
						NewParentSizeSubtree = uint.MaxValue;

					Buffer.BlockCopy(BitConverter.GetBytes(NewParentBytesUsed), 0, NewParentBlock, 0, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(NewParentSizeSubtree), 0, NewParentBlock, 2, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(RightLink), 0, NewParentBlock, 6, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(LeftLink), 0, NewParentBlock, 14, 4);
					Buffer.BlockCopy(Splitter.ParentObject, 0, NewParentBlock, 18, Splitter.ParentObject.Length);

					this.QueueSaveBlockLocked(0, NewParentBlock);
				}
				else
				{
					byte[] ParentBlock = await this.LoadBlockLocked(ParentLink, true);
					BinaryDeserializer ParentReader = new BinaryDeserializer(this.collectionName, this.encoding, ParentBlock, this.blockLimit);

					BlockHeader ParentHeader = new BlockHeader(ParentReader);
					int ParentLen;
					int ParentPos;
					uint ParentBlockIndex;

					if (ParentHeader.LastBlockIndex == LeftLink)
						ParentPos = BlockHeaderSize + ParentHeader.BytesUsed;
					else
					{
						do
						{
							ParentPos = ParentReader.Position;

							ParentBlockIndex = ParentReader.ReadBlockLink();                  // Block link.
							if (!this.recordHandler.SkipKey(ParentReader))
								break;

							ParentLen = this.isGetPayloadSizeAsync
								? await this.recordHandler.GetPayloadSizeAsync(ParentReader)
								: this.recordHandler.GetPayloadSize(ParentReader);

							ParentReader.Position += ParentLen;
						}
						while (ParentBlockIndex != LeftLink && ParentReader.BytesLeft >= 4);

						if (ParentBlockIndex != LeftLink)
						{
							throw Database.FlagForRepair(this.collectionName, "Parent link points to parent block (" + ParentLink.ToString() +
								") with no reference to child block (" + LeftLink.ToString() + ").");
						}
					}

					await this.InsertObjectLocked(ParentLink, ParentHeader, ParentBlock,
						Splitter.ParentObject, Splitter.ParentObject.Length, ParentPos,
						RightLink, Splitter.RightSizeSubtree, IncSize, LastObject);
				}

				if (!Leaf)
				{
					if (CheckParentLinksLeft)
						await this.UpdateParentLinksLocked(LeftLink, Splitter.LeftBlock);

					if (CheckParentLinksRight)
						await this.UpdateParentLinksLocked(RightLink, Splitter.RightBlock);
				}
			}
		}

		private async Task UpdateParentLinksLocked(uint BlockIndex, byte[] Block)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			int Len;
			uint ChildLink;

			BlockHeader.SkipHeader(Reader);

			do
			{
				ChildLink = Reader.ReadBlockLink();                  // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				if (ChildLink != 0)
					await this.CheckChildParentLinkLocked(ChildLink, BlockIndex);

				Reader.Position += Len;
			}
			while (Reader.BytesLeft >= 4);

			ChildLink = BitConverter.ToUInt32(Block, 6);
			if (ChildLink != 0)
				await this.CheckChildParentLinkLocked(ChildLink, BlockIndex);
		}

		private async Task<uint> GetObjectSizeOfBlockLocked(uint BlockIndex)
		{
			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);

			return BitConverter.ToUInt32(Block, 2);
		}

		private async Task CheckChildParentLinkLocked(uint ChildLink, uint NewParentLink)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] ChildBlock = await this.LoadBlockLocked(ChildLink, true);

			uint ChildParentLink = BitConverter.ToUInt32(ChildBlock, 10);
			if (ChildParentLink != NewParentLink)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(NewParentLink), 0, ChildBlock, 10, 4);
				this.QueueSaveBlockLocked(ChildLink, ChildBlock);
			}
		}

		internal async Task<BlockInfo> FindLeafNodeLocked(IPrimaryKey PrimaryKey)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			uint BlockIndex = 0;
			bool LastObject = true;

			while (true)
			{
				byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);

				BlockHeader Header = new BlockHeader(Reader);
				IPrimaryKey PrimaryKey2 = this.recordHandler.CreateKey();
				int Len;
				int Pos;
				uint BlockLink;
				int Comparison;
				bool IsEmpty;

				do
				{
					Pos = Reader.Position;

					BlockLink = Reader.ReadBlockLink();                  // Block link.
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);

					if (IsEmpty = PrimaryKey2.Empty)
					{
						Comparison = 1;
						break;
					}

					Comparison = PrimaryKey.CompareTo(PrimaryKey2);

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					Reader.Position += Len;
				}
				while (Comparison > 0 && Reader.BytesLeft >= 4);

				if (Comparison == 0)                                       // Object ID already found.
					return null;
				else if (IsEmpty || Comparison > 0)
				{
					if (Header.LastBlockIndex == 0)
						return new BlockInfo(Header, Block, BlockIndex, IsEmpty ? Pos : Reader.Position, LastObject, false);
					else
						BlockIndex = Header.LastBlockIndex;
				}
				else
				{
					LastObject = false;
					if (BlockLink == 0)
						return new BlockInfo(Header, Block, BlockIndex, Pos, false, false);
					else
						BlockIndex = BlockLink;
				}
			}
		}

		#endregion

		#region Load Object

		/// <summary>
		/// Loads an object from the file.
		/// </summary>
		/// <param name="PrimaryKey">ID of object to load.</param>
		public Task<object> LoadObject(IPrimaryKey PrimaryKey)
		{
			return this.LoadObject(PrimaryKey, null);
		}

		/// <summary>
		/// Loads an object from the file.
		/// </summary>
		/// <typeparam name="T">Type of object to load.</typeparam>
		/// <param name="PrimaryKey">ID of object to load.</param>
		public async Task<T> LoadObject<T>(IPrimaryKey PrimaryKey)
		{
			return (T)await this.LoadObject(PrimaryKey, await this.provider.GetObjectSerializer(typeof(T)));
		}

		/// <summary>
		/// Loads an object from the file.
		/// </summary>
		/// <param name="PrimaryKey">ID of object to load.</param>
		/// <param name="Type">Type of object to load.</param>
		public async Task<T> LoadObject<T>(IPrimaryKey PrimaryKey, Type Type)
		{
			return (T)await this.LoadObject(PrimaryKey, await this.provider.GetObjectSerializer(Type));
		}

		/// <summary>
		/// Loads an object from the file.
		/// </summary>
		/// <param name="PrimaryKey">ID of object to load.</param>
		/// <param name="Serializer">Object serializer. If not provided, the serializer will be deduced from information stored in the file.</param>
		public Task<object> LoadObject(IPrimaryKey PrimaryKey, IObjectSerializer Serializer)
		{
			return ReferenceLocks.Read(this, true, () => this.LoadObjectLocked(PrimaryKey, Serializer));
		}

		internal async Task<object> LoadObjectLocked(IPrimaryKey PrimaryKey, IObjectSerializer Serializer)
		{
			BlockInfo Info = await this.FindNodeLocked(PrimaryKey, false)
				?? throw new KeyNotFoundException("Object not found.");

			return await this.ParseObjectLocked(Info, Serializer);
		}

		internal Task<object> TryLoadObject(IPrimaryKey PrimaryKey, IObjectSerializer Serializer)
		{
			return ReferenceLocks.Read(this, true, () => this.TryLoadObjectLocked(PrimaryKey, Serializer));
		}

		internal async Task<object> TryLoadObjectLocked(IPrimaryKey PrimaryKey, IObjectSerializer Serializer)
		{
			BlockInfo Info = await this.FindNodeLocked(PrimaryKey, false);
			if (Info is null)
				return null;
			else
				return await this.ParseObjectLocked(Info, Serializer);
		}

		internal async Task<object> ParseObjectLocked(BlockInfo Info, IObjectSerializer Serializer)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			int Pos = Info.InternalPosition + 4;
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Info.Block, this.blockLimit, Pos);

			this.recordHandler.SkipKey(Reader);
			bool IsBlob = this.isGetPayloadSizeAsync
				? await this.recordHandler.IsBlobAsync(Reader)
				: this.recordHandler.IsBlob(Reader);

			if (IsBlob)
			{
				Reader = await this.LoadBlobLocked(Info.Block, Pos, null, null);
				Pos = 0;
			}

			if (Serializer is null)
			{
				string TypeName = this.recordHandler.GetPayloadType(Reader);
				if (string.IsNullOrEmpty(TypeName))
					Serializer = this.genericSerializer;
				else
				{
					Type T = Types.GetType(TypeName);
					if (!(T is null))
						Serializer = await this.provider.GetObjectSerializer(T);
					else
						Serializer = this.genericSerializer;
				}
			}

			Reader.Position = Pos;

			return await Serializer.Deserialize(Reader, ObjectSerializer.TYPE_OBJECT, false);
		}

		internal async Task<BlockInfo> FindNodeLocked(IPrimaryKey PrimaryKey, bool ReturnInsertPositionIfNotFound)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			uint BlockIndex = 0;
			bool LastObject = true;

			if (PrimaryKey.Empty)
				return null;

			while (true)
			{
				byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);

				BlockHeader Header = new BlockHeader(Reader);
				IPrimaryKey PrimaryKey2 = this.recordHandler.CreateKey();
				int Len;
				int Pos;
				uint BlockLink;
				int Comparison;
				bool IsEmpty;

				do
				{
					Pos = Reader.Position;

					BlockLink = Reader.ReadBlockLink();                  // Block link.
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);

					if (IsEmpty = PrimaryKey2.Empty)
					{
						Comparison = 1;
						break;
					}

					Comparison = PrimaryKey.CompareTo(PrimaryKey2);

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					Reader.Position += Len;
				}
				while (Comparison > 0 && Reader.BytesLeft >= 4);

				if (Comparison == 0)                                       // Object ID found.
					return new BlockInfo(Header, Block, BlockIndex, Pos, false, true);
				else if (IsEmpty || Comparison > 0)
				{
					if (Header.LastBlockIndex == 0)
					{
						if (ReturnInsertPositionIfNotFound)
							return new BlockInfo(Header, Block, BlockIndex, IsEmpty ? Pos : Reader.Position, LastObject, false);
						else
							return null;
					}
					else
						BlockIndex = Header.LastBlockIndex;
				}
				else
				{
					LastObject = false;
					if (BlockLink == 0)
					{
						if (ReturnInsertPositionIfNotFound)
							return new BlockInfo(Header, Block, BlockIndex, Pos, false, false);
						else
							return null;
					}
					else
						BlockIndex = BlockLink;
				}
			}
		}

		/// <summary>
		/// Loads the next object in a block that may be damaged. Objects that cannot be loaded are skipped.
		/// </summary>
		/// <param name="Block">Block</param>
		/// <param name="Pos">Position in the block where the next object should begin.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		/// <returns>Next object, and the position after it. The object is null if there are no more objects that can be loaded.</returns>
		internal async Task<KeyValuePair<GenericObject, int>> LoadNextObjectLocked(byte[] Block, int Pos, ProfilerThread Thread)
		{
			KeyValuePair<GenericObject, int> Next = await this.LoadObjectAtLocked(Block, Pos, false, Thread);
			int NextPos = Pos;

			while (Next.Key is null && Next.Value > 0)
			{
				NextPos = Next.Value;
				Next = await this.LoadObjectAtLocked(Block, NextPos, false, Thread);
			}

			if (!(Next.Key is null))
				return Next;

			int Expected = -Next.Value;
			int End = Block.Length;

			while (End > NextPos && Block[End - 1] == 0)        // Unused bytes are zero.
				End--;

			if (End == NextPos)
				return Next;

			// If an object is damaged, its length can be damaged too, or the rest of the block can have moved, so the next
			// object is searched for. To avoid contents that resemble an object, it must begin where the damaged object ends,
			// or be followed by another object, or by the end of the objects in the block. The search includes objects with
			// unknown names, since damaged contents, if short, can look like such objects.

			while (++Pos + MinObjectSize <= End)
			{
				Next = await this.LoadObjectAtLocked(Block, Pos, Pos != Expected, null);

				if (!(Next.Key is null) &&
					(Next.Key.Count > 0 || !string.IsNullOrEmpty(Next.Key.TypeName)) &&
					(Pos == Expected || Next.Value >= End || (await this.LoadObjectAtLocked(Block, Next.Value, true, null)).Value > 0))
				{
					return Next;
				}
			}

			return new KeyValuePair<GenericObject, int>(null, 0);
		}

		/// <summary>
		/// Loads the object at a position in a block that may be damaged.
		/// </summary>
		/// <param name="Block">Block</param>
		/// <param name="Pos">Position in the block.</param>
		/// <param name="CheckLink">If the block link of the object must be valid.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		/// <returns>Object, and the position after it. The object is null if it cannot be loaded. If it is damaged, the position is
		/// negative, since the length of the object can be damaged too. The position is 0 if there is no object.</returns>
		private async Task<KeyValuePair<GenericObject, int>> LoadObjectAtLocked(byte[] Block, int Pos, bool CheckLink, ProfilerThread Thread)
		{
			GenericObject Object = null;
			int End = 0;

			if (Pos + MinObjectSize > Block.Length ||
				(CheckLink && BitConverter.ToUInt32(Block, Pos) >= this.blockLimit))
			{
				return new KeyValuePair<GenericObject, int>(null, 0);
			}

			try
			{
				BinaryDeserializer Reader = new StackSafeDeserializer(this.collectionName, this.encoding, Block, this.blockLimit, Pos);

				Reader.SkipBlockLink();
				Pos = Reader.Position;

				if (!this.recordHandler.SkipKey(Reader))
					return new KeyValuePair<GenericObject, int>(null, 0);

				uint Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetFullPayloadSizeAsync(Reader)
					: this.recordHandler.GetFullPayloadSize(Reader);
				bool IsBlob = Reader.Position - Pos + Len > this.inlineObjectSizeLimit;
				int Size = IsBlob ? 4 : (int)Len;

				if (Size > Reader.BytesLeft)
					return new KeyValuePair<GenericObject, int>(null, 0);

				End = -(Reader.Position + Size);

				if (IsBlob)
				{
					Reader = await this.LoadBlobLocked(Block, Pos, null, null);
					Reader = new StackSafeDeserializer(this.collectionName, this.encoding, Reader.Data, this.blockLimit, 0);
					Pos = 0;
				}

				// The structure is checked first. If it is correct, the length is correct, even if the names in the object are unknown.

				Reader.Position = Pos;
				await this.genericSerializer.Deserialize(Reader, ObjectSerializer.TYPE_OBJECT, false, false);

				if (Reader.Position == (IsBlob ? Reader.Data.Length : -End))
				{
					End = -End;
					Reader.Position = Pos;
					Object = await this.genericSerializer.Deserialize(Reader, ObjectSerializer.TYPE_OBJECT, false, true) as GenericObject;
				}
			}
			catch (Exception ex) when (!(ex is TimeoutException))
			{
				Thread?.Exception(ex);
			}

			return new KeyValuePair<GenericObject, int>(Object, End);
		}

		#endregion

		#region Update Object

		/// <summary>
		/// Updates an object in the database, using the object serializer corresponding to the type of object being updated.
		/// </summary>
		/// <param name="Object">Object to update.</param>
		/// <param name="Lazy">If update can be done at next convenient time.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <returns>Task object that can be used to wait for the asynchronous method to complete.</returns>
		/// <exception cref="NotSupportedException">Thrown, if the corresponding class does not have an Object ID property, 
		/// or if the corresponding property type is not supported.</exception>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task UpdateObject(object Object, bool Lazy, ObjectCallback Callback)
		{
			Type ObjectType = Object.GetType();
			ObjectSerializer Serializer = await this.provider.GetObjectSerializerEx(ObjectType);
			await this.UpdateObject(Object, Serializer, Lazy, Callback);
		}

		/// <summary>
		/// Updates an object in the database.
		/// </summary>
		/// <param name="Object">Object to update.</param>
		/// <param name="Serializer">Object serializer to use.</param>
		/// <param name="Lazy">If update can be done at next convenient time.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <returns>Task object that can be used to wait for the asynchronous method to complete.</returns>
		/// <exception cref="NotSupportedException">Thrown, if the corresponding class does not have an Object ID property, 
		/// or if the corresponding property type is not supported.</exception>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task UpdateObject(object Object, ObjectSerializer Serializer, bool Lazy, ObjectCallback Callback)
		{
			if (Lazy && !await this.TryBeginWrite(0))
			{
				this.QueueForSave(Object, Serializer, Callback, WriteOp.Update);
				return;
			}

			await ReferenceLocks.Write(this, Lazy, () => this.UpdateObjectLocked(Object, Serializer));

			if (!(Callback is null))
				Callback(Object);
		}

		private async Task UpdateObjectLocked(object Object, ObjectSerializer Serializer)
		{
			Guid ObjectId = await Serializer.GetObjectId(Object, false, NestedLocks.CreateIfNested(this, true, Serializer));
			BinarySerializer Writer = new BinarySerializer(this.collectionName, this.encoding);
			await Serializer.Serialize(Writer, false, false, Object, NestedLocks.CreateIfNested(this, true, Serializer));
			byte[] Bin = Writer.GetSerialization();

			BlockInfo Info = await this.FindNodeLocked(new GuidPrimaryKey(ObjectId), false)
				?? throw new KeyNotFoundException("Object not found.");

			object Old = await this.ParseObjectLocked(Info, Serializer);

			await this.ReplaceObjectLocked(Bin, Info, true);

			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile Index in this.indices)
					await Index.UpdateObjectLocked(ObjectId, Old, Object, Serializer);
			}
		}

		/// <summary>
		/// Updates a set of objects in the database.
		/// </summary>
		/// <param name="Objects">Objects to update.</param>
		/// <param name="Serializer">Object serializer to use.</param>
		/// <param name="Lazy">If update can be done at next convenient time.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <returns>Task object that can be used to wait for the asynchronous method to complete.</returns>
		/// <exception cref="NotSupportedException">Thrown, if the corresponding class does not have an Object ID property, 
		/// or if the corresponding property type is not supported.</exception>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task UpdateObjects(IEnumerable<object> Objects, ObjectSerializer Serializer, bool Lazy, ObjectsCallback Callback)
		{
			using (IEnumerator<object> e = Objects.GetEnumerator())
			{
				bool Updated = true;

				if (Lazy && !await this.TryBeginWrite(0))
				{
					this.QueueForSave(Objects, Serializer, Callback, WriteOp.Update);
					return;
				}

				await ReferenceLocks.Write(this, Lazy, async () =>
				{
					while (!Updated || e.MoveNext())
					{
						Updated = false;    // If starting over, the operation continues with this object.
						await this.UpdateObjectLocked(e.Current, Serializer);
						Updated = true;
					}
				});
			}

			if (!(Callback is null))
				Callback(Objects);
		}

		internal async Task ReplaceObjectLocked(byte[] Bin, BlockInfo Info, bool DeleteBlob)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			this.provider.DisableBlockCachePruning();
			try
			{
				byte[] Block = Info.Block;
				BlockHeader Header = Info.Header;
				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit, Info.InternalPosition + 4);
				this.recordHandler.SkipKey(Reader);

				uint BlockIndex = Info.BlockIndex;
				KeyValuePair<int, bool> P = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeExAsync(Reader)
					: this.recordHandler.GetPayloadSizeEx(Reader);
				int Len = P.Key;
				bool IsBlob = P.Value;

				if (IsBlob && DeleteBlob)
					await this.DeleteBlobLocked(Block, Info.InternalPosition + 4);

				if (DeleteBlob && Bin.Length > this.inlineObjectSizeLimit)
				{
					byte[] BlobReference = await this.SaveBlobLocked(Bin);
					BlobReference = this.recordHandler.EncodeBlobReference(BlobReference, Bin);

					if (BlobReference.Length > this.inlineObjectSizeLimit)
					{
						await this.DeleteBlobLocked(BlobReference, 0);
						throw new ArgumentException("Key too long.");
					}

					Bin = BlobReference;
				}

				int NewSize = Bin.Length;
				int OldSize = Reader.Position + Len - (Info.InternalPosition + 4);
				int DeltaSize = NewSize - OldSize;
				int i;

				if (Header.BytesUsed + BlockHeaderSize + DeltaSize <= this.blockSize)
				{
					if (DeltaSize != 0)
					{
						i = Header.BytesUsed + BlockHeaderSize - (Info.InternalPosition + 4 + OldSize);
						if (i > 0)
							Buffer.BlockCopy(Block, Info.InternalPosition + 4 + OldSize, Block, Info.InternalPosition + 4 + NewSize, i);

						Header.BytesUsed += (ushort)DeltaSize;
						Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);

						if (DeltaSize < 0)
							Array.Clear(Block, Header.BytesUsed + BlockHeaderSize, -DeltaSize);
					}

					Buffer.BlockCopy(Bin, 0, Block, Info.InternalPosition + 4, NewSize);

					this.QueueSaveBlockLocked(BlockIndex, Block);
				}
				else
				{
					BlockSplitter Splitter = new BlockSplitterMiddle(this.blockSize);
					Tuple<uint, byte[]> Left;
					Tuple<uint, byte[]> Right = await this.CreateNewBlockLocked();
					uint LeftLink;
					uint RightLink = Right.Item1;
					bool CheckParentLinksLeft = false;
					bool CheckParentLinksRight = true;

					Splitter.RightBlock = Right.Item2;

					if (BlockIndex == 0)   // Create new root
					{
						Left = await this.CreateNewBlockLocked();
						LeftLink = Left.Item1;
						Splitter.LeftBlock = Left.Item2;
						CheckParentLinksLeft = true;
					}
					else                        // Reuse current node for new left node.
					{
						LeftLink = BlockIndex;
						Splitter.LeftBlock = new byte[this.blockSize];
					}

					int Pos;
					int c;
					uint BlockLink;
					uint ChildSize;
					IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
					bool Leaf = true;

					Reader.Restart(Block, BlockHeaderSize);

					do
					{
						Pos = Reader.Position;

						BlockLink = Reader.ReadBlockLink();                    // Block link.
						this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
						if (PrimaryKey.Empty)
							break;

						if (BlockLink != 0)
						{
							Leaf = false;
							ChildSize = await this.GetObjectSizeOfBlockLocked(BlockLink);
						}
						else
							ChildSize = 0;

						Len = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeAsync(Reader)
							: this.recordHandler.GetPayloadSize(Reader);

						c = Reader.Position - Pos + Len;

						if (Pos == Info.InternalPosition)
							Splitter.NextBlock(BlockLink, Bin, 0, Bin.Length, ChildSize);
						else
							Splitter.NextBlock(BlockLink, Block, Pos + 4, c - 4, ChildSize);

						Reader.Position += Len;
					}
					while (Reader.BytesLeft >= 4);

					BlockLink = BitConverter.ToUInt32(Block, 6);
					Splitter.RightLastBlockIndex = BlockLink;
					if (BlockLink != 0)
						Splitter.RightSizeSubtree += await this.GetObjectSizeOfBlockLocked(BlockLink);

					ushort LeftBytesUsed = (ushort)(Splitter.LeftPos - BlockHeaderSize);
					ushort RightBytesUsed = (ushort)(Splitter.RightPos - BlockHeaderSize);

					uint ParentLink = BlockIndex == 0 ? 0 : Header.ParentBlockIndex;

					Buffer.BlockCopy(BitConverter.GetBytes(LeftBytesUsed), 0, Splitter.LeftBlock, 0, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(Splitter.LeftSizeSubtree), 0, Splitter.LeftBlock, 2, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(ParentLink), 0, Splitter.LeftBlock, 10, 4);

					Buffer.BlockCopy(BitConverter.GetBytes(RightBytesUsed), 0, Splitter.RightBlock, 0, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(Splitter.RightSizeSubtree), 0, Splitter.RightBlock, 2, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(ParentLink), 0, Splitter.RightBlock, 10, 4);

					this.QueueSaveBlockLocked(LeftLink, Splitter.LeftBlock);
					this.QueueSaveBlockLocked(RightLink, Splitter.RightBlock);

					if (BlockIndex == 0)
					{
						ushort NewParentBytesUsed = (ushort)(4 + Splitter.ParentObject.Length);
						uint NewParentSizeSubtree = 1 + Splitter.LeftSizeSubtree + Splitter.RightSizeSubtree;
						byte[] NewParentBlock = new byte[this.blockSize];

						if (NewParentSizeSubtree <= Splitter.LeftSizeSubtree || NewParentSizeSubtree <= Splitter.RightSizeSubtree)
							NewParentSizeSubtree = uint.MaxValue;

						Buffer.BlockCopy(BitConverter.GetBytes(NewParentBytesUsed), 0, NewParentBlock, 0, 2);
						Buffer.BlockCopy(BitConverter.GetBytes(NewParentSizeSubtree), 0, NewParentBlock, 2, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(RightLink), 0, NewParentBlock, 6, 4);
						Buffer.BlockCopy(BitConverter.GetBytes(LeftLink), 0, NewParentBlock, 14, 4);
						Buffer.BlockCopy(Splitter.ParentObject, 0, NewParentBlock, 18, Splitter.ParentObject.Length);

						this.QueueSaveBlockLocked(0, NewParentBlock);
					}
					else
					{
						byte[] ParentBlock = await this.LoadBlockLocked(ParentLink, true);
						BinaryDeserializer ParentReader = new BinaryDeserializer(this.collectionName, this.encoding, ParentBlock, this.blockLimit);

						BlockHeader ParentHeader = new BlockHeader(ParentReader);
						int ParentLen;
						int ParentPos;
						uint ParentBlockIndex;

						if (ParentHeader.LastBlockIndex == LeftLink)
							ParentPos = BlockHeaderSize + ParentHeader.BytesUsed;
						else
						{
							do
							{
								ParentPos = ParentReader.Position;

								ParentBlockIndex = ParentReader.ReadBlockLink();                  // Block link.
								if (!this.recordHandler.SkipKey(ParentReader))
									break;

								ParentLen = this.isGetPayloadSizeAsync
									? await this.recordHandler.GetPayloadSizeAsync(ParentReader)
									: this.recordHandler.GetPayloadSize(ParentReader);

								ParentReader.Position += ParentLen;
							}
							while (ParentBlockIndex != LeftLink && ParentReader.BytesLeft >= 4);

							if (ParentBlockIndex != LeftLink)
							{
								throw Database.FlagForRepair(this.collectionName, "Parent link points to parent block (" + ParentLink.ToString() +
									") with no reference to child block (" + LeftLink.ToString() + ").");
							}
						}

						await this.InsertObjectLocked(ParentLink, ParentHeader, ParentBlock,
							Splitter.ParentObject, Splitter.ParentObject.Length, ParentPos,
							RightLink, Splitter.RightSizeSubtree, false, Info.LastObject);
					}

					if (!Leaf)
					{
						if (CheckParentLinksLeft)
							await this.UpdateParentLinksLocked(LeftLink, Splitter.LeftBlock);

						if (CheckParentLinksRight)
							await this.UpdateParentLinksLocked(RightLink, Splitter.RightBlock);
					}
				}
			}
			finally
			{
				this.provider.EnableBlockCachePruning();
			}
		}

		#endregion

		#region Delete Object

		/// <summary>
		/// Deletes an object from the database, using the object serializer corresponding to the type of object being updated, to find
		/// the Object ID of the object.
		/// </summary>
		/// <param name="Object">Object to delete.</param>
		/// <param name="Lazy">If deletion can be done at next convenient time.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <exception cref="NotSupportedException">Thrown, if the corresponding class does not have an Object ID property, 
		/// or if the corresponding property type is not supported.</exception>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task DeleteObject(object Object, bool Lazy, ObjectCallback Callback)
		{
			Type ObjectType = Object.GetType();
			ObjectSerializer Serializer = await this.provider.GetObjectSerializerEx(ObjectType);

			await this.DeleteObject(Object, Serializer, Lazy, Callback);
		}

		/// <summary>
		/// Deletes an object from the database.
		/// </summary>
		/// <param name="Object">Object to delete.</param>
		/// <param name="Serializer">Binary serializer.</param>
		/// <param name="Lazy">If deletion can be done at next convenient time.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task DeleteObject(object Object, ObjectSerializer Serializer, bool Lazy, ObjectCallback Callback)
		{
			if (Lazy)
			{
				if (await this.TryBeginWrite(0))
				{
					try
					{
						await this.DeleteObjectLocked(Object, Serializer);
					}
					finally
					{
						await this.EndWrite();
					}
				}
				else
				{
					this.QueueForSave(Object, Serializer, Callback, WriteOp.Delete);
					return;
				}
			}
			else
			{
				await this.BeginWrite();
				try
				{
					await this.DeleteObjectLocked(Object, Serializer);
				}
				finally
				{
					await this.EndWrite();
				}
			}

			if (!(Callback is null))
				Callback(Object);
		}

		private async Task DeleteObjectLocked(object Object, ObjectSerializer Serializer)
		{
			Guid ObjectId = await Serializer.GetObjectId(Object, false, NestedLocks.CreateIfNested(this, true, Serializer));

			if (ObjectId != Guid.Empty)
			{
				await this.DeleteObjectLocked(new GuidPrimaryKey(ObjectId), false, true, null, null, 0);

				if (!(this.indices is null))
				{
					foreach (IndexBTreeFile Index in this.indices)
						await Index.DeleteObjectLocked(ObjectId, Object, Serializer);
				}
			}
		}

		/// <summary>
		/// Deletes an object from the database.
		/// </summary>
		/// <param name="ObjectId">Object ID of the object to delete.</param>
		/// <returns>Object that was deleted.</returns>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task<object> DeleteObject(Guid ObjectId)
		{
			await this.BeginWrite();
			try
			{
				object DeletedObject = await this.DeleteObjectLocked(
					new GuidPrimaryKey(ObjectId), false, true, this.genericSerializer,
					null, 0);

				if (!(this.indices is null))
				{
					foreach (IndexBTreeFile Index in this.indices)
						await Index.DeleteObjectLocked(ObjectId, DeletedObject, this.genericSerializer);
				}

				return DeletedObject;
			}
			finally
			{
				await this.EndWrite();
			}
		}

		/// <summary>
		/// Deletes a set of objects from the database.
		/// </summary>
		/// <param name="Objects">Objects to delete.</param>
		/// <param name="Serializer">Binary serializer.</param>
		/// <param name="Lazy">If deletion can be done at next convenient time.</param>
		/// <param name="Callback">Method to call when operation completed.</param>
		/// <exception cref="KeyNotFoundException">If the object is not found in the database.</exception>
		public async Task DeleteObjects(IEnumerable<object> Objects, ObjectSerializer Serializer, bool Lazy, ObjectsCallback Callback)
		{
			if (Lazy)
			{
				if (await this.TryBeginWrite(0))
				{
					try
					{
						foreach (object Object in Objects)
							await this.DeleteObjectLocked(Object, Serializer);
					}
					finally
					{
						await this.EndWrite();
					}
				}
				else
				{
					this.QueueForSave(Objects, Serializer, Callback, WriteOp.Delete);
					return;
				}
			}
			else
			{
				await this.BeginWrite();
				try
				{
					foreach (object Object in Objects)
						await this.DeleteObjectLocked(Object, Serializer);
				}
				finally
				{
					await this.EndWrite();
				}
			}

			if (!(Callback is null))
				Callback(Objects);
		}

		internal async Task<object> DeleteObjectLocked(IPrimaryKey PrimaryKey, bool MergeNodes, bool DeleteAnyBlob,
			IObjectSerializer Serializer, object OldObject, int MergeCount)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			BlockInfo Info = await this.FindNodeLocked(PrimaryKey, false)
				?? throw new KeyNotFoundException("Object not found.");

			byte[] Block = Info.Block;
			BlockHeader Header = Info.Header;
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit, Info.InternalPosition);
			uint BlockIndex = Info.BlockIndex;
			uint LeftBlockLink = Reader.ReadBlockLink();
			int Len;
			int i, c;

			this.recordHandler.SkipKey(Reader);
			KeyValuePair<int, bool> P = this.isGetPayloadSizeAsync
				? await this.recordHandler.GetPayloadSizeExAsync(Reader)
				: this.recordHandler.GetPayloadSizeEx(Reader);
			Len = P.Key;
			bool IsBlob = P.Value;

			if (DeleteAnyBlob)
			{
				if (Len == 0 || Serializer is null)
					OldObject = null;
				else
					OldObject = await this.ParseObjectLocked(Info, Serializer);

				if (IsBlob)
					await this.DeleteBlobLocked(Block, Info.InternalPosition + 4);
			}

			i = Reader.Position + Len;
			c = Header.BytesUsed + BlockHeaderSize - i;

			if (LeftBlockLink == 0)
			{
				if (c > 0)
					Buffer.BlockCopy(Block, i, Block, Info.InternalPosition, c);

				Header.BytesUsed -= (ushort)(i - Info.InternalPosition);
				Header.SizeSubtree--;

				Array.Clear(Block, Header.BytesUsed + BlockHeaderSize, i - Info.InternalPosition);
				Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);

				if (Header.BytesUsed == 0)
				{
					if (BlockIndex == 0)
					{
						if (Header.LastBlockIndex != 0)
						{
							Block = await this.LoadBlockLocked(Header.LastBlockIndex, true);
							this.QueueSaveBlockLocked(0, Block);

							this.RegisterEmptyBlockLocked(Header.LastBlockIndex);

							await this.UpdateParentLinksLocked(0, Block);
						}
						else
							this.QueueSaveBlockLocked(0, Block);
					}
					else
					{
						Header.SizeSubtree = 0;
						Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
						Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);

						this.QueueSaveBlockLocked(BlockIndex, Block);
						await this.DecreaseSizeLocked(Header.ParentBlockIndex);

						if (BlockIndex != 0)
							await this.MergeEmptyBlockWithSiblingLocked(BlockIndex, Header.ParentBlockIndex);
						else
							await this.RebalanceEmptyBlockLocked(BlockIndex, Block, Header);
					}
				}
				else
				{
					this.QueueSaveBlockLocked(BlockIndex, Block);

					if (BlockIndex != 0)
						await this.DecreaseSizeLocked(Header.ParentBlockIndex);
				}
			}
			else
			{
				Reader.Position += Len;

				int ObjLen = Reader.Position - (Info.InternalPosition + 4);
				uint RightBlockLink;
				bool Last;

				if (Reader.Position >= Header.BytesUsed + BlockHeaderSize)
				{
					RightBlockLink = Header.LastBlockIndex;
					Last = true;
				}
				else
				{
					RightBlockLink = Reader.ReadBlockLink();
					Last = false;
				}

				if (MergeNodes)
				{
					if (MergeCount > 100)
						throw Database.FlagForRepair(this.collectionName, "Suspected circular reference found in database.");

					byte[] Separator = new byte[ObjLen];
					Buffer.BlockCopy(Block, Info.InternalPosition + 4, Separator, 0, ObjLen);

					MergeResult MergeResult = await this.MergeBlocksLocked(LeftBlockLink, Separator, RightBlockLink);

					this.RegisterEmptyBlockLocked(RightBlockLink);

					if (Last)
					{
						if ((i = Info.InternalPosition) == BlockHeaderSize && BlockIndex == 0)
						{
							this.QueueSaveBlockLocked(0, MergeResult.ResultBlock);
							this.RegisterEmptyBlockLocked(LeftBlockLink);

							await this.UpdateParentLinksLocked(0, MergeResult.ResultBlock);

							if (!(MergeResult.Separator is null))
							{
								await this.UpdateSizeLocked(BlockIndex);
								await this.ReinsertMergeOverflow(MergeResult);
							}

							return await this.DeleteObjectLocked(PrimaryKey, false, false, Serializer, OldObject, MergeCount + 1);  // This time, the object will be lower in the tree.
						}
						else
						{
							c = Header.BytesUsed + BlockHeaderSize - i;

							Header.LastBlockIndex = LeftBlockLink;
							Buffer.BlockCopy(BitConverter.GetBytes(Header.LastBlockIndex), 0, Block, 6, 4);
						}
					}
					else
					{
						c = Header.BytesUsed + BlockHeaderSize - Reader.Position;
						Buffer.BlockCopy(Block, Reader.Position, Block, Info.InternalPosition + 4, c);
						i = Info.InternalPosition + 4 + c;
						c = Header.BytesUsed + BlockHeaderSize - i;
					}

					Array.Clear(Block, i, c);

					Header.BytesUsed -= (ushort)c;
					Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);

					this.QueueSaveBlockLocked(BlockIndex, Block);
					this.QueueSaveBlockLocked(LeftBlockLink, MergeResult.ResultBlock);

					await this.UpdateParentLinksLocked(LeftBlockLink, MergeResult.ResultBlock);

					if (!(MergeResult.Separator is null))
						await this.UpdateSizeLocked(BlockIndex);    // Must be done before the block is merged.

					if (Header.BytesUsed == 0 && BlockIndex != 0)
						await this.MergeEmptyBlockWithSiblingLocked(BlockIndex, Header.ParentBlockIndex);

					if (!(MergeResult.Separator is null))
						await this.ReinsertMergeOverflow(MergeResult);

					return await this.DeleteObjectLocked(PrimaryKey, false, false, Serializer, OldObject, MergeCount + 1);  // This time, the object will be lower in the tree.
				}
				else
				{
					byte[] NewSeparator = null;
					int Attempt;

					// Eight attempts to extract an object will be made:
					//
					// | Attempt | Subtree | Order    | Rotation | Merge | Empty leaf |
					// |---------|---------|----------|----------|-------|------------|
					// | 0       | Left    | Largest  | No       | No    | No         |
					// | 1       | Right   | Smallest | No       | No    | No         |
					// | 2       | Left    | Largest  | Yes      | No    | No         |
					// | 3       | Right   | Smallest | Yes      | No    | No         |
					// | 4       | Left    | Largest  | No       | Yes   | No         |
					// | 5       | Right   | Smallest | No       | Yes   | No         |
					// | 6       | Left    | Largest  | No       | No    | Yes        |
					// | 7       | Right   | Smallest | No       | No    | Yes        |

					for (Attempt = 0; Attempt < 8; Attempt++)
					{
						// Even an unsuccessful extraction can split or merge an ancestor.
						// Locate the object and its current adjacent subtrees before retrying.

						Info = await this.FindNodeLocked(PrimaryKey, false)
							?? throw new KeyNotFoundException("Object not found.");

						Reader = new BinaryDeserializer(this.collectionName, this.encoding, Info.Block, this.blockLimit, Info.InternalPosition);    // Blocks might have been added.
						LeftBlockLink = Reader.ReadBlockLink();

						if (LeftBlockLink == 0)
							return await this.DeleteObjectLocked(PrimaryKey, false, false, Serializer, OldObject, MergeCount);

						this.recordHandler.SkipKey(Reader);

						P = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeExAsync(Reader)
							: this.recordHandler.GetPayloadSizeEx(Reader);

						Reader.Position += P.Key;
						RightBlockLink = Reader.Position >= Info.Header.BytesUsed + BlockHeaderSize
							? Info.Header.LastBlockIndex
							: Reader.ReadBlockLink();

						bool AllowRotation = Attempt == 2 || Attempt == 3;
						bool AllowMerge = Attempt == 4 || Attempt == 5;
						bool Largest = (Attempt & 1) == 0;

						if (Attempt >= 6)
							NewSeparator = await this.TryExtractOnlyObjectLocked(Largest ? LeftBlockLink : RightBlockLink, Largest);
						else if (Largest)
							NewSeparator = await this.TryExtractLargestObjectLocked(LeftBlockLink, AllowRotation, AllowMerge);
						else
							NewSeparator = await this.TryExtractSmallestObjectLocked(RightBlockLink, AllowRotation, AllowMerge);

						if (!(NewSeparator is null))
							break;
					}

					if (NewSeparator is null)
						return await this.DeleteObjectLocked(PrimaryKey, true, false, Serializer, OldObject, MergeCount);

					// A successful extraction can also relocate the object being deleted.

					Info = await this.FindNodeLocked(PrimaryKey, false)
						?? throw new KeyNotFoundException("Object not found.");

					await this.ReplaceObjectLocked(NewSeparator, Info, false);
				}
			}

			return OldObject;
		}

		private async Task UpdateSizeLocked(uint BlockIndex)
		{
			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			ulong Size = 0;
			ulong PrevSize;

			await this.ForEachObjectAsync(Block, async (Link, ObjectId2, Pos, Len) =>
			{
				Size++;

				if (Link != 0)
					Size += await this.GetObjectCountLocked(Link, true);

				return true;
			});

			if (Header.LastBlockIndex != 0)
				Size += await this.GetObjectCountLocked(Header.LastBlockIndex, true);

			if (Header.SizeSubtree == uint.MaxValue)
				PrevSize = await this.GetObjectCountLocked(BlockIndex, true);
			else
				PrevSize = Header.SizeSubtree;

			if (Size > uint.MaxValue)
				Header.SizeSubtree = uint.MaxValue;
			else
				Header.SizeSubtree = (uint)Size;

			Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);
			this.QueueSaveBlockLocked(BlockIndex, Block);

			if (BlockIndex != 0)
				await this.DecreaseSizeLocked(Header.ParentBlockIndex, (uint)(PrevSize - Size));
		}

		private async Task ReinsertMergeOverflow(MergeResult MergeResult)
		{
			IPrimaryKey PrimaryKey = this.GetObjectId(MergeResult.Separator);
			BlockInfo Leaf = await this.FindLeafNodeLocked(PrimaryKey);
			await this.InsertObjectLocked(Leaf.BlockIndex, Leaf.Header, Leaf.Block,
				MergeResult.Separator, MergeResult.Separator.Length, Leaf.InternalPosition,
				0, 0, true, Leaf.LastObject);

			if (!(MergeResult.Residue is null))
			{
				ChunkedList<uint> Links = null;
				byte[] Block = MergeResult.Residue;
				uint BlockIndex;

				while (!(Block is null))
				{
					Block = (byte[])Block.Clone();

					await this.ForEachObjectAsync(Block, async (Link, PrimaryKey2, Pos, Len) =>
					{
						byte[] Obj = new byte[Len];
						Buffer.BlockCopy(Block, Pos, Obj, 0, Len);
						BlockInfo Leaf2 = await this.FindLeafNodeLocked(PrimaryKey2);
					
						await this.InsertObjectLocked(Leaf2.BlockIndex, Leaf2.Header,
							Leaf2.Block, Obj, Obj.Length, Leaf2.InternalPosition, 0, 0,
							true, Leaf2.LastObject);

						if (Link != 0)
						{
							if (Links is null)
								Links = new ChunkedList<uint>();

							Links.Add(Link);
						}

						return true;
					});

					BlockIndex = BitConverter.ToUInt32(Block, 6);
					if (BlockIndex != 0)
					{
						if (Links is null)
							Links = new ChunkedList<uint>();

						Links.Add(BlockIndex);
					}

					if (Links is null || !Links.HasFirstItem)
						Block = null;
					else
					{
						BlockIndex = Links.RemoveFirst();
						Block = await this.LoadBlockLocked(BlockIndex, true);
						this.RegisterEmptyBlockLocked(BlockIndex);
					}
				}
			}
		}

		private async Task RebalanceEmptyBlockLocked(uint BlockIndex, byte[] Block, BlockHeader Header)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Object;

			if (BlockIndex == 0)
			{
				this.emptyRoot = true;
				return;
			}

			if (Header.LastBlockIndex != 0)
			{
				Object = await this.RotateLeftLocked(Header.LastBlockIndex, BlockIndex);
				if (Object is null)
					Object = await this.RotateRightLocked(BlockIndex, Header.ParentBlockIndex);
			}
			else
			{
				Object = await this.RotateLeftLocked(BlockIndex, Header.ParentBlockIndex);
				if (Object is null)
					Object = await this.RotateRightLocked(BlockIndex, Header.ParentBlockIndex);
			}

			if (Object is null)
			{
				if (BlockIndex != 0)
					await this.MergeEmptyBlockWithSiblingLocked(BlockIndex, Header.ParentBlockIndex);
			}
			else
			{
				Array.Clear(Block, BlockHeaderSize, 4);
				Buffer.BlockCopy(Object, 0, Block, BlockHeaderSize + 4, Object.Length);

				Header.BytesUsed = (ushort)(4 + Object.Length);
				Header.SizeSubtree++;
				Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);

				if (Header.LastBlockIndex == 0)
					this.QueueSaveBlockLocked(BlockIndex, Block);
				else
				{
					Tuple<uint, byte[]> NewChild = await this.CreateNewBlockLocked();
					byte[] NewChildBlock = NewChild.Item2;
					uint NewChildBlockIndex = NewChild.Item1;

					Buffer.BlockCopy(BitConverter.GetBytes(NewChildBlockIndex), 0, Block, BlockHeaderSize, 4);

					this.QueueSaveBlockLocked(BlockIndex, Block);

					byte[] Object2 = await this.RotateLeftLocked(NewChildBlockIndex, BlockIndex);
					if (Object2 is null && BlockIndex != 0)
						Object2 = await this.RotateRightLocked(BlockIndex, Header.ParentBlockIndex);

					if (!(Object2 is null))
					{
						Buffer.BlockCopy(Object2, 0, NewChildBlock, BlockHeaderSize + 4, Object2.Length);
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)(Object2.Length + 4)), 0, NewChildBlock, 0, 2);
						Buffer.BlockCopy(BitConverter.GetBytes((uint)1), 0, NewChildBlock, 2, 4);
					}

					Buffer.BlockCopy(BitConverter.GetBytes(BlockIndex), 0, NewChildBlock, 10, 4);

					this.QueueSaveBlockLocked(NewChildBlockIndex, NewChildBlock);

					if (!(Object2 is null))
						await this.IncreaseSizeLocked(BlockIndex);
				}

				await this.IncreaseSizeLocked(BitConverter.ToUInt32(Block, 10));    // Note that Header.ParentBlockIndex might no longer be correct.
			}
		}

		private async Task MergeEmptyBlockWithSiblingLocked(uint ChildBlockIndex, uint ParentBlockIndex)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] ParentBlock = await this.LoadBlockLocked(ParentBlockIndex, true);
			BinaryDeserializer ParentReader = new BinaryDeserializer(this.collectionName, this.encoding, ParentBlock, this.blockLimit);
			BlockHeader ParentHeader = new BlockHeader(ParentReader);
			int LastPos = 0;
			int LastLen = 0;
			uint LastLink = 0;
			int i, c;

			if (await this.ForEachObject(ParentBlock, (Link, ObjectId2, Pos, Len2) =>
			{
				LastPos = Pos;
				LastLink = Link;
				LastLen = Len2;
				return (Link != ChildBlockIndex);
			}))
			{
				if (LastPos != 0)
				{
					// BlockIndex is Parent.Last, and LastPos contains the position of last object separator in parent block.

					c = ParentHeader.BytesUsed + BlockHeaderSize - LastPos;
					byte[] Separator = new byte[c];
					Buffer.BlockCopy(ParentBlock, LastPos, Separator, 0, c);
					MergeResult MergeResult = await this.MergeBlocksLocked(LastLink, Separator, ChildBlockIndex);

					Array.Clear(ParentBlock, LastPos - 4, ParentHeader.BytesUsed + BlockHeaderSize - (LastPos - 4));
					ParentHeader.BytesUsed = (ushort)(LastPos - 4 - BlockHeaderSize);
					ParentHeader.LastBlockIndex = LastLink;
					Buffer.BlockCopy(BitConverter.GetBytes(ParentHeader.BytesUsed), 0, ParentBlock, 0, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(ParentHeader.LastBlockIndex), 0, ParentBlock, 6, 4);

					this.QueueSaveBlockLocked(LastLink, MergeResult.ResultBlock);
					this.QueueSaveBlockLocked(ParentBlockIndex, ParentBlock);

					await this.UpdateParentLinksLocked(LastLink, MergeResult.ResultBlock);

					this.RegisterEmptyBlockLocked(ChildBlockIndex);

					if (!(MergeResult.Separator is null))
						await this.UpdateSizeLocked(ParentBlockIndex);  // Must be done before the parent block is merged.

					if (ParentHeader.BytesUsed == 0)
					{
						if (ParentBlockIndex != 0)
							await this.MergeEmptyBlockWithSiblingLocked(ParentBlockIndex, ParentHeader.ParentBlockIndex);
						else
							await this.RebalanceEmptyBlockLocked(ParentBlockIndex, ParentBlock, ParentHeader);
					}

					if (!(MergeResult.Separator is null))
						await this.ReinsertMergeOverflow(MergeResult);
				}
				else
				{
					// Empty node.

					if (ParentBlockIndex != 0)
						await this.MergeEmptyBlockWithSiblingLocked(ParentBlockIndex, ParentHeader.ParentBlockIndex);
					else
						await this.RebalanceEmptyBlockLocked(ParentBlockIndex, ParentBlock, ParentHeader);
				}
			}
			else
			{
				// BlockIndex is a left child, and LastPos points to the object separator.

				uint RightLink;
				bool Last;

				i = LastPos + LastLen;
				if (i >= ParentHeader.BytesUsed + BlockHeaderSize)
				{
					Last = true;
					RightLink = ParentHeader.LastBlockIndex;
				}
				else
				{
					Last = false;
					ParentReader.Position = i;
					RightLink = ParentReader.ReadBlockLink();
				}

				byte[] Separator = new byte[c = i - LastPos];
				Buffer.BlockCopy(ParentBlock, LastPos, Separator, 0, c);

				MergeResult MergeResult = await this.MergeBlocksLocked(ChildBlockIndex, Separator, RightLink);

				if (Last)
				{
					this.RegisterEmptyBlockLocked(ParentHeader.LastBlockIndex);

					Array.Clear(ParentBlock, LastPos - 4, ParentHeader.BytesUsed + BlockHeaderSize - (LastPos - 4));
					ParentHeader.LastBlockIndex = ChildBlockIndex;
					ParentHeader.BytesUsed = (ushort)(LastPos - BlockHeaderSize - 4);
					Buffer.BlockCopy(BitConverter.GetBytes(ParentHeader.BytesUsed), 0, ParentBlock, 0, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(ParentHeader.LastBlockIndex), 0, ParentBlock, 6, 4);
				}
				else
				{
					this.RegisterEmptyBlockLocked(RightLink);

					c = ParentHeader.BytesUsed + BlockHeaderSize - i - 4;
					Buffer.BlockCopy(ParentBlock, i + 4, ParentBlock, LastPos, c);
					c += LastPos;

					Array.Clear(ParentBlock, c, ParentHeader.BytesUsed + BlockHeaderSize - c);
					ParentHeader.BytesUsed = (ushort)(c - BlockHeaderSize);
					Buffer.BlockCopy(BitConverter.GetBytes(ParentHeader.BytesUsed), 0, ParentBlock, 0, 2);
				}

				this.QueueSaveBlockLocked(ParentBlockIndex, ParentBlock);
				this.QueueSaveBlockLocked(ChildBlockIndex, MergeResult.ResultBlock);

				await this.UpdateParentLinksLocked(ChildBlockIndex, MergeResult.ResultBlock);

				if (!(MergeResult.Separator is null))
					await this.UpdateSizeLocked(ParentBlockIndex);  // Must be done before the parent block is merged.

				if (ParentHeader.BytesUsed == 0)
				{
					if (ParentBlockIndex != 0)
						await this.MergeEmptyBlockWithSiblingLocked(ParentBlockIndex, ParentHeader.ParentBlockIndex);
					else
						await this.RebalanceEmptyBlockLocked(ParentBlockIndex, ParentBlock, ParentHeader);
				}

				if (!(MergeResult.Separator is null))
					await this.ReinsertMergeOverflow(MergeResult);
			}
		}

		private async Task<MergeResult> MergeBlocksLocked(uint LeftIndex, byte[] Separator, uint RightIndex)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] LeftBlock = await this.LoadBlockLocked(LeftIndex, true);
			byte[] RightBlock = await this.LoadBlockLocked(RightIndex, true);

			return await this.MergeBlocksLocked(LeftBlock, Separator, RightBlock);
		}

		private async Task<MergeResult> MergeBlocksLocked(byte[] Left, byte[] Separator, byte[] Right)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			BlockSplitterLast Splitter = new BlockSplitterLast(this.blockSize);
			uint LeftLastLink = BitConverter.ToUInt32(Left, 6);
			uint RightLastLink = BitConverter.ToUInt32(Right, 6);
			uint Size, Size2;

			Splitter.LeftBlock = new byte[this.blockSize];
			Splitter.RightBlock = new byte[this.blockSize];

			await this.ForEachObjectAsync(Left, async (Link, ObjectId, Pos, Len) =>
			{
				if (Link == 0)
					Size = 0;
				else
					Size = await this.GetObjectCount32Locked(Link);

				Splitter.NextBlock(Link, Left, Pos, Len, Size);
				return true;
			});

			if (LeftLastLink == 0)
				Size = 0;
			else
				Size = await this.GetObjectCount32Locked(LeftLastLink);

			Splitter.NextBlock(LeftLastLink, Separator, 0, Separator.Length, Size);

			await this.ForEachObjectAsync(Right, async (Link, ObjectId, Pos, Len) =>
			{
				if (Link == 0)
					Size = 0;
				else
					Size = await this.GetObjectCount32Locked(Link);

				Splitter.NextBlock(Link, Right, Pos, Len, Size);
				return true;
			});

			Buffer.BlockCopy(BitConverter.GetBytes((ushort)(Splitter.LeftPos - BlockHeaderSize)), 0, Splitter.LeftBlock, 0, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(Splitter.LeftSizeSubtree), 0, Splitter.LeftBlock, 2, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(Splitter.LeftLastBlockIndex), 0, Splitter.LeftBlock, 6, 4);
			Buffer.BlockCopy(Left, 10, Splitter.LeftBlock, 10, 4);

			if (RightLastLink == 0)
				Size = 0;
			else
				Size = await this.GetObjectCount32Locked(RightLastLink);

			MergeResult Result = new MergeResult()
			{
				ResultBlock = Splitter.LeftBlock,
				ResultBlockSize = Splitter.LeftSizeSubtree,
				Separator = Splitter.ParentObject
			};

			if (Splitter.ParentObject is null)
			{
				if (Size != 0)
				{
					Size2 = Result.ResultBlockSize + Size;
					if (Size2 < Size)
						Size2 = uint.MaxValue;

					Result.ResultBlockSize = Size2;
				}

				Result.Residue = null;
				Buffer.BlockCopy(Right, 6, Result.ResultBlock, 6, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(Result.ResultBlockSize), 0, Result.ResultBlock, 2, 4);
			}
			else
			{
				if (Size != 0)
				{
					Size2 = Splitter.RightSizeSubtree + Size;
					if (Size2 < Size)
						Size2 = uint.MaxValue;

					Splitter.RightSizeSubtree = Size2;
				}

				Buffer.BlockCopy(BitConverter.GetBytes((ushort)(Splitter.RightPos - BlockHeaderSize)), 0, Splitter.RightBlock, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(Splitter.RightSizeSubtree), 0, Splitter.RightBlock, 2, 4);
				Buffer.BlockCopy(Right, 6, Splitter.RightBlock, 6, 8);

				Result.Residue = Splitter.RightBlock;
				Result.ResidueSize = Splitter.RightSizeSubtree;
			}

			return Result;
		}

		private delegate Task<bool> ForEachAsyncDelegate(uint Link, IPrimaryKey PrimaryKey, int Pos, int Len);

		private async Task<bool> ForEachObjectAsync(byte[] Block, ForEachAsyncDelegate Method)
		{
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			uint Link;
			int Pos, Len, c;

			BlockHeader.SkipHeader(Reader);

			do
			{
				Pos = Reader.Position;

				Link = Reader.ReadBlockLink();
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				Reader.Position += Len;

				c = Reader.Position - Pos - 4;

				if (!await Method(Link, PrimaryKey, Pos + 4, c))
					return false;
			}
			while (Reader.BytesLeft >= 4);

			return true;
		}

		private delegate bool ForEachDelegate(uint Link, IPrimaryKey PrimaryKey, int Pos, int Len);

		private async Task<bool> ForEachObject(byte[] Block, ForEachDelegate Method)
		{
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			uint Link;
			int Pos, Len, c;

			BlockHeader.SkipHeader(Reader);

			do
			{
				Pos = Reader.Position;

				Link = Reader.ReadBlockLink();
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				Reader.Position += Len;

				c = Reader.Position - Pos - 4;

				if (!Method(Link, PrimaryKey, Pos + 4, c))
					return false;
			}
			while (Reader.BytesLeft >= 4);

			return true;
		}

		private async Task<byte[]> TryExtractLargestObjectLocked(uint BlockIndex, bool AllowRotation, bool AllowMerge)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			byte[] Result = null;
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			uint Link;
			int Len, c;
			int Pos, LastPos;

			if (Header.LastBlockIndex != 0)
			{
				Result = await this.TryExtractLargestObjectLocked(Header.LastBlockIndex, AllowRotation, AllowMerge);

				if (Result is null && AllowMerge)
				{
					LastPos = 0;
					do
					{
						Pos = Reader.Position;
						Reader.SkipBlockLink();
						this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
						if (PrimaryKey.Empty)
							break;

						Len = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeAsync(Reader)
							: this.recordHandler.GetPayloadSize(Reader);

						Reader.Position += Len;
						LastPos = Pos;
					}
					while (Reader.BytesLeft >= 4);

					if (LastPos != 0)
					{
						Reader.Position = LastPos;
						Link = Reader.ReadBlockLink();
						this.recordHandler.SkipKey(Reader);

						Len = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeAsync(Reader)
							: this.recordHandler.GetPayloadSize(Reader);

						c = Reader.Position + Len - LastPos - 4;

						byte[] Separator = new byte[c];
						Buffer.BlockCopy(Block, LastPos + 4, Separator, 0, c);

						MergeResult MergeResult = await this.MergeBlocksLocked(Link, Separator, Header.LastBlockIndex);

						if (MergeResult.Separator is null)
						{
							this.RegisterEmptyBlockLocked(Header.LastBlockIndex);
							Header.LastBlockIndex = Link;

							Array.Clear(Block, LastPos, c + 4);
							Header.BytesUsed -= (ushort)(c + 4);
							Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
							Buffer.BlockCopy(BitConverter.GetBytes(Header.LastBlockIndex), 0, Block, 6, 4);

							this.QueueSaveBlockLocked(BlockIndex, Block);
							this.QueueSaveBlockLocked(Link, MergeResult.ResultBlock);

							await this.UpdateParentLinksLocked(Link, MergeResult.ResultBlock);

							return await this.TryExtractLargestObjectLocked(BlockIndex, AllowRotation, AllowMerge);
						}
					}
				}
			}
			else
			{
				int Prev = 0;
				int Prev2 = 0;

				do
				{
					Pos = Reader.Position;
					Link = Reader.ReadBlockLink();
					if (Link != 0)
						return null;

					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
					if (PrimaryKey.Empty)
					{
						Reader.Position = Pos;
						break;
					}

					Prev2 = Prev;
					Prev = Pos;

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					Reader.Position += Len;
				}
				while (Reader.BytesLeft >= 4);

				if (Prev2 == 0)
				{
					if (BlockIndex != 0 && AllowRotation)
					{
						Result = await this.RotateRightLocked(BlockIndex, Header.ParentBlockIndex);

						if (!(Result is null))
						{
							if (Prev != 0)
							{
								byte[] Result2 = new byte[Header.BytesUsed - 4];
								Buffer.BlockCopy(Block, Prev + 4, Result2, 0, Header.BytesUsed - 4);

								Buffer.BlockCopy(Result, 0, Block, Prev + 4, Result.Length);

								c = Result.Length + 4;
								if (c < Header.BytesUsed)
									Array.Clear(Block, BlockHeaderSize + c, Header.BytesUsed - c);

								Header.BytesUsed = (ushort)c;
								Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);

								this.QueueSaveBlockLocked(BlockIndex, Block);

								Result = Result2;
							}
						}
					}
				}
				else
				{
					c = Reader.Position - Prev - 4;
					Result = new byte[c];
					Buffer.BlockCopy(Block, Prev + 4, Result, 0, c);
					Array.Clear(Block, Prev, c + 4);

					Header.BytesUsed -= (ushort)(c + 4);
					Header.SizeSubtree--;
					Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);

					this.QueueSaveBlockLocked(BlockIndex, Block);

					await this.DecreaseSizeLocked(Header.ParentBlockIndex);
				}
			}

			return Result;
		}

		private async Task<byte[]> TryExtractSmallestObjectLocked(uint BlockIndex, bool AllowRotation, bool AllowMerge)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			byte[] Result = null;
			uint Link;
			int Len;
			int Pos;
			int First = 0;
			int Second = 0;
			int c;

			do
			{
				Pos = Reader.Position;
				Link = Reader.ReadBlockLink();
				if (Link != 0)
				{
					if (First == 0)
					{
						Result = await this.TryExtractSmallestObjectLocked(Link, AllowRotation, AllowMerge);

						if (Result is null && AllowMerge)
						{
							uint RightLink;

							First = Pos;
							this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
							if (!PrimaryKey.Empty)
							{
								Len = this.isGetPayloadSizeAsync
									? await this.recordHandler.GetPayloadSizeAsync(Reader)
									: this.recordHandler.GetPayloadSize(Reader);

								Reader.Position += Len;

								Second = Reader.Position;
								RightLink = Reader.ReadBlockLink();
								this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
								if (PrimaryKey.Empty)
									RightLink = Header.LastBlockIndex;

								c = Second - First - 4;
								byte[] Separator = new byte[c];
								Buffer.BlockCopy(Block, First + 4, Separator, 0, c);

								MergeResult MergeResult = await this.MergeBlocksLocked(Link, Separator, RightLink);

								if (MergeResult.Separator is null)
								{
									this.RegisterEmptyBlockLocked(RightLink);

									c = Header.BytesUsed + BlockHeaderSize - Second - 4;
									if (c > 0)
										Buffer.BlockCopy(Block, Second + 4, Block, First + 4, c);
									else
										Buffer.BlockCopy(BitConverter.GetBytes(Link), 0, Block, 6, 4);

									c = Second - First;
									Header.BytesUsed -= (ushort)c;
									Array.Clear(Block, Header.BytesUsed + BlockHeaderSize, c);
									Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);

									this.QueueSaveBlockLocked(BlockIndex, Block);
									this.QueueSaveBlockLocked(Link, MergeResult.ResultBlock);

									await this.UpdateParentLinksLocked(Link, MergeResult.ResultBlock);

									return await this.TryExtractSmallestObjectLocked(BlockIndex, AllowRotation, AllowMerge);
								}
							}
						}

						return Result;
					}
					else
						return null;
				}
				else
				{
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
					if (PrimaryKey.Empty)
					{
						Reader.Position = Pos;
						break;
					}

					if (First == 0)
						First = Pos;
					else if (Second == 0)
					{
						Second = Pos;
						break;
					}

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					Reader.Position += Len;
				}
			}
			while (Reader.BytesLeft >= 4);

			if (First == 0)
			{
				if (Header.LastBlockIndex != 0)
					return await this.TryExtractSmallestObjectLocked(Header.LastBlockIndex, AllowRotation, AllowMerge);
				else
					return null;
			}
			else if (Second == 0)
			{
				if (BlockIndex != 0 && AllowRotation)
				{
					byte[] NewChild = await this.RotateLeftLocked(BlockIndex, Header.ParentBlockIndex);

					if (!(NewChild is null))
					{
						c = Header.BytesUsed - 4;
						Result = new byte[c];
						Buffer.BlockCopy(Block, First + 4, Result, 0, c);

						Buffer.BlockCopy(NewChild, 0, Block, First + 4, NewChild.Length);

						c -= NewChild.Length;
						if (c != 0)
						{
							if (c > 0)
								Array.Clear(Block, First + 4 + NewChild.Length, c);

							Header.BytesUsed -= (ushort)c;
							Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
						}

						this.QueueSaveBlockLocked(BlockIndex, Block);
					}
				}
			}
			else
			{
				c = Second - First - 4;
				Result = new byte[c];
				Buffer.BlockCopy(Block, First + 4, Result, 0, c);
				Buffer.BlockCopy(Block, Second, Block, First, Header.BytesUsed + BlockHeaderSize - Second);

				Header.BytesUsed -= (ushort)(c + 4);
				Header.SizeSubtree--;
				Array.Clear(Block, Header.BytesUsed + BlockHeaderSize, c + 4);
				Buffer.BlockCopy(BitConverter.GetBytes(Header.BytesUsed), 0, Block, 0, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(Header.SizeSubtree), 0, Block, 2, 4);

				this.QueueSaveBlockLocked(BlockIndex, Block);

				await this.DecreaseSizeLocked(Header.ParentBlockIndex);
			}

			return Result;
		}

		private async Task<byte[]> TryExtractOnlyObjectLocked(uint BlockIndex, bool Largest)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Result = Largest
				? await this.TryExtractLargestObjectLocked(BlockIndex, false, false)
				: await this.TryExtractSmallestObjectLocked(BlockIndex, false, false);

			if (!(Result is null))
				return Result;

			// The leaf contains at most one object. When it has been extracted, the empty leaf is merged with its sibling.

			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);

			while (Header.LastBlockIndex != 0)
			{
				BlockIndex = Largest || Header.BytesUsed == 0 ? Header.LastBlockIndex : Reader.ReadBlockLink();
				Block = await this.LoadBlockLocked(BlockIndex, true);
				Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
				Header = new BlockHeader(Reader);
			}

			if (Reader.ReadBlockLink() != 0 || !this.recordHandler.SkipKey(Reader))
				return null;

			int Len = this.isGetPayloadSizeAsync
				? await this.recordHandler.GetPayloadSizeAsync(Reader)
				: this.recordHandler.GetPayloadSize(Reader);

			if (Reader.Position + Len != Header.BytesUsed + BlockHeaderSize)
				return null;

			Result = new byte[Header.BytesUsed - 4];
			Buffer.BlockCopy(Block, BlockHeaderSize + 4, Result, 0, Result.Length);

			Array.Clear(Block, 0, 6);   // Number of bytes used, and size of subtree.
			Array.Clear(Block, BlockHeaderSize, Header.BytesUsed);
			this.QueueSaveBlockLocked(BlockIndex, Block);

			await this.DecreaseSizeLocked(Header.ParentBlockIndex);
			await this.MergeEmptyBlockWithSiblingLocked(BlockIndex, Header.ParentBlockIndex);

			return Result;
		}

		private async Task<byte[]> RotateLeftLocked(uint ChildIndex, uint BlockIndex)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			int Pos, PrevPos, Len;
			uint BlockLink;
			uint PrevBlockLink;

			if (ChildIndex == Header.LastBlockIndex)
			{
				if (BlockIndex == 0)
					return null;
				else
					return await this.RotateLeftLocked(BlockIndex, Header.ParentBlockIndex);
			}

			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();

			BlockLink = 0;
			Pos = 0;
			do
			{
				PrevBlockLink = BlockLink;
				PrevPos = Pos;

				Pos = Reader.Position;

				BlockLink = Reader.ReadBlockLink();                  // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					return null;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				Reader.Position += Len;
			}
			while (PrevBlockLink != ChildIndex && Reader.Position < Header.BytesUsed + BlockHeaderSize);

			// The right sibling of the last separator is stored in the header.
			if (PrevBlockLink != ChildIndex && BlockLink == ChildIndex)
			{
				PrevBlockLink = BlockLink;
				BlockLink = Header.LastBlockIndex;
				PrevPos = Pos;
				Pos = Reader.Position;
			}

			if (PrevBlockLink != ChildIndex || BlockLink == 0)
				return null;

			bool Reshuffled = false;
			byte[] Object = await this.TryExtractSmallestObjectLocked(BlockLink, false, false);

			if (Object is null)
			{
				Reshuffled = true;
				Object = await this.TryExtractSmallestObjectLocked(BlockLink, true, false);

				if (Object is null)
				{
					Object = await this.TryExtractSmallestObjectLocked(BlockLink, false, true);
					if (Object is null)
						return null;
				}
			}

			if (Reshuffled)
			{
				Block = await this.LoadBlockLocked(BlockIndex, true); // Refresh
				Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
				Header = new BlockHeader(Reader);

				BlockLink = 0;
				Pos = 0;
				do
				{
					PrevBlockLink = BlockLink;
					PrevPos = Pos;

					Pos = Reader.Position;

					BlockLink = Reader.ReadBlockLink();                  // Block link.
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
					if (PrimaryKey.Empty)
					{
						BlockInfo Leaf = await this.FindLeafNodeLocked(this.GetObjectId(Object));
						await this.InsertObjectLocked(Leaf.BlockIndex, Leaf.Header,
							Leaf.Block, Object, Object.Length, Leaf.InternalPosition,
							0, 0, true, Leaf.LastObject);

						return null;
					}

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					Reader.Position += Len;
				}
				while (PrevBlockLink != ChildIndex && Reader.Position < Header.BytesUsed + BlockHeaderSize);

				// The right sibling of the last separator is stored in the header.
				if (PrevBlockLink != ChildIndex && BlockLink == ChildIndex)
				{
					PrevBlockLink = BlockLink;
					BlockLink = Header.LastBlockIndex;
					PrevPos = Pos;
					Pos = Reader.Position;
				}

				if (PrevBlockLink != ChildIndex || BlockLink == 0)
				{
					BlockInfo Leaf = await this.FindLeafNodeLocked(this.GetObjectId(Object));
					await this.InsertObjectLocked(Leaf.BlockIndex, Leaf.Header,
						Leaf.Block, Object, Object.Length, Leaf.InternalPosition,
						0, 0, true, Leaf.LastObject);

					return null;
				}
			}

			int c;
			byte[] OldSeparator = new byte[c = Pos - PrevPos - 4];

			Buffer.BlockCopy(Block, PrevPos + 4, OldSeparator, 0, c);

			await this.ReplaceObjectLocked(Object,
				new BlockInfo(Header, Block, BlockIndex, PrevPos, false, true),
				false);

			return OldSeparator;
		}

		private IPrimaryKey GetObjectId(byte[] Object)
		{
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Object, this.blockLimit);
			return this.recordHandler.ReadPrimaryKey(Reader);
		}

		private async Task<byte[]> RotateRightLocked(uint ChildIndex, uint BlockIndex)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			int Pos, PrevPos, Len;
			uint BlockLink;
			uint PrevBlockLink;

			BlockLink = 0;
			Pos = 0;
			do
			{
				PrevBlockLink = BlockLink;
				PrevPos = Pos;

				Pos = Reader.Position;

				BlockLink = Reader.ReadBlockLink();                  // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);

				if (PrimaryKey.Empty)
				{
					BlockLink = PrevBlockLink;
					Reader.Position = Pos;
					Pos = PrevPos;
					break;
				}

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				Reader.Position += Len;
			}
			while (BlockLink != ChildIndex && Reader.BytesLeft >= 4);

			if (BlockLink != ChildIndex)
			{
				PrevBlockLink = BlockLink;
				BlockLink = Header.LastBlockIndex;
				PrevPos = Pos;
				Pos = Reader.Position;

				if (BlockLink != ChildIndex)
					return null;
			}

			if (PrevPos == 0)
				return null;

			bool Reshuffled = false;
			byte[] Object = await this.TryExtractLargestObjectLocked(PrevBlockLink, false, false);
			if (Object is null)
			{
				Reshuffled = true;
				Object = await this.TryExtractLargestObjectLocked(PrevBlockLink, true, false);
				if (Object is null)
				{
					Object = await this.TryExtractLargestObjectLocked(PrevBlockLink, false, true);
					if (Object is null)
						return null;
				}
			}

			if (Reshuffled)
			{
				Block = await this.LoadBlockLocked(BlockIndex, true); // Refresh
				Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
				Header = new BlockHeader(Reader);

				BlockLink = 0;
				Pos = 0;
				do
				{
					PrevBlockLink = BlockLink;
					PrevPos = Pos;

					Pos = Reader.Position;

					BlockLink = Reader.ReadBlockLink();                  // Block link.
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
					if (PrimaryKey.Empty)
					{
						BlockLink = PrevBlockLink;
						Reader.Position = Pos;
						Pos = PrevPos;
						break;
					}

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(Reader)
						: this.recordHandler.GetPayloadSize(Reader);

					Reader.Position += Len;
				}
				while (BlockLink != ChildIndex && Reader.BytesLeft >= 4);

				if (BlockLink != ChildIndex)
				{
					BlockLink = Header.LastBlockIndex;
					PrevPos = Pos;
					Pos = Reader.Position;

					if (BlockLink != ChildIndex)
					{
						BlockInfo Leaf = await this.FindLeafNodeLocked(this.GetObjectId(Object));
						await this.InsertObjectLocked(Leaf.BlockIndex, Leaf.Header,
							Leaf.Block, Object, Object.Length, Leaf.InternalPosition,
							0, 0, true, Leaf.LastObject);

						return null;
					}
				}
			}

			int c;
			byte[] OldSeparator = new byte[c = Pos - PrevPos - 4];

			Buffer.BlockCopy(Block, PrevPos + 4, OldSeparator, 0, c);

			await this.ReplaceObjectLocked(Object, new BlockInfo(Header, Block, BlockIndex, PrevPos, false, true), false);

			return OldSeparator;
		}

		private Task DecreaseSizeLocked(uint BlockIndex)
		{
			return this.DecreaseSizeLocked(BlockIndex, 1);
		}

		private async Task DecreaseSizeLocked(uint BlockIndex, uint Delta)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			if (Delta == 0)
				return;

			while (true)
			{
				byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
				uint Size = BitConverter.ToUInt32(Block, 2);

				if (Size == uint.MaxValue)
				{
					ulong TotCount = await this.GetObjectCountLocked(BlockIndex, true);
					if (TotCount >= uint.MaxValue)
						return;

					Size = (uint)TotCount;
				}
				else
					Size -= Delta;

				Buffer.BlockCopy(BitConverter.GetBytes(Size), 0, Block, 2, 4);

				this.QueueSaveBlockLocked(BlockIndex, Block);

				if (BlockIndex == 0)
					return;

				BlockIndex = BitConverter.ToUInt32(Block, 10);
			}
		}

		private async Task IncreaseSizeLocked(uint BlockIndex)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			while (true)
			{
				byte[] Block = await this.LoadBlockLocked(BlockIndex, true);
				uint Size = BitConverter.ToUInt32(Block, 2);

				if (Size < uint.MaxValue)
				{
					Size++;
					Buffer.BlockCopy(BitConverter.GetBytes(Size), 0, Block, 2, 4);
					this.QueueSaveBlockLocked(BlockIndex, Block);

					if (BlockIndex == 0)
						return;

					BlockIndex = BitConverter.ToUInt32(Block, 10);
				}
			}
		}

		#endregion

		#region Statistics

		/// <summary>
		/// Provides a report on the current state of the file.
		/// </summary>
		/// <param name="WriteStat">If statistics is to be included in the report.</param>
		/// <param name="Properties">If object properties should be exported as well, in case the database is corrupt or unbalanced.</param>
		/// <returns>Report</returns>
		public async Task<string> GetCurrentStateReport(bool WriteStat, bool Properties)
		{
			StringBuilder Output = new StringBuilder();
			Dictionary<Guid, bool> ObjectIds = new Dictionary<Guid, bool>();
			FileStatistics Statistics;

			await this.BeginWrite();
			try
			{
				Statistics = await this.ComputeStatisticsLocked(ObjectIds, null, CancellationToken.None);
			}
			finally
			{
				await this.EndWrite();
			}

			if (Statistics.IsCorrupt)
				Output.AppendLine("Database is corrupt.");

			if (!Statistics.IsBalanced)
				Output.AppendLine("Database is unbalanced.");

			if (Statistics.IsCorrupt || !Statistics.IsBalanced)
				Output.AppendLine();

			Statistics.ToString(Output, WriteStat);

			if (Statistics.IsCorrupt || !Statistics.IsBalanced)
			{
				Output.AppendLine();
				await this.ExportGraphXML(Output, Properties);
				Output.AppendLine();
			}

			return Output.ToString();
		}

		/// <summary>
		/// Goes through the entire file and computes statistics abouts its composition.
		/// </summary>
		/// <returns>File statistics and found Object IDs.</returns>
		public virtual async Task<KeyValuePair<FileStatistics, Dictionary<Guid, bool>>> ComputeStatistics()
		{
			await this.BeginWrite();
			try
			{
				return await this.ComputeStatisticsLocked();
			}
			finally
			{
				await this.EndWrite();
			}
		}

		/// <summary>
		/// Goes through the entire file and computes statistics abouts its composition.
		/// </summary>
		/// <returns>File statistics and found Object IDs.</returns>
		public virtual Task<KeyValuePair<FileStatistics, Dictionary<Guid, bool>>> ComputeStatisticsLocked()
		{
			return this.ComputeStatisticsLocked(CancellationToken.None);
		}

		internal async Task<KeyValuePair<FileStatistics, Dictionary<Guid, bool>>> ComputeStatisticsLocked(CancellationToken Cancel)
		{
			Dictionary<Guid, bool> ObjectIds = new Dictionary<Guid, bool>();
			FileStatistics Result = await this.ComputeStatisticsLocked(ObjectIds, null, Cancel);
			return new KeyValuePair<FileStatistics, Dictionary<Guid, bool>>(Result, ObjectIds);
		}

		internal async Task<FileStatistics> ComputeStatisticsLocked(Dictionary<Guid, bool> ObjectIds, Dictionary<Guid, bool> ExistingIds,
			CancellationToken Cancel)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			this.blockLimit = this.file.BlockLimit + this.blocksAdded;
			this.blobBlockLimit = this.blobFile is null ? 0 : this.blobFile.BlockLimit;

			FileStatistics Statistics = new FileStatistics((uint)this.blockSize, this.nrBlockLoads, this.nrCacheLoads, this.nrBlockSaves,
				this.nrBlobBlockLoads, this.nrBlobBlockSaves, this.nrFullFileScans, this.nrSearches);
			BitArray BlocksReferenced = new BitArray((int)this.blockLimit);
			BitArray BlobBlocksReferenced = new BitArray((int)this.blobBlockLimit);
			int i;

			try
			{
				byte[] Block = await this.LoadBlockLocked(0, false);
				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);

				BlockHeader.SkipHeader(Reader);

				await this.AnalyzeBlock(1, 0, 0, Statistics, BlocksReferenced, BlobBlocksReferenced, ObjectIds, ExistingIds, null, null, Cancel);

				ChunkedList<int> Blocks = new ChunkedList<int>();

				for (i = 0; i < this.blockLimit; i++)
				{
					if (!BlocksReferenced[i])
					{
						Statistics.LogError("Block " + i.ToString() + " is not referenced.");
						Blocks.Add(i);
					}
				}

				Statistics.UnreferencedBlocks = Blocks.ToArray();
				Blocks.Clear();

				for (i = 0; i < this.blobBlockLimit; i++)
				{
					if (!BlobBlocksReferenced[i])
						Statistics.LogError("BLOB Block " + i.ToString() + " is not referenced.");
				}

				Statistics.UnreferencedBlobBlocks = Blocks.ToArray();
			}
			catch (OperationCanceledException) when (Cancel.IsCancellationRequested)
			{
				throw;    // Must not be reported as an error in the file.
			}
			catch (Exception ex)
			{
				Statistics.LogError(ex.Message);
			}

			if (Statistics.NrObjects == 0)
			{
				Statistics.MinObjectSize = 0;
			}

			return Statistics;
		}

		private async Task<ulong> AnalyzeBlock(uint Depth, uint ParentIndex,
			uint BlockIndex, FileStatistics Statistics, BitArray BlocksReferenced,
			BitArray BlobBlocksReferenced, Dictionary<Guid, bool> ObjectIds,
			Dictionary<Guid, bool> ExistingIds, IPrimaryKey MinExclusive,
			IPrimaryKey MaxExclusive, CancellationToken Cancel)
		{
			Cancel.ThrowIfCancellationRequested();

			if (BlockIndex >= BlocksReferenced.Length)
			{
				Statistics.LogError("Referenced block not available in file: " + BlockIndex.ToString());
				return 0;
			}

			lock (BlocksReferenced)
			{
				if (BlocksReferenced[(int)BlockIndex])
				{
					Statistics.LogError("Block referenced multiple times: " + BlockIndex.ToString());
					return 0;
				}
				else
					BlocksReferenced[(int)BlockIndex] = true;
			}

			byte[] Block = await this.LoadBlockLocked(BlockIndex, false);
			BinaryDeserializer Reader = new StackSafeDeserializer(this.collectionName, this.encoding, Block, this.blockLimit, 0);
			BinaryDeserializer Reader2;
			BlockHeader Header = new BlockHeader(Reader);

			if (Header.ParentBlockIndex != ParentIndex)
			{
				Statistics.LogError("Parent link in block " + BlockIndex.ToString() + " invalid. Should point to " + ParentIndex.ToString() +
					" but points to " + Header.ParentBlockIndex.ToString() + ".");
			}

			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			uint Len;
			int Pos = 14;
			int Pos2;
			uint BlockLink;
			ulong NrObjects = 0;
			uint ObjectsInBlock = 0;
			bool Leaf = true;
			IPrimaryKey MinPrimaryKey = null;
			IPrimaryKey LastPrimaryKey = MinExclusive?.Clone();
			int NrChildLinks = 0;
			int NrSeparators = 0;

			while (Reader.BytesLeft >= 4)
			{
				BlockLink = Reader.ReadBlockLink();                    // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				if (PrimaryKey is GuidPrimaryKey GuidPrimaryKey)
				{
					if (ObjectIds.ContainsKey(GuidPrimaryKey.Value))
					{
						Statistics.LogError("Object ID " + PrimaryKey.ToString() +
							" occurred multiple times in file.");
					}
					else
						ObjectIds[GuidPrimaryKey.Value] = true;

					if (!(ExistingIds is null))
					{
						if (!ExistingIds.ContainsKey(GuidPrimaryKey.Value))
						{
							Statistics.LogError("Object ID " + PrimaryKey.ToString() +
								" referenced in file, but no such object exists in master file.");
						}
					}
				}

				NrSeparators++;

				if (!(MinExclusive is null) &&
					PrimaryKey.CompareTo(MinExclusive) <= 0)
				{
					Statistics.LogError("Block " + BlockIndex.ToString() +
						", contains an object with an Object ID (" + PrimaryKey.ToString() +
						") that is smaller or equal to the smallest allowed value (" +
						MinExclusive.ToString() + ").");
				}

				if (!(MaxExclusive is null) &&
					PrimaryKey.CompareTo(MaxExclusive) >= 0)
				{
					Statistics.LogError("Block " + BlockIndex.ToString() +
						", contains an object with an Object ID (" + PrimaryKey.ToString() +
						") that is larger or equal to the largest allowed value (" +
						MaxExclusive.ToString() + ").");
				}

				if (!(LastPrimaryKey is null) &&
					LastPrimaryKey.CompareTo(PrimaryKey) >= 0)
				{
					Statistics.LogError("Objects in block " + BlockIndex.ToString() +
						" are not sorted correctly.");
				}

				if (LastPrimaryKey is null)
					LastPrimaryKey = this.recordHandler.CreateKey();

				LastPrimaryKey.Set(PrimaryKey);

				ObjectsInBlock++;
				NrObjects++;
				if (BlockLink != 0)
				{
					NrChildLinks++;
					Leaf = false;
					NrObjects += await this.AnalyzeBlock(Depth + 1, BlockIndex, BlockLink,
						Statistics, BlocksReferenced, BlobBlocksReferenced, ObjectIds,
						ExistingIds, MinPrimaryKey, PrimaryKey, Cancel);
				}

				try
				{
					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetFullPayloadSizeAsync(Reader)
						: this.recordHandler.GetFullPayloadSize(Reader);
				}
				catch (IndexOutOfRangeException)
				{
					Statistics.LogError("Block " + BlockIndex.ToString() + " contains an object with an invalid length.");
					break;
				}

				Statistics.ReportObjectStatistics((uint)(Reader.Position - Pos - 4 + Len));

				if (Len == 0)
				{
					if (!(this.recordHandler is IndexRecords))
						Statistics.LogError("Block " + BlockIndex.ToString() + " contains an object of length 0.");
				}
				else
				{
					Pos2 = 0;

					if (Reader.Position - Pos - 4 + Len > this.inlineObjectSizeLimit)
					{
						try
						{
							Reader2 = await this.LoadBlobLocked(Block, Pos + 4, BlobBlocksReferenced, Statistics);
							Reader2 = new StackSafeDeserializer(this.collectionName, this.encoding, Reader2.Data, this.blockLimit, 0);
							Pos2 = Reader2.Data.Length;
						}
						catch (Exception ex)
						{
							Statistics.LogError(ex.Message);
							Reader2 = null;
						}

						Len = 4;
						Reader.Position += (int)Len;
					}
					else
					{
						if (Len > Reader.BytesLeft)
						{
							Statistics.LogError("Block " + BlockIndex.ToString() + " contains an object of length " + Len.ToString() + ", which does not fit in the block.");
							break;
						}
						else
						{
							Reader.Position += (int)Len;
							Pos2 = Reader.Position;

							Reader2 = Reader;
							Reader2.Position = Pos + 4;
						}
					}

					if (!(Reader2 is null))
					{
						int Len2;

						try
						{
							object Obj = await this.genericSerializer.Deserialize(Reader2, ObjectSerializer.TYPE_OBJECT, false, false);
							Len2 = Pos2 - Reader2.Position;
						}
						catch (InsufficientExecutionStackException ex)
						{
							Statistics.LogError(ex.Message);
							break;      // Takes time to detect, and the rest of the block can have the same kind of contents.
						}
						catch (Exception ex)
						{
							Statistics.LogError(ex.Message);
							Len2 = 0;
						}

						if (Len2 != 0)
						{
							Statistics.LogError("Block " + BlockIndex.ToString() + " contains an object (" +
								PrimaryKey.ToString() + ") that is not serialized correctly.");
						}

						if (Reader2 == Reader)
							Reader.Position = Pos2;     // Next object, even if this one is damaged.
					}
				}

				if (MinPrimaryKey is null)
					MinPrimaryKey = this.recordHandler.CreateKey();

				MinPrimaryKey.Set(PrimaryKey);
				Pos = Reader.Position;
			}

			if (Header.BytesUsed != Pos - BlockHeaderSize)
			{
				Statistics.LogError("Number of bytes used as recorded in block " + BlockIndex.ToString() +
					" is wrong. Reported size: " + Header.BytesUsed.ToString() + ", Actual size: " + (Pos - BlockHeaderSize).ToString());
			}

			int i;

			for (i = Reader.Position; i < this.blockSize; i++)
			{
				if (Block[i] != 0)
				{
					Statistics.LogError("Block " + BlockIndex.ToString() + " contains garbage after end of objects, starting at byte " + i.ToString() + ".");
					break;
				}
			}

			if (Header.LastBlockIndex != 0)
			{
				NrChildLinks++;
				Leaf = false;
				NrObjects += await this.AnalyzeBlock(Depth + 1, BlockIndex, Header.LastBlockIndex, Statistics,
					BlocksReferenced, BlobBlocksReferenced, ObjectIds, ExistingIds, MinPrimaryKey, null, Cancel);
			}

			if (!Leaf && NrChildLinks != NrSeparators + 1)
			{
				Statistics.IsBalanced = false;
				Statistics.LogError("Block " + BlockIndex.ToString() + " has " + NrSeparators.ToString() + " separator(s), but only " +
					NrChildLinks.ToString() + " child node link(s), should be " + (NrSeparators + 1).ToString() + ".");
			}

			int Used = Header.BytesUsed + BlockHeaderSize;
			int Unused = this.blockSize - Used;

			if (Unused < 0)
			{
				Unused = 0;
				Statistics.LogError("Block " + BlockIndex.ToString() + " uses more bytes than the block size.");
			}

			/* Allow empty nodes, since it's required for optimal storage of an increasing sequence of Object IDs.
             *
             *	if (ObjectsInBlock == 0)
             *		Statistics.LogError("Block " + BlockIndex.ToString() + " is empty.");
             */

			Statistics.ReportBlockStatistics((uint)Used, (uint)Unused, ObjectsInBlock);

			if (Leaf)
				Statistics.ReportDepthStatistics(Depth);

			if (NrObjects != Header.SizeSubtree)
			{
				if (Header.SizeSubtree != uint.MaxValue)
				{
					if (this.fileAccess.IsWriting)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(NrObjects), 0, Block, 2, 4);
						this.QueueSaveBlockLocked(BlockIndex, Block);

						Statistics.LogComment("Size of subtree rooted at block " + BlockIndex.ToString() + " updated. Incorrect count: " + Header.SizeSubtree.ToString() + ", Actual count: " + NrObjects.ToString());
					}
					else
						Statistics.LogError("Size of subtree rooted at block " + BlockIndex.ToString() + " is wrong. Stated count: " + Header.SizeSubtree.ToString() + ", Actual count: " + NrObjects.ToString());
				}
				else
					Statistics.LogComment("Size field of block " + BlockIndex.ToString() + " cannot hold actual subtree size: " + NrObjects.ToString());
			}

			return NrObjects;
		}

		#endregion

		#region Graphs

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <returns>Graph XML.</returns>
		public Task<string> ExportGraphXML(bool Properties)
		{
			return this.ExportGraphXML(Properties, false);
		}

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <param name="Locked">If a write lock has been taken already.</param>
		/// <returns>Graph XML.</returns>
		public async Task<string> ExportGraphXML(bool Properties, bool Locked)
		{
			StringBuilder Output = new StringBuilder();
			await this.ExportGraphXML(Output, Properties, Locked);
			return Output.ToString();
		}

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="Output">XML Output</param>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <returns>Asynchronous task object.</returns>
		public Task ExportGraphXML(StringBuilder Output, bool Properties)
		{
			return this.ExportGraphXML(Output, Properties, false);
		}

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="Output">XML Output</param>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <param name="Locked">If a write lock has been taken already.</param>
		/// <returns>Asynchronous task object.</returns>
		public async Task ExportGraphXML(StringBuilder Output, bool Properties, bool Locked)
		{
			XmlWriterSettings Settings = new XmlWriterSettings()
			{
				CloseOutput = false,
				ConformanceLevel = ConformanceLevel.Document,
				Encoding = System.Text.Encoding.UTF8,
				Indent = true,
				IndentChars = "\t",
				NewLineChars = "\r\n",
				NewLineHandling = NewLineHandling.Replace,
				NewLineOnAttributes = false,
				OmitXmlDeclaration = true
			};

			using (XmlWriter w = XmlWriter.Create(Output, Settings))
			{
				await this.ExportGraphXML(w, Properties, Locked);
				w.Flush();
			}
		}

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="XmlOutput">XML Output</param>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <returns>Asynchronous task object.</returns>
		public Task ExportGraphXML(XmlWriter XmlOutput, bool Properties)
		{
			return this.ExportGraphXML(XmlOutput, Properties, false);
		}

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="XmlOutput">XML Output</param>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <param name="Locked">If a write lock has been taken already.</param>
		/// <returns>Asynchronous task object.</returns>
		public async Task ExportGraphXML(XmlWriter XmlOutput, bool Properties, bool Locked)
		{
			if (!Locked)
				await this.BeginWrite();
			try
			{
				await this.ExportGraphXMLLocked(XmlOutput, Properties);
			}
			finally
			{
				if (!Locked)
					await this.EndWrite();
			}
		}

		/// <summary>
		/// Exports the structure of the file to XML.
		/// </summary>
		/// <param name="XmlOutput">XML Output</param>
		/// <param name="Properties">If object properties should be exported as well.</param>
		/// <returns>Asynchronous task object.</returns>
		internal async Task ExportGraphXMLLocked(XmlWriter XmlOutput, bool Properties)
		{
			BinaryDeserializer Reader = null;
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			long NrBlocks = this.file.BlockLimit + this.blocksAdded;
			byte[] BlobBlock = new byte[this.blobBlockSize];
			byte[] DecryptedBlock;
			uint Link;

			this.blockLimit = (uint)NrBlocks;

			XmlOutput.WriteStartElement("Collection", "http://waher.se/Schema/Persistence/Files.xsd");
			XmlOutput.WriteAttributeString("name", this.collectionName);

			XmlOutput.WriteStartElement("BTreeFile");
			XmlOutput.WriteAttributeString("fileName", this.fileName);

			await this.ExportGraphXMLLocked(0, XmlOutput, Properties);

			XmlOutput.WriteEndElement();

			if (!(this.blobFile is null))
			{
				XmlOutput.WriteStartElement("BlobFile");
				XmlOutput.WriteAttributeString("fileName", this.blobFileName);

				for (uint BlobBlockIndex = 0; BlobBlockIndex < this.blobFile.BlockLimit; BlobBlockIndex++)
				{
					await this.blobFile.LoadBlock(BlobBlockIndex, BlobBlock);
					this.nrBlobBlockLoads++;

					if (this.encrypted)
					{
						using (ICryptoTransform Aes = this.aes.CreateDecryptor(this.aesKey, this.GetIV(((long)BlobBlockIndex) * this.blobBlockSize)))
						{
							DecryptedBlock = Aes.TransformFinalBlock(BlobBlock, 0, BlobBlock.Length);
						}
					}
					else
						DecryptedBlock = (byte[])BlobBlock.Clone();

					if (Reader is null)
						Reader = new BinaryDeserializer(this.collectionName, this.encoding, DecryptedBlock, this.blockLimit);
					else
						Reader.Restart(DecryptedBlock, 0);

					XmlOutput.WriteStartElement("Block");
					XmlOutput.WriteAttributeString("index", BlobBlockIndex.ToString());
					this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
					this.recordHandler.ExportKey(PrimaryKey, XmlOutput);

					Link = Reader.ReadUInt32();
					if (Link != uint.MaxValue)
						XmlOutput.WriteAttributeString("prev", Link.ToString());

					Link = Reader.ReadUInt32();
					if (Link != uint.MaxValue)
						XmlOutput.WriteAttributeString("next", Link.ToString());

					XmlOutput.WriteEndElement();
				}

				XmlOutput.WriteEndElement();
			}

			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile Index in this.indices)
				{
					XmlOutput.WriteStartElement("IndexFile");
					XmlOutput.WriteAttributeString("fileName", Index.FileName);

					await Index.ExportGraphXMLLocked(XmlOutput, false);

					XmlOutput.WriteEndElement();
				}
			}

			XmlOutput.WriteEndElement();
		}

		private async Task ExportGraphXMLLocked(uint BlockIndex, XmlWriter XmlOutput, bool Properties)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, false);
			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BinaryDeserializer Reader2;
			BinaryDeserializer BlobReader;
			BlockHeader Header = new BlockHeader(Reader);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			GenericObject Obj;
			int Pos;
			uint Len;
			uint BlockLink;
			uint BlobLink = 0;
			long? BlobSize;

			XmlOutput.WriteStartElement("Block");
			XmlOutput.WriteAttributeString("index", BlockIndex.ToString());
			XmlOutput.WriteAttributeString("bytes", Header.BytesUsed.ToString());
			XmlOutput.WriteAttributeString("size", Header.SizeSubtree.ToString());

			while (Reader.BytesLeft >= 4)
			{
				Pos = Reader.Position;
				BlockLink = Reader.ReadBlockLink();                    // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetFullPayloadSizeAsync(Reader)
					: this.recordHandler.GetFullPayloadSize(Reader);

				if (Reader.Position - Pos - 4 + Len > this.inlineObjectSizeLimit)
				{
					BlobLink = Reader.ReadBlockLink();
					Len = 0;

					BlobReader = await this.LoadBlobLocked(Block, Pos + 4, null, null);
					BlobSize = BlobReader.Data.Length;

					Reader2 = BlobReader;
					Reader2.Position = 0;
				}
				else
				{
					BlobSize = null;
					Reader2 = Reader;

					if (Properties)
						Reader2.Position = Pos + 4;
				}

				XmlOutput.WriteStartElement("Object");
				this.recordHandler.ExportKey(PrimaryKey, XmlOutput);
				XmlOutput.WriteAttributeString("pos", Pos.ToString());

				if (BlobSize.HasValue)
				{
					XmlOutput.WriteAttributeString("blob", BlobSize.Value.ToString());
					XmlOutput.WriteAttributeString("blobLink", BlobLink.ToString());
				}

				if (Properties)
				{
					Obj = (GenericObject)await this.genericSerializer.Deserialize(Reader2, ObjectSerializer.TYPE_OBJECT, false);
					Len = (uint)(Reader.Position - Pos);
					XmlOutput.WriteAttributeString("len", Len.ToString());

					this.ExportGraphXMLLocked(XmlOutput, Obj);
				}
				else
				{
					Reader.Position += (int)Len;
					Len = (uint)(Reader.Position - Pos);
					XmlOutput.WriteAttributeString("len", Len.ToString());
				}

				if (BlockLink != 0)
					await this.ExportGraphXMLLocked(BlockLink, XmlOutput, Properties);

				XmlOutput.WriteEndElement();
			}

			if (Header.LastBlockIndex != 0)
				await this.ExportGraphXMLLocked(Header.LastBlockIndex, XmlOutput, Properties);

			XmlOutput.WriteEndElement();
		}

		private void ExportGraphXMLLocked(XmlWriter XmlOutput, GenericObject Object)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			ChunkedList<KeyValuePair<string, Array>> Arrays = null;
			ChunkedList<KeyValuePair<string, GenericObject>> Objects = null;
			object Value;
			uint TypeCode;
			string s;

			if (!string.IsNullOrEmpty(Object.TypeName))
				XmlOutput.WriteAttributeString("type", Object.TypeName);

			foreach (KeyValuePair<string, object> Property in Object)
			{
				s = Property.Key;
				Value = Property.Value;
				TypeCode = ObjectSerializer.GetFieldDataTypeCode(Value);

				if (s == "pos" || s == "len" || s == "blob" || s == "blobLink" || s == "objectId" || s == "type")
					s = "obj-" + s;

				switch (TypeCode)
				{
					case ObjectSerializer.TYPE_ARRAY:
						if (Arrays is null)
							Arrays = new ChunkedList<KeyValuePair<string, Array>>();

						Arrays.Add(new KeyValuePair<string, Array>(s, (Array)Value));
						break;

					case ObjectSerializer.TYPE_OBJECT:
						if (Objects is null)
							Objects = new ChunkedList<KeyValuePair<string, GenericObject>>();

						Objects.Add(new KeyValuePair<string, GenericObject>(s, (GenericObject)Value));
						break;

					default:
						XmlOutput.WriteAttributeString(s, Searching.Comparison.ToString(Property.Value));
						break;
				}
			}

			if (!(Arrays is null))
			{
				foreach (KeyValuePair<string, Array> P in Arrays)
				{
					XmlOutput.WriteStartElement(P.Key);

					foreach (object Item in P.Value)
						this.ExportGraphXMLLocked(XmlOutput, Item);

					XmlOutput.WriteEndElement();
				}
			}

			if (!(Objects is null))
			{
				foreach (KeyValuePair<string, GenericObject> P in Objects)
				{
					XmlOutput.WriteStartElement(P.Key);
					this.ExportGraphXMLLocked(XmlOutput, P.Value);
					XmlOutput.WriteEndElement();
				}
			}
		}

		private void ExportGraphXMLLocked(XmlWriter XmlOutput, object Item)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			uint TypeCode = ObjectSerializer.GetFieldDataTypeCode(Item);

			switch (TypeCode)
			{
				case ObjectSerializer.TYPE_BOOLEAN:
					XmlOutput.WriteElementString("Boolean", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_BYTE:
					XmlOutput.WriteElementString("Byte", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_BYTEARRAY:
					XmlOutput.WriteElementString("ByteArray", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_CHAR:
					XmlOutput.WriteElementString("Char", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_DATETIME:
					XmlOutput.WriteElementString("DateTime", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_DATETIMEOFFSET:
					XmlOutput.WriteElementString("DateTimeOffset", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_DECIMAL:
					XmlOutput.WriteElementString("Decimal", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_DOUBLE:
					XmlOutput.WriteElementString("Double", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_ENUM:
					XmlOutput.WriteElementString("Enum", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_GUID:
					XmlOutput.WriteElementString("Guid", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_INT16:
				case ObjectSerializer.TYPE_VARINT16:
					XmlOutput.WriteElementString("Int16", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_INT32:
				case ObjectSerializer.TYPE_VARINT32:
					XmlOutput.WriteElementString("Int32", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_INT64:
				case ObjectSerializer.TYPE_VARINT64:
					XmlOutput.WriteElementString("Int64", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_NULL:
					XmlOutput.WriteElementString("Null", string.Empty);
					break;

				case ObjectSerializer.TYPE_SBYTE:
					XmlOutput.WriteElementString("SByte", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_SINGLE:
					XmlOutput.WriteElementString("Single", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_STRING:
					XmlOutput.WriteElementString("String", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_CI_STRING:
					XmlOutput.WriteElementString("CiString", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_TIMESPAN:
					XmlOutput.WriteElementString("TimeSpan", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_UINT16:
				case ObjectSerializer.TYPE_VARUINT16:
					XmlOutput.WriteElementString("UInt16", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_UINT32:
				case ObjectSerializer.TYPE_VARUINT32:
					XmlOutput.WriteElementString("UInt32", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_UINT64:
				case ObjectSerializer.TYPE_VARUINT64:
					XmlOutput.WriteElementString("UInt64", Searching.Comparison.ToString(Item, TypeCode));
					break;

				case ObjectSerializer.TYPE_ARRAY:
					XmlOutput.WriteStartElement("Array");

					foreach (object Item2 in (Array)Item)
						this.ExportGraphXMLLocked(XmlOutput, Item2);

					XmlOutput.WriteEndElement();
					break;

				case ObjectSerializer.TYPE_OBJECT:
					XmlOutput.WriteStartElement("Object");
					this.ExportGraphXMLLocked(XmlOutput, (GenericObject)Item);
					XmlOutput.WriteEndElement();
					break;

				default:
					XmlOutput.WriteAttributeString("Value", Searching.Comparison.ToString(Item));
					break;
			}
		}

		#endregion

		#region Order Statistic Tree

		/// <summary>
		/// Get number of objects in subtree spanned by <paramref name="BlockIndex">BlockIndex</paramref>.
		/// </summary>
		/// <param name="BlockIndex">Block index of root of subtree.</param>
		/// <param name="IncludeChildren">If objects in children are to be included in count.</param>
		/// <returns>Total number of objects in subtree.</returns>
		public async Task<ulong> GetObjectCount(uint BlockIndex, bool IncludeChildren)
		{
			await this.BeginRead();
			try
			{
				return await this.GetObjectCountLocked(BlockIndex, IncludeChildren);
			}
			finally
			{
				await this.EndRead();
			}
		}

		internal async Task<ulong> GetObjectCountLocked(uint BlockIndex, bool IncludeChildren)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, false);
			uint BlockSize;

			if (!IncludeChildren)
			{
				BlockSize = 0;

				await this.ForEachObject(Block, (Link, ObjectId2, Pos2, Len2) =>
				{
					BlockSize++;
					return true;
				});

				return BlockSize;
			}

			BlockSize = BitConverter.ToUInt32(Block, 2);
			if (BlockSize < uint.MaxValue)
				return BlockSize;

			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Block, this.blockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			uint Len;
			int Pos;
			uint BlockLink;
			ulong NrObjects = 0;

			while (Reader.BytesLeft >= 4)
			{
				Pos = Reader.Position;

				BlockLink = Reader.ReadBlockLink();                    // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				NrObjects++;
				if (IncludeChildren && BlockLink != 0)
					NrObjects += await this.GetObjectCountLocked(BlockLink, IncludeChildren);

				Len = this.isGetPayloadSizeAsync
					? (uint)await this.recordHandler.GetPayloadSizeAsync(Reader)
					: (uint)this.recordHandler.GetPayloadSize(Reader);

				Reader.Position += (int)Len;
			}

			if (IncludeChildren && Header.LastBlockIndex != 0)
				NrObjects += await this.GetObjectCountLocked(Header.LastBlockIndex, IncludeChildren);

			return NrObjects;
		}

		private async Task<uint> GetObjectCount32Locked(uint BlockIndex)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			byte[] Block = await this.LoadBlockLocked(BlockIndex, false);
			return BitConverter.ToUInt32(Block, 2);
		}

		/// <summary>
		/// Calculates the rank of an object in the database, given its Object ID.
		/// </summary>
		/// <param name="PrimaryKey">Primary key of object.</param>
		/// <returns>Rank of object in database.</returns>
		/// <exception cref="KeyNotFoundException">If the object is not found.</exception>
		public async Task<ulong> GetRank(IPrimaryKey PrimaryKey)
		{
			await this.BeginRead();
			try
			{
				return await this.GetRankLocked(PrimaryKey);
			}
			finally
			{
				await this.EndRead();
			}
		}

		internal async Task<ulong> GetRankLocked(IPrimaryKey PrimaryKey)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertReadingOrWriting();
#endif
			BlockInfo Info = await this.FindNodeLocked(PrimaryKey, false)
				?? throw new KeyNotFoundException("Object not found.");

			BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Info.Block, this.blockLimit, BlockHeaderSize);
			IPrimaryKey PrimaryKey2 = this.recordHandler.CreateKey();
			ulong Rank = 0;
			int Len;
			uint BlockLink;

			do
			{
				BlockLink = Reader.ReadBlockLink();                  // Block link.
				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);
				if (PrimaryKey2.Empty)
					break;

				if (BlockLink != 0)
					Rank += await this.GetObjectSizeOfBlockLocked(BlockLink);

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				if (PrimaryKey2.CompareTo(PrimaryKey) == 0)
				{
					BlockHeader Header = Info.Header;
					uint BlockIndex = Info.BlockIndex;

					while (BlockIndex != 0)
					{
						uint ParentIndex = Header.ParentBlockIndex;
						byte[] Block = await this.LoadBlockLocked(ParentIndex, true);
						Reader.Restart(Block, 0);
						Header = new BlockHeader(Reader);

						do
						{
							BlockLink = Reader.ReadBlockLink();                  // Block link.
							if (BlockLink == BlockIndex)
								break;

							this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey2);
							if (PrimaryKey2.Empty)
								break;

							if (BlockLink != 0)
								Rank += await this.GetObjectSizeOfBlockLocked(BlockLink);

							Len = this.isGetPayloadSizeAsync
								? await this.recordHandler.GetPayloadSizeAsync(Reader)
								: this.recordHandler.GetPayloadSize(Reader);

							Rank++;
							Reader.Position += Len;
						}
						while (Reader.BytesLeft >= 4);

						BlockIndex = ParentIndex;
					}

					return Rank;
				}

				Rank++;
				Reader.Position += Len;
			}
			while (Reader.BytesLeft >= 4);

			throw new KeyNotFoundException("Object not found.");
		}

		#endregion

		#region ICollection<object>

		/// <summary>
		/// Checks if an item is stored in the file.
		/// </summary>
		/// <param name="Item">Object to check for.</param>
		/// <returns>If the object is stored in the file.</returns>
		public async Task<bool> ContainsAsync(object Item)
		{
			if (Item is null)
				return false;

			if (!(await this.provider.GetObjectSerializer(Item.GetType()) is ObjectSerializer Serializer))
				return false;

			if (!await Serializer.HasObjectId(Item))
				return false;

			GuidPrimaryKey PrimaryKey = new GuidPrimaryKey(await Serializer.GetObjectId(Item, false, null));
			GenericObject Obj;

			await this.BeginRead();
			try
			{
				Obj = await this.TryLoadObjectLocked(PrimaryKey, this.genericSerializer) as GenericObject;
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				await this.EndRead();
			}

			if (Obj is null)
				return false;

			try
			{
				BinarySerializer Writer = new BinarySerializer(this.collectionName, this.encoding);
				await Serializer.Serialize(Writer, false, false, Item, null);
				byte[] Bin = Writer.GetSerialization();

				BinaryDeserializer Reader = new BinaryDeserializer(this.collectionName, this.encoding, Bin, this.blockLimit);
				if (!(await this.genericSerializer.Deserialize(Reader, ObjectSerializer.TYPE_OBJECT, false) is GenericObject Obj2))
					return false;

				return Obj.Equals(Obj2);
			}
			catch (Exception)
			{
				return false;
			}
		}

		/// <summary>
		/// Number of objects in file.
		/// </summary>
		public Task<ulong> CountAsync => this.GetObjectCount(0, true);

		/// <summary>
		/// Number of objects in file.
		/// </summary>
		internal Task<ulong> CountAsyncLocked => this.GetObjectCountLocked(0, true);

		/// <summary>
		/// <see cref="ICollection{Object}.IsReadOnly"/>
		/// </summary>
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Clears the database of all objects.
		/// </summary>
		/// <returns>Task object.</returns>
		public async Task ClearAsync()
		{
			await this.BeginWrite();
			try
			{
				await this.ClearAsyncLocked();
			}
			finally
			{
				await this.EndWrite();
			}
		}

		internal async Task ClearAsyncLocked()
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif
			await this.file.Truncate(0);

			if (!(this.blobFile is null))
				await this.blobFile.Truncate(0);

			if (!(this.indices is null))
			{
				foreach (IndexBTreeFile IndexFile in this.indices)
					await IndexFile.ClearAsyncLocked();
			}

			this.provider.RemoveBlocks(this.id);

			this.emptyBlocks?.Clear();
			this.blocksToSave?.Clear();
			this.objectsToSave?.Clear();
			this.blocksAdded = 0;
			this.blockLimit = 0;
			this.blobBlockLimit = 0;

			await this.CreateNewBlockLocked();
		}

		/// <summary>
		/// Returns an untyped enumerator that iterates through the collection.
		/// 
		/// For a typed enumerator, call the <see cref="GetTypedEnumeratorAsyncLocked{T}()"/> method.
		/// </summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		public async Task<ObjectBTreeFileCursor<object>> GetEnumeratorAsyncLocked()
		{
			return await ObjectBTreeFileCursor<object>.CreateLocked(this, this.recordHandler, null);
		}

		/// <summary>
		/// Returns an typed enumerator that iterates through the collection. The typed enumerator uses
		/// the object serializer of <typeparamref name="T"/> to deserialize objects by default.
		/// </summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		public Task<ObjectBTreeFileCursor<T>> GetTypedEnumeratorAsyncLocked<T>()
		{
			return ObjectBTreeFileCursor<T>.CreateLocked(this, this.recordHandler, null);
		}

		#endregion

		#region Indices

		/// <summary>
		/// Adds an index to the file. When objects are added, updated or deleted from the file, the corresponding references in the
		/// index file will be updated as well. The index files will be disposed together with the main file as well.
		/// </summary>
		/// <param name="Index">Index file to add.</param>
		/// <param name="Regenerate">If the index is to be regenerated.</param>
		internal async Task AddIndexLocked(IndexBTreeFile Index, bool Regenerate)
		{
#if ASSERT_LOCKS
			this.fileAccess.AssertWriting();
#endif

			lock (this.synchObject)
			{
				this.indexList.Add(Index);
				this.indices = this.indexList.ToArray();
			}

			if (Regenerate)
				await Index.RegenerateLocked();
		}

		/// <summary>
		/// Removes an index from the file.
		/// </summary>
		/// <param name="Index">Index file to add.</param>
		/// <returns>If the index was found and removed.</returns>
		public bool RemoveIndex(IndexBTreeFile Index)
		{
			bool Result;

			lock (this.synchObject)
			{
				Result = this.indexList.Remove(Index);

				if (Result)
					this.indices = this.indexList.ToArray();
			}

			return Result;
		}

		/// <summary>
		/// Regenerates a given index.
		/// </summary>
		/// <param name="Index">Index to regenerate.</param>
		public async Task RegenerateIndex(IndexBTreeFile Index)
		{
			await this.BeginWrite();
			try
			{
				await Index.RegenerateLocked();
			}
			finally
			{
				await this.EndWrite();
			}
		}

		/// <summary>
		/// Regenerates all indices.
		/// </summary>
		public async Task RegenerateIndices()
		{
			await this.BeginWrite();
			try
			{
				foreach (IndexBTreeFile Index in this.indices)
					await Index.RegenerateLocked();
			}
			finally
			{
				await this.EndWrite();
			}
		}

		/// <summary>
		/// Available indices.
		/// </summary>
		public IndexBTreeFile[] Indices => this.indices;

		/// <summary>
		/// Finds the best index for finding objects using  a given property.
		/// </summary>
		/// <param name="BestNrFields">Number of index fields used in best index.</param>
		/// <param name="Property">Property to search on. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the corresponding field name by a hyphen (minus) sign.</param>
		/// <param name="SortOrder">Sort order result is to be presented with.</param>
		/// <returns>Best index to use for the search. If no index is found matching the properties, null is returned.</returns>
		internal IndexBTreeFile FindBestIndex(out int BestNrFields, string Property, string[] SortOrder)
		{
			string s, s2;

			if (SortOrder is null || SortOrder.Length == 0)
				return this.FindBestIndex(out BestNrFields, 1, 1, Property);

			s = SortOrder[0];
			if (s.StartsWith("-"))
				s = s.Substring(1);

			if (Property.StartsWith("-"))
				s2 = Property.Substring(1);
			else
				s2 = Property;

			if (s2 == s)
				return this.FindBestIndex(out BestNrFields, 1, 1, SortOrder);

			string[] Properties = new string[SortOrder.Length + 1];

			Properties[0] = Property;
			Array.Copy(SortOrder, 0, Properties, 1, SortOrder.Length);

			return this.FindBestIndex(out BestNrFields, 1, 1, Properties);
		}

		/// <summary>
		/// Finds the best index for finding objects using  a given set of properties. The method assumes the most restrictive
		/// property is mentioned first in <paramref name="Properties"/>.
		/// </summary>
		/// <param name="BestNrFields">Number of index fields used in best index.</param>
		/// <param name="Properties">Properties to search on. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the corresponding field name by a hyphen (minus) sign.</param>
		/// <param name="SortOrder">Sort order result is to be presented with.</param>
		/// <returns>Best index to use for the search. If no index is found matching the properties, null is returned.</returns>
		internal IndexBTreeFile FindBestIndex(out int BestNrFields, string[] Properties, string[] SortOrder)
		{
			string s2;
			int NrProperties;

			if (Properties is null || (NrProperties = Properties.Length) == 0)
				return this.FindBestIndex(out BestNrFields, 0, 0, SortOrder);

			if (SortOrder is null || SortOrder.Length == 0)
				return this.FindBestIndex(out BestNrFields, 1, NrProperties, Properties);

			ChunkedList<string> TotProperties = new ChunkedList<string>();
			Dictionary<string, bool> Added = new Dictionary<string, bool>();

			TotProperties.AddRange(Properties);

			foreach (string s in Properties)
			{
				if (s.StartsWith("-"))
					s2 = s.Substring(1);
				else
					s2 = s;

				Added[s2] = true;
			}

			foreach (string s in SortOrder)
			{
				if (s.StartsWith("-"))
					s2 = s.Substring(1);
				else
					s2 = s;

				if (!Added.ContainsKey(s2))
				{
					Added[s2] = true;
					TotProperties.Add(s);
				}
			}

			return this.FindBestIndex(out BestNrFields, 1, Properties.Length, TotProperties.ToArray());
		}

		/// <summary>
		/// Finds the best index for finding objects using  a given set of properties. The method assumes the most restrictive
		/// property is mentioned first in <paramref name="Properties"/>.
		/// </summary>
		/// <param name="Properties">Properties to search on. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the corresponding field name by a hyphen (minus) sign.</param>
		/// <returns>Best index to use for the search. If no index is found matching the properties, null is returned.</returns>
		internal IndexBTreeFile FindBestIndex(params string[] Properties)
		{
			int c = Properties?.Length ?? 0;

			return this.FindBestIndex(out int _, c > 0 ? 1 : 0, c, Properties);
		}

		/// <summary>
		/// Finds the best index for finding objects using  a given set of properties. The method assumes the most restrictive
		/// property is mentioned first in <paramref name="Properties"/>.
		/// </summary>
		/// <param name="BestNrFields">Number of index fields used in best index.</param>
		/// <param name="FirstRequired">Number of field names in index that must exist among properties.</param>
		/// <param name="NrRequiredPropertyCandidates">Number of properties that required field names may choose from.</param>
		/// <param name="Properties">Properties to search on. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the corresponding field name by a hyphen (minus) sign.</param>
		/// <returns>Best index to use for the search. If no index is found matching the properties, null is returned.</returns>
		internal IndexBTreeFile FindBestIndex(out int BestNrFields, int FirstRequired, int NrRequiredPropertyCandidates, params string[] Properties)
		{
			Dictionary<string, int> PropertyOrder = new Dictionary<string, int>();
			IndexBTreeFile Best = null;
			int i, c = Properties?.Length ?? 0;
			int MinOrdinal, NrFields, ExpectedOptional;
			int BestMinOrdinal = int.MaxValue;
			bool RequiredMismatch;
			string s;

			BestNrFields = int.MinValue;

			for (i = 0; i < c; i++)
			{
				s = Properties[i];
				if (s.StartsWith("-"))
					s = s.Substring(1);

				PropertyOrder[s] = i;
			}

			foreach (IndexBTreeFile Index in this.indices)
			{
				MinOrdinal = int.MaxValue;
				NrFields = 0;
				ExpectedOptional = FirstRequired;
				RequiredMismatch = false;

				foreach (string FieldName in Index.FieldNames)
				{
					if (!PropertyOrder.TryGetValue(FieldName, out int PropertyOrdinal))
						break;

					if (NrFields < FirstRequired)
					{
						if (PropertyOrdinal >= NrRequiredPropertyCandidates)
						{
							RequiredMismatch = true;
							break;
						}
					}
					else
					{
						if (PropertyOrdinal != ExpectedOptional)
							break;

						ExpectedOptional++;
					}

					NrFields++;

					if (PropertyOrdinal < MinOrdinal)
						MinOrdinal = PropertyOrdinal;
				}

				if (NrFields == 0 || RequiredMismatch)
					continue;

				if (NrFields > BestNrFields || (NrFields == BestNrFields && MinOrdinal < BestMinOrdinal))
				{
					Best = Index;
					BestNrFields = NrFields;
					BestMinOrdinal = MinOrdinal;
				}
			}

			return Best;
		}

		#endregion

		#region Searching

		/// <summary>
		/// Checks that indices have been loaded and are active for searching.
		/// </summary>
		public async Task CheckIndicesInitialized<T>()
		{
			ObjectSerializer Serializer = await this.provider.GetObjectSerializerEx(typeof(T));
			await this.CheckIndicesInitialized(Serializer);
		}

		/// <summary>
		/// Checks that indices have been loaded and are active for searching.
		/// </summary>
		/// <param name="Serializer">Serializer with index information.</param>
		/// <returns>If successful in checkin indices.</returns>
		public async Task CheckIndicesInitialized(ObjectSerializer Serializer)
		{
			if (!(Serializer.Tag is ObjectBTreeFile File) || File.Disposed) // Collection might have been dropped, and created again.
			{
				string CollectionName = await Serializer.CollectionName(null) ?? this.collectionName;
				File = await this.provider.GetFile(CollectionName);
				if (File == this)
				{
					foreach (string[] Index in Serializer.Indices)
						await this.provider.GetIndexFile(File, RegenerationOptions.RegenerateIfIndexNotInstantiated, Index);

					Serializer.Tag = File;
				}
			}
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<ICursor<T>> FindLocked<T>(int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
		{
			ICursor<T> Result;

			this.nrSearches++;

			if (Filter is null)
			{
				Result = null;

				if (!(SortOrder is null) && SortOrder.Length > 0)
				{
					IndexBTreeFile Index = this.FindBestIndex(SortOrder);

					if (Index is null)
					{
						if (await this.provider.GetObjectSerializer(typeof(T)) is ObjectSerializer Serializer &&
							!(Serializer is null) &&
							Serializer.HasObjectIdField)
						{
							if (SortOrder[0] == Serializer.ObjectIdMemberName)
							{
								Result = await this.GetTypedEnumeratorAsyncLocked<T>();
								Result = new Searching.ObjectIdCursor<T>(Result, Serializer.ObjectIdMemberName);
							}
							else if (SortOrder[0] == "-" + Serializer.ObjectIdMemberName)
							{
								Result = await this.GetTypedEnumeratorAsyncLocked<T>();
								Result = new Searching.ObjectIdCursor<T>(Result, Serializer.ObjectIdMemberName);
								Result = new Searching.ReversedCursor<T>(Result);
							}
						}
					}
					else
					{
						if (Index.SameSortOrder(null, SortOrder))
							Result = await Index.GetTypedEnumeratorLocked<T>();
						else if (Index.ReverseSortOrder(null, SortOrder))
							Result = new Searching.ReversedCursor<T>(await Index.GetTypedEnumeratorLocked<T>());
					}
				}

				if (Result is null)
				{
					this.nrFullFileScans++;
					Result = await this.GetTypedEnumeratorAsyncLocked<T>();

					if (!(SortOrder is null) && SortOrder.Length > 0)
						Result = await this.SortLocked(Result, this.ConvertFilter(Filter)?.ConstantFields, SortOrder, true, false);
				}

				if (Offset > 0 && Result.CanSkip)
				{
					if (await Result.Skip(Offset - 1))  // One element will be skipped in the first MoveNext
						Offset = 0;
					else
						return new Searching.EmptyCursor<T>();
				}

				if (Offset > 0 || MaxCount < int.MaxValue)
					Result = new Searching.PagesCursor<T>(Offset, MaxCount, Result);
			}
			else
			{
				Result = await this.ConvertFilterToCursorLocked<T>(Filter.Normalize(), SortOrder, MaxCount == int.MaxValue);

				if (!(SortOrder is null) && SortOrder.Length > 0)
					Result = await this.SortLocked(Result, this.ConvertFilter(Filter)?.ConstantFields, SortOrder, true, true);

				if (Offset > 0 && Result.CanSkip)
				{
					if (await Result.Skip(Offset - 1))  // One element will be skipped in the first MoveNext
						Offset = 0;
					else
						return new Searching.EmptyCursor<T>();
				}

				if (Offset > 0 || MaxCount < int.MaxValue)
					Result = new Searching.PagesCursor<T>(Offset, MaxCount, Result);
			}

			return Result;
		}

		private async Task<ICursor<T>> SortLocked<T>(ICursor<T> Result, string[] ConstantFields, string[] SortOrder, bool CanReverse, bool IndexFound)
		{
			if (Result.SameSortOrder(ConstantFields, SortOrder))
				return Result;

			if (CanReverse && Result.ReverseSortOrder(ConstantFields, SortOrder))
				return new Searching.ReversedCursor<T>(Result);

			if (!IndexFound)
			{
				Log.Notice("Sort order in search result did not match index.",
					this.fileName, string.Empty, "DBOpt", EventLevel.Minor, string.Empty,
					string.Empty, Log.CleanStackTrace(Environment.StackTrace),
					new KeyValuePair<string, object>("Collection", this.collectionName),
					new KeyValuePair<string, object>("ConstantFields", ToString(ConstantFields)),
					new KeyValuePair<string, object>("SortOrder", ToString(SortOrder)));
			}

			SortedDictionary<Searching.SortedReference<T>, bool> SortedObjects;
			IndexRecords Records;
			BinaryPrimaryKey ForeignKey;

			Records = new IndexRecords(this.collectionName, this.encoding, int.MaxValue, SortOrder);
			SortedObjects = new SortedDictionary<Searching.SortedReference<T>, bool>();

			while (await Result.MoveNextAsyncLocked())
			{
				if (!Result.CurrentTypeCompatible)
					continue;

				ForeignKey = await Records.Serialize(Result.CurrentPrimaryKey.Guid, Result.Current, Result.CurrentSerializer, MissingFieldAction.Null);
				SortedObjects[new Searching.SortedReference<T>(ForeignKey,
					Result.Current, Result.CurrentSerializer, Result.CurrentPrimaryKey.Clone())] = true;
			}

			return new Searching.SortedCursor<T>(SortedObjects, Records);
		}

		private static string ToString(string[] SortOrder)
		{
			if (SortOrder is null)
				return string.Empty;
			else
			{
				StringBuilder sb = new StringBuilder();
				bool First = true;

				foreach (string s in SortOrder)
				{
					if (First)
						First = false;
					else
						sb.Append(", ");

					sb.Append(s);
				}

				return sb.ToString();
			}
		}

		internal async Task<ICursor<T>> ConvertFilterToCursorLocked<T>(Filter Filter, string[] SortOrder, bool IsFull)
		{
			Searching.IApplicableFilter ApplicableFilter;

			if (Filter is FilterChildren FilterChildren)
			{
				Filter[] ChildFilters = FilterChildren.ChildFilters;

				if (Filter is FilterAnd)
				{
					ChunkedList<string> Properties = null;
					ChunkedList<KeyValuePair<Searching.FilterFieldLikeRegEx, string>> RegExFields = null;
					string FieldName;

					foreach (Filter ChildFilter in ChildFilters)
					{
						if (ChildFilter is FilterFieldValue FilterFieldValue)
						{
							if (!(FilterFieldValue is FilterFieldNotEqualTo))
							{
								if (Properties is null)
									Properties = new ChunkedList<string>();

								FieldName = FilterFieldValue.FieldName;
								if (!Properties.Contains(FieldName))
									Properties.Add(FieldName);
							}
						}
						else if (ChildFilter is FilterFieldLikeRegEx FilterFieldLikeRegEx)
						{
							Searching.FilterFieldLikeRegEx FilterFieldLikeRegEx2 = (Searching.FilterFieldLikeRegEx)this.ConvertFilter(ChildFilter);
							string ConstantPrefix = FilterFieldLikeRegEx.GetRegExConstantPrefix(FilterFieldLikeRegEx.RegularExpression, FilterFieldLikeRegEx2.Regex);

							if (RegExFields is null)
								RegExFields = new ChunkedList<KeyValuePair<Searching.FilterFieldLikeRegEx, string>>();

							RegExFields.Add(new KeyValuePair<Searching.FilterFieldLikeRegEx, string>(FilterFieldLikeRegEx2, ConstantPrefix));

							if (!string.IsNullOrEmpty(ConstantPrefix))
							{
								if (Properties is null)
									Properties = new ChunkedList<string>();

								FieldName = FilterFieldLikeRegEx2.FieldName;
								if (!Properties.Contains(FieldName))
									Properties.Add(FieldName);
							}
						}
					}

					IndexBTreeFile Index;
					int NrFields;
					int i;

					if (Properties is null)
					{
						NrFields = 0;
						Index = null;
					}
					else
					{
						Index = this.FindBestIndex(out NrFields, Properties.ToArray(), SortOrder);

						if (NrFields > Properties.Count)
							NrFields = Properties.Count;
					}

					if (Index is null)
					{
						if (await this.provider.GetObjectSerializer(typeof(T)) is ObjectSerializer Serializer &&
							!(Serializer is null) &&
							Serializer.HasObjectIdField)
						{
							ICursor<T> Cursor;
							int c = ChildFilters.Length;
							int j;

							for (i = 0; i < c; i++)
							{
								if (ChildFilters[i] is FilterFieldValue FilterFieldValue &&
									FilterFieldValue.FieldName == Serializer.ObjectIdMemberName &&
									!((Cursor = await this.TryGetObjectIdCursorLocked<T>(FilterFieldValue, Serializer)) is null))
								{
									Filter Rest;

									if (c == 2)
										Rest = ChildFilters[1 - i];
									else
									{
										Filter[] ChildrenLeft = new Filter[c - 1];

										for (j = 0; j < c; j++)
										{
											if (j < i)
												ChildrenLeft[j] = ChildFilters[j];
											else if (j > i)
												ChildrenLeft[j - 1] = ChildFilters[j];
										}

										Rest = new FilterAnd(ChildrenLeft);
									}

									ApplicableFilter = this.ConvertFilter(Rest);
									return new Searching.FilteredCursor<T>(Cursor, ApplicableFilter,
										false, true, this.provider);
								}
							}
						}

						return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
					}

					Searching.RangeInfo[] RangeInfo = new Searching.RangeInfo[NrFields];
					Dictionary<string, int> FieldOrder = new Dictionary<string, int>();
					ChunkedList<Searching.IApplicableFilter> AdditionalFields = null;

					i = 0;

					foreach (string FieldName2 in Index.FieldNames)
					{
						RangeInfo[i] = new Searching.RangeInfo(FieldName2);
						FieldOrder[FieldName2] = i++;
						if (i >= NrFields)
							break;
					}

					bool Consistent = true;

					foreach (Filter ChildFilter in ChildFilters)
					{
						if (ChildFilter is FilterFieldValue FilterFieldValue)
						{
							if (!FieldOrder.TryGetValue(FilterFieldValue.FieldName, out i) ||
								i >= NrFields || ChildFilter is FilterFieldNotEqualTo)
							{
								if (AdditionalFields is null)
									AdditionalFields = new ChunkedList<Searching.IApplicableFilter>();

								AdditionalFields.Add(this.ConvertFilter(FilterFieldValue));
								continue;
							}

							if (!this.SetRange(RangeInfo[i], FilterFieldValue))
							{
								Consistent = false;
								break;
							}
						}
						else if (ChildFilter is FilterFieldLikeRegEx FilterFieldLikeRegEx)
						{
							KeyValuePair<Searching.FilterFieldLikeRegEx, string> P = RegExFields.RemoveFirst();
							Searching.FilterFieldLikeRegEx FilterFieldLikeRegEx2 = P.Key;
							string ConstantPrefix = P.Value;

							if (AdditionalFields is null)
								AdditionalFields = new ChunkedList<Searching.IApplicableFilter>();

							AdditionalFields.Add(FilterFieldLikeRegEx2);

							if (!FieldOrder.TryGetValue(FilterFieldLikeRegEx.FieldName, out i) ||
								i >= NrFields || string.IsNullOrEmpty(ConstantPrefix))
							{
								continue;
							}

							RangeInfo[i].AddFilterReference(ChildFilter);

							if (!SetRange(RangeInfo[i], ConstantPrefix))
							{
								Consistent = false;
								break;
							}

							int c = NrFields;
							NrFields = ++i;

							if (i < c)
							{
								for (; i < c; i++)
								{
									Searching.RangeInfo R = RangeInfo[i];

									if (R.HasFilters)
									{
										foreach (Filter F in R)
										{
											if (AdditionalFields is null)
												AdditionalFields = new ChunkedList<Searching.IApplicableFilter>();

											AdditionalFields.Add(this.ConvertFilter(F));
										}
									}
								}

								Array.Resize(ref RangeInfo, NrFields);
							}
						}
						else if (ChildFilter is ICustomFilter)
						{
							if (AdditionalFields is null)
								AdditionalFields = new ChunkedList<Searching.IApplicableFilter>();

							AdditionalFields.Add(this.ConvertFilter(ChildFilter));
						}
						else
							throw this.UnknownFilterType(Filter);
					}

					for (i = 0; i < NrFields; i++)
					{
						if (!RangeInfo[i].HasFilters)
						{
							for (int j = i + 1; j < NrFields; j++)
							{
								Searching.RangeInfo R = RangeInfo[j];

								if (R.HasFilters)
								{
									foreach (Filter F in R)
									{
										if (AdditionalFields is null)
											AdditionalFields = new ChunkedList<Searching.IApplicableFilter>();

										AdditionalFields.Add(this.ConvertFilter(F));
									}
								}
							}

							Array.Resize(ref RangeInfo, i);
							NrFields = i;
						}
					}

					if (!Consistent)
						return new Searching.UnionCursor<T>(Array.Empty<Filter>(), this);   // Empty result set.
					else if (await this.CanSearchLocked(Index, RangeInfo))
						return new Searching.RangesCursor<T>(Index, RangeInfo, AdditionalFields?.ToArray(), true, this.provider);
					else
						return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
				}
				else if (Filter is FilterOr)
				{
					bool DoFullScan = false;

					foreach (Filter F in ChildFilters)
					{
						if (this.GeneratesFullFileScan(F))
						{
							DoFullScan = true;
							break;
						}
					}

					if (DoFullScan)
					{
						return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
					}
					else
						return new Searching.UnionCursor<T>(ChildFilters, this);
				}
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterChild FilterChild)
			{
				if (Filter is FilterNot)
				{
					Filter NegatedFilter = FilterChild.ChildFilter.Negate();

					if (NegatedFilter is FilterNot)
					{
						return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
					}
					else
						return await this.ConvertFilterToCursorLocked<T>(NegatedFilter, SortOrder, IsFull);
				}
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterFieldValue FilterFieldValue)
			{
				IndexBTreeFile Index = this.FindBestIndex(out int _, FilterFieldValue.FieldName, SortOrder);

				if (Index is null)
				{
					if (await this.provider.GetObjectSerializer(typeof(T)) is ObjectSerializer Serializer &&
						!(Serializer is null) &&
						Serializer.HasObjectIdField &&
						Serializer.ObjectIdMemberName == FilterFieldValue.FieldName)
					{
						ICursor<T> Cursor = await this.TryGetObjectIdCursorLocked<T>(FilterFieldValue, Serializer);
						if (!(Cursor is null))
							return Cursor;
					}
				}
				else if (!(Filter is FilterFieldNotEqualTo))
				{
					Searching.RangeInfo Range = new Searching.RangeInfo(FilterFieldValue.FieldName);

					if (this.SetRange(Range, FilterFieldValue) && await this.CanSearchLocked(Index, Range))
					{
						ICursor<T> Result = new Searching.RangesCursor<T>(Index, new Searching.RangeInfo[] { Range }, null, false, this.provider);

						// If there is only one limit, objects closest to it come first.

						if (Range.IsRange && Range.HasMax == Index.Ascending[0])
							Result = new Searching.ReversedCursor<T>(Result);

						return Result;
					}
				}

				return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
			}
			else if (Filter is FilterFieldLikeRegEx FilterFieldLikeRegEx)
			{
				Searching.FilterFieldLikeRegEx FilterFieldLikeRegEx2 = (Searching.FilterFieldLikeRegEx)this.ConvertFilter(Filter);
				IndexBTreeFile Index = this.FindBestIndex(out int _, FilterFieldLikeRegEx.FieldName, SortOrder);

				string ConstantPrefix = Index is null ? string.Empty : FilterFieldLikeRegEx.GetRegExConstantPrefix(FilterFieldLikeRegEx.RegularExpression, FilterFieldLikeRegEx2.Regex);

				if (!string.IsNullOrEmpty(ConstantPrefix))
				{
					Searching.RangeInfo Range = new Searching.RangeInfo(FilterFieldLikeRegEx.FieldName);

					if (SetRange(Range, ConstantPrefix) && await this.CanSearchLocked(Index, Range))
					{
						return new Searching.RangesCursor<T>(Index, new Searching.RangeInfo[] { Range },
							new Searching.IApplicableFilter[] { FilterFieldLikeRegEx2 }, false, this.provider);
					}
				}

				return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
			}
			else if (Filter is ICustomFilter)
				return await this.ScanFileLocked<T>(Filter, SortOrder, IsFull);
			else
				throw this.UnknownFilterType(Filter);
		}

		/// <summary>
		/// Finds objects by going through all objects in the file, applying a filter to each one.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Filter">Filter to apply.</param>
		/// <param name="SortOrder">Requested sort order.</param>
		/// <param name="IsFull">If all matching objects are requested.</param>
		/// <returns>Objects found.</returns>
		private async Task<ICursor<T>> ScanFileLocked<T>(Filter Filter, string[] SortOrder, bool IsFull)
		{
			if (IsFull)
			{
				this.nrFullFileScans++;
				Log.Notice("Search resulted in entire file to be scanned. Consider either adding indices, or enumerate objects using an object enumerator.",
					this.fileName, string.Empty, "DBOpt", EventLevel.Minor, string.Empty,
					string.Empty, Log.CleanStackTrace(Environment.StackTrace),
					new KeyValuePair<string, object>("Collection", this.collectionName),
					new KeyValuePair<string, object>("Filter", Filter?.ToString()),
					new KeyValuePair<string, object>("SortOrder", ToString(SortOrder)));
			}

			return new Searching.FilteredCursor<T>(await this.GetTypedEnumeratorAsyncLocked<T>(),
				this.ConvertFilter(Filter), false, true, this.provider);
		}

		/// <summary>
		/// Limits a range to values that match a filter.
		/// </summary>
		/// <param name="Range">Range to limit.</param>
		/// <param name="Filter">Filter</param>
		/// <returns>If range is consistent.</returns>
		private bool SetRange(Searching.RangeInfo Range, FilterFieldValue Filter)
		{
			Range.AddFilterReference(Filter);

			if (Filter is FilterFieldEqualTo)
				return Range.SetPoint(Filter.Value);
			else if (Filter is FilterFieldGreaterOrEqualTo)
				return Range.SetMin(Filter.Value, true, out bool _);
			else if (Filter is FilterFieldLesserOrEqualTo)
				return Range.SetMax(Filter.Value, true, out bool _);
			else if (Filter is FilterFieldGreaterThan)
				return Range.SetMin(Filter.Value, false, out bool _);
			else if (Filter is FilterFieldLesserThan)
				return Range.SetMax(Filter.Value, false, out bool _);
			else
				throw this.UnknownFilterType(Filter);
		}

		/// <summary>
		/// Limits a range to strings beginning with a given prefix.
		/// </summary>
		/// <param name="Range">Range to limit.</param>
		/// <param name="Prefix">Prefix. Cannot be empty.</param>
		/// <returns>If range is consistent.</returns>
		private static bool SetRange(Searching.RangeInfo Range, string Prefix)
		{
			if (!Range.SetMin(Prefix, true, out bool _))
				return false;

			// Strings are sorted by the rules of the current culture, not by character codes. ({ is sorted before a, for example,
			// even though it follows z in Unicode.) U+FFFF is defined to be sorted after all other characters. On UWP, U+FA6C is.

			string Limit = Prefix + "\uFFFF\uFA6C";

			// Some cultures sort pairs of characters as separate letters, after all other strings beginning with the first of them.
			// (Examples: aa in Danish and Norwegian, ch in Czech.) If the prefix can end inside such a pair, there is no upper limit.

			foreach (char ch in "abcdefghijklmnopqrstuvwxyz'ħž")
			{
				if (string.Compare(Prefix + ch, Limit, StringComparison.CurrentCulture) >= 0)
					return true;
			}

			return Range.SetMax(Limit, false, out bool _);
		}

		/// <summary>
		/// Checks if an index can be used to find objects in given ranges. Objects are not included in the index, if their
		/// values are too long. The index can only be used to search for such values, if it includes all objects in the file.
		/// It cannot be used for ranges of values that are compared in a different way than they are sorted in the index.
		/// </summary>
		/// <param name="Index">Index</param>
		/// <param name="Ranges">Ranges of values, corresponding to the first fields of the index.</param>
		/// <returns>If the index can be used.</returns>
		private async Task<bool> CanSearchLocked(IndexBTreeFile Index, params Searching.RangeInfo[] Ranges)
		{
			int i, c = Ranges.Length;
			object[] Min = new object[c];
			object[] Max = new object[c];

			for (i = 0; i < c; i++)
			{
				Searching.RangeInfo Range = Ranges[i];

				if (Range.IsRange && (IsSortedAsText(Range.Min) || IsSortedAsText(Range.Max)))
					return false;

				Min[i] = Range.IsPoint ? Range.Point : Range.Min;
				Max[i] = Range.IsPoint ? Range.Point : Range.Max;
			}

			BinaryPrimaryKey MinPosition = Index.GetPosition(Min, c, false);
			BinaryPrimaryKey MaxPosition = Index.GetPosition(Max, c, true);

			if (MinPosition.Empty || MaxPosition.Empty)
				return false;
			else if (MinPosition.Length <= Index.InlineObjectSizeLimit && MaxPosition.Length <= Index.InlineObjectSizeLimit)
				return true;
			else
				return await Index.CountAsyncLocked == await this.CountAsyncLocked;
		}

		/// <summary>
		/// Checks if values of the same type as a given value are sorted by their string representations in indices.
		/// </summary>
		/// <param name="Value">Value, can be null.</param>
		/// <returns>If values are sorted by their string representations.</returns>
		private static bool IsSortedAsText(object Value)
		{
			if (Value is null)
				return false;

			uint TypeCode = ObjectSerializer.GetFieldDataTypeCode(Value.GetType());

			return TypeCode == ObjectSerializer.TYPE_ENUM || TypeCode == ObjectSerializer.TYPE_OBJECT;
		}

		internal async Task<ICursor<T>> TryGetObjectIdCursorLocked<T>(FilterFieldValue FilterFieldValue,
			IObjectSerializer Serializer)
		{
			object Value = FilterFieldValue.Value;
			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			bool IsObjectId;

			if (Value is Guid Guid)
				IsObjectId = PrimaryKey.Set(Guid);
			else if (Value is string s)
				IsObjectId = PrimaryKey.Set(s);
			else if (Value is CaseInsensitiveString cis)
				IsObjectId = PrimaryKey.Set(cis.Value);
			else if (Value is byte[] ba)
				IsObjectId = PrimaryKey.Set(ba);
			else
				IsObjectId = false;

			if (!IsObjectId)
			{
				// No object can have such an Object ID. Other conditions than equality have to be tested on each object.

				if (FilterFieldValue is FilterFieldEqualTo)
					return new Searching.EmptyCursor<T>();
				else
					return null;
			}

			if (FilterFieldValue is FilterFieldEqualTo)
			{
				try
				{
					T Obj = (T)await this.LoadObjectLocked(PrimaryKey, Serializer);

					return new Searching.ObjectIdCursor<T>(
						new Searching.SingletonCursor<T>(Obj, Serializer, PrimaryKey),
						FilterFieldValue.FieldName);
				}
				catch (TimeoutException)
				{
					throw;  // The object exists, but an object it refers to cannot be loaded now.
				}
				catch (Exception)
				{
					return new Searching.EmptyCursor<T>();
				}
			}
			else if (FilterFieldValue is FilterFieldGreaterThan)
			{
				if (PrimaryKey.Empty || PrimaryKey.Increment()) // All Object IDs come after the empty GUID.
				{
					return new Searching.ObjectIdCursor<T>(this, await this.GetTypedEnumeratorAsyncLocked<T>(),
						FilterFieldValue.FieldName, PrimaryKey, null);
				}
			}
			else if (FilterFieldValue is FilterFieldGreaterOrEqualTo)
			{
				return new Searching.ObjectIdCursor<T>(this, await this.GetTypedEnumeratorAsyncLocked<T>(),
					FilterFieldValue.FieldName, PrimaryKey, null);
			}
			else if (FilterFieldValue is FilterFieldLesserThan)
			{
				if (PrimaryKey.Empty)
					return new Searching.EmptyCursor<T>();

				return new Searching.ReversedCursor<T>(
					new Searching.ObjectIdCursor<T>(this, await this.GetTypedEnumeratorAsyncLocked<T>(),
					FilterFieldValue.FieldName, null, PrimaryKey));
			}
			else if (FilterFieldValue is FilterFieldLesserOrEqualTo)
			{
				if (PrimaryKey.Empty)
					return new Searching.EmptyCursor<T>();

				if (PrimaryKey.Increment())
				{
					return new Searching.ReversedCursor<T>(
						new Searching.ObjectIdCursor<T>(this, await this.GetTypedEnumeratorAsyncLocked<T>(),
						FilterFieldValue.FieldName, null, PrimaryKey));
				}
			}

			return null;
		}

		private bool GeneratesFullFileScan(Filter Filter)
		{
			if (Filter is FilterChildren FilterChildren)
			{
				Filter[] ChildFilters = FilterChildren.ChildFilters;

				if (Filter is FilterAnd)
				{
					ChunkedList<string> Properties = null;
					ChunkedList<KeyValuePair<Searching.FilterFieldLikeRegEx, string>> RegExFields = null;

					foreach (Filter ChildFilter in ChildFilters)
					{
						if (ChildFilter is FilterFieldValue FilterFieldValue)
						{
							if (!(FilterFieldValue is FilterFieldNotEqualTo))
							{
								if (Properties is null)
									Properties = new ChunkedList<string>();

								Properties.Add(FilterFieldValue.FieldName);
							}
						}
						else if (ChildFilter is FilterFieldLikeRegEx FilterFieldLikeRegEx)
						{
							Searching.FilterFieldLikeRegEx FilterFieldLikeRegEx2 = (Searching.FilterFieldLikeRegEx)this.ConvertFilter(ChildFilter);
							string ConstantPrefix = FilterFieldLikeRegEx.GetRegExConstantPrefix(FilterFieldLikeRegEx.RegularExpression, FilterFieldLikeRegEx2.Regex);

							if (RegExFields is null)
								RegExFields = new ChunkedList<KeyValuePair<Searching.FilterFieldLikeRegEx, string>>();

							RegExFields.Add(new KeyValuePair<Searching.FilterFieldLikeRegEx, string>(FilterFieldLikeRegEx2, ConstantPrefix));

							if (!string.IsNullOrEmpty(ConstantPrefix))
							{
								if (Properties is null)
									Properties = new ChunkedList<string>();

								Properties.Add(FilterFieldLikeRegEx2.FieldName);
							}
						}
					}

					IndexBTreeFile Index = Properties is null ? null : this.FindBestIndex(out int _, 1, Properties.Count, Properties.ToArray());
					return !(Index is null);
				}
				else if (Filter is FilterOr)
				{
					foreach (Filter F in ChildFilters)
					{
						if (this.GeneratesFullFileScan(F))
							return true;
					}

					return false;
				}
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterChild FilterChild)
			{
				if (Filter is FilterNot)
				{
					Filter NegatedFilter = FilterChild.ChildFilter.Negate();

					if (NegatedFilter is FilterNot)
						return true;
					else
						return this.GeneratesFullFileScan(NegatedFilter);
				}
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterFieldValue FilterFieldValue)
			{
				IndexBTreeFile Index = this.FindBestIndex(FilterFieldValue.FieldName);

				if (Index is null)
					return true;

				if (Filter is FilterFieldEqualTo ||
					Filter is FilterFieldGreaterOrEqualTo ||
					Filter is FilterFieldLesserOrEqualTo ||
					Filter is FilterFieldGreaterThan ||
					Filter is FilterFieldLesserThan)
				{
					return false;
				}
				else if (Filter is FilterFieldNotEqualTo)
					return true;
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterFieldLikeRegEx FilterFieldLikeRegEx)
			{
				Searching.FilterFieldLikeRegEx FilterFieldLikeRegEx2 = (Searching.FilterFieldLikeRegEx)this.ConvertFilter(Filter);
				IndexBTreeFile Index = this.FindBestIndex(FilterFieldLikeRegEx.FieldName);

				string ConstantPrefix = Index is null ? string.Empty :
					FilterFieldLikeRegEx.GetRegExConstantPrefix(FilterFieldLikeRegEx.RegularExpression, FilterFieldLikeRegEx2.Regex);

				if (string.IsNullOrEmpty(ConstantPrefix))
					return true;
				else
					return false;
			}
			else if (Filter is ICustomFilter)
				return true;
			else
				throw this.UnknownFilterType(Filter);
		}

		private Searching.IApplicableFilter ConvertFilter(Filter Filter)
		{
			if (Filter is null)
				return null;

			if (!(Filter.Tag is null) && Filter.Tag is Searching.IApplicableFilter Result)
				return Result;

			if (Filter is FilterFieldValue FilterFieldValue)
			{
				object Value = FilterFieldValue.Value;

				if (Filter is FilterFieldEqualTo)
					Result = new Searching.FilterFieldEqualTo(FilterFieldValue.FieldName, Value);
				else if (Filter is FilterFieldNotEqualTo)
					Result = new Searching.FilterFieldNotEqualTo(FilterFieldValue.FieldName, Value);
				else if (Filter is FilterFieldGreaterThan)
					Result = new Searching.FilterFieldGreaterThan(FilterFieldValue.FieldName, Value);
				else if (Filter is FilterFieldGreaterOrEqualTo)
					Result = new Searching.FilterFieldGreaterOrEqualTo(FilterFieldValue.FieldName, Value);
				else if (Filter is FilterFieldLesserThan)
					Result = new Searching.FilterFieldLesserThan(FilterFieldValue.FieldName, Value);
				else if (Filter is FilterFieldLesserOrEqualTo)
					Result = new Searching.FilterFieldLesserOrEqualTo(FilterFieldValue.FieldName, Value);
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterFieldLikeRegEx FilterFieldLikeRegEx)
				Result = new Searching.FilterFieldLikeRegEx(FilterFieldLikeRegEx.FieldName, FilterFieldLikeRegEx.RegularExpression);
			else if (Filter is FilterChildren FilterChildren)
			{
				Filter[] ChildFilters = FilterChildren.ChildFilters;
				int i, c = ChildFilters.Length;
				Searching.IApplicableFilter[] ApplicableFilters = new Searching.IApplicableFilter[c];
				Filter[] ConvertedChildFilters = new Filter[c];

				for (i = 0; i < c; i++)
				{
					ApplicableFilters[i] = this.ConvertFilter(ChildFilters[i]);
					ConvertedChildFilters[i] = (Filter)ApplicableFilters[i];
				}

				if (Filter is FilterAnd)
					Result = new Searching.FilterAnd(ApplicableFilters, ConvertedChildFilters);
				else if (Filter is FilterOr)
					Result = new Searching.FilterOr(ApplicableFilters, ConvertedChildFilters);
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is FilterChild FilterChild)
			{
				if (Filter is FilterNot)
					Result = new Searching.FilterNot(this.ConvertFilter(FilterChild.ChildFilter));
				else
					throw this.UnknownFilterType(Filter);
			}
			else if (Filter is ICustomFilter CustomFilter)
				return new Searching.FilterCustom(CustomFilter);
			else
				throw this.UnknownFilterType(Filter);

			Filter.Tag = Result;

			return Result;
		}

		private Exception UnknownFilterType(Filter Filter)
		{
			return new NotSupportedException("Filters of type " + Filter.GetType().FullName + " not supported.");
		}

		#endregion

		#region Finding and Deleting

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="Serializer">Object serializer.</param>
		/// <param name="Lazy">If operation can be performed at next opportune time.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// <param name="Callback">Method to call when operation completed.</param>
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<IEnumerable<T>> FindDelete<T>(int Offset, int MaxCount, Filter Filter, ObjectSerializer Serializer, bool Lazy, string[] SortOrder, ObjectsCallback Callback)
			where T : class
		{
			await this.CheckIndicesInitialized<T>();

			if (Lazy && !await this.TryBeginWrite(0))
			{
				this.QueueForSave(new FindDeleteLazyRec()
				{
					T = typeof(T),
					Offset = Offset,
					MaxCount = MaxCount,
					Filter = Filter,
					Serializer = Serializer,
					SortOrder = SortOrder
				}, Serializer, Callback, WriteOp.FindDelete);

				return null;
			}

			IEnumerable<T> Objects = await ReferenceLocks.Write(this, Lazy,
				() => this.FindDeleteLocked<T>(Offset, MaxCount, Filter, Serializer, SortOrder));

			if (!(Callback is null))
				Callback(Objects);

			return Objects;
		}

		private class FindDeleteLazyRec
		{
			public Type T;
			public int Offset;
			public int MaxCount;
			public Filter Filter;
			public ObjectSerializer Serializer;
			public string[] SortOrder;
		}

		private async Task<IEnumerable<T>> FindDeleteLocked<T>(int Offset, int MaxCount, Filter Filter, ObjectSerializer Serializer, params string[] SortOrder)
			where T : class
		{
			ICursor<T> ResultSet = await this.FindLocked<T>(Offset, MaxCount, Filter, SortOrder);
			IEnumerable<T> Result = await FilesProvider.LoadAllLocked(ResultSet);

			foreach (T Object in Result)
				await this.DeleteObjectLocked(Object, Serializer);

			return Result;
		}

		/// <summary>
		/// Finds objects in a given collection.
		/// </summary>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="Lazy">If operation can be performed at next opportune time.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// <param name="Callback">Method to call when operation completed.</param>
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<IEnumerable<object>> FindDelete(int Offset, int MaxCount, Filter Filter, bool Lazy, string[] SortOrder, ObjectsCallback Callback)
		{
			await this.CheckIndicesInitialized<object>();

			if (Lazy && !await this.TryBeginWrite(0))
			{
				this.QueueForSave(new FindDeleteLazyRec()
				{
					T = typeof(object),
					Offset = Offset,
					MaxCount = MaxCount,
					Filter = Filter,
					Serializer = null,
					SortOrder = SortOrder
				}, null, Callback, WriteOp.FindDelete);

				return null;
			}

			IEnumerable<object> Objects = await ReferenceLocks.Write(this, Lazy,
				() => this.FindDeleteLocked(Offset, MaxCount, Filter, SortOrder));

			if (!(Callback is null))
				Callback(Objects);

			return Objects;
		}

		private async Task<IEnumerable<object>> FindDeleteLocked(int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
		{
			ICursor<object> ResultSet = await this.FindLocked<object>(Offset, MaxCount, Filter, SortOrder);
			IEnumerable<object> Result = await FilesProvider.LoadAllLocked(ResultSet);
			ObjectSerializer Serializer = null;
			Type LastType = null;
			Type Type;

			foreach (object Object in Result)
			{
				Type = Object.GetType();

				if (Serializer is null || Type != LastType)
				{
					Serializer = await this.provider.GetObjectSerializerEx(Type);
					LastType = Type;
				}

				await this.DeleteObjectLocked(Object, Serializer);
			}

			return Result;
		}

		private async Task<IEnumerable<object>> FindDeleteLocked(Type T, int Offset, int MaxCount, Filter Filter, ObjectSerializer Serializer, params string[] SortOrder)
		{
			TypeInfo TI = T.GetTypeInfo();
			FilterCustom<object> TypeFilter = new FilterCustom<object>(o => TI.IsAssignableFrom(o.GetType().GetTypeInfo()));

			if (Filter is null)
				Filter = TypeFilter;
			else
				Filter = new FilterAnd(Filter, TypeFilter);

			ICursor<object> ResultSet = await this.FindLocked<object>(Offset, MaxCount, Filter, SortOrder);
			IEnumerable<object> Result = await FilesProvider.LoadAllLocked(ResultSet);

			foreach (object Object in Result)
				await this.DeleteObjectLocked(Object, Serializer);

			return Result;
		}

		#endregion

		#region Encryption & Description

		/// <summary>
		/// Encrypts field data.
		/// </summary>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Property">Name of property.</param>
		/// <param name="ObjectId">Object ID of object with encrypted data.</param>
		/// <param name="MinLength">Minimum length of the property, in bytes, before 
		/// encryption. If the clear text property is shorter than this, random bytes 
		/// will be appended to pad the property to this length, before encryption.</param>
		/// <returns>Encrypted field data.</returns>
		internal byte[] Encrypt(byte[] Data, string Property, Guid ObjectId, int MinLength)
		{
			return this.Encrypt(Data, 0, Data?.Length ?? 0, Property, ObjectId, MinLength);
		}

		/// <summary>
		/// Encrypts field data.
		/// </summary>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Offset">Offset into <paramref name="Data"/> where data begins.</param>
		/// <param name="Count">Number of bytes to encrypt.</param>
		/// <param name="Property">Name of property.</param>
		/// <param name="ObjectId">Object ID of object with encrypted data.</param>
		/// <param name="MinLength">Minimum length of the property, in bytes, before 
		/// encryption. If the clear text property is shorter than this, random bytes 
		/// will be appended to pad the property to this length, before encryption.</param>
		/// <returns>Encrypted field data.</returns>
		internal byte[] Encrypt(byte[] Data, int Offset, int Count, string Property,
			Guid ObjectId, int MinLength)
		{
			this.GetFieldKeys(Property, ObjectId, out byte[] Key, out byte[] IV);

			if (Data is null)
				Data = Array.Empty<byte>();

			int i = Count;
			int c = i;

			do
			{
				c++;
				i >>= 7;
			}
			while (i > 0);

			if (c < MinLength)
				c = MinLength;

			i = c & 15;
			if (i > 0)
				c += 16 - i;

			byte[] Bin = new byte[c];
			int Pos = 0;
			byte b;

			i = Count;
			do
			{
				b = (byte)(i & 127);
				i >>= 7;
				if (i > 0)
					b |= 0x80;

				Bin[Pos++] = b;
			}
			while (i > 0);

			if (Count > 0)
			{
				Buffer.BlockCopy(Data, Offset, Bin, Pos, Count);
				Pos += Count;
			}

			if (Pos < c)
				FilesProvider.GetRandomBytes(Bin, Pos, c - Pos);

			using (ICryptoTransform Aes = this.aes.CreateEncryptor(Key, IV))
			{
				Bin = Aes.TransformFinalBlock(Bin, 0, c);
			}

			return Bin;
		}

		/// <summary>
		/// Decrypts field data.
		/// </summary>
		/// <param name="Data">Data to decrypt.</param>
		/// <param name="Property">Name of property.</param>
		/// <param name="ObjectId">Object ID of object with encrypted data.</param>
		/// <returns>Decrypted field data.</returns>
		internal byte[] Decrypt(byte[] Data, string Property, Guid ObjectId)
		{
			return this.Decrypt(Data, 0, Data?.Length ?? 0, Property, ObjectId);
		}

		/// <summary>
		/// Decrypts field data.
		/// </summary>
		/// <param name="Data">Data to decrypt.</param>
		/// <param name="Offset">Offset into <paramref name="Data"/> where data begins.</param>
		/// <param name="Count">Number of bytes to encrypt.</param>
		/// <param name="Property">Name of property.</param>
		/// <param name="ObjectId">Object ID of object with encrypted data.</param>
		/// <returns>Decrypted field data.</returns>
		internal byte[] Decrypt(byte[] Data, int Offset, int Count, string Property, Guid ObjectId)
		{
			this.GetFieldKeys(Property, ObjectId, out byte[] Key, out byte[] IV);

			byte[] Bin;

			using (ICryptoTransform Aes = this.aes.CreateDecryptor(Key, IV))
			{
				Bin = Aes.TransformFinalBlock(Data, Offset, Count);
			}

			int Pos = 0;
			int c = 0;
			int Shift = 0;
			byte b;

			do
			{
				b = Bin[Pos++];
				c |= (b & 0x7f) << Shift;
				Shift += 7;
			}
			while (b >= 0x80);

			byte[] Result = new byte[c];
			Buffer.BlockCopy(Bin, Pos, Result, 0, c);

			return Result;
		}

		private void GetFieldKeys(string Property, Guid ObjectId, out byte[] Key, out byte[] IV)
		{
			byte[] B;
			int i, c;

			using (SHA256 Sha256 = SHA256.Create())
			{
				Key = Sha256.ComputeHash(ObjectId.ToByteArray());
				IV = Sha256.ComputeHash(Encoding.UTF8.GetBytes(Property));

				if (this.aesKey.Length == (c = Key.Length))
					B = this.aesKey;
				else
					B = Sha256.ComputeHash(this.aesKey);

				for (i = 0; i < c; i++)
					Key[i] ^= B[i];

				if (this.ivSeedLen == c)
					B = this.ivSeed;
				else
					B = Sha256.ComputeHash(this.ivSeed);

				for (i = 0; i < c; i++)
					IV[i] ^= B[i];

				c >>= 1;

				for (i = 0; i < c; i++)
					IV[i] ^= IV[i + 16];

				Array.Resize(ref IV, 16);
			}
		}

		#endregion
	}
}
