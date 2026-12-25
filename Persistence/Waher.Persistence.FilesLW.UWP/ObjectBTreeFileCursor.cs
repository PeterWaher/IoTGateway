using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Waher.Persistence.Exceptions;
using Waher.Persistence.Files.Storage;
using Waher.Persistence.Files.Storage.PrimaryKeys;
using Waher.Persistence.Serialization;
using Waher.Runtime.Inventory;

namespace Waher.Persistence.Files
{
	/// <summary>
	/// Enumerates object in a <see cref="ObjectBTreeFile"/> in GUID order. You can use the enumerator to enumerate objects
	/// forwards and backwards, as well as skip a given number of objects.
	/// </summary>
	public class ObjectBTreeFileCursor<T> : ICursor<T>, IDisposable
	{
		private ObjectBTreeFile file;
		private BlockHeader currentHeader;
		private BinaryDeserializer currentReader;
		private IObjectSerializer defaultSerializer;
		private ObjectSerializer defaultSerializerEx;
		private IObjectSerializer currentSerializer;
		private BlockInfo startingPoint;
		private IRecordHandler recordHandler;
		private IPrimaryKey currentPrimaryKey;
		private string objectIdMemberName;
		private int fieldCount;
		private T current;
		private ulong? currentRank;
		private byte[] currentBlock;
		private ulong blockUpdateCounter;
		private uint currentBlockIndex;
		private int currentObjPos;
		private bool hasCurrent;
		private bool currentTypeCompatible;
		private bool isGetPayloadSizeAsync;
		internal bool readLock = false;

		internal static Task<ObjectBTreeFileCursor<T>> CreateLocked(ObjectBTreeFile File, IRecordHandler RecordHandler)
		{
			return CreateLocked(File, RecordHandler, null);
		}

		internal static async Task<ObjectBTreeFileCursor<T>> CreateLocked(ObjectBTreeFile File, IRecordHandler RecordHandler, IObjectSerializer DefaultSerializer)
		{
			ObjectBTreeFileCursor<T> Result = new ObjectBTreeFileCursor<T>()
			{
				file = File,
				currentBlockIndex = 0,
				currentBlock = null,
				currentReader = null,
				currentHeader = null,
				blockUpdateCounter = File.BlockUpdateCounter,
				recordHandler = RecordHandler,
				isGetPayloadSizeAsync = RecordHandler.IsGetPayloadSizeAsync,
				startingPoint = null,
				defaultSerializer = DefaultSerializer,
				objectIdMemberName = null,
				fieldCount = 0
			};

			Result.Reset();

			if (Result.defaultSerializer is null && typeof(T) != typeof(object))
				Result.defaultSerializer = await File.Provider.GetObjectSerializer(typeof(T));

			Result.defaultSerializerEx = Result.defaultSerializer as ObjectSerializer;

			if (!(Result.defaultSerializerEx is null) && Result.defaultSerializerEx.HasObjectIdField)
			{
				Result.objectIdMemberName = Result.defaultSerializerEx.ObjectIdMemberName;
				Result.fieldCount = 1;
			}

			return Result;
		}

