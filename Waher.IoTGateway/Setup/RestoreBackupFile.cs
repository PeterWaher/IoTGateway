using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Persistence;
using Waher.Persistence.Serialization;
using Waher.Runtime.IO;
using Waher.Security;

namespace Waher.IoTGateway.Setup
{
	/// <summary>
	/// Class restoring the contents of a backup file.
	/// </summary>
	public class RestoreBackupFile : ValidateBackupFile
	{
		private readonly List<object> objects = new List<object>();
		private GenericObject obj = null;
		private EntryType entryType;
		private int nrObjectsInBulk = 0;
		private int nrObjectsFailed = 0;

		/// <summary>
		/// Class restoring the contents of a backup file.
		/// </summary>
		/// <param name="FileName">Name of file</param>
		/// <param name="ObjectIdMap">Object ID Mapping, if available.</param>
		public RestoreBackupFile(string FileName, Dictionary<string, string> ObjectIdMap)
			: base(FileName, ObjectIdMap)
		{
		}

		/// <summary>
		/// Number of objects that have not been possible to import.
		/// </summary>
		public int NrObjectsFailed => this.nrObjectsFailed;

		/// <summary>
		/// Starts export
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override Task<bool> Start()
		{
			PropertyInfo PI = Database.Provider.GetType().GetProperty("DeleteObsoleteKeys");
			if (!(PI is null) && PI.PropertyType == typeof(bool))
				PI.SetValue(Database.Provider, false);

			return base.Start();
		}

		/// <summary>
		/// Ends export
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override Task<bool> End()
		{
			PropertyInfo PI = Database.Provider.GetType().GetProperty("DeleteObsoleteKeys");
			if (!(PI is null) && PI.PropertyType == typeof(bool))
				PI.SetValue(Database.Provider, true);

			return base.End();
		}

		/// <summary>
		/// Is called when a collection is started.
		/// </summary>
		/// <param name="CollectionName">Name of collection</param>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> StartCollection(string CollectionName)
		{
			if (!await base.StartCollection(CollectionName))
				return false;

			await Database.Provider.Clear(CollectionName);
			await Database.StartBulk();
			this.nrObjectsInBulk = 0;

			return true;
		}

		/// <summary>
		/// Is called when a collection is finished.
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> EndCollection()
		{
			await this.InsertObjects();
			await Database.EndBulk();

			return await base.EndCollection();
		}

		/// <summary>
		/// Is called when an index in a collection is finished.
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> EndIndex()
		{
			await Database.Provider.AddIndex(this.collectionName, this.index.ToArray());
			return true;
		}

		/// <summary>
		/// Is called when an object is started.
		/// </summary>
		/// <param name="ObjectId">ID of object.</param>
		/// <param name="TypeName">Type name of object.</param>
		/// <returns>Object ID of object, after optional mapping. null means export cannot continue</returns>
		public override async Task<string> StartObject(string ObjectId, string TypeName)
		{
			ObjectId = await base.StartObject(ObjectId, TypeName);
			this.obj = new GenericObject(this.collectionName, TypeName, Guid.Parse(ObjectId));
			return ObjectId;
		}

		/// <summary>
		/// Is called when an object is finished.
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> EndObject()
		{
			if (!(this.obj is null))
			{
				this.objects.Add(this.obj);
				this.obj = null;

				if (this.objects.Count >= 100)
				{
					await this.InsertObjects();

					if (this.nrObjectsInBulk >= 1000)
					{
						await Database.EndBulk();
						await Database.StartBulk();
						this.nrObjectsInBulk = 0;
					}
				}
			}

			return await base.EndObject();
		}

		private async Task InsertObjects()
		{
			int c = this.objects.Count;
			if (c == 0)
				return;

			try
			{
				await Database.Provider.Insert(this.objects);
			}
			catch (Exception)
			{
				// An object that cannot be inserted should not affect the other objects.

				foreach (GenericObject Obj in this.objects)
				{
					try
					{
						if (await Database.Provider.TryLoadObject<GenericObject>(this.collectionName, Obj.ObjectId) is null)
							await Database.Provider.Insert(new object[] { Obj });    // Object already has an Object ID.
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
						this.nrObjectsFailed++;
					}
				}
			}

			this.objects.Clear();
			this.nrObjectsInBulk += c;
		}

