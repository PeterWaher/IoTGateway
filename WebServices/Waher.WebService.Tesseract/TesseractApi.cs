using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Events;
using Waher.IoTGateway;
using Waher.IoTGateway.Setup;
using Waher.Networking;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.Authentication;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Runtime.Temporary;
using Waher.Runtime.Timing;
using Waher.Security;
using Waher.Security.JWT;
using Waher.Security.Users;

namespace Waher.WebService.Tesseract
{
	/// <summary>
	/// Class providing a web API for OCR using Tesseract, installed on the server.
	/// </summary>
	[ModuleDependency("Waher.Service.IoTBroker.XmppServerModule")]
	public class TesseractApi : IConfigurableModule
	{
		private const string FolderPrefix = "Tesseract";
		private const string ExecutableName = "tesseract.exe";

		private static readonly Regex languages = new Regex(@"^[A-Za-z0-9_][A-Za-z0-9_/+\-]*\z", RegexOptions.Singleline | RegexOptions.Compiled);
		private static readonly Random rnd = new Random();
		private static Scheduler scheduler = null;
		private static ApiResource apiResource;
		private static bool disposeScheduler = false;
		private static string tesseractExe = null;
		private static string tesseractFolder = null;
		private static string tesseractDataFolder = null;
		private static string imagesFolder = null;
		private static bool hasImagesFolder = false;
		private static bool exeFound = false;

		/// <summary>
		/// Class providing a web API for OCR using Tesseract, installed on the server.
		/// </summary>
		public TesseractApi()
		{
		}