		internal void SetStartingPoint(BlockInfo StartingPoint)
		{
			this.startingPoint = StartingPoint;
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		public void Dispose()
		{
			if (this.readLock)
			{
				Task _ = this.file.EndRead();
				this.readLock = false;
			}
		}

		/// <summary>
		/// Gets the element in the collection at the current position of the enumerator.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		public T Current
		{
			get
			{
				if (this.hasCurrent)
					return this.current;
				else
					throw new InvalidOperationException("Enumeration not started. Call MoveNext() first.");
			}
		}

		/// <summary>
		/// If the curent object is type compatible with <typeparamref name="T"/> or not. If not compatible, <see cref="Current"/> 
		/// will be null, even if there exists an object at the current position.
		/// </summary>
		public bool CurrentTypeCompatible
		{
			get
			{
				if (this.hasCurrent)
					return this.currentTypeCompatible;
				else
					throw new InvalidOperationException("Enumeration not started. Call MoveNext() first.");
			}
		}

		/// <summary>
		/// Serializer used to deserialize <see cref="Current"/>.
		/// </summary>
		public IObjectSerializer CurrentSerializer
		{
			get
			{
				if (this.hasCurrent)
					return this.currentSerializer;
				else
					throw new InvalidOperationException("Enumeration not started. Call MoveNext() first.");
			}
		}

		/// <summary>
		/// Gets the Primary Key of the current object.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		public IPrimaryKey CurrentPrimaryKey
		{
			get
			{
				if (this.hasCurrent)
					return this.currentPrimaryKey;
				else
					throw new InvalidOperationException("Enumeration not started. Call MoveNext() first.");
			}
		}

		/// <summary>
		/// Gets the rank of the current object.
		/// </summary>
		public async Task<ulong> GetCurrentRankLocked()
		{
			if (!this.hasCurrent)
			{
				if (!(this.startingPoint is null))
				{
					this.GoToStartingPoint(this.startingPoint);
					this.hasCurrent = true;
				}
				else
					await this.GoToFirstLocked();
			}

			if (this.hasCurrent)
			{
				if (!this.currentRank.HasValue)
				{
					if (this.blockUpdateCounter != this.file.BlockUpdateCounter)
						throw new InvalidOperationException("Contents of file has been changed.");

					this.currentRank = await this.file.GetRankLocked(this.currentPrimaryKey);
				}

				return this.currentRank.Value;
			}
			else
				throw new InvalidOperationException("Enumeration not started. Call MoveNext() first.");
		}

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// Note: Enumerator only works if object is locked.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		Task<bool> IAsyncEnumerator.MoveNextAsync() => this.MoveNextAsyncLocked();

		/// <summary>
		/// Gets the element in the collection at the current position of the enumerator.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		object IEnumerator.Current => this.Current;

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// Note: Enumerator only works if object is locked.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public bool MoveNext() => this.MoveNextAsyncLocked().Result;

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public async Task<bool> MoveNextAsyncLocked()
		{
			if (this.blockUpdateCounter != this.file.BlockUpdateCounter)
				throw new InvalidOperationException("Contents of file has been changed.");

			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			uint BlockLink;
			int Pos;

			if (!this.hasCurrent)
			{
				if (!(this.startingPoint is null))
				{
					this.GoToStartingPoint(this.startingPoint);
					this.hasCurrent = true;

					if (this.currentRank.HasValue)
						this.currentRank++;

					if (this.currentReader.BytesLeft >= 4)
					{
						this.currentReader.SkipBlockLink(); // Must skip first left branch

						Pos = this.currentReader.Position;
						this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
						if (!PrimaryKey.Empty)
						{
							await this.LoadObjectLocked(PrimaryKey, Pos);
							return true;
						}

						Pos = this.currentReader.Position;
						this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
						if (!PrimaryKey.Empty)
						{
							await this.LoadObjectLocked(PrimaryKey, Pos);
							return true;
						}
					}
				}
				else
					return await this.GoToFirstLocked();
			}
			else
			{
				if (this.currentRank.HasValue)
					this.currentRank++;

				if (this.currentReader.BytesLeft >= 4)
				{
					BlockLink = this.currentReader.ReadBlockLink();
					if (BlockLink != 0)
						return await this.GoToFirstLocked(BlockLink, PrimaryKey);

					Pos = this.currentReader.Position;
					this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
					if (!PrimaryKey.Empty)
					{
						await this.LoadObjectLocked(PrimaryKey, Pos);
						return true;
					}
				}
			}

			BlockLink = this.currentHeader.LastBlockIndex;
			if (BlockLink != 0)
				return await this.GoToFirstLocked(BlockLink, PrimaryKey);

			do
			{
				BlockLink = this.currentHeader.ParentBlockIndex;
				if (BlockLink == 0 && this.currentBlockIndex == 0)
				{
					this.Reset();
					return false;
				}

				this.currentBlock = await this.LoadBlockLocked(BlockLink);
				this.currentReader.Restart(this.currentBlock, 0);

				BlockHeader ParentHeader = new BlockHeader(this.currentReader);

				if (ParentHeader.LastBlockIndex == this.currentBlockIndex)
				{
					this.currentBlockIndex = BlockLink;
					this.currentHeader = ParentHeader;
				}
				else
				{
					uint BlockLink2;
					int Len = 0;
					bool IsEmpty;

					do
					{
						this.currentReader.Position += Len;

						BlockLink2 = this.currentReader.ReadBlockLink();
						Pos = this.currentReader.Position;

						this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
						if (IsEmpty = PrimaryKey.Empty)
							break;

						Len = this.isGetPayloadSizeAsync 
							? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
							: this.recordHandler.GetPayloadSize(this.currentReader);
					}
					while (BlockLink2 != this.currentBlockIndex && this.currentReader.BytesLeft >= 4);

					if (IsEmpty || BlockLink2 != this.currentBlockIndex)
					{
						this.Reset();
						return false;
					}

					this.currentBlockIndex = BlockLink;
					this.currentHeader = ParentHeader;

					await this.LoadObjectLocked(PrimaryKey, Pos);
					return true;
				}
			}
			while (PrimaryKey.Empty);

			this.Reset();
			return false;
		}

		private void GoToStartingPoint(BlockInfo StartingPoint)
		{
			this.currentBlockIndex = StartingPoint.BlockIndex;
			this.currentBlock = StartingPoint.Block;
			this.currentHeader = StartingPoint.Header;
			this.currentObjPos = StartingPoint.InternalPosition;

			if (this.currentReader is null)
				this.currentReader = new BinaryDeserializer(this.file.CollectionName, this.file.Encoding, this.currentBlock, this.file.BlockLimit, StartingPoint.InternalPosition);
			else
				this.currentReader.Restart(this.currentBlock, StartingPoint.InternalPosition);
		}

		/// <summary>
		/// Goes to the first object.
		/// </summary>
		/// <returns>If a first object was found.</returns>
		internal Task<bool> GoToFirstLocked()
		{
			this.currentRank = 0;
			return this.GoToFirstLocked(0, this.recordHandler.CreateKey());
		}

		private async Task<bool> GoToFirstLocked(uint StartBlock, IPrimaryKey PrimaryKey)
		{
			uint BlockLink;
			int Pos;
			bool IsEmpty;

			BlockLink = StartBlock;

			do
			{
				this.currentBlockIndex = BlockLink;
				this.currentBlock = await this.LoadBlockLocked(this.currentBlockIndex);

				if (this.currentReader is null)
					this.currentReader = new BinaryDeserializer(this.file.CollectionName, this.file.Encoding, this.currentBlock, this.file.BlockLimit);
				else
					this.currentReader.Restart(this.currentBlock, 0);

				this.currentHeader = new BlockHeader(this.currentReader);

				BlockLink = this.currentReader.ReadBlockLink();
				Pos = this.currentReader.Position;
				this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);

				if (IsEmpty = PrimaryKey.Empty)
					BlockLink = this.currentHeader.LastBlockIndex;
			}
			while (BlockLink != 0);

			if (IsEmpty)
			{
				while (this.currentBlockIndex != 0 && IsEmpty)
				{
					uint ChildLink = this.currentBlockIndex;
					int Len;

					this.currentBlockIndex = this.currentHeader.ParentBlockIndex;
					this.currentBlock = await this.LoadBlockLocked(this.currentBlockIndex);
					this.currentReader.Restart(this.currentBlock, 0);
					this.currentHeader = new BlockHeader(this.currentReader);

					if (this.currentHeader.LastBlockIndex != ChildLink)
					{
						do
						{
							BlockLink = this.currentReader.ReadBlockLink();
							Pos = this.currentReader.Position;

							this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
							if (IsEmpty = PrimaryKey.Empty)
								break;

							if (BlockLink == ChildLink)
								break;

							Len = this.isGetPayloadSizeAsync
								? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
								: this.recordHandler.GetPayloadSize(this.currentReader);

							this.currentReader.Position += Len;
						}
						while (this.currentReader.BytesLeft >= 4);
					}
				}

				if (IsEmpty)
				{
					this.Reset();
					return false;
				}
			}

			await this.LoadObjectLocked(PrimaryKey, Pos);
			return true;
		}

