using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Binary;
using Waher.Content.Markdown;
using Waher.Content.Text;
using Waher.Content.Xml;
using Waher.Content.Xml.Text;
using Waher.Events;
using Waher.IoTGateway.WebResources.ExportFormats;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.HttpFileUpload;
using Waher.Persistence;
using Waher.Persistence.XmlLedger;
using Waher.Runtime.IO;
using Waher.Runtime.Profiling;
using Waher.Runtime.Threading;

namespace Waher.IoTGateway.WebResources
{
	/// <summary>
	/// Starts data export
	/// </summary>
	public class StartExport : HttpSynchronousResource, IHttpPostMethod
	{
		internal static Aes aes = GetCryptoProvider();

		/// <summary>
		/// Starts data export
		/// </summary>
		public StartExport()
			: base("/StartExport")
		{
		}

		private static Aes GetCryptoProvider()
		{
			Aes Result = Aes.Create();

			Result.BlockSize = 128;
			Result.KeySize = 256;
			Result.Mode = CipherMode.CBC;
			Result.Padding = PaddingMode.None;

			return Result;
		}

		/// <summary>
		/// If the resource handles sub-paths.
		/// </summary>
		public override bool HandlesSubPaths => false;

		/// <summary>
		/// If the resource uses user sessions.
		/// </summary>
		public override bool UserSessions => true;

		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		/// <summary>
		/// Executes the POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public async Task POST(HttpRequest Request, HttpResponse Response)
		{
			try
			{
				Gateway.AssertUserAuthenticated(Request, "Admin.Data.Backup");

				if (!Request.HasData)
				{
					await Response.SendResponse(new UnsupportedMediaTypeException("Invalid request."));
					return;
				}

				ContentResponse Content = await Request.DecodeDataAsync();
				if (Content.HasError || !(Content.Decoded is Dictionary<string, object> RequestObj))
				{
					await Response.SendResponse(new UnsupportedMediaTypeException("Invalid request."));
					return;
				}

				if (!RequestObj.TryGetValue("TypeOfFile", out object Obj) || !(Obj is string TypeOfFile))
				{
					await Response.SendResponse(new BadRequestException("Missing: TypeOfFile"));
					return;
				}

				if (!RequestObj.TryGetValue("Database", out Obj) || !(Obj is bool Database))
				{
					await Response.SendResponse(new BadRequestException("Missing: Database"));
					return;
				}

				if (!RequestObj.TryGetValue("Ledger", out Obj) || !(Obj is bool Ledger))
					Ledger = false;

				if (!RequestObj.TryGetValue("WebContent", out Obj) || !(Obj is bool WebContent))
				{
					await Response.SendResponse(new BadRequestException("Missing: WebContent"));
					return;
				}

				if (!RequestObj.TryGetValue("OnlySelectedCollections", out Obj) || !(Obj is bool OnlySelectedCollections))
				{
					await Response.SendResponse(new BadRequestException("Missing: OnlySelectedCollections"));
					return;
				}

				if (!RequestObj.TryGetValue("selectedCollections", out Obj) || !(Obj is Array SelectedCollections))
				{
					await Response.SendResponse(new BadRequestException("Missing: selectedCollections"));
					return;
				}

				if (!RequestObj.TryGetValue("exportOnly", out Obj) || !(Obj is bool ExportOnly))
				{
					await Response.SendResponse(new BadRequestException("Missing: exportOnly"));
					return;
				}

				ExportInfo ExportInfo = await BeginExport(TypeOfFile, OnlySelectedCollections, SelectedCollections, true);
				if (ExportInfo is null)
				{
					Response.StatusCode = 409;
					Response.StatusMessage = "Conflict";
					Response.ContentType = PlainTextCodec.DefaultContentType;
					await Response.Write("Export is underway.");
					return;
				}

				List<string> Folders = new List<string>();

				try
				{
					if (!ExportOnly)
					{
						Export.ExportType = TypeOfFile;
						Export.ExportDatabase = Database;
						Export.ExportLedger = Ledger;
						Export.ExportWebContent = WebContent;
					}

					foreach (Export.FolderCategory FolderCategory in Export.GetRegisteredFolders())
					{
						if (RequestObj.TryGetValue(FolderCategory.CategoryId, out Obj) && Obj is bool b)
						{
							if (!ExportOnly)
								await Export.SetExportFolderAsync(FolderCategory.CategoryId, b);

							if (b)
								Folders.AddRange(FolderCategory.Folders);
						}
					}
				}
				catch (Exception)
				{
					DeleteFiles(ExportInfo);
					EndExport(ExportInfo, false);
					throw;
				}

				Task _ = DoExport(ExportInfo, Database, Ledger, WebContent, Folders.ToArray());

				Response.StatusCode = 200;
				Response.StatusMessage = "OK";
				Response.ContentType = PlainTextCodec.DefaultContentType;

				await Response.Write(ExportInfo.LocalBackupFileName);
			}
			catch (Exception ex)
			{
				await Response.SendResponse(ex);
			}
		}

