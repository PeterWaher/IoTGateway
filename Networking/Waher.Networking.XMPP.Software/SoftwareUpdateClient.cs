using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Getters;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Runtime.IO;
using Waher.Runtime.Temporary;

namespace Waher.Networking.XMPP.Software
{
	/// <summary>
	/// Implements an XMPP interface for remote software updates.
	/// 
	/// The interface is defined in the Neuro-Foundation XMPP IoT extensions:
	/// https://neuro-foundation.io
	/// </summary>
	public class SoftwareUpdateClient : XmppExtension
	{
		/// <summary>
		/// Subscribing to a wildcard allows you to receive events when any software package is updated.
		/// </summary>
		public const string Wildcard = "*";

		private const string DownloadFolderPrefix = "Download.";

		private readonly string componentAddress;
		private readonly string packageFolder;
		private readonly Random rnd = new Random();

		/// <summary>
		/// urn:ieee:iot:swu:1.0
		/// </summary>
		public const string NamespaceSoftwareUpdatesIeeeV1 = "urn:ieee:iot:swu:1.0";

		/// <summary>
		/// urn:nf:iot:swu:1.0
		/// </summary>
		public const string NamespaceSoftwareUpdatesNeuroFoundationV1 = "urn:nf:iot:swu:1.0";

		/// <summary>
		/// Current namespace for software updates.
		/// </summary>
		public const string NamespaceSoftwareUpdatesCurrent = NamespaceSoftwareUpdatesNeuroFoundationV1;

		/// <summary>
		/// Namespaces supported for software updates.
		/// </summary>
		public static readonly string[] NamespacesSoftwareUpdates = new string[]
		{
			NamespaceSoftwareUpdatesIeeeV1,
			NamespaceSoftwareUpdatesNeuroFoundationV1
		};

		/// <summary>
		/// Implements an XMPP interface for remote software updates.
		/// 
		/// The interface is defined in the Neuro-Foundation XMPP IoT extensions:
		/// https://neuro-foundation.io
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="ComponentAddress">Component XMPP Address.</param>
		/// <param name="PackageFolder">Folder with package files.</param>
		public SoftwareUpdateClient(XmppClient Client, string ComponentAddress, string PackageFolder)
			: base(Client)
		{
			this.componentAddress = ComponentAddress;
			this.packageFolder = PackageFolder;

			if (!Directory.Exists(PackageFolder))
				Directory.CreateDirectory(PackageFolder);

			#region Neuro-Foundation V1

			this.Client.RegisterMessageHandler("packageInfo", NamespaceSoftwareUpdatesNeuroFoundationV1, this.PackageNotificationHandler, true);
			this.Client.RegisterMessageHandler("packageDeleted", NamespaceSoftwareUpdatesNeuroFoundationV1, this.PackageDeletedNotificationHandler, false);

			#endregion

			#region IEEE V1

			this.Client.RegisterMessageHandler("packageInfo", NamespaceSoftwareUpdatesIeeeV1, this.PackageNotificationHandler, true);
			this.Client.RegisterMessageHandler("packageDeleted", NamespaceSoftwareUpdatesIeeeV1, this.PackageDeletedNotificationHandler, false);

			#endregion
		}