		/// <summary>
		/// Advances the enumerator to the previous element of the collection.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the previous element; false if
		/// the enumerator has passed the beginning of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public async Task<bool> MovePreviousAsyncLocked()
		{
			if (this.blockUpdateCounter != this.file.BlockUpdateCounter)
				throw new InvalidOperationException("Contents of file has been changed.");

			if (!this.hasCurrent)
			{
				if (!(this.startingPoint is null))
				{
					this.GoToStartingPoint(this.startingPoint);
					this.hasCurrent = true;
					return await this.MovePreviousAsyncLocked();
				}
				else
					return await this.GoToLastLocked();
			}

			if (this.currentRank.HasValue)
				this.currentRank--;

			IPrimaryKey PrimaryKey = this.recordHandler.CreateKey();
			IPrimaryKey LastPrimaryKey = null;
			uint BlockLink;
			uint ParentBlockLink;
			int LastPos;
			int Pos;
			int Len;
			bool IsEmpty;

			this.currentReader.Position = ObjectBTreeFile.BlockHeaderSize;

			if (this.currentObjPos > ObjectBTreeFile.BlockHeaderSize)
			{
				do
				{
					this.currentReader.SkipBlockLink();
					Pos = this.currentReader.Position;

					this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
						: this.recordHandler.GetPayloadSize(this.currentReader);

					this.currentReader.Position += Len;
				}
				while (this.currentReader.Position < this.currentObjPos);

				// A starting point can be at the end of a block, with no room for another block link.
				BlockLink = this.currentReader.BytesLeft >= 4 ? this.currentReader.ReadBlockLink() : 0;

				if (BlockLink == 0)
				{
					await this.LoadObjectLocked(PrimaryKey, Pos);
					return true;
				}
				else
					return await this.GoToLastLocked(BlockLink, PrimaryKey);
			}
			else
			{
				BlockLink = this.currentReader.ReadBlockLink();
				if (BlockLink != 0)
					return await this.GoToLastLocked(BlockLink, PrimaryKey);
			}

			while (this.currentBlockIndex != 0)
			{
				ParentBlockLink = this.currentHeader.ParentBlockIndex;
				this.currentBlock = await this.LoadBlockLocked(ParentBlockLink);
				this.currentReader.Restart(this.currentBlock, 0);
				this.currentHeader = new BlockHeader(this.currentReader);

				if (this.currentHeader.BytesUsed == 0)
					this.currentBlockIndex = ParentBlockLink;
				else if (this.currentHeader.LastBlockIndex == this.currentBlockIndex)
				{
					LastPos = this.currentReader.Position;
					LastPrimaryKey?.Clear();
					do
					{
						this.currentReader.SkipBlockLink();
						Pos = this.currentReader.Position;

						this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
						if (PrimaryKey.Empty)
							break;

						LastPos = Pos;

						if (LastPrimaryKey is null)
							LastPrimaryKey = PrimaryKey.Clone();
						else
							LastPrimaryKey.Set(PrimaryKey);

						Len = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
							: this.recordHandler.GetPayloadSize(this.currentReader);

						this.currentReader.Position += Len;
					}
					while (this.currentReader.BytesLeft >= 4);

					this.currentBlockIndex = ParentBlockLink;
					await this.LoadObjectLocked(LastPrimaryKey, LastPos);
					return true;
				}
				else
				{
					LastPos = 0;
					LastPrimaryKey?.Clear();
					do
					{
						BlockLink = this.currentReader.ReadBlockLink();
						Pos = this.currentReader.Position;

						this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
						if (IsEmpty = PrimaryKey.Empty)
							break;

						if (BlockLink == this.currentBlockIndex)
							break;

						LastPos = Pos;

						if (LastPrimaryKey is null)
							LastPrimaryKey = PrimaryKey.Clone();
						else
							LastPrimaryKey.Set(PrimaryKey);

						Len = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
							: this.recordHandler.GetPayloadSize(this.currentReader);

						this.currentReader.Position += Len;
					}
					while (this.currentReader.BytesLeft >= 4);

					if (IsEmpty || BlockLink != this.currentBlockIndex)
					{
						this.Reset();
						return false;
					}

					this.currentBlockIndex = ParentBlockLink;

					if (LastPos != 0)
					{
						await this.LoadObjectLocked(LastPrimaryKey, LastPos);
						return true;
					}
				}
			}

			this.Reset();
			return false;
		}