		private static readonly List<ExportInfo> exports = new List<ExportInfo>();
		private static readonly object synchObject = new object();

		internal class ExportInfo
		{
			public readonly CancellationTokenSource Cancellation = new CancellationTokenSource();
			public readonly TaskCompletionSource<bool> Ended = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			public string LocalBackupFileName;
			public string LocalKeyFileName;
			public string FullBackupFileName;
			public string FullKeyFileName;
			public string ContentType;
			public FileStream BackupFile;
			public IExportFormat Exporter;
		}

		/// <summary>
		/// If a backup (or other export) is in process, i.e. if its files have not been completed yet.
		/// Use <see cref="AbortBackup"/> to abort it.
		/// </summary>
		public static bool BackupInProcess
		{
			get
			{
				lock (synchObject)
				{
					return exports.Count > 0;
				}
			}
		}

		/// <summary>
		/// Aborts any backup (or other export) in process, and waits for it to end. Unfinished files, including key files, are deleted,
		/// and a warning is logged. If a collection in the database is being repaired, the repair is completed first.
		/// </summary>
		/// <returns>If a backup was aborted. False is returned if there was no backup in process, or if it ended before it could
		/// be aborted.</returns>
		public static async Task<bool> AbortBackup()
		{
			ExportInfo[] InProcess;
			bool Aborted = false;

			lock (synchObject)
			{
				InProcess = exports.ToArray();
			}

			foreach (ExportInfo ExportInfo in InProcess)
			{
				try
				{
					ExportInfo.Cancellation.Cancel();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			foreach (ExportInfo ExportInfo in InProcess)
			{
				if (await ExportInfo.Ended.Task)
					Aborted = true;
			}

			return Aborted;
		}

		/// <summary>
		/// Begins an export, and creates the files to export to. The export ends when <see cref="DoExport"/> has been called.
		/// </summary>
		/// <param name="TypeOfFile">Type of file to export to.</param>
		/// <param name="OnlySelectedCollections">If only selected collections should be exported.</param>
		/// <param name="SelectedCollections">Array of selected collections.</param>
		/// <param name="OnlyIfIdle">If the export should only begin if no other export is in process.</param>
		/// <returns>Export information, or null if <paramref name="OnlyIfIdle"/> is true, and another export is in process.</returns>
		internal static async Task<ExportInfo> BeginExport(string TypeOfFile, bool OnlySelectedCollections, Array SelectedCollections,
			bool OnlyIfIdle)
		{
			ExportInfo Result = new ExportInfo();

			lock (synchObject)
			{
				if (OnlyIfIdle && exports.Count > 0)
					return null;

				exports.Add(Result);
			}

			try
			{
				await GetExporter(Result, TypeOfFile, OnlySelectedCollections, SelectedCollections);
			}
			catch (Exception)
			{
				DeleteFiles(Result);
				EndExport(Result, false);
				throw;
			}

			return Result;
		}

		private static void EndExport(ExportInfo ExportInfo, bool Aborted)
		{
			lock (synchObject)
			{
				exports.Remove(ExportInfo);
			}

			ExportInfo.Ended.TrySetResult(Aborted);
		}

		/// <summary>
		/// Closes and deletes the files of an unfinished export.
		/// </summary>
		/// <param name="ExportInfo">Export Information</param>
		/// <returns>If all files were deleted.</returns>
		private static bool DeleteFiles(ExportInfo ExportInfo)
		{
			bool Result = true;

			try
			{
				try
				{
					ExportInfo.Exporter?.Dispose();
				}
				finally
				{
					ExportInfo.BackupFile?.Dispose();   // Closes the file, even if the exporter is unable to write remaining data to it.
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			if (!(ExportInfo.BackupFile is null) && !DeleteFile(ExportInfo.FullBackupFileName))
				Result = false;

			if (!string.IsNullOrEmpty(ExportInfo.FullKeyFileName) && !DeleteFile(ExportInfo.FullKeyFileName))
				Result = false;

			return Result;
		}

		private static bool DeleteFile(string FileName)
		{
			try
			{
				File.Delete(FileName);
				ExportFormat.UpdateClientsFileDeleted(Path.GetFileName(FileName));

				return true;
			}
			catch (Exception ex)
			{
				Log.Exception(ex, FileName);
				return false;
			}
		}

		private static async Task GetExporter(ExportInfo Result, string TypeOfFile, bool OnlySelectedCollections, Array SelectedCollections)
		{
			CancellationToken Cancel = Result.Cancellation.Token;
			string BasePath = await Export.GetFullExportFolderAsync();

			if (!Directory.Exists(BasePath))
				Directory.CreateDirectory(BasePath);

			BasePath += Path.DirectorySeparatorChar;

			Result.FullBackupFileName = BasePath + DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss");

			switch (TypeOfFile)
			{
				case "XML":
					Result.FullBackupFileName = await GetUniqueFileName(Result.FullBackupFileName, ".xml");
					Result.ContentType = XmlCodec.DefaultContentType;
					FileStream fs = new FileStream(Result.FullBackupFileName, FileMode.Create, FileAccess.Write);
					Result.BackupFile = fs;
					DateTime Created = File.GetCreationTime(Result.FullBackupFileName);
					XmlWriterSettings Settings = XML.WriterSettings(true, false);
					Settings.Async = true;
					XmlWriter XmlOutput = XmlWriter.Create(fs, Settings);
					Result.LocalBackupFileName = Result.FullBackupFileName[BasePath.Length..];
					Result.Exporter = new XmlExportFormat(Result.LocalBackupFileName, Created, XmlOutput, fs, OnlySelectedCollections, SelectedCollections, Cancel);
					break;

				case "Binary":
					Result.FullBackupFileName = await GetUniqueFileName(Result.FullBackupFileName, ".bin");
					Result.ContentType = BinaryCodec.DefaultContentType;
					fs = new FileStream(Result.FullBackupFileName, FileMode.Create, FileAccess.Write);
					Result.BackupFile = fs;
					Created = File.GetCreationTime(Result.FullBackupFileName);
					Result.LocalBackupFileName = Result.FullBackupFileName[BasePath.Length..];
					Result.Exporter = new BinaryExportFormat(Result.LocalBackupFileName, Created, fs, fs, OnlySelectedCollections, SelectedCollections, Cancel);
					break;

				case "Compressed":
					Result.FullBackupFileName = await GetUniqueFileName(Result.FullBackupFileName, ".gz");
					Result.ContentType = "application/gzip";
					fs = new FileStream(Result.FullBackupFileName, FileMode.Create, FileAccess.Write);
					Result.BackupFile = fs;
					Created = File.GetCreationTime(Result.FullBackupFileName);
					Result.LocalBackupFileName = Result.FullBackupFileName[BasePath.Length..];
					GZipStream gz = new GZipStream(fs, CompressionLevel.Optimal, false);
					Result.Exporter = new BinaryExportFormat(Result.LocalBackupFileName, Created, gz, fs, OnlySelectedCollections, SelectedCollections, Cancel);
					break;

				case "Encrypted":
					Result.FullBackupFileName = await GetUniqueFileName(Result.FullBackupFileName, ".bak");
					Result.ContentType = BinaryCodec.DefaultContentType;
					fs = new FileStream(Result.FullBackupFileName, FileMode.Create, FileAccess.Write);
					Result.BackupFile = fs;
					Created = File.GetCreationTime(Result.FullBackupFileName);
					Result.LocalBackupFileName = Result.FullBackupFileName[BasePath.Length..];

					byte[] Key = Gateway.NextBytes(32);
					byte[] IV = Gateway.NextBytes(16);

					ICryptoTransform AesTransform = aes.CreateEncryptor(Key, IV);
					CryptoStream cs = new CryptoStream(fs, AesTransform, CryptoStreamMode.Write);

					gz = new GZipStream(cs, CompressionLevel.Optimal, false);
					Result.Exporter = new BinaryExportFormat(Result.LocalBackupFileName, Created, gz, fs, cs, 32, OnlySelectedCollections, SelectedCollections, Cancel);

					string BasePath2 = await Export.GetFullKeyExportFolderAsync();

					if (!Directory.Exists(BasePath2))
						Directory.CreateDirectory(BasePath2);

					BasePath2 += Path.DirectorySeparatorChar;
					Result.LocalKeyFileName = Result.LocalBackupFileName.Replace(".bak", ".key");
					Result.FullKeyFileName = BasePath2 + Result.LocalKeyFileName;

					using (XmlOutput = XmlWriter.Create(Result.FullKeyFileName, XML.WriterSettings(true, false)))
					{
						XmlOutput.WriteStartDocument();
						XmlOutput.WriteStartElement("KeyAes256", XmlFileLedger.Namespace);
						XmlOutput.WriteAttributeString("key", Convert.ToBase64String(Key));
						XmlOutput.WriteAttributeString("iv", Convert.ToBase64String(IV));
						XmlOutput.WriteEndElement();
						XmlOutput.WriteEndDocument();
					}

					long Size;

					try
					{
						using (fs = File.OpenRead(Result.FullKeyFileName))
						{
							Size = fs.Length;
						}
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
						Size = 0;
					}

					Created = File.GetCreationTime(Result.FullKeyFileName);

					ExportFormat.UpdateClientsFileUpdated(Result.LocalKeyFileName, Size, Created);
					break;

				default:
					throw new NotSupportedException("Unsupported file type.");
			}
		}

		/// <summary>
		/// Gets a unique filename.
		/// </summary>
		/// <param name="Base">Filename base</param>
		/// <param name="Extension">Extension</param>
		/// <returns>Unique file name.</returns>
		public static async Task<string> GetUniqueFileName(string Base, string Extension)
		{
			using Runtime.Threading.Semaphore Semaphore = await Semaphores.BeginWrite("Export." + Base);
			string Suffix = string.Empty;
			string s;
			int i = 1;

			while (true)
			{
				s = Base + Suffix + Extension;
				if (!File.Exists(s))
					return s;

				i++;
				Suffix = " (" + i.ToString() + ")";
			}
		}

		/// <summary>
		/// Exports gateway data
		/// </summary>
		/// <param name="ExportInfo">Export Information</param>
		/// <param name="Database">If the contents of the database is to be exported.</param>
		/// <param name="Ledger">If the contents of the ledger is to be exported.</param>
		/// <param name="WebContent">If web content is to be exported.</param>
		/// <param name="Folders">Root subfolders to export.</param>
		/// <returns>true if the export has ended, false if it was aborted, and its files deleted.</returns>
		internal static async Task<bool> DoExport(ExportInfo ExportInfo, bool Database, bool Ledger, bool WebContent, string[] Folders)
		{
			CancellationToken Cancel = ExportInfo.Cancellation.Token;
			bool Aborted = false;

			Profiler Profiler = new Profiler("Export", ProfilerThreadType.Sequential);
			Profiler.Start();
			Profiler.NewState("Start");

			try
			{
				List<KeyValuePair<string, object>> Tags = new List<KeyValuePair<string, object>>()
				{
					new KeyValuePair<string, object>("Database", Database),
					new KeyValuePair<string, object>("Ledger", Ledger)
				};

				foreach (string Folder in Folders)
					Tags.Add(new KeyValuePair<string, object>(Folder, true));

				Log.Informational("Starting export.", ExportInfo.Exporter.FileName, Tags.ToArray());

				await ExportInfo.Exporter.Start();

				if (Database)
				{
					Profiler.NewState("Database");

					StringBuilder Temp = new StringBuilder();
					string[] RepairedCollections;

					using (XmlWriter w = XmlWriter.Create(Temp, XML.WriterSettings(true, true)))
					{
						RepairedCollections = await Persistence.Database.Analyze(w, Path.Combine(Gateway.AppDataFolder,
							"Transforms", "DbStatXmlToHtml.xslt"), Path.Combine(Gateway.RootFolder, "Data"), false, true,
							Profiler.CreateThread("Analyze", ProfilerThreadType.Sequential), Cancel);
					}

					if (RepairedCollections.Length > 0)
					{
						string Xml = Temp.ToString();
						string ReportFileName = Path.Combine(Path.GetDirectoryName(ExportInfo.FullBackupFileName),
							"AutoRepair " + DateTime.Now.ToString("yyyy-MM-ddTHH.mm.ss.ffffff") + ".xml");
						await Files.WriteAllTextAsync(ReportFileName, Xml);
					}

					Cancel.ThrowIfCancellationRequested();

					SortedDictionary<string, bool> CollectionsToExport = new SortedDictionary<string, bool>();

					if (ExportInfo.Exporter.CollectionNames is null)
					{
						foreach (string Collection in await Persistence.Database.GetCollections())
							CollectionsToExport[Collection] = true;
					}
					else
					{
						foreach (string Collection in ExportInfo.Exporter.CollectionNames)
							CollectionsToExport[Collection] = true;
					}

					foreach (string Collection in Persistence.Database.GetExcludedCollections())
						CollectionsToExport.Remove(Collection);

					string[] ToExport = new string[CollectionsToExport.Count];
					CollectionsToExport.Keys.CopyTo(ToExport, 0);

					await Persistence.Database.Export(ExportInfo.Exporter, ToExport,
						Profiler.CreateThread("Database", ProfilerThreadType.Sequential));

					Cancel.ThrowIfCancellationRequested();
				}

				if (Ledger && Persistence.Ledger.HasProvider)
				{
					Profiler.NewState("Ledger");

					LedgerExportRestriction Restricion = new LedgerExportRestriction()
					{
						CollectionNames = ExportInfo.Exporter.CollectionNames
					};

					await Persistence.Ledger.Export(ExportInfo.Exporter, Restricion,
						Profiler.CreateThread("Ledger", ProfilerThreadType.Sequential));

					Cancel.ThrowIfCancellationRequested();
				}

				if (WebContent || Folders.Length > 0)
				{
					Profiler.NewState("Files");

					await ExportInfo.Exporter.StartFiles();
					try
					{
						string[] FileNames;
						string Folder2;

						if (WebContent)
						{
							string ConfigFileName = Gateway.ConfigFilePath;
							if (File.Exists(ConfigFileName))
								await ExportFile(ConfigFileName, ExportInfo.Exporter, Cancel);

							FileNames = Directory.GetFiles(Gateway.RootFolder, "*.*", SearchOption.TopDirectoryOnly);

							foreach (string FileName in FileNames)
								await ExportFile(FileName, ExportInfo.Exporter, Cancel);

							Export.FolderCategory[] ExportFolders = Export.GetRegisteredFolders();

							foreach (string Folder in Directory.GetDirectories(Gateway.RootFolder, "*.*", SearchOption.TopDirectoryOnly))
							{
								bool IsWebContent = true;

								foreach (Export.FolderCategory FolderCategory in ExportFolders)
								{
									foreach (string Folder3 in FolderCategory.Folders)
									{
										if (string.Compare(Folder3, Folder, true) == 0)
										{
											IsWebContent = false;
											break;
										}
									}

									if (!IsWebContent)
										break;
								}

								if (IsWebContent)
								{
									FileNames = Directory.GetFiles(Folder, "*.*", SearchOption.AllDirectories);

									foreach (string FileName in FileNames)
										await ExportFile(FileName, ExportInfo.Exporter, Cancel);
								}
							}
						}

						foreach (string Folder in Folders)
						{
							if (Directory.Exists(Folder2 = Path.Combine(Gateway.RootFolder, Folder)))
							{
								FileNames = Directory.GetFiles(Folder2, "*.*", SearchOption.AllDirectories);

								foreach (string FileName in FileNames)
									await ExportFile(FileName, ExportInfo.Exporter, Cancel);
							}
						}
					}
					finally
					{
						await ExportInfo.Exporter.EndFiles();
					}
				}

				Cancel.ThrowIfCancellationRequested();

				Log.Informational("Export successfully completed.", ExportInfo.Exporter.FileName);
			}
			catch (Exception ex) when (Cancel.IsCancellationRequested)
			{
				Aborted = true;

				if (!(ex is OperationCanceledException))
				{
					Profiler.Exception(ex);
					Log.Exception(ex);
				}
			}
			catch (Exception ex)
			{
				Profiler.Exception(ex);

				Log.Exception(ex);

				string[] Tabs = ClientEvents.GetTabIDsForLocation("/Settings/Backup.md");
				await ClientEvents.PushEvent(Tabs, "BackupFailed", "{\"fileName\":\"" + CommonTypes.JsonStringEncode(ExportInfo.Exporter.FileName) +
					"\", \"message\": \"" + CommonTypes.JsonStringEncode(ex.Message) + "\"}", true, "User");
			}
			finally
			{
				Profiler.NewState("End");

				if (Aborted)
				{
					if (DeleteFiles(ExportInfo))
						Log.Warning("Backup was aborted. Its unfinished files have been deleted.", ExportInfo.LocalBackupFileName);
					else
						Log.Warning("Backup was aborted, but its unfinished files could not be deleted. Do not use them.", ExportInfo.LocalBackupFileName);
				}
				else
				{
					try
					{
						await ExportInfo.Exporter.End();
						ExportInfo.Exporter.Dispose();
					}
					catch (Exception ex)
					{
						Profiler.Exception(ex);
						Log.Exception(ex);
					}
				}

				EndExport(ExportInfo, Aborted);

				if (!Aborted)
				{
					Profiler.NewState("Upload");

					ProfilerThread Thread = Profiler.CreateThread("Upload", ProfilerThreadType.StateMachine);

					await UploadBackupFile(ExportInfo.LocalBackupFileName,
						ExportInfo.FullBackupFileName, ExportInfo.ContentType,
						false, Thread);

					if (!string.IsNullOrEmpty(ExportInfo.FullKeyFileName))
					{
						await UploadBackupFile(ExportInfo.LocalKeyFileName,
							ExportInfo.FullKeyFileName, ExportInfo.ContentType,
							true, Thread);
					}
				}

				Profiler.Stop();

				//string Uml = Profiler.ExportPlantUml(TimeUnit.DynamicPerProfiling);
				//string UmlFileName = Path.ChangeExtension(ExportInfo.FullBackupFileName, "uml");
				//long UmlFileSize;
				//
				//await Files.WriteAllTextAsync(UmlFileName, Uml);
				//
				//using (FileStream fs = File.OpenRead(UmlFileName))
				//{
				//	UmlFileSize = fs.Length;
				//}
				//
				//ExportFormat.UpdateClientsFileUpdated(Path.ChangeExtension(ExportInfo.LocalBackupFileName, "uml"), UmlFileSize, DateTime.Now);
			}

			return !Aborted;
		}

		private static async Task<bool> ExportFile(string FileName, IExportFormat Output, CancellationToken Cancel)
		{
			Cancel.ThrowIfCancellationRequested();

			using (FileStream fs = File.OpenRead(FileName))
			{
				if (FileName.StartsWith(Gateway.AppDataFolder))
					FileName = FileName[Gateway.AppDataFolder.Length..];

				if (!await Output.ExportFile(FileName, fs))
					return false;
			}

			return await Output.UpdateClient(false);
		}

		private static Task UploadBackupFile(string LocalFileName, string FullFileName, 
			string ContentType, bool IsKey, ProfilerThread Thread)
		{
			return UploadBackupFile(new BackupInfo()
			{
				LocalFileName = LocalFileName,
				FullFileName = FullFileName,
				ContentType = ContentType,
				IsKey = IsKey,
				Thread = Thread,
				Rescheduled = false
			});
		}

		private class BackupInfo
		{
			public string LocalFileName;
			public string FullFileName;
			public string ContentType;
			public bool IsKey;
			public bool Rescheduled;
			public Dictionary<string, bool> Recipients = null;
			public ProfilerThread Thread;
		}

		private static async Task UploadBackupFile(object State)
		{
			BackupInfo BackupInfo = (BackupInfo)State;
			bool Reschedule = false;
			string Msg;

			try
			{
				if (!File.Exists(BackupInfo.FullFileName))
				{
					Log.Warning(Msg = "Backup file has been removed. Upload cancelled.", BackupInfo.LocalFileName);

					if (BackupInfo.Rescheduled)
						await Gateway.SendNotification(Msg);

					return;
				}
				else if (Gateway.XmppClient is null || Gateway.XmppClient.State != XmppState.Connected)
					Reschedule = true;
				else
				{
					if (BackupInfo.Recipients is null)
					{
						BackupInfo.Recipients = new Dictionary<string, bool>();

						string[] Hosts = await Export.GetKeyHostsAsync();

						if (BackupInfo.IsKey && !(Hosts is null))
						{
							foreach (string Host in Hosts)
								BackupInfo.Recipients[Host] = false;
						}

						Hosts = await Export.GetBackupHostsAsync();

						if (!BackupInfo.IsKey && !(Hosts is null))
						{
							foreach (string Host in Hosts)
								BackupInfo.Recipients[Host] = false;
						}
					}

					LinkedList<string> Recipients = new LinkedList<string>();
					string Recipient;

					foreach (KeyValuePair<string, bool> P in BackupInfo.Recipients)
					{
						if (!P.Value)
							Recipients.AddLast(P.Key);
					}

					while (!((Recipient = Recipients.First?.Value) is null))
					{
						Recipients.RemoveFirst();

						if (Recipient.IndexOf('@') >= 0)
						{
							RosterItem Item = Gateway.XmppClient[Recipient];
							if (Item is null)
								continue;

							if (!Item.HasLastPresence || !Item.LastPresence.IsOnline)
							{
								Reschedule = true;
								continue;
							}
						}

						try
						{
							BackupInfo.Thread?.NewState("Discover_" + Recipient);

							using HttpFileUploadClient UploadClient = new HttpFileUploadClient(Gateway.XmppClient, Recipient, null);
							
							await UploadClient.DiscoverAsync(Recipient);

							if (UploadClient.HasSupport)
							{
								using FileStream fs = File.OpenRead(BackupInfo.FullFileName);
								long FileSize = fs.Length;

								BackupInfo.Thread?.NewState("Prepare_" + Recipient);

								await UploadClient.PrepareFileUpload(BackupInfo.LocalFileName,
									BackupInfo.ContentType, FileSize, FilePurpose.Backup);

								BackupInfo.Thread?.NewState("Get_Slot_" + Recipient);

								HttpFileUploadEventArgs e2 = await UploadClient.RequestUploadSlotAsync(BackupInfo.LocalFileName,
									BackupInfo.ContentType, FileSize, false);

								if (!e2.Ok)
									throw e2.StanzaError ?? new XmppException("Unable to get HTTP upload slot for backup file.");

								BackupInfo.Thread?.NewState("Upload_" + Recipient);

								if (BackupInfo.IsKey)
									Log.Informational("Uploading key file to " + Recipient + ".", BackupInfo.LocalFileName);
								else
									Log.Informational("Uploading backup file to " + Recipient + ".", BackupInfo.LocalFileName);

								await e2.PUT(fs, BackupInfo.ContentType, 60 * 60 * 1000);   // 1h timeout

								if (BackupInfo.IsKey)
									Log.Informational("Key file uploaded to " + Recipient + ".", BackupInfo.LocalFileName);
								else
									Log.Informational("Backup file uploaded to " + Recipient + ".", BackupInfo.LocalFileName);
							}
						}
						catch (Exception ex)
						{
							BackupInfo.Thread?.Exception(ex, BackupInfo.LocalFileName);
							Log.Exception(ex);
							Reschedule = true;

							await Gateway.SendNotification("Unable to upload backup to " + MarkdownDocument.Encode(Recipient) + 
								".\r\n\r\n" + MarkdownDocument.Encode(ex.Message));
						}
					}
				}
			}
			catch (Exception ex)
			{
				BackupInfo.Thread?.Exception(ex);
				Log.Exception(ex);
				Reschedule = true;
			}
			finally
			{
				if (Reschedule)
				{
					BackupInfo.Thread?.NewState("Reschedule");
					BackupInfo.Rescheduled = true;

					Gateway.ScheduleEvent(UploadBackupFile, DateTime.Now.AddMinutes(15), BackupInfo);
				}
				else if (BackupInfo.Rescheduled)
				{
					await Gateway.SendNotification("Backup file has been successfully been uploaded. The initial attempt to upload the backup file failed, but a sequent rescheduled upload succeeded.");
					BackupInfo.Rescheduled = false;
				}

				BackupInfo.Thread = null;
			}
		}

	}
}