		/// <summary>
		/// Starts the module.
		/// </summary>
		public Task Start()
		{
			try
			{
				string ExeFolder = SearchForInstallationFolder();
				string ImagesFolder = null;

				if (!string.IsNullOrEmpty(Gateway.AppDataFolder))
					ImagesFolder = Path.Combine(Gateway.AppDataFolder, FolderPrefix);

				if (!(Gateway.HttpServer is null))
				{
					List<HttpAuthenticationScheme> Schemes = new List<HttpAuthenticationScheme>();
					bool RequireEncryption;
					int MinSecurityStrength;

					if (DomainConfiguration.Instance.UseEncryption && 
						!string.IsNullOrEmpty(DomainConfiguration.Instance.Domain))
					{
						RequireEncryption = true;
						MinSecurityStrength = 128;
					}
					else
					{
						RequireEncryption = false;
						MinSecurityStrength = 0;
					}

					if (!Types.TryGetModuleParameter("Users", out IUserSource UserSource))
						UserSource = Users.Source; // Default users source

					if (Types.TryGetModuleParameter("JWT", out JwtFactory JwtFactory) &&
						!JwtFactory.Disposed)
					{
						Schemes.Add(new JwtAuthentication(RequireEncryption, MinSecurityStrength, 
							Gateway.Domain, UserSource, JwtFactory));
					}

					if (Gateway.HttpServer.ClientCertificates != ClientCertificates.NotUsed)
						Schemes.Add(new MutualTlsAuthentication(UserSource));

					Schemes.Add(new BasicAuthentication(RequireEncryption, MinSecurityStrength, Gateway.Domain, UserSource));
					Schemes.Add(new DigestAuthentication(RequireEncryption, MinSecurityStrength, DigestAlgorithm.MD5, Gateway.Domain, UserSource));
					Schemes.Add(new DigestAuthentication(RequireEncryption, MinSecurityStrength, DigestAlgorithm.SHA256, Gateway.Domain, UserSource));
					Schemes.Add(new DigestAuthentication(RequireEncryption, MinSecurityStrength, DigestAlgorithm.SHA3_256, Gateway.Domain, UserSource));

					apiResource = new ApiResource(this, Schemes.ToArray());

					Gateway.HttpServer.Register(apiResource);
				}

				if (scheduler is null)
				{
					if (Types.TryGetModuleParameter("Scheduler", out Scheduler Scheduler))
					{
						scheduler = Scheduler;
						disposeScheduler = false;
					}
					else
					{
						scheduler = new Scheduler();
						disposeScheduler = true;
					}
				}

				if (string.IsNullOrEmpty(ExeFolder))
					Log.Warning("Tesseract not found. Tesseract support will not be available via the Tesseract API.");
				else
				{
					SetInstallationPaths(ExeFolder, ImagesFolder);

					Log.Informational("Tesseract found. Tesseract API added.",
						new KeyValuePair<string, object>("Folder", ExeFolder));
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Stops the module.
		/// </summary>
		public Task Stop()
		{
			if (disposeScheduler)
			{
				scheduler?.Dispose();
				scheduler = null;
				disposeScheduler = false;
			}

			if (!(apiResource is null))
			{
				Gateway.HttpServer.Unregister(apiResource);
				apiResource = null;
			}

			exeFound = false;

			return Task.CompletedTask;
		}

		/// <summary>
		/// Gets an array of configurable pages for the module.
		/// </summary>
		/// <returns>Configurable pages</returns>
		public Task<IConfigurablePage[]> GetConfigurablePages()
		{
			return Task.FromResult(new IConfigurablePage[]
			{
				new ConfigurablePage("Tesseract OCR", "/Tesseract/Api.md")
			});
		}

		/// <summary>
		/// Path of executable file.
		/// </summary>
		public string ExecutablePath => tesseractExe;

		/// <summary>
		/// Path to folder with images.
		/// </summary>
		public string ImagesPath = imagesFolder;

		/// <summary>
		/// If the Tesseract executable application was found.
		/// </summary>
		public bool ExeFound => exeFound;

		/// <summary>
		/// Sets the installation folder of Tesseract.
		/// </summary>
		/// <param name="ExePath">Path to executable file.</param>
		/// <param name="ImagesFolder">Optional path to folder hosting images.</param>
		/// <exception cref="Exception">If trying to set the installation folder to a different folder than the one set previously.
		/// The folder can only be set once, for security reasons.</exception>
		public static void SetInstallationPaths(string ExePath, string ImagesFolder)
		{
			if (!string.IsNullOrEmpty(tesseractExe) && ExePath != tesseractExe)
				throw new Exception("Tesseract executable path has already been set.");

			tesseractExe = ExePath;
			tesseractFolder = Path.GetDirectoryName(ExePath);
			tesseractDataFolder = Path.Combine(tesseractFolder, "tessdata");
			imagesFolder = ImagesFolder;
			hasImagesFolder = !string.IsNullOrEmpty(imagesFolder);
			exeFound = true;

			if (hasImagesFolder)
			{
				if (!Directory.Exists(imagesFolder))
					Directory.CreateDirectory(imagesFolder);

				DeleteOldFiles(TimeSpan.FromDays(7));
			}
		}

		private static void DeleteOldFiles(object P)
		{
			if (P is TimeSpan MaxAge)
				DeleteOldFiles(MaxAge, true);
		}

		/// <summary>
		/// Deletes generated files older than <paramref name="MaxAge"/>.
		/// </summary>
		/// <param name="MaxAge">Age limit.</param>
		/// <param name="Reschedule">If rescheduling should be done.</param>
		public static void DeleteOldFiles(TimeSpan MaxAge, bool Reschedule)
		{
			DateTime Limit = DateTime.Now - MaxAge;
			int Count = 0;

			DirectoryInfo ImagesFolder = new DirectoryInfo(imagesFolder);
			FileInfo[] Files = ImagesFolder.GetFiles("*.*");

			foreach (FileInfo FileInfo in Files)
			{
				if (FileInfo.LastAccessTime < Limit)
				{
					try
					{
						File.Delete(FileInfo.FullName);
						Count++;
					}
					catch (Exception ex)
					{
						Log.Error("Unable to delete old file: " + ex.Message, FileInfo.FullName);
					}
				}
			}

			if (Count > 0)
				Log.Informational(Count.ToString() + " old file(s) deleted.", imagesFolder);

			if (Reschedule)
			{
				lock (rnd)
				{
					scheduler.Add(DateTime.Now.AddDays(rnd.NextDouble() * 2), DeleteOldFiles, MaxAge);
				}
			}
		}

		/// <summary>
		/// Searches for the installation folder on the local machine.
		/// </summary>
		/// <returns>Installation folder, if found, null otherwise.</returns>
		public static string SearchForInstallationFolder()
		{
			string InstallationFolder;

			InstallationFolder = SearchForInstallationFolder(Environment.SpecialFolder.ProgramFilesX86);
			if (string.IsNullOrEmpty(InstallationFolder))
			{
				InstallationFolder = SearchForInstallationFolder(Environment.SpecialFolder.ProgramFiles);
				if (string.IsNullOrEmpty(InstallationFolder))
				{
					InstallationFolder = SearchForInstallationFolder(Environment.SpecialFolder.Programs);
					if (string.IsNullOrEmpty(InstallationFolder))
					{
						InstallationFolder = SearchForInstallationFolder(Environment.SpecialFolder.CommonProgramFilesX86);
						if (string.IsNullOrEmpty(InstallationFolder))
						{
							InstallationFolder = SearchForInstallationFolder(Environment.SpecialFolder.CommonProgramFiles);
							if (string.IsNullOrEmpty(InstallationFolder))
								InstallationFolder = SearchForInstallationFolder(Environment.SpecialFolder.CommonPrograms);
						}
					}
				}
			}

			return InstallationFolder;
		}

		private static string SearchForInstallationFolder(Environment.SpecialFolder SpecialFolder)
		{
			string Folder;

			try
			{
				Folder = Environment.GetFolderPath(SpecialFolder);
			}
			catch (Exception)
			{
				return null; // Folder not defined for the operating system.
			}

			string Result = SearchForInstallationFolder(Folder);

			if (string.IsNullOrEmpty(Result) && !string.IsNullOrEmpty(Gateway.RuntimeFolder))
				Result = SearchForInstallationFolder(Path.Combine(Gateway.RuntimeFolder, SpecialFolder.ToString()));

			return Result;
		}

		private static string SearchForInstallationFolder(string Folder)
		{
			if (string.IsNullOrEmpty(Folder))
				return null;

			if (!Directory.Exists(Folder))
				return null;

			string FolderName;
			string[] SubFolders;

			try
			{
				SubFolders = Directory.GetDirectories(Folder);
			}
			catch (UnauthorizedAccessException)
			{
				return null;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				return null;
			}

			foreach (string SubFolder in SubFolders)
			{
				try
				{
					FolderName = Path.GetFileName(SubFolder);
					if (!FolderName.StartsWith(FolderPrefix, StringComparison.CurrentCultureIgnoreCase))
						continue;

					string ExePath = Path.Combine(SubFolder, ExecutableName);
					if (File.Exists(ExePath))
						return ExePath;
				}
				catch (Exception)
				{
					continue;	// Ignore. Some folders might be protected.
				}
			}

			return null;
		}

		/// <summary>
		/// Checks that an image can be passed on to Tesseract. The Content-Type must be recognized, and the content must be
		/// possible to decode.
		/// </summary>
		/// <param name="Image">Binary representation of image.</param>
		/// <param name="ContentType">Content-Type of image representation.</param>
		/// <exception cref="UnsupportedMediaTypeException">If the image cannot be passed on to Tesseract.</exception>
		private static async Task CheckImage(byte[] Image, string ContentType)
		{
			if (!IsImage(Image))
				throw new UnsupportedMediaTypeException("Image format not supported.");

			object Decoded = null;

			try
			{
				InternetContent.ParseContentType(ref ContentType, out _, out _);
				ContentType = ContentType.ToLowerInvariant();

				if (ContentType.StartsWith("image/") && InternetContent.Decodes(ContentType, out _, out _))
				{
					ContentResponse Content = await InternetContent.DecodeAsync(ContentType, Image, null);
					Decoded = Content.HasError ? null : Content.Decoded;
				}
			}
			catch (Exception)
			{
				// Content-Type, or image, cannot be decoded.
			}

			if (Decoded is null)
				throw new UnsupportedMediaTypeException("Content-Type not recognized, or image cannot be decoded.");

			if (Decoded is IDisposable Disposable)
				Disposable.Dispose();
		}

		/// <summary>
		/// Checks if binary data starts as an image in a format known to Tesseract. Tesseract treats all other data as a list
		/// of names of files on the machine, reads these files, and returns the text it finds in them. The signatures must
		/// therefore be at least as long as the ones Tesseract looks for. That the data can be decoded is not sufficient,
		/// as there are image formats that can be decoded, but are not known to Tesseract.
		/// </summary>
		/// <param name="Image">Binary representation of image.</param>
		/// <returns>If the data starts as an image known to Tesseract.</returns>
		private static bool IsImage(byte[] Image)
		{
			if (Image is null || Image.Length < 12) // Tesseract does not look for a signature in shorter files.
				return false;

			return StartsWith(Image, 0, 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a) ||  // PNG
				StartsWith(Image, 0, 0xff, 0xd8) ||                                         // JPEG
				StartsWith(Image, 0, 0x49, 0x49, 0x2a, 0x00) ||                             // TIFF, little-endian
				StartsWith(Image, 0, 0x4d, 0x4d, 0x00, 0x2a) ||                             // TIFF, big-endian
				StartsWith(Image, 0, 0x42, 0x4d) ||                                         // BMP
				StartsWith(Image, 0, 0x47, 0x49, 0x46, 0x38, 0x37, 0x61) ||                 // GIF87a
				StartsWith(Image, 0, 0x47, 0x49, 0x46, 0x38, 0x39, 0x61) ||                 // GIF89a
				(StartsWith(Image, 0, 0x52, 0x49, 0x46, 0x46) &&                            // WebP
				StartsWith(Image, 8, 0x57, 0x45, 0x42, 0x50));
		}

		private static bool StartsWith(byte[] Data, int Offset, params byte[] Signature)
		{
			if (Data.Length < Offset + Signature.Length)
				return false;

			for (int i = 0; i < Signature.Length; i++)
			{
				if (Data[Offset + i] != Signature[i])
					return false;
			}

			return true;
		}

		/// <summary>
		/// Performs OCR on an image.
		/// </summary>
		/// <param name="Image">Binary representation of image.</param>
		/// <param name="ContentType">Content-Type of image representation.</param>
		/// <param name="PageSegmentationMode">Optional Page segmentation mode.</param>
		/// <param name="Language">Optional language.</param>
		/// <returns>Decoded text.</returns>
		public Task<string> PerformOcr(byte[] Image, string ContentType, string PageSegmentationMode, string Language)
		{
			if (Enum.TryParse(PageSegmentationMode, out PageSegmentationMode ParsedPageSegmentationMode))
				return this.PerformOcr(Image, ContentType, ParsedPageSegmentationMode, Language);
			else
				return this.PerformOcr(Image, ContentType, (PageSegmentationMode?)null, Language);
		}

		/// <summary>
		/// Performs OCR on an image.
		/// </summary>
		/// <param name="Image">Binary representation of image.</param>
		/// <param name="ContentType">Content-Type of image representation.</param>
		/// <param name="PageSegmentationMode">Optional Page segmentation mode.</param>
		/// <param name="Language">Optional language.</param>
		/// <returns>Decoded text.</returns>
		public async Task<string> PerformOcr(byte[] Image, string ContentType, PageSegmentationMode? PageSegmentationMode,
			string Language)
		{
			// Note: It is not sufficient to pass the language as one argument to Tesseract. Windows converts the command line
			// to the ANSI code page before Tesseract reads it. Characters such as the fullwidth quotation mark (U+FF02) become
			// ordinary quotation marks in that conversion, and what follows them becomes options of its own.

			if (!string.IsNullOrEmpty(Language) && !languages.IsMatch(Language))
				throw new BadRequestException("Invalid language.");

			await CheckImage(Image, ContentType);

			string Extension = InternetContent.GetFileExtension(ContentType);
			TemporaryFile TempFile = null;
			string ResultFileName = null;
			string FileName;

			try
			{
				if (hasImagesFolder)
				{
					string Hash = Hashes.ComputeSHA256HashString(Image);
					FileName = Path.Combine(imagesFolder, Path.ChangeExtension(Hash, Extension));
				}
				else
				{
					TempFile = new TemporaryFile(Path.ChangeExtension(Path.GetTempFileName(), Extension));
					await TempFile.WriteAsync(Image, 0, Image.Length);

					FileName = TempFile.FileName;
				}

				ResultFileName = FileName + ".txt";

				if (!(imagesFolder is null) && File.Exists(ResultFileName))
					return await Files.ReadAllTextAsync(ResultFileName);
				else
				{
					if (!string.IsNullOrEmpty(imagesFolder))
						await Files.WriteAllBytesAsync(FileName, Image);

					ProcessStartInfo ProcessInformation = new ProcessStartInfo()
					{
						FileName = tesseractExe,
						UseShellExecute = false,
						RedirectStandardError = true,
						RedirectStandardOutput = true,
						WorkingDirectory = tesseractFolder,
						CreateNoWindow = true,
						WindowStyle = ProcessWindowStyle.Hidden
					};

					ProcessInformation.ArgumentList.Add(FileName);
					ProcessInformation.ArgumentList.Add(FileName);

					if (!string.IsNullOrEmpty(Language))
					{
						ProcessInformation.ArgumentList.Add("-l");
						ProcessInformation.ArgumentList.Add(Language);
					}

					if (PageSegmentationMode.HasValue)
					{
						ProcessInformation.ArgumentList.Add("--psm");
						ProcessInformation.ArgumentList.Add(((int)PageSegmentationMode.Value).ToString());
					}

					if (!string.IsNullOrEmpty(tesseractDataFolder))
					{
						ProcessInformation.ArgumentList.Add("--tessdata-dir");
						ProcessInformation.ArgumentList.Add(tesseractDataFolder);
					}

					Process P = new Process();
					TaskCompletionSource<string> ResultSource = new TaskCompletionSource<string>();

					P.ErrorDataReceived += (Sender, e) =>
					{
						Log.Error("Unable to perform OCR: " + e.Data);
						ResultSource.TrySetResult(null);
					};

					P.Exited += async (Sender, e) =>
					{
						try
						{
							if (P.ExitCode != 0)
							{
								string ErrorText = await P.StandardError.ReadToEndAsync();
								Log.Error("Unable to perform OCR. Exit code: " + P.ExitCode.ToString() + "\r\n\r\n" + ErrorText);
								ResultSource.TrySetResult(null);
							}
							else
							{
								string Result = await Files.ReadAllTextAsync(ResultFileName);
								ResultSource.TrySetResult(Result);
							}
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					};

					Task _ = Task.Delay(10000).ContinueWith(Prev => ResultSource.TrySetException(new TimeoutException("Tesseract process did not terminate properly.")));

					P.StartInfo = ProcessInformation;
					P.EnableRaisingEvents = true;
					P.Start();

					string Text = null;

					try
					{
						Text = await ResultSource.Task;
					}
					finally
					{
						if (Text is null)
							StopProcess(P, ResultFileName);
					}

					return Text;
				}
			}
			finally
			{
				if (!(TempFile is null))
				{
					TempFile.Dispose();

					if (!string.IsNullOrEmpty(ResultFileName))
						File.Delete(ResultFileName);
				}
			}
		}

		/// <summary>
		/// Stops a Tesseract process that did not provide a result, if it is still running, and deletes the file it created
		/// for the result. If the file remained, it would be returned as the result, the next time the same image is sent.
		/// </summary>
		/// <param name="Process">Tesseract process.</param>
		/// <param name="ResultFileName">Name of the file created for the result.</param>
		private static void StopProcess(Process Process, string ResultFileName)
		{
			try
			{
				if (!Process.HasExited)
				{
					Process.Kill();
					Process.WaitForExit(5000);  // The file cannot be deleted before the process has terminated.
				}

				File.Delete(ResultFileName);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}
	}
}