		/// <summary>
		/// Goes to the last object.
		/// </summary>
		/// <returns>If a last object was found.</returns>
		internal Task<bool> GoToLastLocked()
		{
			this.currentRank = null;
			return this.GoToLastLocked(0, this.recordHandler.CreateKey());
		}

		private async Task<bool> GoToLastLocked(uint StartBlock, IPrimaryKey PrimaryKey)
		{
			uint BlockLink;
			int Len;
			int Pos;
			int LastPos;
			bool IsEmpty;

			BlockLink = StartBlock;

			do
			{
				this.currentBlockIndex = BlockLink;
				this.currentBlock = await this.LoadBlockLocked(this.currentBlockIndex);

				if (this.currentReader is null)
					this.currentReader = new BinaryDeserializer(this.file.CollectionName, this.file.Encoding, this.currentBlock, this.file.BlockLimit);
				else
					this.currentReader.Restart(this.currentBlock, 0);

				this.currentHeader = new BlockHeader(this.currentReader);

				BlockLink = this.currentHeader.LastBlockIndex;
			}
			while (BlockLink != 0);

			LastPos = this.currentReader.Position;
			do
			{
				Pos = this.currentReader.Position;

				this.currentReader.SkipBlockLink();
				this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				LastPos = Pos;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
					: this.recordHandler.GetPayloadSize(this.currentReader);

				this.currentReader.Position += Len;
			}
			while (this.currentReader.BytesLeft >= 4);

			this.currentReader.Position = LastPos;
			this.currentReader.SkipBlockLink();
			this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);