		/// <summary>
		/// Is called when a property is reported.
		/// </summary>
		/// <param name="PropertyName">Property name.</param>
		/// <param name="PropertyValue">Property value.</param>
		/// <returns>If export can continue.</returns>
		public override Task<bool> ReportProperty(string PropertyName, object PropertyValue)
		{
			if (!(this.obj is null))
			{
				if (this.mapObjectIds)
				{
					if (PropertyValue is string s)
					{
						if (this.objectIdMap.TryGetValue(s, out s))
							PropertyValue = s;
					}
					else if (PropertyValue is Guid id)
					{
						s = id.ToString();

						if (this.objectIdMap.TryGetValue(s, out string s2))
						{
							if (Guid.TryParse(s2, out id))
								PropertyValue = id;
							else
								PropertyValue = s2;
						}
					}
					else if (PropertyValue is byte[] bin)
					{
						s = Hashes.BinaryToString(bin);

						if (this.objectIdMap.TryGetValue(s, out string s2))
						{
							if (Guid.TryParse(s2, out id))
								PropertyValue = id;
							else
							{
								byte[] bin2 = Hashes.StringToBinary(s2);

								if (bin2 is null)
									PropertyValue = s2;
								else if (bin2.Length == 16)
									PropertyValue = new Guid(bin2);
								else
									PropertyValue = bin2;
							}
						}
					}
				}

				this.obj[PropertyName] = PropertyValue;
			}

			return base.ReportProperty(PropertyName, PropertyValue);
		}

		/// <summary>
		/// Is called when an entry is started.
		/// </summary>
		/// <param name="ObjectId">ID of object.</param>
		/// <param name="TypeName">Type name of object.</param>
		/// <param name="EntryType">Type of entry</param>
		/// <param name="EntryTimestamp">Timestamp of entry</param>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> StartEntry(string ObjectId, string TypeName, EntryType EntryType, DateTimeOffset EntryTimestamp)
		{
			if (!await base.StartEntry(ObjectId, TypeName, EntryType, EntryTimestamp))
				return false;

			this.obj = new GenericObject(this.collectionName, TypeName, string.IsNullOrEmpty(this.objectId) ? Guid.Empty : Guid.Parse(this.objectId));
			this.entryType = EntryType;
			
			return true;
		}

		/// <summary>
		/// Is called when an entry is finished.
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> EndEntry()
		{
			if (this.entryType == EntryType.Clear)
				await Database.Provider.Clear(this.collectionName);
			else if (!(this.obj is null))
			{
				try
				{
					GenericObject Obj2 = await Database.Provider.TryLoadObject<GenericObject>(this.collectionName, this.objectId);

					switch (this.entryType)
					{
						case EntryType.New:
						case EntryType.Update:
							if (Obj2 is null)
								await Database.Provider.Insert(new object[] { this.obj });    // Object already has an Object ID.
							else if (!Obj2.Equals(this.obj))
								await Database.Provider.Update(this.obj);
							break;

						case EntryType.Delete:
							if (!(Obj2 is null))
								await Database.Provider.Delete(Obj2);
							break;
					}
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
					this.nrObjectsFailed++;
				}

				this.obj = null;
				this.nrObjectsInBulk++;
				if (this.nrObjectsInBulk >= 1000)
				{
					await Database.EndBulk();
					await Database.StartBulk();
					this.nrObjectsInBulk = 0;
				}
			}

			return await base.EndEntry();
		}

		/// <summary>
		/// Starts export of files.
		/// </summary>
		/// <returns>If export can continue.</returns>
		public override Task<bool> StartFiles()
		{
			string Folder2;

			foreach (Export.FolderCategory Rec in Export.GetRegisteredFolders())
			{
				foreach (string Folder in Rec.Folders)
				{
					if (Directory.Exists(Folder2 = Path.Combine(Gateway.RootFolder, Folder)))
						Directory.Delete(Folder2, true);
				}
			}

			return base.StartFiles();
		}

		/// <summary>
		/// Export file.
		/// </summary>
		/// <param name="FileName">Name of file</param>
		/// <param name="File">File stream</param>
		/// <returns>If export can continue.</returns>
		public override async Task<bool> ExportFile(string FileName, Stream File)
		{
			await base.ExportFile(FileName, File);

			string Folder = Path.GetDirectoryName(FileName);
			if (!Directory.Exists(Folder))
				Directory.CreateDirectory(Folder);

			try
			{
				using (FileStream f = System.IO.File.Create(FileName))
				{
					await File.CopyToAsync(f);
				}
			}
			catch (Exception ex)
			{
				using (FileStream f = System.IO.File.OpenRead(FileName))
				{
					if (File.Length == f.Length)
					{
						File.Position = 0;

						byte[] Buf1 = new byte[65536];
						byte[] Buf2 = new byte[65536];
						long l = File.Length;
						int i, c;
						bool Same = true;

						while ((c = (int)Math.Min(l - File.Position, 65536)) > 0)
						{
							await File.ReadAllAsync(Buf1, 0, c);
							await f.ReadAllAsync(Buf2, 0, c);

							for (i = 0; i < c; i++)
							{
								if (Buf1[i] != Buf2[i])
								{
									Same = false;
									break;
								}
							}
						}

						if (!Same)
							ExceptionDispatchInfo.Capture(ex).Throw();
					}
				}
			}

			return true;
		}

	}
}