		/// <inheritdoc/>
		public override void Dispose()
		{
			#region Neuro-Foundation V1

			this.Client.UnregisterMessageHandler("packageInfo", NamespaceSoftwareUpdatesNeuroFoundationV1, this.PackageNotificationHandler, true);
			this.Client.UnregisterMessageHandler("packageDeleted", NamespaceSoftwareUpdatesNeuroFoundationV1, this.PackageDeletedNotificationHandler, false);

			#endregion

			#region IEEE V1

			this.Client.UnregisterMessageHandler("packageInfo", NamespaceSoftwareUpdatesIeeeV1, this.PackageNotificationHandler, true);
			this.Client.UnregisterMessageHandler("packageDeleted", NamespaceSoftwareUpdatesIeeeV1, this.PackageDeletedNotificationHandler, false);

			#endregion
		
			base.Dispose();
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => new string[] { };

		/// <summary>
		/// Component XMPP address.
		/// </summary>
		public string ComponentAddress => this.componentAddress;

		/// <summary>
		/// Folder of downloaded packages.
		/// </summary>
		public string PackageFolder => this.packageFolder;

		/// <summary>
		/// Gets information about a software package.
		/// </summary>
		/// <param name="FileName">Filename of software package.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetPackageInformation(string FileName, EventHandlerAsync<PackageEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getPackageInfo xmlns='");
			Xml.Append(NamespaceSoftwareUpdatesCurrent);
			Xml.Append("' fileName='");
			Xml.Append(XML.Encode(FileName));
			Xml.Append("'/>");

			return this.client.SendIqGet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				XmlElement E = e.FirstElement;
				Package PackageInfo = null;

				if (e.Ok && !(E is null) && E.LocalName == "packageInfo")
					PackageInfo = Package.Parse(E);
				else
					e.Ok = false;

				PackageEventArgs e2 = new PackageEventArgs(PackageInfo, e);
				await Callback.Raise(this, e2);

			}, State);
		}

		/// <summary>
		/// Gets information about a software package.
		/// </summary>
		/// <param name="FileName">Filename of software package.</param>
		/// <returns>Information about software package.</returns>
		/// <exception cref="Exception">If information about package was not accessible or granted.</exception>
		public async Task<Package> GetPackageInformationAsync(string FileName)
		{
			TaskCompletionSource<Package> Result = new TaskCompletionSource<Package>();

			await this.GetPackageInformation(FileName, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Package);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get package information."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Gets information about available software packages.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetPackagesInformation(EventHandlerAsync<PackagesEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getPackages xmlns='");
			Xml.Append(NamespaceSoftwareUpdatesCurrent);
			Xml.Append("'/>");

			return this.client.SendIqGet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				XmlElement E = e.FirstElement;
				Package[] PackagesInfo = null;

				if (e.Ok && !(E is null) && E.LocalName == "packages")
				{
					List<Package> Packages = new List<Package>();

					foreach (XmlNode N in E.ChildNodes)
					{
						if (N is XmlElement E2 && E2.LocalName == "packageInfo")
							Packages.Add(Package.Parse(E2));
					}

					PackagesInfo = Packages.ToArray();
				}
				else
					e.Ok = false;

				PackagesEventArgs e2 = new PackagesEventArgs(PackagesInfo, e);
				await Callback.Raise(this, e2);

			}, State);
		}

		/// <summary>
		/// Gets information about available software packages.
		/// </summary>
		/// <returns>Information about available software packages.</returns>
		/// <exception cref="Exception">If information about packages were not accessible or granted.</exception>
		public async Task<Package[]> GetPackagesAsync()
		{
			TaskCompletionSource<Package[]> Result = new TaskCompletionSource<Package[]>();

			await this.GetPackagesInformation((Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Packages);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get packages."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Subscribes to updates to a given software package.
		/// </summary>
		/// <param name="FileName">Filename of software package. If using a <see cref="Wildcard"/>,
		/// events will be received when any software package is updated.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task Subscribe(string FileName, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<subscribe xmlns='");
			Xml.Append(NamespaceSoftwareUpdatesCurrent);
			Xml.Append("' fileName='");
			Xml.Append(XML.Encode(FileName));
			Xml.Append("'/>");

			return this.client.SendIqSet(this.componentAddress, Xml.ToString(), Callback, State);
		}

		/// <summary>
		/// Subscribes to updates to a given software package.
		/// </summary>
		/// <param name="FileName">Filename of software package. If using a <see cref="Wildcard"/>,
		/// events will be received when any software package is updated.</param>
		/// <exception cref="Exception">If subscription could not be performed.</exception>
		public async Task SubscribeAsync(string FileName)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			await this.Subscribe(FileName, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(true);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to subscribe to software updates for " + FileName + "."));

				return Task.CompletedTask;

			}, null);

			await Result.Task;
		}

		/// <summary>
		/// Unsubscribes to updates to a given software package.
		/// </summary>
		/// <param name="FileName">Filename of software package. If using a <see cref="Wildcard"/>,
		/// events will be received when any software package is updated.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task Unsubscribe(string FileName, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<unsubscribe xmlns='");
			Xml.Append(NamespaceSoftwareUpdatesCurrent);
			Xml.Append("' fileName='");
			Xml.Append(XML.Encode(FileName));
			Xml.Append("'/>");

			return this.client.SendIqSet(this.componentAddress, Xml.ToString(), Callback, State);
		}

		/// <summary>
		/// Unsubscribes to updates to a given software package.
		/// </summary>
		/// <param name="FileName">Filename of software package. If using a <see cref="Wildcard"/>,
		/// events will be received when any software package is updated.</param>
		/// <exception cref="Exception">If unsubscription could not be performed.</exception>
		public async Task UnsubscribeAsync(string FileName)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			await this.Unsubscribe(FileName, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(true);
				else
				{
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to unsubscribe from software updates for " + FileName + "."));
				}

				return Task.CompletedTask;

			}, null);

			await Result.Task;
		}

		/// <summary>
		/// Gets current software update subscriptions.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetSubscriptions(EventHandlerAsync<SubscriptionsEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getSubscriptions xmlns='");
			Xml.Append(NamespaceSoftwareUpdatesCurrent);
			Xml.Append("'/>");

			return this.client.SendIqGet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				XmlElement E = e.FirstElement;
				string[] FileNames = null;

				if (e.Ok && !(E is null) && E.LocalName == "subscriptions")
				{
					List<string> Subscriptions = new List<string>();

					foreach (XmlNode N in E.ChildNodes)
					{
						if (N is XmlElement E2 && E2.LocalName == "subscription")
							Subscriptions.Add(E2.InnerText);
					}

					FileNames = Subscriptions.ToArray();
				}
				else
					e.Ok = false;

				SubscriptionsEventArgs e2 = new SubscriptionsEventArgs(FileNames, e);
				await Callback.Raise(this, e2);
			}, State);
		}

		/// <summary>
		/// Gets current software update subscriptions.
		/// </summary>
		/// <returns>Array of file names of software packages with active subscriptions.</returns>
		/// <exception cref="Exception">If list of subscriptions could not be accessed or granted.</exception>
		public async Task<string[]> GetSubscriptionsAsync()
		{
			TaskCompletionSource<string[]> Result = new TaskCompletionSource<string[]>();

			await this.GetSubscriptions((Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.FileNames);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get list of current subscriptions."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		private async Task PackageNotificationHandler(object Sender, MessageEventArgs e)
		{
			if (string.Compare(e.From, this.componentAddress, true) != 0)
			{
				this.client.Warning("Discarding package notification. Expected source: " + this.componentAddress + ". Actual source: " + e.From);
				return;
			}

			Package PackageInfo = Package.Parse(e.Content);
			PackageUpdatedEventArgs e2 = new PackageUpdatedEventArgs(PackageInfo, e);

			await this.OnSoftwareUpdated.Raise(this, e2, false);

			if (e2.Download)
			{
				Task _ = Task.Run(() => this.Download(PackageInfo, e));
			}
		}

		private async Task Download(Package PackageInfo, MessageEventArgs e)
		{
			try
			{
				string FileName = await this.DownloadPackageAsync(PackageInfo, null, GetDefaultRemoteCertificateValidator(PackageInfo), e);

				await this.OnSoftwareDownloaded.Raise(this, new PackageFileEventArgs(PackageInfo, FileName, e));
			}
			catch (Exception ex)
			{
				Log.Exception(ex, PackageInfo.FileName);
			}
		}

		/// <summary>
		/// Downloads a software package. If an error can be temporary, a new attempt is made later. See <see cref="OnSoftwareDownloadRetry"/>.
		/// The package is validated before it replaces an earlier version of the package. See <see cref="OnSoftwareValidation"/>.
		/// </summary>
		/// <param name="PackageInfo">Information about the software package.</param>
		/// <returns>Filename of downloaded file.</returns>
		/// <exception cref="GenericException">If package no longer exists, or is not accessible, and therefore could not be downloaded, or if
		/// its signature or file name is not valid.</exception>
		public Task<string> DownloadPackageAsync(Package PackageInfo)
		{
			return this.DownloadPackageAsync(PackageInfo, null);
		}

		/// <summary>
		/// Downloads a software package. If an error can be temporary, a new attempt is made later. See <see cref="OnSoftwareDownloadRetry"/>.
		/// The package is validated before it replaces an earlier version of the package. See <see cref="OnSoftwareValidation"/>.
		/// </summary>
		/// <param name="PackageInfo">Information about the software package.</param>
		/// <param name="Destination">Optional destination. Content will be output to this stream. If not provided, a new temporary stream will be created.
		/// The stream is emptied before a failed download is retried.</param>
		/// <returns>Filename of downloaded file.</returns>
		/// <exception cref="GenericException">If package no longer exists, or is not accessible, and therefore could not be downloaded, or if
		/// its signature or file name is not valid.</exception>
		public Task<string> DownloadPackageAsync(Package PackageInfo, TemporaryStream Destination)
		{
			return this.DownloadPackageAsync(PackageInfo, Destination, GetDefaultRemoteCertificateValidator(PackageInfo));
		}

		private static EventHandler<RemoteCertificateEventArgs> GetDefaultRemoteCertificateValidator(Package PackageInfo)
		{
			if (PackageInfo.Url.StartsWith("https://localhost:") ||
				PackageInfo.Url.StartsWith("https://localhost/"))
			{
				return TrustLocalhost;
			}
			else
				return null;
		}

		private static void TrustLocalhost(object Sender, RemoteCertificateEventArgs e)
		{
			e.IsValid = true;
		}

		/// <summary>
		/// Downloads a software package. If an error can be temporary, a new attempt is made later. See <see cref="OnSoftwareDownloadRetry"/>.
		/// The package is validated before it replaces an earlier version of the package. See <see cref="OnSoftwareValidation"/>.
		/// </summary>
		/// <param name="PackageInfo">Information about the software package.</param>
		/// <param name="Destination">Optional destination. Content will be output to this stream. If not provided, a new temporary stream will be created.
		/// The stream is emptied before a failed download is retried.</param>
		/// <param name="RemoteCertificateValidator">Optional validator of remote certificates.</param>
		/// <returns>Filename of downloaded file.</returns>
		/// <exception cref="GenericException">If package no longer exists, or is not accessible, and therefore could not be downloaded, or if
		/// its signature or file name is not valid.</exception>
		public Task<string> DownloadPackageAsync(Package PackageInfo, TemporaryStream Destination,
			EventHandler<RemoteCertificateEventArgs> RemoteCertificateValidator)
		{
			return this.DownloadPackageAsync(PackageInfo, Destination, RemoteCertificateValidator, null);
		}

		private async Task<string> DownloadPackageAsync(Package PackageInfo, TemporaryStream Destination,
			EventHandler<RemoteCertificateEventArgs> RemoteCertificateValidator, MessageEventArgs e)
		{
			string FileName = this.GetFileName(PackageInfo);
			int MaxRetryDelayMinutes = 5;

			while (true)
			{
				Exception Error = null;

				try
				{
					ContentStreamResponse Content = await InternetContent.GetTempStreamAsync(
						new Uri(PackageInfo.Url), null, RemoteCertificateValidator, 120000, Destination);

					if (Content.HasError)
						Error = Content.Error;
					else if (await this.SavePackage(PackageInfo, Content.Encoded, FileName, e))
						return FileName;
				}
				catch (Exception ex)
				{
					Error = ex;
				}

				if (Error is null)
					throw new GenericException("Package with invalid signature downloaded and deleted.", EventType.Warning, PackageInfo.FileName);

				GenericException DownloadError = GetDownloadError(PackageInfo, Error);

				if (Error is WebException WebError && (int)WebError.StatusCode < 500)
					throw DownloadError;

				if (!(Destination is null))
				{
					Destination.Position = 0;	// The next attempt downloads the entire file again.
					Destination.SetLength(0);
				}

				TimeSpan Delay;

				lock (this.rnd)
				{
					Delay = TimeSpan.FromSeconds(this.rnd.Next(1, MaxRetryDelayMinutes * 60));

					MaxRetryDelayMinutes <<= 1;
					if (MaxRetryDelayMinutes > 1440)
						MaxRetryDelayMinutes = 1440;    // Try at least once a day.
				}

				Log.Warning("Unable to download new package from server. A new attempt will be made.", PackageInfo.FileName,
					DownloadError.Tags.Join(new KeyValuePair<string, object>("Delay", Delay)));

				await this.OnSoftwareDownloadRetry.Raise(this, new PackageRetryEventArgs(PackageInfo, DownloadError, Delay));
				await Task.Delay(Delay);
			}
		}

		private static GenericException GetDownloadError(Package PackageInfo, Exception Error)
		{
			List<KeyValuePair<string, object>> Tags = new List<KeyValuePair<string, object>>();
			string Message = Error.Message;

			if (Error is WebException WebError)
				Tags.Add(new KeyValuePair<string, object>("Status Code", (int)WebError.StatusCode));
			else if (Error is HttpRequestException && !(Error.InnerException is null) && !Message.Contains(Error.InnerException.Message))
				Message += " " + Error.InnerException.Message;	// Contains the reason, such as an expired certificate.

			Tags.Add(new KeyValuePair<string, object>("Message", Message));

			return new GenericException("Unable to download new package from server.", Error, null, PackageInfo.FileName,
				null, null, null, null, null, Tags.ToArray());
		}

		private string GetFileName(Package PackageInfo)
		{
			// The name comes from the server. It must not refer to a file in another folder, or to another package. (In Windows, packages
			// also have short names, such as EXAMPL~1.PAC.)

			if (!Files.IsSafeName(PackageInfo.FileName))
				throw new GenericException("Invalid file name of software package.", EventType.Warning, PackageInfo.FileName);

			return Path.Combine(this.packageFolder, PackageInfo.FileName);
		}

		private async Task<bool> SavePackage(Package PackageInfo, Stream Data, string FileName, MessageEventArgs e)
		{
			// An earlier version of the package can be waiting to be installed, and must not be replaced until the new one has been validated.
			// Until then, the new one is kept in a folder of its own, with the same file name, since event handlers can use the name.

			string Folder = Path.Combine(this.packageFolder, DownloadFolderPrefix + Guid.NewGuid().ToString("N"));
			string NewFileName = Path.Combine(Folder, PackageInfo.FileName);

			Directory.CreateDirectory(Folder);
			try
			{
				this.DeleteInterruptedDownloads();

				using (Stream Output = File.Create(NewFileName))
				{
					Data.Position = 0;
					await Data.CopyToAsync(Output);
				}

				if (!await this.IsValid(new PackageFileEventArgs(PackageInfo, NewFileName, e)))
					return false;

				if (File.Exists(FileName))
					File.Replace(NewFileName, FileName, null, true);
				else
					File.Move(NewFileName, FileName);

				return true;
			}
			finally
			{
				DeleteFolder(Folder);
			}
		}

		private async Task<bool> IsValid(PackageFileEventArgs e)
		{
			EventHandlerAsync<PackageFileEventArgs> EventHandlers = this.OnSoftwareValidation;
			if (EventHandlers is null)
				return true;

			// All event handlers must accept the package. Raising the event once only gives the result of the last asynchronous one.

			foreach (EventHandlerAsync<PackageFileEventArgs> EventHandler in EventHandlers.GetInvocationList())
			{
				if (!await EventHandler.Raise(this, e, false))
					return false;
			}

			return true;
		}

		private void DeleteInterruptedDownloads()
		{
			// Downloads delete their own folders, unless the application ends first.

			foreach (string Folder in Directory.GetDirectories(this.packageFolder, DownloadFolderPrefix + "*"))
			{
				if (Guid.TryParse(Path.GetExtension(Folder).TrimStart('.'), out Guid _) &&
					Directory.GetLastWriteTimeUtc(Folder) < DateTime.UtcNow.AddDays(-1))
				{
					DeleteFolder(Folder);
				}
			}
		}

		private static void DeleteFolder(string Folder)
		{
			try
			{
				Directory.Delete(Folder, true);
			}
			catch (Exception ex)
			{
				Log.Error("Unable to delete folder: " + ex.Message, Folder);
			}
		}

		/// <summary>
		/// Event raised when new software has been made available on the server. Only events from the software package component
		/// will be raised. The event arguments contains a property to control if the software package is to be downloaded or not.
		/// </summary>
		public event EventHandlerAsync<PackageUpdatedEventArgs> OnSoftwareUpdated = null;

		/// <summary>
		/// Event raised just after physically downloading a file, but before raising the 
		/// <see cref="OnSoftwareDownloaded"/> event. Can be used by clients to validate
		/// the signature of the file. If the signature is found to be invalid, an exception
		/// must be thrown by the event handler.
		///
		/// The event is also raised for files downloaded using
		/// <see cref="DownloadPackageAsync(Package)"/>. The file is a temporary file, with the
		/// same name as the package. An earlier version of the package is not replaced until
		/// the new version has been validated.
		///
		/// All files are accepted, if there is no event handler. Files can be downloaded until
		/// the application ends. Do not remove the event handler when it is closing.
		/// 
		/// Note that the software client does not know how to validate files. It only provides 
		/// information about the signature used by the packet creator. How to interpret the 
		/// signature, is packet/manufacturer-specific.
		/// </summary>
		public event EventHandlerAsync<PackageFileEventArgs> OnSoftwareValidation = null;

		/// <summary>
		/// Event raised when new software has been downloaded.
		/// </summary>
		public event EventHandlerAsync<PackageFileEventArgs> OnSoftwareDownloaded = null;

		/// <summary>
		/// Event raised when a software package could not be downloaded, and a new attempt will be made later. This is done for errors that
		/// can be temporary: if the server cannot be reached, stops responding or reports an internal error, or if the file cannot be saved.
		/// </summary>
		public event EventHandlerAsync<PackageRetryEventArgs> OnSoftwareDownloadRetry = null;

		private async Task PackageDeletedNotificationHandler(object Sender, MessageEventArgs e)
		{
			if (string.Compare(e.From, this.componentAddress, true) != 0)
				return;

			Package PackageInfo = Package.Parse(e.Content);
			PackageDeletedEventArgs e2 = new PackageDeletedEventArgs(PackageInfo, e);
			await this.OnSoftwareDeleted.Raise(this, e2, false);

			if (e2.Delete)
			{
				try
				{
					string FileName = this.GetFileName(PackageInfo);

					if (File.Exists(FileName))
					{
						File.Delete(FileName);

						await this.OnDownloadedSoftwareDeleted.Raise(this, new PackageFileEventArgs(PackageInfo, FileName, e));
					}
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		/// <summary>
		/// Event raised when a software package has been deleted on the server. Only events from the software package component
		/// will be raised. The event arguments contains a property to control if the software package is to be deleted or not.
		/// </summary>
		public event EventHandlerAsync<PackageDeletedEventArgs> OnSoftwareDeleted = null;

		/// <summary>
		/// Event raised when a local software package file has been deleted.
		/// </summary>
		public event EventHandlerAsync<PackageFileEventArgs> OnDownloadedSoftwareDeleted = null;

	}
}