			if (IsEmpty = PrimaryKey.Empty)
			{
				while (IsEmpty && this.currentBlockIndex != 0)
				{
					this.currentBlockIndex = this.currentHeader.ParentBlockIndex;
					this.currentBlock = await this.LoadBlockLocked(this.currentBlockIndex);
					this.currentReader.Restart(this.currentBlock, 0);
					this.currentHeader = new BlockHeader(this.currentReader);

					LastPos = this.currentReader.Position;
					do
					{
						Pos = this.currentReader.Position;

						this.currentReader.SkipBlockLink();
						this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
						if (PrimaryKey.Empty)
							break;

						LastPos = Pos;

						Len = this.isGetPayloadSizeAsync
							? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
							: this.recordHandler.GetPayloadSize(this.currentReader);

						this.currentReader.Position += Len;
					}
					while (this.currentReader.BytesLeft >= 4);

					this.currentReader.Position = LastPos;
					this.currentReader.SkipBlockLink();
					this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey);
					IsEmpty = PrimaryKey.Empty;
				}

				if (IsEmpty)
				{
					this.Reset();
					return false;
				}
			}

			await this.LoadObjectLocked(PrimaryKey, LastPos + 4);
			return true;
		}

		private async Task LoadObjectLocked(IPrimaryKey PrimaryKey, int Start)
		{
			this.currentSerializer = this.defaultSerializer;

			this.currentReader.Position = Start;
			this.currentObjPos = Start - 4;
			this.recordHandler.SkipKey(this.currentReader);

			BinaryDeserializer Reader = this.currentReader;
			KeyValuePair<int, bool> P = this.isGetPayloadSizeAsync
				? await this.recordHandler.GetPayloadSizeExAsync(Reader)
				: this.recordHandler.GetPayloadSizeEx(Reader);
			int Len = P.Key;
			bool IsBlob = P.Value;
			int PosBak = this.currentReader.Position;

			if (Len == 0)
				this.current = default;
			else
			{
				try
				{
					if (IsBlob)
					{
						this.currentReader.SkipUInt32();

						if (this.blockUpdateCounter != this.file.BlockUpdateCounter)
							throw new InvalidOperationException("Contents of file has been changed.");

						Reader = await this.file.LoadBlobLocked(this.currentBlock, Start, null, null);

						Start = 0;
					}

					if (this.currentSerializer is null)
					{
						ulong TypeCode = Reader.ReadVariableLengthUInt64();
						string TypeName;

						if (TypeCode == 0)
							TypeName = string.Empty;
						else
							TypeName = await this.file.Provider.GetFieldName(this.currentReader.CollectionName, TypeCode);

						if (string.IsNullOrEmpty(TypeName))
							this.currentSerializer = this.file.GenericObjectSerializer;
						else
						{
							Type T = Types.GetType(TypeName);
							if (!(T is null))
								this.currentSerializer = await this.file.Provider.GetObjectSerializer(T);
							else
								this.currentSerializer = this.file.GenericObjectSerializer;
						}
					}

					Reader.Position = Start;
					if (await this.currentSerializer.Deserialize(Reader, ObjectSerializer.TYPE_OBJECT, false) is T Item)
					{
						this.current = Item;
						this.currentTypeCompatible = true;
					}
					else
					{
						this.current = default;
						this.currentTypeCompatible = false;
						this.currentReader.Position = PosBak + Len;
					}
				}
				catch (InconsistencyException ex)
				{
					this.current = default;
					this.currentTypeCompatible = false;
					this.currentReader.Position = PosBak + Len;

					ExceptionDispatchInfo.Capture(ex).Throw();
				}
				catch (Exception)
				{
					this.current = default;
					this.currentTypeCompatible = false;
					this.currentReader.Position = PosBak + Len;
				}
			}

			if (this.currentPrimaryKey is null)
				this.currentPrimaryKey = PrimaryKey.Clone();
			else
				this.currentPrimaryKey.Set(PrimaryKey);

			this.hasCurrent = true;
		}

		private Task<byte[]> LoadBlockLocked(uint BlockIndex)
		{
			if (this.blockUpdateCounter != this.file.BlockUpdateCounter)
				throw new InvalidOperationException("Contents of file has been changed.");

			return this.file.LoadBlockLocked(BlockIndex, true);
		}

		/// <summary>
		/// Finds the position of an object in the underlying database.
		/// </summary>
		/// <param name="PrimaryKey">Primary key of object.</param>
		/// <returns>If the corresponding object was found. If so, the <see cref="Current"/> property will contain the corresponding
		/// object.</returns>
		public async Task<bool> GoToObjectLocked(IPrimaryKey PrimaryKey)
		{
			uint BlockIndex = 0;
			IPrimaryKey PrimaryKey2 = this.recordHandler.CreateKey();
			int Len;
			int Pos;
			uint BlockLink;
			int Comparison;
			bool IsEmpty;

			this.currentRank = null;

			while (true)
			{
				this.currentBlockIndex = BlockIndex;
				this.currentBlock = await this.LoadBlockLocked(this.currentBlockIndex);

				if (this.currentReader is null)
					this.currentReader = new BinaryDeserializer(this.file.CollectionName, this.file.Encoding, this.currentBlock, this.file.BlockLimit);
				else
					this.currentReader.Restart(this.currentBlock, 0);

				this.currentHeader = new BlockHeader(this.currentReader);

				do
				{
					Pos = this.currentReader.Position;

					BlockLink = this.currentReader.ReadBlockLink();                  // Block link.
					this.recordHandler.ReadPrimaryKey(this.currentReader, PrimaryKey2);                         // Object ID of object.

					if (IsEmpty = PrimaryKey2.Empty)
					{
						Comparison = 1;
						break;
					}

					Comparison = PrimaryKey.CompareTo(PrimaryKey2);

					Len = this.isGetPayloadSizeAsync
						? await this.recordHandler.GetPayloadSizeAsync(this.currentReader)
						: this.recordHandler.GetPayloadSize(this.currentReader);

					this.currentReader.Position += Len;
				}
				while (Comparison > 0 && this.currentReader.BytesLeft >= 4);

				if (Comparison == 0)                                       // Object ID found.
				{
					await this.LoadObjectLocked(PrimaryKey2, Pos + 4);
					return true;
				}
				else if (IsEmpty || Comparison > 0)
				{
					if (this.currentHeader.LastBlockIndex == 0)
					{
						this.Reset();
						return false;
					}
					else
						BlockIndex = this.currentHeader.LastBlockIndex;
				}
				else
				{
					if (BlockLink == 0)
					{
						this.Reset();
						return false;
					}
					else
						BlockIndex = BlockLink;
				}
			}
		}

		/// <summary>
		/// Finds the object given its order in the underlying database.
		/// </summary>
		/// <param name="ObjectIndex">Order of object in database.</param>
		/// <param name="PrimaryKey">Primary key object to use during navigation.</param>
		/// <returns>If the corresponding object was found. If so, the <see cref="Current"/> property will contain the corresponding
		/// object.</returns>
		public async Task<bool> GoToObjectLocked(ulong ObjectIndex, IPrimaryKey PrimaryKey)
		{
			ulong? Index = await this.GoToObjectLocked(ObjectIndex, 0, PrimaryKey);

			if (Index.HasValue && Index.Value == ObjectIndex + 1)
			{
				this.hasCurrent = true;
				this.currentRank = ObjectIndex;
				return true;
			}
			else
			{
				this.Reset();
				return false;
			}
		}

		private async Task<ulong?> GoToObjectLocked(ulong ObjectIndex, uint BlockIndex,
			IPrimaryKey PrimaryKey)
		{
			if (ObjectIndex == 0)
			{
				if (await this.GoToFirstLocked(BlockIndex, PrimaryKey))
					return 1;
				else
					return null;
			}

			int Len;
			int Pos;
			uint BlockLink;

			byte[] Block = await this.LoadBlockLocked(BlockIndex);
			BinaryDeserializer Reader = new BinaryDeserializer(this.file.CollectionName, this.file.Encoding, Block, this.file.BlockLimit);
			BlockHeader Header = new BlockHeader(Reader);
			ulong Count = 0;
			ulong? SubtreeCount;

			if (ObjectIndex >= Header.SizeSubtree && Header.SizeSubtree < uint.MaxValue)
				return Header.SizeSubtree;

			do
			{
				Pos = Reader.Position;

				BlockLink = Reader.ReadBlockLink();                  // Block link.

				this.recordHandler.ReadPrimaryKey(Reader, PrimaryKey);
				if (PrimaryKey.Empty)
					break;

				Len = this.isGetPayloadSizeAsync
					? await this.recordHandler.GetPayloadSizeAsync(Reader)
					: this.recordHandler.GetPayloadSize(Reader);

				Reader.Position += Len;

				if (BlockLink != 0)
				{
					SubtreeCount = await this.GoToObjectLocked(ObjectIndex - Count, 
						BlockLink, this.recordHandler.CreateKey());

					if (SubtreeCount.HasValue)
					{
						Count += SubtreeCount.Value;
						if (Count > ObjectIndex)
							return Count;
					}
					else
						return null;
				}

				if (Count++ == ObjectIndex)
				{
					this.currentBlockIndex = BlockIndex;
					this.currentBlock = Block;
					this.currentReader = Reader;
					this.currentHeader = Header;

					await this.LoadObjectLocked(PrimaryKey, Pos + 4);
					return Count;
				}
			}
			while (Reader.BytesLeft >= 4);

			if (Header.LastBlockIndex != 0)
			{
				SubtreeCount = await this.GoToObjectLocked(ObjectIndex - Count, 
					Header.LastBlockIndex, PrimaryKey);

				if (SubtreeCount.HasValue)
				{
					Count += SubtreeCount.Value;
					if (Count == ObjectIndex)
						return Count;
				}
				else
					return null;
			}

			return Count;
		}

		/// <summary>
		/// <see cref="IEnumerator.Reset()"/>
		/// </summary>
		public void Reset()
		{
			this.hasCurrent = false;
			this.currentTypeCompatible = false;
			this.currentRank = null;
			this.current = default;
			this.currentSerializer = null;
			
			this.currentPrimaryKey?.Clear();
		}

		/// <summary>
		/// Resets the enumerator, and sets the starting point to a given starting point.
		/// </summary>
		/// <param name="StartingPoint">Starting point to start enumeration.</param>
		public void Reset(Bookmark StartingPoint)
		{
			if (StartingPoint.File != this.file)
				throw new ArgumentException("Bookmark made for different file.", nameof(StartingPoint));

			this.Reset();
			this.startingPoint = StartingPoint.Position;
		}

		/// <summary>
		/// Skips a certain number of objects forward (positive <paramref name="NrObjects"/>) or backward (negative <paramref name="NrObjects"/>).
		/// </summary>
		/// <param name="NrObjects">Number of objects to skip forward (positive) or backward (negative).</param>
		/// <returns>If the skip operation was successful and a new object is available in <see cref="Current"/>.</returns>
		internal async Task<bool> SkipLocked(long NrObjects)
		{
			long Rank = (long)await this.GetCurrentRankLocked();

			Rank += NrObjects;
			if (Rank < 0)
				return false;

			if (!await this.GoToObjectLocked((ulong)Rank, this.recordHandler.CreateKey()))
				return false;

			return true;
		}

		/// <summary>
		/// Gets a bookmark for the current position. You can set the current position of the enumerator, calling the
		/// <see cref="Reset(Bookmark)"/> method.
		/// </summary>
		/// <returns>Bookmark</returns>
		internal async Task<Bookmark> GetBookmarkLocked()
		{
			if (!this.hasCurrent)
			{
				if (!(this.startingPoint is null))
					return new Bookmark(this.file, this.startingPoint);
				else
				{
					if (!await this.GoToFirstLocked())
						return null;

					BlockInfo Position = new BlockInfo(this.currentHeader,
						this.currentBlock, this.currentBlockIndex, this.currentObjPos,
						false, true);

					this.Reset();

					return new Bookmark(this.file, Position);
				}
			}
			else
				return new Bookmark(this.file, new BlockInfo(this.currentHeader, this.currentBlock, this.currentBlockIndex, this.currentObjPos, false, true));
		}

		/// <summary>
		/// If the index ordering corresponds to a given sort order.
		/// </summary>
		/// <param name="ConstantFields">Optional array of names of fields that will be constant during the enumeration.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If the index matches the sort order. (The index ordering is allowed to be more specific.)</returns>
		public bool SameSortOrder(string[] ConstantFields, string[] SortOrder)
		{
			if (SortOrder is null)
				return true;

			int SortLen = SortOrder.Length;
			if (SortLen == 0)
				return true;

			if (this.fieldCount < SortLen)
				return false;

			string s;
			int FieldIndex = 0;
			int SortIndex;
			int NrConstantsFound = 0;
			bool Ascending;

			for (SortIndex = 0; SortIndex < SortLen; SortIndex++)
			{
				s = SortOrder[SortIndex];
				if (s.StartsWith("-"))
				{
					Ascending = false;
					s = s.Substring(1);
				}
				else
				{
					Ascending = true;

					if (s.StartsWith("+"))
						s = s.Substring(1);
				}

				while (FieldIndex < this.fieldCount)
				{
					if (s == this.objectIdMemberName)
						break;
					else if (ConstantFields is null || Array.IndexOf(ConstantFields, this.objectIdMemberName) < 0)
						return false;
					else
					{
						NrConstantsFound++;
						FieldIndex++;
					}
				}

				if (FieldIndex >= this.fieldCount)
					return false;

				if (!Ascending)
					return false;

				FieldIndex++;
			}

			return true;
		}

		/// <summary>
		/// If the index ordering is a reversion of a given sort order.
		/// </summary>
		/// <param name="ConstantFields">Optional array of names of fields that will be constant during the enumeration.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If the index matches the sort order. (The index ordering is allowed to be more specific.)</returns>
		public bool ReverseSortOrder(string[] ConstantFields, string[] SortOrder)
		{
			if (SortOrder is null)
				return false;

			int SortLen = SortOrder.Length;
			if (SortLen == 0)
				return true;

			if (this.fieldCount < SortLen)
				return false;

			string s;
			int FieldIndex = 0;
			int SortIndex;
			int NrConstantsFound = 0;
			bool Ascending;

			for (SortIndex = 0; SortIndex < SortLen; SortIndex++)
			{
				s = SortOrder[SortIndex];
				if (s.StartsWith("-"))
				{
					Ascending = false;
					s = s.Substring(1);
				}
				else
				{
					Ascending = true;

					if (s.StartsWith("+"))
						s = s.Substring(1);
				}

				while (FieldIndex < this.fieldCount)
				{
					if (s == this.objectIdMemberName)
						break;
					else if (ConstantFields is null || Array.IndexOf(ConstantFields, this.objectIdMemberName) < 0)
						return false;
					else
					{
						NrConstantsFound++;
						FieldIndex++;
					}
				}

				if (FieldIndex >= this.fieldCount)
					return false;

				if (Ascending)
					return false;

				FieldIndex++;
			}

			return true;
		}

		/// <summary>
		/// Index of current block
		/// </summary>
		public uint CurrentBlockIndex => this.currentBlockIndex;

		/// <summary>
		/// Current object position, within block.
		/// </summary>
		public int CurrentObjectPosition => this.currentObjPos;

		/// <summary>
		/// Continues operating after a given item.
		/// </summary>
		/// <param name="LastItem">Last item in a previous process.</param>
		public async Task ContinueAfterLocked(T LastItem)
		{
			ObjectSerializer Serializer = this.defaultSerializerEx ??
				await this.file.Provider.GetObjectSerializerEx(typeof(T));

			IPrimaryKey LastKey = new GuidPrimaryKey(await Serializer.GetObjectId(LastItem, false, null));
			await this.ContinueAfterLocked(LastKey);
		}

		/// <summary>
		/// Continues operating after a given item.
		/// </summary>
		/// <param name="LastKey">Key of Last item in a previous process.</param>
		public async Task ContinueAfterLocked(IPrimaryKey LastKey)
		{
			BlockInfo Info = await this.file.FindNodeLocked(LastKey, false);
			if (!(Info is null))
			{
				this.SetStartingPoint(Info);
				await this.MoveNextAsyncLocked();
			}
			else
			{
				Info = await this.file.FindNodeLocked(LastKey, true);
				this.SetStartingPoint(Info);
			}
		}

		/// <summary>
		/// Continues operating before a given item.
		/// </summary>
		/// <param name="LastItem">Last item in a previous process.</param>
		public async Task ContinueBeforeLocked(T LastItem)
		{
			ObjectSerializer Serializer = this.defaultSerializerEx ??
				await this.file.Provider.GetObjectSerializerEx(typeof(T));

			IPrimaryKey LastKey = new GuidPrimaryKey(await Serializer.GetObjectId(LastItem, false, null));
			await this.ContinueBeforeLocked(LastKey);
		}

		/// <summary>
		/// Continues operating before a given item.
		/// </summary>
		/// <param name="LastKey">Key of Last item in a previous process.</param>
		public async Task ContinueBeforeLocked(IPrimaryKey LastKey)
		{
			BlockInfo Info = await this.file.FindNodeLocked(LastKey, false) ??
				await this.file.FindNodeLocked(LastKey, true);

			this.SetStartingPoint(Info);    // Moving backwards from here returns the item before the last one.
		}

		/// <summary>
		/// If cursor supports skipping elements.
		/// </summary>
		public bool CanSkip => true;

		/// <summary>
		/// Skips a number of objects.
		/// </summary>
		/// <param name="NrObjects">Number of objects to skip.</param>
		/// <returns>If the skip operation was successful and a new object is available in <see cref="Current"/>.</returns>
		public Task<bool> Skip(long NrObjects)
		{
			return this.SkipLocked(NrObjects);
		}
	}
}
