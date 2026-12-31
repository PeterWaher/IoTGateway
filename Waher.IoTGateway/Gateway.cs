using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using Waher.Content;
using Waher.Content.Emoji.Emoji1;
using Waher.Content.Html;
using Waher.Content.Images;
using Waher.Content.Markdown;
using Waher.Content.Markdown.GraphViz;
using Waher.Content.Markdown.Layout2D;
using Waher.Content.Markdown.PlantUml;
using Waher.Content.Markdown.Rendering;
using Waher.Content.Markdown.Web;
using Waher.Content.Markdown.Web.WebScript;
using Waher.Content.SystemFiles;
using Waher.Content.Text;
using Waher.Content.Xml;
using Waher.Content.Xsl;
using Waher.Content.Zip;
using Waher.Events;
using Waher.Events.Files;
using Waher.Events.Filter;
using Waher.Events.MQTT;
using Waher.Events.Persistence;
using Waher.Events.Pipe;
using Waher.Events.Queue;
using Waher.Events.Socket;
using Waher.Events.Syslog;
using Waher.Events.WebHook;
using Waher.Events.XMPP;
using Waher.Groups;
using Waher.IoTGateway.Cssx;
using Waher.IoTGateway.Events;
using Waher.IoTGateway.Exceptions;
using Waher.IoTGateway.Htmlx;
using Waher.IoTGateway.Jsx;
using Waher.IoTGateway.Setup;
using Waher.IoTGateway.Setup.Legal;
using Waher.IoTGateway.WebResources;
using Waher.IoTGateway.WebResources.ExportFormats;
using Waher.Jobs;
using Waher.Mcp.Contract;
using Waher.Mcp.Feedback;
using Waher.Mcp.Files;
using Waher.Mcp.Identity;
using Waher.Mcp.Models;
using Waher.Mcp.Xmpp;
using Waher.Networking;
using Waher.Networking.CoAP;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.Authentication;
using Waher.Networking.HTTP.ContentEncodings;
using Waher.Networking.HTTP.HeaderFields;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.MQTT;
using Waher.Networking.PeerToPeer;
using Waher.Networking.Sniffers;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.Avatar;
using Waher.Networking.XMPP.Concentrator;
using Waher.Networking.XMPP.Contracts;
using Waher.Networking.XMPP.Contracts.EventArguments;
using Waher.Networking.XMPP.Control;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.Geo;
using Waher.Networking.XMPP.HTTPX;
using Waher.Networking.XMPP.Mail;
using Waher.Networking.XMPP.MUC;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Networking.XMPP.PEP;
using Waher.Networking.XMPP.PEP.Events;
using Waher.Networking.XMPP.Provisioning;
using Waher.Networking.XMPP.Provisioning.Events;
using Waher.Networking.XMPP.PubSub;
using Waher.Networking.XMPP.PubSub.Events;
using Waher.Networking.XMPP.Sensor;
using Waher.Networking.XMPP.Software;
using Waher.Networking.XMPP.Synchronization;
using Waher.Output;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Processors;
using Waher.Reports;
using Waher.Reports.Files;
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.Inventory.Loader;
using Waher.Runtime.IO;
using Waher.Runtime.Language;
using Waher.Runtime.Profiling;
using Waher.Runtime.ServiceRegistration;
using Waher.Runtime.Settings;
using Waher.Runtime.Threading;
using Waher.Runtime.Threading.Sync;
using Waher.Runtime.Timing;
using Waher.Script;
using Waher.Script.Graphs;
using Waher.Script.Model;
using Waher.Security;
using Waher.Security.CallStack;
using Waher.Security.JWT;
using Waher.Security.LoginMonitor;
using Waher.Security.SHA3;
using Waher.Security.Users;
using Waher.Security.WAF;
using Waher.Things;
using Waher.Things.Authorities;
using Waher.Things.Http;
using Waher.Things.Metering;
using Waher.Things.SensorData;
using Waher.Things.SourceEvents;

namespace Waher.IoTGateway
{
	/// <summary>
	/// Delegate for callback methods used for the creation of database providers.
	/// </summary>
	/// <param name="Definition">XML definition of provider.</param>
	/// <returns>Database provider.</returns>
	public delegate Task<IDatabaseProvider> GetDatabaseProviderEventHandler(XmlElement Definition);

	/// <summary>
	/// Delegate for registration callback methods.
	/// </summary>
	/// <param name="MetaData">Meta data used in registration.</param>
	/// <param name="e">Event arguments.</param>
	public delegate Task RegistrationEventHandler(MetaDataTag[] MetaData, RegistrationEventArgs e);

	/// <summary>
	/// Delegate for events requesting meta data for registration.
	/// </summary>
	/// <param name="MetaData">Defult meta data.</param>
	/// <returns>Meta data to register.</returns>
	public delegate Task<MetaDataTag[]> GetRegistryMetaDataEventHandler(MetaDataTag[] MetaData);

	/// <summary>
	/// Static class managing the runtime environment of the IoT Gateway.
	/// </summary>
	public static class Gateway
	{
		/// <summary>
		/// Gateway.config
		/// </summary>
		public const string GatewayConfigLocalFileName = "Gateway.config";

		/// <summary>
		/// WAF.xml
		/// </summary>
		public const string WebApplicationFirewallLocalFileName = "WAF.xml";

		/// <summary>
		/// GatewayConfiguration
		/// </summary>
		public const string GatewayConfigLocalName = "GatewayConfiguration";

		/// <summary>
		/// http://waher.se/Schema/GatewayConfiguration.xsd
		/// </summary>
		public const string GatewayConfigNamespace = "http://waher.se/Schema/GatewayConfiguration.xsd";

		private const int MaxChunkSize = 4096;

		private static readonly LinkedList<KeyValuePair<string, int>> ports = new LinkedList<KeyValuePair<string, int>>();
		private static readonly Dictionary<int, EventHandlerAsync> serviceCommandByNr = new Dictionary<int, EventHandlerAsync>();
		private static readonly Dictionary<EventHandlerAsync, int> serviceCommandNrByCallback = new Dictionary<EventHandlerAsync, int>();
		private static readonly Dictionary<string, DateTime> lastUnauthorizedAccess = new Dictionary<string, DateTime>();
		private static readonly DateTime startTime = DateTime.Now;
		private static Cache<string, XmlFileSniffer> xmlFileSnifferCache = null;
		private static byte[] emergencyMemory = new byte[1024 * 1024];
		private static IDatabaseProvider internalProvider = null;
		private static ThingRegistryClient thingRegistryClient = null;
		private static ProvisioningClient provisioningClient = null;
		private static XmppCredentials xmppCredentials = null;
		private static XmppClient xmppClient = null;
		private static ChunkedList<XmppEventSink> awaitingXmppClient = null;
		private static AvatarClient avatarClient = null;
		private static Networking.XMPP.InBandBytestreams.IbbClient ibbClient = null;
		private static Socks5Proxy socksProxy = null;
		private static ConcentratorServer concentratorServer = null;
		private static SensorClient sensorClient = null;
		private static ControlClient controlClient = null;
		private static ConcentratorClient concentratorClient = null;
		private static SynchronizationClient synchronizationClient = null;
		private static PepClient pepClient = null;
		private static MultiUserChatClient mucClient = null;
		private static ContractsClient contractsClient = null;
		private static SoftwareUpdateClient softwareUpdateClient = null;
		private static GeoClient geoClient = null;
		private static MailClient mailClient = null;
		private static X509Certificate2 certificate = null;
		private static DateTime checkCertificate = DateTime.MinValue;
		private static DateTime checkIp = DateTime.MinValue;
		private static OAuth2Environment oauthEnvironment = null;
		private static HttpServer webServer = null;
		private static HttpFolderResource root = null;
		private static HttpxProxy httpxProxy = null;
		private static HttpxServer httpxServer = null;
		private static CoapEndpoint coapEndpoint = null;
		private static McpModelsManager mcpModelsManager = null;
		private static SystemConfiguration[] configurations;
		private static LoginAuditor loginAuditor = null;
		private static Scheduler scheduler = null;
		private readonly static RandomNumberGenerator rnd = RandomNumberGenerator.Create();
		private static AsyncMutex gatewayRunning = null;
		private static AsyncMutex startingServer = null;
		private static Emoji1LocalFiles emoji1_24x24 = null;
		private static StreamWriter exceptionFile = null;
		private static CaseInsensitiveString domain = null;
		private static CaseInsensitiveString[] alternativeDomains = null;
		private static CaseInsensitiveString ownerJid = null;
		private static Dictionary<string, string> defaultPageByHostName = null;
		private static CommunicationLayer firstChanceExceptions = new CommunicationLayer(true);
		private static IPersistentDictionary nonceValues;
		private static JwtFactory jwtFactory = null;
		private static XmlFileSnifferSet mcpSniffers = null;
		private static DateTime wafTimestamp = DateTime.MinValue;
		private static string instance;
		private static string appDataFolder;
		private static string runtimeFolder;
		private static string rootFolder;
		private static string reportsFolder;
		private static string applicationName;
		private static string exceptionFolder = null;
		private static string exceptionFileName = null;
		private static int nextServiceCommandNr = 128;
		private static int beforeUninstallCommandNr = 0;
		private static bool firstStart = true;
		private static bool registered = false;
		private static bool connected = false;
		private static bool immediateReconnect;
		private static bool consoleOutput;
		private static bool loopbackIntefaceAvailable;
		private static bool configuring = false;
		private static bool simplifiedSetup = false;
		private static bool exportExceptions = false;
		private static bool stopped = false;

		#region Life Cycle

		/// <summary>
		/// Timepoint of starting the gateway.
		/// </summary>
		public static DateTime StartTime => startTime;

		/// <summary>
		/// Starts the gateway.
		/// </summary>
		/// <param name="ConsoleOutput">If console output is permitted.</param>
		/// <returns>If the gateway was successfully started.</returns>
		public static Task<bool> Start(bool ConsoleOutput)
		{
			return Start(ConsoleOutput, true, string.Empty);
		}

		/// <summary>
		/// Starts the gateway.
		/// </summary>
		/// <param name="ConsoleOutput">If console output is permitted.</param>
		/// <param name="LoopbackIntefaceAvailable">If the loopback interface is available.</param>
		/// <returns>If the gateway was successfully started.</returns>
		public static Task<bool> Start(bool ConsoleOutput, bool LoopbackIntefaceAvailable)
		{
			return Start(ConsoleOutput, LoopbackIntefaceAvailable, string.Empty);
		}

		/// <summary>
		/// Starts the gateway.
		/// </summary>
		/// <param name="ConsoleOutput">If console output is permitted.</param>
		/// <param name="LoopbackIntefaceAvailable">If the loopback interface is available.</param>
		/// <param name="InstanceName">Name of instance. Default=<see cref="string.Empty"/>.</param>
		/// <returns>If the gateway was successfully started.</returns>
		public static Task<bool> Start(bool ConsoleOutput, bool LoopbackIntefaceAvailable, string InstanceName)
		{
			return Start(ConsoleOutput, LoopbackIntefaceAvailable, InstanceName, CancellationToken.None);
		}

		/// <summary>
		/// Starts the gateway.
		/// </summary>
		/// <param name="ConsoleOutput">If console output is permitted.</param>
		/// <param name="LoopbackIntefaceAvailable">If the loopback interface is available.</param>
		/// <param name="InstanceName">Name of instance. Default=<see cref="string.Empty"/>.</param>
		/// <param name="Cancel">Cancels the start. The start ends as soon as the step being performed, such as starting a
		/// module, has been completed. Call <see cref="Stop"/> to stop what has already been started.</param>
		/// <returns>If the gateway was successfully started.</returns>
		public static async Task<bool> Start(bool ConsoleOutput, bool LoopbackIntefaceAvailable, string InstanceName,
			CancellationToken Cancel)
		{
			bool FirstStart = firstStart;

			firstStart = false;
			instance = InstanceName;

			string Suffix = string.IsNullOrEmpty(InstanceName) ? string.Empty : "." + InstanceName;
			gatewayRunning = new AsyncMutex(false, "Waher.IoTGateway.Running" + Suffix);
			if (!await gatewayRunning.WaitOne(1000))
				return false; // Is running in another process.

			startingServer = new AsyncMutex(false, "Waher.IoTGateway.Starting" + Suffix);
			if (!await startingServer.WaitOne(1000))
			{
				await gatewayRunning.ReleaseMutex();
				gatewayRunning.Dispose();
				gatewayRunning = null;

				startingServer.Dispose();
				startingServer = null;
				return false; // Being started in another process.
			}

			try
			{
				stopped = false;
				NetworkingModule.PrepareStart();
				ports.Clear();

				consoleOutput = ConsoleOutput;
				loopbackIntefaceAvailable = LoopbackIntefaceAvailable;

				appDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

				if (!appDataFolder.EndsWith(new string(Path.DirectorySeparatorChar, 1)))
					appDataFolder += Path.DirectorySeparatorChar;

				appDataFolder += "IoT Gateway";

				if (!string.IsNullOrEmpty(InstanceName))
					appDataFolder += " " + InstanceName;

				if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) && !Directory.Exists(appDataFolder))
					appDataFolder = appDataFolder.Replace("/usr/share", "/usr/local/share");
				else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && !Directory.Exists(appDataFolder))
					appDataFolder = appDataFolder.Replace("/usr/share", "/var/lib");

				appDataFolder += Path.DirectorySeparatorChar;
				rootFolder = appDataFolder + "Root" + Path.DirectorySeparatorChar;
				reportsFolder = appDataFolder + "Reports" + Path.DirectorySeparatorChar;

				Log.Register(new EventFilter("Alert Filter", new AlertNotifier("Alert Notifier"), EventType.Alert,
					(Event) => string.IsNullOrEmpty(Event.Facility)));

				Log.Register(new XmlFileEventSink("XML File Event Sink",
					appDataFolder + "Events" + Path.DirectorySeparatorChar + "Event Log %YEAR%-%MONTH%-%DAY%T%HOUR%.xml",
					appDataFolder + "Transforms" + Path.DirectorySeparatorChar + "EventXmlToHtml.xslt", 7));

				if (FirstStart)
					Assert.UnauthorizedAccess += Assert_UnauthorizedAccess;

				Log.Informational("Server starting up.");

				if (FirstStart)
				{
					Initialize();

					beforeUninstallCommandNr = RegisterServiceCommand(BeforeUninstall);
					NextBytes(emergencyMemory);

					if (!Directory.Exists(rootFolder))
					{
						string s = Path.Combine(runtimeFolder, "Root");
						if (Directory.Exists(s))
						{
							CopyFolder(runtimeFolder, appDataFolder, "*.config", CopyOptions.IfNotExists);
							CopyFolders(s, rootFolder, CopyOptions.IfNewer);
							CopyFolders(Path.Combine(runtimeFolder, "Graphics"), Path.Combine(appDataFolder, "Graphics"), CopyOptions.IfNewer);
							CopyFolders(Path.Combine(runtimeFolder, "Transforms"), Path.Combine(appDataFolder, "Transforms"), CopyOptions.IfNewer);
						}
					}

					string[] ManifestFiles = Directory.GetFiles(runtimeFolder, "*.manifest", SearchOption.TopDirectoryOnly);
					Dictionary<string, CopyOptions> ContentOptions = new Dictionary<string, CopyOptions>();
					int i;

					for (i = 0; i < 2; i++)
					{
						foreach (string ManifestFile in ManifestFiles)
						{
							if (Cancel.IsCancellationRequested)
								return false;

							string FileName = Path.GetFileName(ManifestFile);
							bool GatewayFile = FileName.StartsWith("Waher.IoTGateway", StringComparison.CurrentCultureIgnoreCase);

							if ((i == 0 && GatewayFile) || (i == 1 && !GatewayFile))
							{
								CheckContentFiles(ManifestFile, ContentOptions);

								if (ManifestFile.EndsWith("Waher.Utility.Install.manifest"))
									CheckInstallUtilityFiles(ManifestFile);
							}
						}
					}
				}

				Types.SetModuleParameter("AppData", appDataFolder);
				Types.SetModuleParameter("Runtime", runtimeFolder);
				Types.SetModuleParameter("Root", rootFolder);
				Types.SetModuleParameter("Reports", reportsFolder);

				scheduler = new Scheduler();

				if (FirstStart)
				{
					Task T = Task.Run(() =>
					{
						GraphViz.Init(rootFolder);
						XmlLayout.Init(rootFolder);
						PlantUml.Init(rootFolder);
					});
				}


				string GatewayConfigFileName = ConfigFilePath;
				if (!File.Exists(GatewayConfigFileName))
					GatewayConfigFileName = GatewayConfigLocalFileName;

				XmlDocument Config = XML.LoadFromFile(GatewayConfigFileName, true);

				XSL.Validate(GatewayConfigLocalFileName, Config, GatewayConfigLocalName, GatewayConfigNamespace,
					XSL.LoadSchema(typeof(Gateway).Namespace + ".Schema.GatewayConfiguration.xsd", typeof(Gateway).Assembly));

				IDatabaseProvider DatabaseProvider = null;
				ClientCertificates ClientCertificates = ClientCertificates.NotUsed;
				bool TrustClientCertificates = false;
				Dictionary<int, KeyValuePair<ClientCertificates, bool>> PortSpecificMTlsSettings = null;
				TimeSpan CleanupTime = new TimeSpan(4, 15, 0);
				bool Http2Enabled = true;
				int Http2InitialStreamWindowSize = 2500000;
				int Http2InitialConnectionWindowSize = 5000000;
				int Http2MaxFrameSize = 16384;
				int Http2MaxConcurrentStreams = 100;
				int Http2HeaderTableSize = 8192;
				bool Http2NoRfc7540Priorities = false;
				bool Http2Profiling = false;
				bool HttpSniffersPerEndpoint = false;

				// Bandwidth Delay Product, 100 MBit/s * 200 ms = 20 MBit = 2.5 MB window size
				// to avoid congestion.

				foreach (XmlNode N in Config.DocumentElement.ChildNodes)
				{
					if (N is XmlElement E)
					{
						switch (E.LocalName)
						{
							case "ApplicationName":
								applicationName = E.InnerText;
								break;

							case "DefaultPage":
								defaultPageByHostName ??= new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);
								defaultPageByHostName[XML.Attribute(E, "host")] = E.InnerText;
								break;

							case "MutualTls":
								ClientCertificates = XML.Attribute(E, "clientCertificates", ClientCertificates.NotUsed);
								TrustClientCertificates = XML.Attribute(E, "trustCertificates", false);

								foreach (XmlNode N2 in E.ChildNodes)
								{
									if (N2.LocalName == "Port" && int.TryParse(N2.InnerText, out int PortNumber))
									{
										XmlElement E2 = (XmlElement)N2;
										ClientCertificates ClientCertificatesPort = XML.Attribute(E2, "clientCertificates", ClientCertificates);
										bool TrustClientCertificatesPort = XML.Attribute(E2, "trustCertificates", TrustClientCertificates);

										PortSpecificMTlsSettings ??= new Dictionary<int, KeyValuePair<ClientCertificates, bool>>();
										PortSpecificMTlsSettings[PortNumber] = new KeyValuePair<ClientCertificates, bool>(ClientCertificatesPort, TrustClientCertificatesPort);
									}
								}
								break;

							case "Http2Settings":
								Http2Enabled = XML.Attribute(E, "enabled", Http2Enabled);
								Http2InitialStreamWindowSize = XML.Attribute(E, "initialWindowSize", Http2InitialStreamWindowSize);
								Http2InitialConnectionWindowSize = XML.Attribute(E, "initialConnectionWindowSize", Http2InitialConnectionWindowSize);
								Http2MaxFrameSize = XML.Attribute(E, "maxFrameSize", Http2MaxFrameSize);
								Http2MaxConcurrentStreams = XML.Attribute(E, "maxConcurrentStreams", Http2MaxConcurrentStreams);
								Http2HeaderTableSize = XML.Attribute(E, "headerTableSize", Http2HeaderTableSize);
								Http2NoRfc7540Priorities = XML.Attribute(E, "noRfc7540Priorities", Http2NoRfc7540Priorities);
								Http2Profiling = XML.Attribute(E, "profiling", Http2Profiling);
								HttpSniffersPerEndpoint = XML.Attribute(E, "sniffersPerEndpoint", false);
								break;

							case "ContentEncodings":
								foreach (XmlNode N2 in E.ChildNodes)
								{
									if (N2.LocalName == "ContentEncoding")
									{
										XmlElement E2 = (XmlElement)N2;
										string Method = XML.Attribute(E2, "method");
										bool Dynamic = XML.Attribute(E2, "dynamic", true);
										bool Static = XML.Attribute(E2, "static", true);

										IContentEncoding Encoding = Types.FindBest<IContentEncoding, string>(Method);

										if (Encoding is null)
											Log.Error("Content-Encoding not found: " + Method, GatewayConfigLocalFileName);
										else
											Encoding.ConfigureSupport(Dynamic, Static);
									}
								}

								HttpFieldAcceptEncoding.ContentEncodingsReconfigured();
								break;

							case "ExportExceptions":
								exceptionFolder = Path.Combine(appDataFolder, XML.Attribute(E, "folder", "Exceptions"));

								if (!Directory.Exists(exceptionFolder))
									Directory.CreateDirectory(exceptionFolder);

								DateTime UtcNow = DateTime.UtcNow;
								string[] ExceptionFiles = Directory.GetFiles(exceptionFolder, "*.txt", SearchOption.TopDirectoryOnly);
								foreach (string ExceptionFile in ExceptionFiles)
								{
									try
									{
										DateTime TP = File.GetLastWriteTimeUtc(ExceptionFile);
										if ((UtcNow - TP).TotalDays > 90)
											File.Delete(ExceptionFile);
										else
										{
											string XmlFile = Path.ChangeExtension(ExceptionFile, "xml");
											if (!File.Exists(XmlFile))
											{
												Log.Informational("Processing " + ExceptionFile);
												Analyze.Process(ExceptionFile, XmlFile);
												File.Delete(ExceptionFile);
											}
										}
									}
									catch (Exception ex)
									{
										Log.Exception(ex, ExceptionFile);
									}
								}

								ExceptionFiles = Directory.GetFiles(exceptionFolder, "*.xml", SearchOption.TopDirectoryOnly);
								foreach (string ExceptionFile in ExceptionFiles)
								{
									try
									{
										DateTime TP = File.GetLastWriteTimeUtc(ExceptionFile);
										if ((UtcNow - TP).TotalDays > 90)
											File.Delete(ExceptionFile);
									}
									catch (Exception ex)
									{
										Log.Exception(ex, ExceptionFile);
									}
								}

								if (FirstStart)
								{
									int MaxTries = 1000;

									do
									{
										UtcNow = DateTime.UtcNow;

										exceptionFileName = Path.Combine(exceptionFolder, UtcNow.Year.ToString("D4") + "-" + UtcNow.Month.ToString("D2") + "-" + UtcNow.Day.ToString("D2") +
											" " + UtcNow.Hour.ToString("D2") + "." + UtcNow.Minute.ToString("D2") + "." + UtcNow.Second.ToString("D2") + ".txt");

										try
										{
											if (!File.Exists(exceptionFileName))
											{
												exceptionFile = File.CreateText(exceptionFileName);
											}
											else
												await Task.Delay(1000);
										}
										catch (IOException)
										{
											exceptionFile = null;
											await Task.Delay(1000);
										}
									}
									while (exceptionFile is null && --MaxTries > 0);

									exportExceptions = !(exceptionFile is null);

									if (exportExceptions)
									{
										exceptionFile.Write("Start of export: ");
										exceptionFile.WriteLine(DateTime.UtcNow.ToString());

										AppDomain.CurrentDomain.FirstChanceException += (Sender, e) =>
										{
											if (!(exceptionFile is null))
											{
												lock (exceptionFile)
												{
													bool Emergency;

													if (e.Exception is SystemException &&
														(e.Exception is StackOverflowException ||
														e.Exception is OutOfMemoryException ||
														e.Exception is AccessViolationException))
													{
														emergencyMemory = null;
														GC.GetTotalMemory(true);
														Emergency = true;
													}
													else
														Emergency = false;

													string StackTrace = e.Exception.StackTrace;

													if (!exportExceptions || StackTrace.Contains("FirstChanceExceptionEventArgs"))
														return;

													StringBuilder sb = new StringBuilder();

													sb.AppendLine(new string('-', 80));
													sb.Append("Type: ");

													if (!(e.Exception is null))
														sb.AppendLine(e.Exception.GetType().FullName);
													else
														sb.AppendLine("null");

													sb.Append("Time: ");
													sb.AppendLine(DateTime.UtcNow.ToString());

													if (!(e.Exception is null))
													{
														if (Emergency)
														{
															sb.AppendLine();
															sb.AppendLine(e.Exception.Message);
															sb.AppendLine();
															sb.AppendLine(StackTrace);     // Avoid worsening the situation and conserve stack space.
															sb.AppendLine();
														}
														else
														{
															LinkedList<Exception> Exceptions = new LinkedList<Exception>();
															Exceptions.AddLast(e.Exception);

															while (!(Exceptions.First is null))
															{
																Exception ex = Exceptions.First.Value;
																Exceptions.RemoveFirst();

																sb.AppendLine();
																sb.AppendLine(ex.Message);
																sb.AppendLine();
																sb.AppendLine(Log.CleanStackTrace(ex.StackTrace));
																sb.AppendLine();

																if (ex is AggregateException ex2)
																{
																	foreach (Exception ex3 in ex2.InnerExceptions)
																		Exceptions.AddLast(ex3);
																}
																else if (!(ex.InnerException is null))
																	Exceptions.AddLast(ex.InnerException);
															}
														}
													}

													exceptionFile.Write(sb.ToString());
													exceptionFile.Flush();
												}

												if (firstChanceExceptions?.HasSniffers ?? false)
													firstChanceExceptions.Exception(e.Exception);
											}
										};
									}
								}
								break;

							case "Database":
								if (FirstStart || !Database.HasProvider)
								{
									if (!(DatabaseProvider is null))
										throw new Exception("Database provider already initiated.");

									if (!(GetDatabaseProvider is null))
										DatabaseProvider = await GetDatabaseProvider(E);
									else
										DatabaseProvider = null;

									if (DatabaseProvider is null)
										throw new Exception("Database provider not defined. Make sure the GetDatabaseProvider event has an appropriate event handler.");

									internalProvider = DatabaseProvider;
									Database.Register(DatabaseProvider, false);
								}
								else
								{
									DatabaseProvider = Database.Provider;
									await DatabaseProvider.Start();

									if (Ledger.HasProvider)
										await Ledger.Provider.Start();
								}
								break;

							case "Ports":
								foreach (XmlNode N2 in E.ChildNodes)
								{
									if (N2.LocalName == "Port")
									{
										XmlElement E2 = (XmlElement)N2;
										string Protocol = XML.Attribute(E2, "protocol");
										if (!string.IsNullOrEmpty(Protocol) && int.TryParse(E2.InnerText, out int Port2))
											ports.AddLast(new KeyValuePair<string, int>(Protocol, Port2));
									}
								}
								break;

							case "LoginAuditor":

								static LoginInterval[] ParseIntervals(XmlElement E)
								{
									List<LoginInterval> LoginIntervals = new List<LoginInterval>();
									Duration LastInterval = Duration.Zero;
									bool LastMaxInterval = false;

									foreach (XmlNode N2 in E.ChildNodes)
									{
										if (N2 is XmlElement E2 && E2.LocalName == "Interval")
										{
											if (LastMaxInterval)
											{
												Log.Error("Only the last login auditor interval can be the empty 'eternal' interval.",
													GatewayConfigLocalFileName);
												break;
											}

											int NrAttempts = XML.Attribute(E2, "nrAttempts", 0);
											if (NrAttempts <= 0)
											{
												Log.Error("Number of attempts must be positive when defining an interval for the LoginAuditor",
													GatewayConfigLocalFileName);
												continue;
											}

											if (!E2.HasAttribute("interval"))
											{
												LoginIntervals.Add(new LoginInterval(NrAttempts, TimeSpan.MaxValue));
												LastMaxInterval = true;
											}
											else
											{
												Duration Interval = XML.Attribute(E2, "interval", Duration.Zero);
												if (Interval <= Duration.Zero)
												{
													Log.Error("Login Auditor intervals must be positive", GatewayConfigLocalFileName);
													continue;
												}

												if (Interval <= LastInterval)
												{
													Log.Error("Login Auditor intervals must be specified in an increasing order.",
														GatewayConfigLocalFileName);
													continue;
												}

												LoginIntervals.Add(new LoginInterval(NrAttempts, Interval));
												LastInterval = Interval;
											}
										}
									}

									return LoginIntervals.ToArray();
								}

								LoginInterval[] LoginIntervals = ParseIntervals(E);
								List<RemoteEndpointIntervals> EndpointExceptions = new List<RemoteEndpointIntervals>();

								foreach (XmlNode N2 in E.ChildNodes)
								{
									if (N2 is XmlElement E2 && E2.LocalName == "Exception")
									{
										string EndPoint = XML.Attribute(E2, "endpoint");
										LoginInterval[] ExceptionIntervals = ParseIntervals(E2);

										if (ExceptionIntervals.Length == 0)
											Log.Error("Login Auditor exception intervals not specified for endpoint: " + EndPoint, GatewayConfigLocalFileName);
										else
											loginAuditor = new LoginAuditor("Login Auditor", LoginIntervals);

										if (ExceptionIntervals.Length == 0)
											Log.Error("Login Auditor intervals not specified.", GatewayConfigLocalFileName);
										else
											EndpointExceptions.Add(new RemoteEndpointIntervals(EndPoint, ExceptionIntervals));
									}
								}

								if (LoginIntervals.Length == 0)
									Log.Error("Login Auditor intervals not specified.", GatewayConfigLocalFileName);
								else
									loginAuditor = new LoginAuditor("Login Auditor", EndpointExceptions.ToArray(), LoginIntervals);

								break;

							case "EventSinks":

								static IEventSink[] ParseSinks(XmlElement E, ref TimeSpan CleanupTime)
								{
									ChunkedList<IEventSink> Sinks = new ChunkedList<IEventSink>();

									foreach (XmlNode N2 in E.ChildNodes)
									{
										if (!(N2 is XmlElement E2) || E2.NamespaceURI != E.NamespaceURI)
											continue;

										try
										{
											switch (E2.LocalName)
											{
												case "TextFileEventSink":
													string SinkId = XML.Attribute(E2, "id");
													string FileName = XML.Attribute(E2, "fileName");
													int DeleteAfterDays = XML.Attribute(E2, "deleteAfterDays", 7);

													Sinks.Add(new TextFileEventSink(SinkId, FileName, DeleteAfterDays));
													break;

												case "XmlFileEventSink":
													SinkId = XML.Attribute(E2, "id");
													FileName = XML.Attribute(E2, "fileName");
													DeleteAfterDays = XML.Attribute(E2, "deleteAfterDays", 7);

													string TransformFileName = XML.Attribute(E2, "transformFileName");
													if (string.IsNullOrEmpty(TransformFileName))
														TransformFileName = appDataFolder + "Transforms" + Path.DirectorySeparatorChar + "EventXmlToHtml.xslt";

													Sinks.Add(new XmlFileEventSink(SinkId, FileName, TransformFileName, DeleteAfterDays));
													break;

												case "MqttEventSink":
													SinkId = XML.Attribute(E2, "id");
													string Broker = XML.Attribute(E2, "broker");
													int Port = XML.Attribute(E2, "port", 1883);
													bool Tls = XML.Attribute(E2, "tls", false);
													string UserName = XML.Attribute(E2, "userName");
													string Password = XML.Attribute(E2, "password");
													string Topic = XML.Attribute(E2, "topic");

													MqttClient MqttClient;

													if (string.IsNullOrEmpty(UserName))
													{
														MqttClient = new MqttClient(Broker, Port, certificate,
															null, MqttQualityOfService.AtMostOnce, false, null);
													}
													else
													{
														MqttClient = new MqttClient(Broker, Port, Tls, UserName, Password,
															null, MqttQualityOfService.AtMostOnce, false, null);
													}

													Sinks.Add(new MqttEventSink(SinkId, MqttClient, Topic, true));
													break;

												case "PipeEventSink":
													SinkId = XML.Attribute(E2, "id");
													string PipeName = XML.Attribute(E2, "pipeName");

													Sinks.Add(new PipeEventSink(SinkId, PipeName));
													break;

												case "SocketEventSink":
													SinkId = XML.Attribute(E2, "id");
													string Host = XML.Attribute(E2, "host");
													Port = XML.Attribute(E2, "port", 0);
													Tls = XML.Attribute(E2, "tls", false);

													Sinks.Add(new SocketEventSink(SinkId, Host, Port, Tls));
													break;

												case "SyslogEventSink":
													SinkId = XML.Attribute(E2, "id");
													string Name = XML.Attribute(E2, "name");
													Host = XML.Attribute(E2, "host");
													Port = XML.Attribute(E2, "port", 514);
													Tls = XML.Attribute(E2, "tls", false);
													SyslogEventSeparation Separation = XML.Attribute(E2, "separation", SyslogEventSeparation.OctetCounting);

													if (Tls)
													{
														if (certificate is null)
														{
															Sinks.Add(new SyslogEventSink(Host, Port, true, Name, applicationName,
																Separation, SinkId));
														}
														else
														{
															Sinks.Add(new SyslogEventSink(Host, Port, certificate, Name, applicationName,
																Separation, SinkId));
														}
													}
													else
													{
														Sinks.Add(new SyslogEventSink(Host, Port, false, Name, applicationName,
															Separation, SinkId));
													}
													break;

												case "WebHookEventSink":
													SinkId = XML.Attribute(E2, "id");
													string Url = XML.Attribute(E2, "url");

													int MaxSecondsUsed = XML.Attribute(E2, "maxSecondsUsed", 0);
													int MaxSecondsUnused = XML.Attribute(E2, "maxSecondsUnused", 0);
													bool CollectOnType = XML.Attribute(E2, "collectOnType", false);
													bool CollectOnLevel = XML.Attribute(E2, "collectOnLevel", false);
													bool CollectOnEventId = XML.Attribute(E2, "collectOnEventId", false);
													bool CollectOnObject = XML.Attribute(E2, "collectOnObject", false);
													bool CollectOnActor = XML.Attribute(E2, "collectOnActor", false);
													bool CollectOnFacility = XML.Attribute(E2, "collectOnFacility", false);
													bool CollectOnModule = XML.Attribute(E2, "collectOnModule", false);

													Sinks.Add(new WebHookEventSink(SinkId, Url, null, MaxSecondsUsed,
														MaxSecondsUnused, CollectOnType, CollectOnLevel,
														CollectOnEventId, CollectOnObject, CollectOnActor,
														CollectOnFacility, CollectOnModule));
													break;

												case "XmppEventSink":
													SinkId = XML.Attribute(E2, "id");
													string Jid = XML.Attribute(E2, "jid");

													XmppEventSink XmppEventSink = new XmppEventSink(SinkId, xmppClient, Jid, false);
													Sinks.Add(XmppEventSink);

													if (xmppClient is null)
													{
														awaitingXmppClient ??= new ChunkedList<XmppEventSink>();
														awaitingXmppClient.Add(XmppEventSink);
													}
													break;

												case "EventFilter":
													SinkId = XML.Attribute(E2, "id");
													FromEventLevel Debug = XML.Attribute(E2, "debug", FromEventLevel.None);
													FromEventLevel Informational = XML.Attribute(E2, "informational", FromEventLevel.None);
													FromEventLevel Notice = XML.Attribute(E2, "notice", FromEventLevel.None);
													FromEventLevel Warning = XML.Attribute(E2, "warning", FromEventLevel.None);
													FromEventLevel Error = XML.Attribute(E2, "error", FromEventLevel.None);
													FromEventLevel Critical = XML.Attribute(E2, "critical", FromEventLevel.None);
													FromEventLevel Alert = XML.Attribute(E2, "alert", FromEventLevel.None);
													FromEventLevel Emergency = XML.Attribute(E2, "emergency", FromEventLevel.None);
													string EventIdsString = XML.Attribute(E2, "eventIds").Trim();
													string[] EventIds;

													if (string.IsNullOrEmpty(EventIdsString))
														EventIds = null;
													else
														EventIds = EventIdsString.Split(',', StringSplitOptions.RemoveEmptyEntries);

													IEventSink[] ChildSinks = ParseSinks(E2, ref CleanupTime);

													switch (ChildSinks.Length)
													{
														case 0:
															break;

														case 1:
															Sinks.Add(new EventFilter(SinkId, ChildSinks[0], Debug, Informational, Notice, Warning,
																Error, Critical, Alert, Emergency, null, EventIds));
															break;

														default:
															Sinks.Add(new EventFilter(SinkId, new EventSinks(SinkId, ChildSinks), Debug, Informational, Notice, Warning,
																Error, Critical, Alert, Emergency, null, EventIds));
															break;
													}
													break;

												case "EventQueue":
													SinkId = XML.Attribute(E2, "id");
													string QueueName = XML.Attribute(E2, "name");
													DeleteAfterDays = XML.Attribute(E2, "deleteAfterDays", 7);

													Sinks.Add(new EventQueue(SinkId, QueueName, DeleteAfterDays, CleanupTime));
													CleanupTime = CleanupTime.Add(TimeSpan.FromMinutes(2));
													break;
											}
										}
										catch (Exception ex)
										{
											Log.Exception(ex, GatewayConfigLocalFileName);
										}
									}

									return Sinks.ToArray();
								}

								foreach (IEventSink Sink in ParseSinks(E, ref CleanupTime))
									Log.Register(Sink);

								break;
						}
					}
				}

				if (DatabaseProvider is null)
					throw new Exception("Database provider not defined in " + GatewayConfigLocalFileName + ".");

				Database.CollectionRepaired += Database_CollectionRepaired;

				await RepairIfInproperShutdown();

				if (Cancel.IsCancellationRequested)
					return false;

				// The selection of database is stored in the internal database.

				Dictionary<string, SystemConfiguration> SystemConfigurations = new Dictionary<string, SystemConfiguration>();

				await LoadConfigurations(internalProvider, SystemConfigurations);

				if (SystemConfigurations.TryGetValue(typeof(DatabaseConfiguration).FullName, out SystemConfiguration SelectedDatabase) &&
					SelectedDatabase.Complete)
				{
					await SelectedDatabase.ConfigureSystem();

					if (Database.Provider != internalProvider)
					{
						foreach (SystemConfiguration SystemConfiguration in new List<SystemConfiguration>(SystemConfigurations.Values))
						{
							if (SystemConfiguration.Priority > 0)
								SystemConfigurations.Remove(SystemConfiguration.GetType().FullName);    // Belongs to the internal database.
						}

						await LoadConfigurations(Database.Provider, SystemConfigurations);
					}
				}

				PersistedEventLog PersistedEventLog = new PersistedEventLog(90, CleanupTime);
				CleanupTime = CleanupTime.Add(TimeSpan.FromMinutes(2));

				Log.Register(PersistedEventLog);
				try
				{
					await PersistedEventLog.Queue(new Event(EventType.Informational, "Server starting up.", string.Empty, string.Empty, string.Empty, EventLevel.Minor, string.Empty, string.Empty, string.Empty));
				}
				catch (Exception ex)
				{
					Event Event = new Event(DateTime.UtcNow, EventType.Critical, ex.Message, PersistedEventLog.ObjectID, string.Empty, string.Empty,
						EventLevel.Major, string.Empty, ex.Source, Log.CleanStackTrace(ex.StackTrace));

					Event.Avoid(PersistedEventLog);

					Log.Event(Event);
				}

				loginAuditor ??= new LoginAuditor("Login Auditor",
					new LoginInterval(5, TimeSpan.FromHours(1)),    // Maximum 5 failed login attempts in an hour
					new LoginInterval(2, TimeSpan.FromDays(1)),     // Maximum 2x5 failed login attempts in a day
					new LoginInterval(2, TimeSpan.FromDays(7)),     // Maximum 2x2x5 failed login attempts in a week
					new LoginInterval(2, TimeSpan.MaxValue));       // Maximum 2x2x2x5 failed login attempts in total, then blocked.

				Log.Register(loginAuditor);

				nonceValues = await Database.GetDictionary("Nonces");

				// Protecting Markdown resources:
				if (!MarkdownCodec.IsRawEncodingAllowedLocked)
					MarkdownCodec.AllowRawEncoding(false, true);
				HttpFolderResource.ProtectContentType(MarkdownCodec.ContentType);
				HttpFolderResource.ProtectContentType(CssxDecoder.DefaultContentType);
				HttpFolderResource.ProtectContentType(JsxDecoder.DefaultContentType);
				HttpFolderResource.ProtectContentType(HtmlxDecoder.DefaultContentType);
				ObjectToZipConverter.ProtectContentType(MarkdownCodec.ContentType);
				ObjectToZipConverter.ProtectContentType(CssxDecoder.DefaultContentType);
				ObjectToZipConverter.ProtectContentType(JsxDecoder.DefaultContentType);
				ObjectToZipConverter.ProtectContentType(HtmlxDecoder.DefaultContentType);

				// Protecting web-script resources:
				if (!WsCodec.IsRawEncodingAllowedLocked)
					WsCodec.AllowRawEncoding(false, true);
				HttpFolderResource.ProtectContentType(WsCodec.ContentType);
				ObjectToZipConverter.ProtectContentType(WsCodec.ContentType);

				LinkedList<SystemConfiguration> NewConfigurations = null;
				List<SystemConfiguration> ToProcess = new List<SystemConfiguration>(SystemConfigurations.Values);
				bool Configured = true;
				bool CheckDeferredConfigurations = false;
				bool Simplify = (await ServiceRegistrationClient.GetRegistrationTime()).HasValue;

				foreach (Type SystemConfigurationType in Types.GetTypesImplementingInterface(typeof(ISystemConfiguration)))
				{
					if (SystemConfigurationType.IsAbstract || SystemConfigurationType.IsInterface || SystemConfigurationType.IsGenericTypeDefinition ||
						SystemConfigurations.ContainsKey(SystemConfigurationType.FullName))
					{
						continue;
					}

					try
					{
						ToProcess.Add((SystemConfiguration)Types.Instantiate(SystemConfigurationType));
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}

				// Configurations are processed in order, since the selection of database determines where the following configurations are stored.

				ToProcess.Sort((c1, c2) => c1.Priority - c2.Priority);

				foreach (SystemConfiguration ConfigurationToProcess in ToProcess)
				{
					if (Cancel.IsCancellationRequested)
						return false;

					string s = ConfigurationToProcess.GetType().FullName;
					bool IsNew = !SystemConfigurations.TryGetValue(s, out SystemConfiguration SystemConfiguration);

					try
					{
						if (IsNew)
						{
							SystemConfiguration = ConfigurationToProcess;
							SystemConfiguration.Complete = false;
							SystemConfiguration.Created = DateTime.Now;

							if (SystemConfiguration.Priority <= 0)
								await internalProvider.Insert(SystemConfiguration);
							else
								await Database.Insert(SystemConfiguration);

							SystemConfigurations[s] = SystemConfiguration;
						}

						if (!SystemConfiguration.Complete)
						{
							if (await SystemConfiguration.EnvironmentConfiguration())
							{
								if (IsNew)
									CheckDeferredConfigurations = true;
							}
							else if (!(Simplify || simplifiedSetup) || !await SystemConfiguration.SimplifiedConfiguration())
							{
								Configured = false;
								continue;
							}

							await SystemConfiguration.MakeCompleted();
							await SystemConfiguration.UpdateInDatabase();

							if (!simplifiedSetup)
							{
								NewConfigurations ??= new LinkedList<SystemConfiguration>();
								NewConfigurations.AddLast(SystemConfiguration);
							}
						}
					}
					catch (Exception ex) when (IsNew)
					{
						Log.Exception(ex);
						continue;
					}

					if (SystemConfiguration is DatabaseConfiguration && !Database.Locked)
					{
						await SystemConfiguration.ConfigureSystem();

						if (Database.Provider != internalProvider)
						{
							await ClearDatabaseCaches();
							await LoadConfigurations(Database.Provider, SystemConfigurations);

							Simplify = (await ServiceRegistrationClient.GetRegistrationTime()).HasValue;
						}
					}
				}

				configurations = new SystemConfiguration[SystemConfigurations.Count];
				SystemConfigurations.Values.CopyTo(configurations, 0);
				Array.Sort(configurations, (c1, c2) => c1.Priority - c2.Priority);

				ISystemConfiguration CurrentConfiguration = null;
				LinkedList<HttpResource> SetupResources = null;
				string StartupTokenFileName = Path.Combine(appDataFolder, "StartupToken.txt");

				if (!Configured)
				{
					configuring = true;

					if (loopbackIntefaceAvailable && !RunsInContainer)
					{
						Log.Notice("System needs to be configured. This is done by " +
							"navigating to the loopback interface using a browser on " +
							"this machine.");
					}
					else
					{
						string StartupToken = Base64Url.Encode(NextBytes(32));
						File.WriteAllText(StartupTokenFileName, StartupToken);

						Log.Notice("System needs to be configured. This is done by " +
							"navigating to the machine using a browser on another " +
							"machine in the same network. You need to manually add " +
							"the startup token to the URL. Open the following resource " +
							"on the machine: /Admin.md?StartupToken=" + StartupToken,
							new KeyValuePair<string, object>("StartupToken", StartupToken),
							new KeyValuePair<string, object>("RunsInContainer", RunsInContainer));
					}

					webServer = new HttpServer(GetConfigPorts("HTTP"), null, null, true)
					{
						ResourceOverride = "/Starting.md",
						ResourceOverrideFilter = "(?<!Login)[.]md(\\?[.]*)?$",
						LoginAuditor = loginAuditor
					};

					webServer.Register("/Starting.md", StartingMd);
					webServer.CustomError += WebServer_CustomError;

					SetupResources = new LinkedList<HttpResource>();

					SetupResources.AddLast(webServer.Register(new HttpFolderResource("/Graphics", Path.Combine(appDataFolder, "Graphics"), false, false, true, false, HostDomainOptions.SameForAllDomains))); // TODO: Add authentication mechanisms for PUT & DELETE.
					SetupResources.AddLast(webServer.Register(new HttpFolderResource("/Transforms", Path.Combine(appDataFolder, "Transforms"), false, false, true, false, HostDomainOptions.SameForAllDomains))); // TODO: Add authentication mechanisms for PUT & DELETE.
					SetupResources.AddLast(webServer.Register(new HttpFolderResource("/highlight", "Highlight", false, false, true, false, HostDomainOptions.SameForAllDomains)));   // Syntax highlighting library, provided by http://highlightjs.org
					SetupResources.AddLast(webServer.Register(root = new HttpFolderResource(string.Empty, rootFolder, false, false, true, true, HostDomainOptions.UseDomainSubfolders)));    // TODO: Add authentication mechanisms for PUT & DELETE.
					SetupResources.AddLast(webServer.Register("/", GoToDefaultPage));
					SetupResources.AddLast(webServer.Register(new ClientEvents()));
					SetupResources.AddLast(webServer.Register(new ClientEventsWebSocket()));
					SetupResources.AddLast(webServer.Register(new Login()));
					SetupResources.AddLast(webServer.Register(new Logout()));
					SetupResources.AddLast(webServer.Register(new MasterJavascript(webServer)));

					emoji1_24x24 = new Emoji1LocalFiles(Emoji1SourceFileType.Svg, 24, 24, "/Graphics/Emoji1/svg/%FILENAME%",
						Path.Combine(runtimeFolder, "Graphics", "Emoji1.zip"), Path.Combine(appDataFolder, "Graphics"));

					root.AllowTypeConversion();

					MarkdownSettings.SetDefaultEmojiSource(emoji1_24x24, true);
					MarkdownToHtmlConverter.EmojiSource = emoji1_24x24;
					MarkdownToHtmlConverter.RootFolder = rootFolder;
				}

				foreach (SystemConfiguration Configuration in configurations)
				{
					Configuration.SetStaticInstance(Configuration);

					if (!(webServer is null))
						await Configuration.InitSetup(webServer);
				}

				bool ReloadConfigurations;

				do
				{
					ReloadConfigurations = false;

					foreach (SystemConfiguration Configuration in configurations)
					{
						if (Cancel.IsCancellationRequested)
							return false;

						bool NeedsCleanup = false;

						if (!Configuration.Complete)
						{
							CurrentConfiguration = Configuration;

							if (!(webServer is null))
								webServer.ResourceOverride = Configuration.Resource;

							Configuration.SetStaticInstance(Configuration);

							if (!(startingServer is null))
							{
								await startingServer.ReleaseMutex();
								startingServer.Dispose();
								startingServer = null;
							}

							await ClientEvents.PushEvent(ClientEvents.GetTabIDs(), "Reload", string.Empty);

							if (!(webServer is null))
							{
								Task<bool> Setup = Configuration.SetupConfiguration(webServer);

								await Task.WhenAny(Setup, Task.Delay(Timeout.Infinite, Cancel));

								if (Cancel.IsCancellationRequested)
									return false;

								if (await Setup)
									ReloadConfigurations = true;
							}

							NeedsCleanup = true;
						}

						IDatabaseProvider PreviousDatabase = Database.Provider;
						DateTime StartConfig = DateTime.UtcNow;

						try
						{
							await Configuration.ConfigureSystem();
						}
						catch (Exception)
						{
							await RepairIfInproperShutdown();

							try
							{
								await Configuration.ConfigureSystem();
							}
							catch (Exception ex)
							{
								Log.Exception(ex);
							}
						}

						if (Database.Provider != PreviousDatabase)
						{
							await ClearDatabaseCaches();
							ReloadConfigurations = true;
						}

						if (NeedsCleanup && !(webServer is null))
							await Configuration.CleanupAfterConfiguration(webServer);

						if (ReloadConfigurations)
						{
							Configured = true;

							await LoadConfigurations(Database.Provider, SystemConfigurations);

							foreach (SystemConfiguration SystemConfiguration in SystemConfigurations.Values)
							{
								if (!SystemConfiguration.Complete)
								{
									Configured = false;
									break;
								}
							}

							configurations = new SystemConfiguration[SystemConfigurations.Count];
							SystemConfigurations.Values.CopyTo(configurations, 0);
							Array.Sort(configurations, (c1, c2) => c1.Priority - c2.Priority);

							break;
						}

						if (DateTime.UtcNow.Subtract(StartConfig).TotalSeconds > 2)
							await ClientEvents.PushEvent(ClientEvents.GetTabIDs(), "Reload", string.Empty);
					}
				}
				while (ReloadConfigurations);

				configuring = false;
				loginAuditor.Domain = DomainConfiguration.Instance.Domain;

				if (File.Exists(StartupTokenFileName))
				{
					File.Delete(StartupTokenFileName);
					webServer?.ClearSessions();	// No web server yet, if no step needed to be configured by the user.
				}

				if (!(webServer is null))
				{
					webServer.ResourceOverride = "/Starting.md";
					await ClientEvents.PushEvent(ClientEvents.GetTabIDs(), "Reload", string.Empty);

					if (!(SetupResources is null))
					{
						foreach (HttpResource Resource in SetupResources)
							webServer.Unregister(Resource);
					}

					webServer.ConfigureMutualTls(ClientCertificates, TrustClientCertificates, PortSpecificMTlsSettings, true);
					webServer.NetworkChanged();

					webServer.AddHttpPorts(GetConfigPorts("HTTP"));

					if (!(certificate is null))
					{
						webServer.AddHttpsPorts(GetConfigPorts("HTTPS"));
						webServer.UpdateCertificate(certificate);
					}
				}
				else
				{
					if (!(certificate is null))
					{
						webServer = new HttpServer(GetConfigPorts("HTTP"), GetConfigPorts("HTTPS"), certificate, true,
							ClientCertificates, TrustClientCertificates, PortSpecificMTlsSettings, true);
					}
					else
						webServer = new HttpServer(GetConfigPorts("HTTP"), null, null, true);

					webServer.Register("/Starting.md", StartingMd);
					webServer.ResourceOverride = "/Starting.md";
					webServer.ResourceOverrideFilter = "^(?!/Settings/TestDomainName$)";	// Used by the deferred test of domain names, below.
					webServer.LoginAuditor = loginAuditor;

					webServer.CustomError += WebServer_CustomError;

					foreach (SystemConfiguration Configuration in configurations)
					{
						try
						{
							await Configuration.InitSetup(webServer);
						}
						catch (Exception)
						{
							await RepairIfInproperShutdown();

							try
							{
								await Configuration.InitSetup(webServer);
							}
							catch (Exception ex)
							{
								Log.Exception(ex);
							}
						}
					}
				}

				if (CheckDeferredConfigurations)
				{
					foreach (SystemConfiguration Configuration in configurations)
					{
						try
						{
							await Configuration.DeferredConfiguration(webServer);
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					}
				}

				webServer.SetHttp2ConnectionSettings(Http2Enabled, Http2InitialStreamWindowSize,
					Http2InitialConnectionWindowSize, Http2MaxFrameSize, Http2MaxConcurrentStreams,
					Http2HeaderTableSize, false, Http2NoRfc7540Priorities, Http2Profiling, true);

				webServer.ConnectionProfiled += WebServer_ConnectionProfiled;
				webServer.OnTryGetLocalResourceFileName += (string Resource, string Host, out string FileName) =>
					TryGetLocalResourceFileName(Resource, Host, out FileName);

				Types.SetModuleParameter("HTTP", webServer);
				Types.SetModuleParameter("X509", certificate);
				Types.SetModuleParameter("LoginAuditor", webServer.LoginAuditor);

				InternetContent.LocalDomainCheck += InternetContent_LocalDomainCheck;

				await WriteWebServerOpenPorts();
				webServer.OnNetworkChanged += async (Sender, e) =>
				{
					try
					{
						await WriteWebServerOpenPorts();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				};

				await CheckWAF();

				InternetContent.SetDefaultTimeout(60000, true);

				if (HasDomain)
				{
					if (DomainConfiguration.Instance.UseEncryption)
						jwtFactory = JwtFactory.CreateHmacSha256("https://" + Domain);
					else
						jwtFactory = JwtFactory.CreateHmacSha256("http://" + Domain);

					JwtFactory.ValidateAudience += (sender, e) =>
					{
						foreach (string Audience in e.Audience)
						{
							if (IsDomain(Audience, true))
							{
								e.Acceptable = true;
								return;
							}
						}
					};
				}
				else
					jwtFactory = JwtFactory.CreateHmacSha256(string.Empty);

				oauthEnvironment = new OAuth2Environment
				{
					LoginMasterFileName = Path.Combine(rootFolder, "MasterOAuth.md")
				};

				Types.SetModuleParameter("JWT", jwtFactory);
				Types.SetModuleParameter("Users", Users.Source);
				Types.SetModuleParameter("OAUTH2", oauthEnvironment);

				webServer.Register(new ProtectedResourceMetaData(oauthEnvironment));
				webServer.Register(new OAuthTokenResource(oauthEnvironment));
				webServer.Register(new OAuthDeviceAuthorizationResource(oauthEnvironment));
				webServer.Register(new OAuthAuthorizeResource(oauthEnvironment));
				webServer.Register(new OAuthIntrospectionResource(oauthEnvironment));
				webServer.Register(new AuthorizationServerMetaData(oauthEnvironment));
				webServer.Register(new OAuthRegistrationResource(oauthEnvironment));
				webServer.Register(new OAuthManagementResource(oauthEnvironment));
				webServer.Register(new HttpFolderResource("/Graphics", Path.Combine(appDataFolder, "Graphics"), false, false, true, false, HostDomainOptions.SameForAllDomains)); // TODO: Add authentication mechanisms for PUT & DELETE.
				webServer.Register(new HttpFolderResource("/Transforms", Path.Combine(appDataFolder, "Transforms"), false, false, true, false, HostDomainOptions.SameForAllDomains)); // TODO: Add authentication mechanisms for PUT & DELETE.
				webServer.Register(new HttpFolderResource("/highlight", "Highlight", false, false, true, false, HostDomainOptions.SameForAllDomains));   // Syntax highlighting library, provided by http://highlightjs.org
				webServer.Register(root = new HttpFolderResource(string.Empty, rootFolder, false, false, true, true, HostDomainOptions.UseDomainSubfolders));    // TODO: Add authentication mechanisms for PUT & DELETE.
				webServer.Register(httpxProxy = new HttpxProxy("/HttpxProxy", xmppClient, MaxChunkSize, null, null,
					HttpModule.GetAuthenticationSchemes("Admin.Communication.HTTPX")));	// GET and HEAD do not require a login.
				webServer.Register("/", GoToDefaultPage);
				webServer.Register(new HttpConfigurableFileResource("/robots.txt", Path.Combine(rootFolder, "robots.txt"), PlainTextCodec.DefaultContentType, true));
				webServer.Register(new HttpConfigurableFileResource("/favicon.ico", Path.Combine(rootFolder, "favicon.ico"), ImageCodec.ContentTypeIcon, false));
				webServer.Register(new ClientEvents());
				webServer.Register(new ClientEventsWebSocket());
				webServer.Register(new Login());
				webServer.Register(new Logout());
				webServer.Register(new MasterJavascript(webServer));
				webServer.Register(new Echo());
				webServer.Register(new WebResources.Ping());
				webServer.Register(new ProposeContract());
				webServer.Register(new UrlShortener());

				Icon FavIcon = new Icon(new Uri(GetUrl("/favicon.ico")),
					ImageCodec.ContentTypeIcon);
				Icon[] Icons = new Icon[] { FavIcon };

				mcpSniffers = new XmlFileSnifferSet(appDataFolder + "MCP" + Path.DirectorySeparatorChar +
					"Sniffers", "MCP Log %YEAR%-%MONTH%-%DAY%T%HOUR%.xml", TimeSpan.FromHours(8),
					appDataFolder + "Transforms" + Path.DirectorySeparatorChar + "SnifferXmlToHtml.xslt",
					7, BinaryPresentationMethod.ByteCount);

				FileStorageMcpServer FileStorageMcpServer;
				IdentityMcpServer IdentityMcpServer;
				XmppMcpServer XmppMcpServer;
				FeedbackMcpServer FeedbackMcpServer;

				webServer.Register(new Mcp.Content.InternetContentMcpServer("/MCP/Content", Icons, null, mcpSniffers));
				webServer.Register(new Mcp.Events.EventLogMcpServer("/MCP/EventLog", Icons, null, mcpSniffers));
				webServer.Register(FileStorageMcpServer = new FileStorageMcpServer("/MCP/Files",
					Path.Combine(appDataFolder, "MCP", "Files"), Icons, null, mcpSniffers));
				webServer.Register(new Mcp.Script.ScriptMcpServer("/MCP/Script",
					Icons, null, mcpSniffers));
				webServer.Register(new Mcp.Publish.PublishMcpServer("/MCP/Publish",
					rootFolder, Icons, null, mcpSniffers));
				webServer.Register(XmppMcpServer = new XmppMcpServer("/MCP/XMPP", Icons, null, mcpSniffers));
				webServer.Register(IdentityMcpServer = new IdentityMcpServer("/MCP/Identity",
					Icons, null, XmppMcpServer, mcpSniffers));
				webServer.Register(new ContractMcpServer("/MCP/Contract", Icons, null,
					FileStorageMcpServer, IdentityMcpServer, mcpSniffers));
				webServer.Register(FeedbackMcpServer = new FeedbackMcpServer("/MCP/Feedback",
					Icons, null, IdentityMcpServer, mcpSniffers));

				mcpModelsManager = await McpModelsManager.Create(webServer,
					Path.Combine(appDataFolder, "MCP", "Models"), mcpSniffers);

				FeedbackMcpServer.FeedbackReceived += async (sender, e) =>
				{
					await SendNotification(e.Markdown);
					Log.Notice(e.Markdown, e.Tags);
					e.Handled = true;
				};

				if (emoji1_24x24 is null)
				{
					emoji1_24x24 = new Emoji1LocalFiles(Emoji1SourceFileType.Svg, 24, 24, "/Graphics/Emoji1/svg/%FILENAME%",
						Path.Combine(runtimeFolder, "Graphics", "Emoji1.zip"), Path.Combine(appDataFolder, "Graphics"));

					MarkdownSettings.SetDefaultEmojiSource(emoji1_24x24, true);
					MarkdownToHtmlConverter.EmojiSource = emoji1_24x24;
					MarkdownToHtmlConverter.RootFolder = rootFolder;
				}

				root.AllowTypeConversion();

				XmlElement DefaultHttpResponseHeaders = Config.DocumentElement["DefaultHttpResponseHeaders"];
				if (!(DefaultHttpResponseHeaders is null))
				{
					foreach (XmlNode N in DefaultHttpResponseHeaders.ChildNodes)
					{
						if (N is XmlElement E && E.LocalName == "DefaultHttpResponseHeader")
						{
							string HeaderKey = XML.Attribute(E, "key");
							string HeaderValue = XML.Attribute(E, "value");

							root.AddDefaultResponseHeader(HeaderKey, HeaderValue);
						}
					}
				}

				XmlElement FileFolders = Config.DocumentElement["FileFolders"];
				if (!(FileFolders is null))
				{
					foreach (XmlNode N in FileFolders.ChildNodes)
					{
						if (N is XmlElement E && E.LocalName == "FileFolder")
						{
							string WebFolder = XML.Attribute(E, "webFolder");
							string FolderPath = XML.Attribute(E, "folderPath");

							HttpFolderResource FileFolder = new HttpFolderResource(WebFolder, FolderPath, false, false, true, true, HostDomainOptions.SameForAllDomains);
							webServer.Register(FileFolder);

							foreach (XmlNode N2 in E.ChildNodes)
							{
								if (N2 is XmlElement E2 && E2.LocalName == "DefaultHttpResponseHeader")
								{
									string HeaderKey = XML.Attribute(E2, "key");
									string HeaderValue = XML.Attribute(E2, "value");

									FileFolder.AddDefaultResponseHeader(HeaderKey, HeaderValue);
								}
							}
						}
					}
				}

				XmlElement VanityResources = Config.DocumentElement["VanityResources"];
				if (!(VanityResources is null))
				{
					foreach (XmlNode N in VanityResources.ChildNodes)
					{
						if (N is XmlElement E && E.LocalName == "VanityResource")
						{
							string RegEx = XML.Attribute(E, "regex");
							string Url = XML.Attribute(E, "url");

							try
							{
								webServer.RegisterVanityResource(RegEx, Url);
							}
							catch (Exception ex)
							{
								Log.Error("Unable to register vanity resource: " + ex.Message,
									new KeyValuePair<string, object>("RegEx", RegEx),
									new KeyValuePair<string, object>("Url", Url));
							}
						}
					}
				}

				XmlElement Redirections = Config.DocumentElement["Redirections"];
				if (!(Redirections is null))
				{
					foreach (XmlNode N in Redirections.ChildNodes)
					{
						if (N is XmlElement E && E.LocalName == "Redirection")
						{
							string Resource = XML.Attribute(E, "resource");
							string Location = XML.Attribute(E, "location");
							bool IncludeSubPaths = XML.Attribute(E, "includeSubPaths", false);
							bool Permanent = XML.Attribute(E, "permanent", false);

							try
							{
								webServer.Register(new HttpRedirectionResource(Resource, Location, IncludeSubPaths, Permanent));
							}
							catch (Exception ex)
							{
								Log.Error("Unable to register redirection: " + ex.Message,
									LoginAuditor.ResourceTag(Resource),
									new KeyValuePair<string, object>("Location", Location),
									new KeyValuePair<string, object>("IncludeSubPaths", IncludeSubPaths),
									new KeyValuePair<string, object>("Permanent", Permanent));
							}
						}
					}
				}

				XmlElement ReverseProxy = Config.DocumentElement["ReverseProxy"];
				if (!(ReverseProxy is null))
				{
					foreach (XmlNode N in ReverseProxy.ChildNodes)
					{
						if (!(N is XmlElement E))
							continue;

						HttpReverseProxyResource Proxy = null;
						string RemoteDomain = XML.Attribute(E, "remoteDomain");
						string RemoteFolder = XML.Attribute(E, "remoteFolder");
						bool Encrypted = XML.Attribute(E, "encrypted", false);
						int RemotePort = XML.Attribute(E, "remotePort", Encrypted ? HttpServer.DefaultHttpsPort : HttpServer.DefaultHttpPort);
						bool UseSession = XML.Attribute(E, "useSession", false);
						int TimeoutMs = XML.Attribute(E, "timeoutMs", 10000);
						string Privilege = XML.Attribute(E, "privilege");
						int MaxConcurrent = XML.Attribute(E, "maxConcurrent", 0);

						switch (E.LocalName)
						{
							case "ProxyResource":
								string LocalResource = XML.Attribute(E, "localResource");

								try
								{
									if (string.IsNullOrEmpty(Privilege))
									{
										Proxy = new HttpReverseProxyResource(LocalResource, RemoteDomain, RemotePort, RemoteFolder, Encrypted,
											TimeSpan.FromMilliseconds(TimeoutMs), UseSession);
									}
									else
									{
										Proxy = new HttpReverseProxyResource(LocalResource, RemoteDomain, RemotePort, RemoteFolder, Encrypted,
											TimeSpan.FromMilliseconds(TimeoutMs), UseSession, HttpModule.GetAuthenticationSchemes(Privilege),
											Privilege);
									}

									webServer.Register(Proxy);
								}
								catch (Exception ex)
								{
									Log.Error("Unable to register reverse proxy: " + ex.Message,
										new KeyValuePair<string, object>("LocalResource", LocalResource),
										new KeyValuePair<string, object>("RemoteDomain", RemoteDomain),
										new KeyValuePair<string, object>("Encrypted", Encrypted),
										new KeyValuePair<string, object>("RemotePort", RemotePort),
										new KeyValuePair<string, object>("RemoteFolder", RemoteFolder),
										new KeyValuePair<string, object>("UseSession", UseSession),
										new KeyValuePair<string, object>("TimeoutMs", TimeoutMs));
								}
								break;

							case "ProxyDomain":
								string LocalDomain = XML.Attribute(E, "localDomain");

								try
								{
									if (string.IsNullOrEmpty(Privilege))
									{
										Proxy = new HttpReverseProxyResource(
											"/", RemoteDomain, RemotePort, RemoteFolder, Encrypted,
											TimeSpan.FromMilliseconds(TimeoutMs), UseSession);
									}
									else
									{
										Proxy = new HttpReverseProxyResource(
											"/", RemoteDomain, RemotePort, RemoteFolder, Encrypted,
											TimeSpan.FromMilliseconds(TimeoutMs), UseSession,
											HttpModule.GetAuthenticationSchemes(Privilege), Privilege);
									}

									webServer.RegisterDomainProxy(LocalDomain, Proxy);
								}
								catch (Exception ex)
								{
									Log.Error("Unable to register reverse proxy: " + ex.Message,
										new KeyValuePair<string, object>("LocalDomain", LocalDomain),
										new KeyValuePair<string, object>("RemoteDomain", RemoteDomain),
										new KeyValuePair<string, object>("Encrypted", Encrypted),
										new KeyValuePair<string, object>("RemotePort", RemotePort),
										new KeyValuePair<string, object>("RemoteFolder", RemoteFolder),
										new KeyValuePair<string, object>("UseSession", UseSession),
										new KeyValuePair<string, object>("TimeoutMs", TimeoutMs));
								}
								break;

							default:
								continue;
						}

						if (MaxConcurrent > 0)
							await Proxy.EnableRateLimit(MaxConcurrent);
					}
				}

				await LoadScriptResources();

				if (Cancel.IsCancellationRequested)
					return false;

				httpxServer = new HttpxServer(xmppClient, webServer, MaxChunkSize);
				Types.SetModuleParameter("HTTPX", httpxProxy);
				Types.SetModuleParameter("HTTPXS", httpxServer);

				httpxProxy.IbbClient = ibbClient;
				httpxServer.IbbClient = ibbClient;

				httpxProxy.Socks5Proxy = socksProxy;
				httpxServer.Socks5Proxy = socksProxy;

				if (xmppCredentials.Sniffer || HttpSniffersPerEndpoint)
				{
					ISniffer Sniffer;

					Sniffer = new XmlFileSniffer(appDataFolder + "HTTP" + Path.DirectorySeparatorChar +
						"HTTP Log %YEAR%-%MONTH%-%DAY%T%HOUR%.xml",
						appDataFolder + "Transforms" + Path.DirectorySeparatorChar + "SnifferXmlToHtml.xslt",
						7, BinaryPresentationMethod.ByteCount);
					webServer.Add(Sniffer);

					if (HttpSniffersPerEndpoint)
					{
						xmlFileSnifferCache = new Cache<string, XmlFileSniffer>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.FromHours(1));
						xmlFileSnifferCache.Removed += XmlFileSnifferCache_Removed;

						webServer.GetCustomSniffers += GetCustomHttpSniffers;
					}
				}

				await ClientEvents.PushEvent(ClientEvents.GetTabIDs(), "Reload", string.Empty);

				try
				{
					coapEndpoint = new CoapEndpoint();
					Types.SetModuleParameter("CoAP", coapEndpoint);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				GetDataSourcesEventArgs Sources;
				IDataSource[] InitialSources = null;

				try
				{
					InitialSources = new IDataSource[]
					{
						new GroupSource(),
						new JobSource(),
						new MeteringTopology(),
						new OutputSource(),
						new ProcessorSource(),
						new ReportsDataSource()
					};

					Sources = new GetDataSourcesEventArgs(InitialSources);
				}
				catch (Exception)
				{
					await RepairIfInproperShutdown();

					try
					{
						InitialSources ??= new IDataSource[]
						{
							new GroupSource(),
							new JobSource(),
							new MeteringTopology(),
							new OutputSource(),
							new ProcessorSource(),
							new ReportsDataSource()
						};

						Sources = new GetDataSourcesEventArgs(InitialSources);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
						Sources = new GetDataSourcesEventArgs();
					}
				}

				await ReportsDataSource.RegisterRootNode(new ReportFilesFolder(reportsFolder, "Report Files", null));

				Types.GetLoadedModules();   // Makes sure all modules are instantiated, allowing static constructors to add
											// appropriate data sources, if necessary.

				await GetDataSources.Raise(typeof(Gateway), Sources);

				concentratorServer = await ConcentratorServer.Create(xmppClient, thingRegistryClient, provisioningClient, Sources.Sources);
				avatarClient = new AvatarClient(xmppClient, pepClient);

				Types.SetModuleParameter("Concentrator", concentratorServer);
				Types.SetModuleParameter("Sources", concentratorServer.DataSources);
				Types.SetModuleParameter("DefaultSource", MeteringTopology.SourceID);
				Types.SetModuleParameter("Sensor", concentratorServer.SensorServer);
				Types.SetModuleParameter("Control", concentratorServer.ControlServer);
				Types.SetModuleParameter("Registry", thingRegistryClient);
				Types.SetModuleParameter("Provisioning", provisioningClient);
				Types.SetModuleParameter("Contracts", contractsClient);
				Types.SetModuleParameter("Avatar", avatarClient);
				Types.SetModuleParameter("Scheduler", scheduler);
				Types.SetModuleParameter("FavIcon", GetUrl("/favicon.ico"));

				if (HasDomain)
					Types.SetModuleParameter("Domain", Domain.Value);

				concentratorServer.SensorServer.AssignAuthority += SensorServer_AssignAuthority;

				if (FirstStart)
				{
					MeteringTopology.OnNewMomentaryValues += NewMomentaryValues;
					ProvisionedMeteringNode.QrCodeUrlRequested += ProvisionedMeteringNode_QrCodeUrlRequested;
				}

				DeleteOldDataSourceEvents(null);

				try
				{
					string BinaryFolder = AppDomain.CurrentDomain.BaseDirectory;
					string[] LanguageFiles = Directory.GetFiles(BinaryFolder, "*.lng", SearchOption.AllDirectories);
					string FileName;

					if (LanguageFiles.Length > 0)
					{
						XmlSchema Schema = XSL.LoadSchema(Translator.SchemaResource, typeof(Translator).Assembly);

						foreach (string LanguageFile in LanguageFiles)
						{
							if (Cancel.IsCancellationRequested)
								return false;

							string Xml = null;

							try
							{
								FileName = LanguageFile;
								if (FileName.StartsWith(BinaryFolder))
									FileName = FileName[BinaryFolder.Length..];

								DateTime LastWriteTime = File.GetLastWriteTimeUtc(LanguageFile);
								DateTime LastImportedTime = await RuntimeSettings.GetAsync(FileName, DateTime.MinValue);

								if (LastWriteTime > LastImportedTime)
								{
									Log.Informational("Importing language file.", FileName);

									Xml = await Files.ReadAllTextAsync(LanguageFile);
									XmlDocument Doc = XML.ParseXml(Xml, true);

									XSL.Validate(FileName, Doc, Translator.SchemaRoot, Translator.SchemaNamespace, Schema);

									using (XmlReader r = new XmlNodeReader(Doc))
									{
										await Translator.ImportAsync(r);
									}

									RuntimeSettings.Set(FileName, LastWriteTime);
								}
							}
							catch (XmlException ex)
							{
								ex = XML.AnnotateException(ex, Xml);
								Log.Exception(ex, LanguageFile);
							}
							catch (Exception ex)
							{
								Log.Exception(ex, LanguageFile);
							}
						}
					}

					foreach (string UnhandledException in Directory.GetFiles(appDataFolder, "UnhandledException*.txt", SearchOption.TopDirectoryOnly))
					{
						try
						{
							string Msg = await Files.ReadAllTextAsync(UnhandledException);
							File.Delete(UnhandledException);

							StringBuilder sb = new StringBuilder();

							sb.AppendLine("Unhandled Exception");
							sb.AppendLine("=======================");
							sb.AppendLine();
							sb.AppendLine("```");
							sb.AppendLine(Msg);
							sb.AppendLine("```");

							Log.Emergency(sb.ToString());
						}
						catch (Exception ex)
						{
							Log.Emergency(ex, UnhandledException);
						}
					}

					ChunkedList<IModule> FailedModules = new ChunkedList<IModule>();
					bool AllStarted = await Types.StartAllModules(int.MaxValue, new ModuleStartOrder(), null, FailedModules, Cancel);

					if (Cancel.IsCancellationRequested)
						return false;

					if (AllStarted)
						Log.Informational("Server started.");
					else
					{
						StringBuilder sb = new StringBuilder();

						sb.AppendLine("Unable to start all modules. The following modules failed to load:");
						sb.AppendLine();

						foreach (IModule Module in FailedModules)
						{
							sb.Append("* `");
							sb.Append(Module.GetType().FullName);
							sb.AppendLine("`");
						}

						Log.Critical(sb.ToString());
					}

					await HttpModule.CheckLocalWebServerNode();
					await ProcessServiceConfigurations(false);

					if (!(NewConfigurations is null))
					{
						foreach (SystemConfiguration Configuration in NewConfigurations)
						{
							StringBuilder sb = new StringBuilder();

							sb.AppendLine("New System Configuration");
							sb.AppendLine("=============================");
							sb.AppendLine();
							sb.AppendLine("A new system configuration is available.");
							sb.AppendLine("It has been set to simplified configuration, to not stop processing.");
							sb.AppendLine("You should review the configuration however, as soon as possible.");
							sb.AppendLine();
							sb.Append("[Click here to review the new system configuration](http");

							if (DomainConfiguration.Instance.UseEncryption &&
								!string.IsNullOrEmpty(DomainConfiguration.Instance.Domain))
							{
								sb.Append('s');
							}

							sb.Append("://");
							sb.Append(DomainConfiguration.Instance.Domain);
							sb.Append(Configuration.Resource);
							sb.AppendLine(").");

							Log.Alert(sb.ToString());
						}
					}
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
				finally
				{
					if (!(webServer is null))
					{
						webServer.ResourceOverride = null;
						webServer.ResourceOverrideFilter = null;

						if (webServer.GetPorts(true, true).Length == 0) // No ports opened
							ScheduleEvent(AttemptReopenPorts, DateTime.Now.AddMinutes(1), null);
					}

					if (!(startingServer is null))
					{
						await startingServer.ReleaseMutex();
						startingServer.Dispose();
						startingServer = null;
					}

					if (!Cancel.IsCancellationRequested && xmppClient.State != XmppState.Connected)
						await xmppClient.Connect();
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);

				if (!(startingServer is null))
				{
					await startingServer.ReleaseMutex();
					startingServer.Dispose();
					startingServer = null;
				}

				if (!(gatewayRunning is null))
				{
					await gatewayRunning.ReleaseMutex();
					gatewayRunning.Dispose();
					gatewayRunning = null;
				}

				ExceptionDispatchInfo.Capture(ex).Throw();
			}

			return true;
		}

		/// <summary>
		/// Checks the Web Application Firewall file and loads or reloads it if necessary.
		/// </summary>
		public static async Task CheckWAF()
		{
			string WafFile = Path.Combine(appDataFolder, WebApplicationFirewallLocalFileName);
			if (File.Exists(WafFile))
			{
				try
				{
					DateTime LastUpdated = File.GetLastWriteTimeUtc(WafFile);

					// The time can also be older than before, if an older version of the file has been put back.

					if (LastUpdated != wafTimestamp)
					{
						if (webServer.WebApplicationFirewall is null)
						{
							WebApplicationFirewall Waf = WebApplicationFirewall.LoadFromFile(WafFile, loginAuditor, appDataFolder);
							webServer.WebApplicationFirewall = Waf;
							Log.Informational("Web Application Firewall configuration loaded.", WafFile);
						}
						else
						{
							await webServer.WebApplicationFirewall.Reload();
							Log.Informational("Web Application Firewall configuration reloaded due to file change.", WafFile);
						}

						wafTimestamp = LastUpdated;
					}
				}
				catch (Exception ex)
				{
					Log.Exception(ex, WafFile);
				}
			}
		}

		private static void AttemptReopenPorts(object _)
		{
			webServer.NetworkChanged();

			if (webServer.GetPorts(true, true).Length == 0) // No ports opened
				ScheduleEvent(AttemptReopenPorts, DateTime.Now.AddMinutes(1), null);
		}

		private static Task GetCustomHttpSniffers(object Sender, CustomSniffersEventArgs e)
		{
			int i, c = e.Sniffers?.Length ?? 0;

			for (i = 0; i < c; i++)
			{
				if (e.Sniffers[i] is XmlFileSniffer)
				{
					string RemoteIp = e.RemoteEndpoint.RemovePortNumber();

					if (!(xmlFileSnifferCache?.TryGetValue(RemoteIp, out XmlFileSniffer Cached) ?? false))
					{
						Cached = new XmlFileSniffer(appDataFolder + "HTTP" + Path.DirectorySeparatorChar +
							RemoteIp.Replace(':', '_') + Path.DirectorySeparatorChar +
							"HTTP Log %YEAR%-%MONTH%-%DAY%T%HOUR%.xml",
							appDataFolder + "Transforms" + Path.DirectorySeparatorChar + "SnifferXmlToHtml.xslt",
							7, BinaryPresentationMethod.ByteCount);

						Cached.OnBeforeWrite += (sender, e2) =>
						{
							xmlFileSnifferCache?.Ping(RemoteIp);
						};

						xmlFileSnifferCache?.Add(RemoteIp, Cached);
					}

					e.Sniffers[i] = Cached;
				}
			}

			return Task.CompletedTask;
		}

		private static async Task XmlFileSnifferCache_Removed(object Sender, CacheItemEventArgs<string, XmlFileSniffer> e)
		{
			await e.Value.DisposeAsync();
		}

		private static Task ProvisionedMeteringNode_QrCodeUrlRequested(object Sender, GetQrCodeUrlEventArgs e)
		{
			StringBuilder Link = new StringBuilder();
			Link.Append("https://");

			if (HasDomain)
				Link.Append(Domain);
			else
				Link.Append(XmppClient.Domain);

			Link.Append("/QR/");
			Link.Append(WebUtility.UrlEncode(e.Text));
			Link.Append("?w=400&h=400&q=2");

			e.Url = Link.ToString();

			return Task.CompletedTask;
		}

		private static async Task StartingMd(HttpRequest Request, HttpResponse Response)
		{
			if (string.IsNullOrEmpty(webServer?.ResourceOverride))
				throw new TemporaryRedirectException("/");

			string Markdown;

			try
			{
				Markdown = await Files.ReadAllTextAsync(Path.Combine(rootFolder, "Starting.md"));
			}
			catch (Exception)
			{
				StringBuilder sb = new StringBuilder();

				sb.AppendLine("Title: Starting");
				sb.AppendLine("Description: The starting page will be displayed while the service is being started.");
				sb.AppendLine("Cache-Control: max-age=0, no-cache, no-store");
				sb.AppendLine("Refresh: 2");
				sb.AppendLine();
				sb.AppendLine("============================================================================================================================================");
				sb.AppendLine();
				sb.AppendLine("Starting Service");
				sb.AppendLine("====================");
				sb.AppendLine();
				sb.AppendLine("Please wait while the service is being started. This page will update automatically.");

				Markdown = sb.ToString();
			}

			Variables v = Request.Session ?? new Variables();
			MarkdownSettings Settings = new MarkdownSettings(emoji1_24x24, true, v);
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Settings);
			string Html = await Doc.GenerateHTML();

			Response.ContentType = "text/html; charset=utf-8";
			await Response.Write(true, System.Text.Encoding.UTF8.GetBytes(Html));
			await Response.SendResponse();
		}

		private static Task GoToDefaultPage(HttpRequest Request, HttpResponse Response)
		{
			if (TryGetDefaultPage(Request, out string DefaultPage))
				return Response.SendResponse(new TemporaryRedirectException(DefaultPage));
			else
				return Response.SendResponse(new NotFoundException("No default page defined."));
		}

		private class ModuleStartOrder : IModuleOrder
		{
			private readonly DependencyOrder dependencyOrder = new DependencyOrder();

			/// <summary>
			/// Sets the modules to order.
			/// </summary>
			/// <param name="Modules">Modules available.</param>
			public void SetModules(IEnumerable<IModule> Modules)
			{
				this.dependencyOrder.SetModules(Modules);
			}

			/// <summary>
			/// Compares two modules.
			/// </summary>
			/// <param name="x">Module 1</param>
			/// <param name="y">Module 2</param>
			/// <returns>Negative if x before y, positive if x after y.</returns>
			public int Compare(IModule x, IModule y)
			{
				int c1 = this.ModuleCategory(x);
				int c2 = this.ModuleCategory(y);

				int i = c1 - c2;
				if (i != 0)
					return i;

				return this.dependencyOrder.Compare(x, y);
			}

			private int ModuleCategory(IModule x)
			{
				if (x is Persistence.LifeCycle.DatabaseModule)
					return 1;
				else if (x is Runtime.Transactions.TransactionModule)
					return 2;
				else if (x is NetworkingModule)
					return int.MaxValue;
				else
					return 3;
			}
		}

		private static async Task RepairIfInproperShutdown()
		{
			IDatabaseProvider DatabaseProvider = Database.Provider;
			Type ProviderType = DatabaseProvider.GetType();
			PropertyInfo AutoRepairReportFolder = ProviderType.GetProperty("AutoRepairReportFolder");
			AutoRepairReportFolder?.SetValue(DatabaseProvider, Path.Combine(AppDataFolder, "Backup"));

			MethodInfo MI = ProviderType.GetMethod("RepairIfInproperShutdown", new Type[] { typeof(string) });

			if (!(MI is null))
			{
				Task T = MI.Invoke(DatabaseProvider, new object[] { AppDataFolder + "Transforms" + Path.DirectorySeparatorChar + "DbStatXmlToHtml.xslt" }) as Task;

				if (T is Task<string[]> StringArrayTask)
					DatabaseConfiguration.RepairedCollections = await StringArrayTask;
				else if (!(T is null))
					await T;
			}
		}

		/// <summary>
		/// Loads system configurations from a database. Configurations that precede, or perform, the selection of database are stored in
		/// the internal database. All others are stored in the selected database.
		/// </summary>
		/// <param name="Provider">Database to load configurations from.</param>
		/// <param name="Configurations">Configurations, ordered by type name. Configurations found in the database replace
		/// configurations in this collection. Configurations missing in the database, for instance because another database has been
		/// selected during setup, or a backup has been restored, are added to it.</param>
		private static async Task LoadConfigurations(IDatabaseProvider Provider, Dictionary<string, SystemConfiguration> Configurations)
		{
			bool IsInternal = Provider == internalProvider;
			Dictionary<string, bool> Loaded = new Dictionary<string, bool>();

			foreach (SystemConfiguration Configuration in await Provider.Find<SystemConfiguration>(0, int.MaxValue))
			{
				if (Configuration.Priority <= 0 && !IsInternal)
					continue;    // Originates from a restored backup of an internal database.

				string s = Configuration.GetType().FullName;

				if (Loaded.ContainsKey(s))
				{
					await Provider.Delete(Configuration);     // No duplicates allowed by mistake
					continue;
				}

				Loaded[s] = true;

				if (!(webServer is null) && Configurations.TryGetValue(s, out SystemConfiguration OldConfiguration))
					await OldConfiguration.UnregisterSetup(webServer);

				Configurations[s] = Configuration;
				Configuration.SetStaticInstance(Configuration);

				if (!(webServer is null))
					await Configuration.InitSetup(webServer);
			}

			foreach (KeyValuePair<string, SystemConfiguration> P in Configurations)
			{
				if (Loaded.ContainsKey(P.Key) || (P.Value.Priority <= 0 && !IsInternal))
					continue;

				P.Value.ObjectId = Guid.Empty;    // Object IDs are assigned by the database.
				await Provider.Insert(P.Value);
			}
		}

		/// <summary>
		/// Clears caches containing objects loaded from the database. Called when another database has been selected.
		/// </summary>
		private static async Task ClearDatabaseCaches()
		{
			loginAuditor.ClearCache();
			Translator.ClearCache();
			Users.ClearCache();
			Roles.ClearCache();

			nonceValues = await Database.GetDictionary("Nonces");
		}

		private static async Task WriteWebServerOpenPorts()
		{
			StringBuilder sb = new StringBuilder();

			foreach (int Port in webServer.OpenPorts)
				sb.AppendLine(Port.ToString());

			try
			{
				await Files.WriteAllTextAsync(appDataFolder + "Ports.txt", sb.ToString());
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static void Assert_UnauthorizedAccess(object Sender, UnauthorizedAccessEventArgs e)
		{
			DateTime Now = DateTime.Now;
			string Key = e.Trace.ToString();

			lock (lastUnauthorizedAccess)
			{
				if (lastUnauthorizedAccess.TryGetValue(Key, out DateTime TP) && (Now - TP).TotalHours < 1)
					return;

				lastUnauthorizedAccess[Key] = Now;
			}

			StringBuilder Markdown = new StringBuilder();

			Markdown.AppendLine("Unauthorized access detected and prevented.");
			Markdown.AppendLine("===============================================");
			Markdown.AppendLine();
			Markdown.AppendLine("| Details ||");
			Markdown.AppendLine("|:---|:---|");
			Markdown.Append("| Method | `");
			Markdown.Append(e.Method.Name);
			Markdown.AppendLine("` |");
			Markdown.Append("| Type | `");
			Markdown.Append(e.Type.FullName);
			Markdown.AppendLine("` |");
			Markdown.Append("| Assembly | `");
			Markdown.Append(e.Assembly.GetName().Name);
			Markdown.AppendLine("` |");
			Markdown.Append("| Date | ");
			Markdown.Append(MarkdownDocument.Encode(Now.ToShortDateString()));
			Markdown.AppendLine(" |");
			Markdown.Append("| Time | ");
			Markdown.Append(MarkdownDocument.Encode(Now.ToLongTimeString()));
			Markdown.AppendLine(" |");
			Markdown.AppendLine();
			Markdown.AppendLine("Stack Trace:");
			Markdown.AppendLine();
			Markdown.AppendLine("```");
			Markdown.AppendLine(Log.CleanStackTrace(e.Trace.ToString()));
			Markdown.AppendLine("```");

			SendNotification(Markdown.ToString());
		}

		private static void CheckContentFiles(string ManifestFileName, Dictionary<string, CopyOptions> ContentOptions)
		{
			try
			{
				XmlDocument Doc = XML.LoadFromFile(ManifestFileName, true);

				if (!(Doc.DocumentElement is null) &&
					Doc.DocumentElement.LocalName == "Module" &&
					Doc.DocumentElement.NamespaceURI == "http://waher.se/Schema/ModuleManifest.xsd")
				{
					CheckContentFiles(Doc.DocumentElement, runtimeFolder, runtimeFolder, appDataFolder, ContentOptions);
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex, ManifestFileName);
			}
		}

		private enum CopyOptions
		{
			IfNewer,
			Always,
			IfNotExists
		}

		private static void CheckContentFiles(XmlElement Element, string RuntimeFolder, string RuntimeSubfolder, string AppDataSubFolder,
			Dictionary<string, CopyOptions> ContentOptions)
		{
			bool AppDataFolderChecked = false;

			foreach (XmlNode N in Element.ChildNodes)
			{
				if (N is XmlElement E)
				{
					switch (E.LocalName)
					{
						case "Folder":
							string Name = XML.Attribute(E, "name");
							CheckContentFiles(E, RuntimeFolder, Path.Combine(RuntimeSubfolder, Name), Path.Combine(AppDataSubFolder, Name),
								ContentOptions);
							break;

						case "Content":
							Name = XML.Attribute(E, "fileName");
							CopyOptions CopyOptions = XML.Attribute(E, "copy", CopyOptions.IfNewer);

							string s = Path.Combine(RuntimeSubfolder, Name);
							if (!File.Exists(s))
							{
								s = Path.Combine(RuntimeFolder, Name);
								if (!File.Exists(s))
									break;
							}

							if (!AppDataFolderChecked)
							{
								AppDataFolderChecked = true;

								if (!Directory.Exists(AppDataSubFolder))
									Directory.CreateDirectory(AppDataSubFolder);
							}

							string s2 = Path.Combine(AppDataSubFolder, Name);

							if (CopyOptions == CopyOptions.Always || !File.Exists(s2))
							{
								File.Copy(s, s2, true);
								ContentOptions[s2] = CopyOptions;
							}
							else if (CopyOptions == CopyOptions.IfNewer)
							{
								DateTime TP = File.GetLastWriteTimeUtc(s);
								DateTime TP2 = File.GetLastWriteTimeUtc(s2);

								if (TP > TP2 &&
									(!ContentOptions.TryGetValue(s2, out CopyOptions CopyOptions2) ||
									CopyOptions2 != CopyOptions.Always))
								{
									File.Copy(s, s2, true);
									ContentOptions[s2] = CopyOptions;
								}
							}
							break;
					}
				}
			}
		}

		/// <summary>
		/// Copies the installation utility to the InstallUtility subfolder, from where it is run when the
		/// software is updated, if any of its files in the program folder are newer, or missing in the subfolder.
		/// The utility is copied as a whole, and only if its files in the program folder are consistent, as a
		/// mix of old and new files may not run. Files the utility depends on, according to its deps.json file,
		/// are copied even if the manifest file does not list them.
		/// </summary>
		/// <param name="ManifestFileName">File name of manifest of installation utility.</param>
		private static void CheckInstallUtilityFiles(string ManifestFileName)
		{
			try
			{
				XmlDocument Doc = XML.LoadFromFile(ManifestFileName, true);

				if (Doc.DocumentElement is null ||
					Doc.DocumentElement.LocalName != "Module" ||
					Doc.DocumentElement.NamespaceURI != "http://waher.se/Schema/ModuleManifest.xsd")
				{
					return;
				}

				Dictionary<string, bool> FileNames = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
				Dictionary<string, Version> Assemblies = new Dictionary<string, Version>(StringComparer.OrdinalIgnoreCase);

				foreach (XmlNode N in Doc.DocumentElement.ChildNodes)
				{
					if (N is XmlElement E && E.LocalName == "Assembly")
						FileNames[XML.Attribute(E, "fileName")] = true;
				}

				// The manifest file lists the executable file for Windows. On Linux and macOS, it has no extension.
				FileNames[Path.GetFileNameWithoutExtension(ManifestFileName)] = true;

				string DepsFileName = Path.ChangeExtension(ManifestFileName, "deps.json");
				if (File.Exists(DepsFileName))
					GetRuntimeFiles(DepsFileName, FileNames, Assemblies);

				string InstallUtilityFolder = Path.Combine(runtimeFolder, "InstallUtility");
				List<string> Changed = new List<string>();
				bool Update = false;

				foreach (string Name in FileNames.Keys)
				{
					string s = Path.Combine(runtimeFolder, Name);
					if (!File.Exists(s))
						continue;

					string s2 = Path.Combine(InstallUtilityFolder, Name);
					if (File.Exists(s2))
					{
						DateTime TP = File.GetLastWriteTimeUtc(s);
						DateTime TP2 = File.GetLastWriteTimeUtc(s2);

						if (TP == TP2 && new FileInfo(s).Length == new FileInfo(s2).Length)
							continue;   // Same file.

						if (TP > TP2)
							Update = true;
					}
					else
						Update = true;

					Changed.Add(Name);
				}

				if (!Update)
					return;

				foreach (KeyValuePair<string, Version> P in Assemblies)
				{
					string s = Path.Combine(runtimeFolder, P.Key);

					if (!File.Exists(s))
					{
						Log.Warning("Installation Utility not copied to InstallUtility subfolder, as a file it depends on is missing.", P.Key);
						return;
					}

					if (!(P.Value is null))
					{
						Version Found = AssemblyName.GetAssemblyName(s).Version;

						if (Found < P.Value)
						{
							Log.Warning("Installation Utility not copied to InstallUtility subfolder, as an assembly it depends on has version " +
								Found.ToString() + ", while version " + P.Value.ToString() + " is required.", P.Key);
							return;
						}
					}
				}

				foreach (string Name in Changed)
				{
					string s2 = Path.Combine(InstallUtilityFolder, Name);

					if (File.Exists(s2) && !CanReplace(s2))
					{
						Log.Warning("Installation Utility not copied to InstallUtility subfolder, as a file there is in use. " +
							"A new attempt will be made the next time the service starts.", s2);
						return;
					}
				}

				Log.Notice("Copying Installation Utility executable files to InstallUtility subfolder.");

				if (!Directory.Exists(InstallUtilityFolder))
					Directory.CreateDirectory(InstallUtilityFolder);

				foreach (string Name in Changed)
					File.Copy(Path.Combine(runtimeFolder, Name), Path.Combine(InstallUtilityFolder, Name), true);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, ManifestFileName);
			}
		}

		/// <summary>
		/// Checks if a file can be replaced, i.e. that it is not locked by a process, and not read-only.
		/// </summary>
		/// <param name="FileName">File name.</param>
		/// <returns>If the file can be replaced.</returns>
		private static bool CanReplace(string FileName)
		{
			try
			{
				using (FileStream f = new FileStream(FileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
				{
					return true;
				}
			}
			catch (IOException)
			{
				return false;
			}
			catch (UnauthorizedAccessException)
			{
				return false;
			}
		}

		/// <summary>
		/// Gets the files an application needs at runtime, from its deps.json file.
		/// </summary>
		/// <param name="DepsFileName">File name of deps.json file.</param>
		/// <param name="FileNames">Names of runtime files, managed and native, are added here.</param>
		/// <param name="Assemblies">Names of managed assemblies are added here, together with the assembly version
		/// required, if specified.</param>
		private static void GetRuntimeFiles(string DepsFileName, Dictionary<string, bool> FileNames,
			Dictionary<string, Version> Assemblies)
		{
			if (!(JSON.Parse(File.ReadAllText(DepsFileName)) is Dictionary<string, object> Deps) ||
				!Deps.TryGetValue("runtimeTarget", out object Obj) ||
				!(Obj is Dictionary<string, object> RuntimeTarget) ||
				!RuntimeTarget.TryGetValue("name", out Obj) ||
				!(Obj is string TargetName) ||
				!Deps.TryGetValue("targets", out Obj) ||
				!(Obj is Dictionary<string, object> Targets) ||
				!Targets.TryGetValue(TargetName, out Obj) ||
				!(Obj is Dictionary<string, object> Libraries))
			{
				return;
			}

			foreach (object Library in Libraries.Values)
			{
				if (!(Library is Dictionary<string, object> Assets))
					continue;

				if (Assets.TryGetValue("runtime", out Obj) && Obj is Dictionary<string, object> Runtime)
				{
					foreach (KeyValuePair<string, object> P in Runtime)
					{
						string FileName = Path.GetFileName(P.Key);
						Version MinVersion = null;

						if (P.Value is Dictionary<string, object> Properties &&
							Properties.TryGetValue("assemblyVersion", out Obj) &&
							Obj is string s)
						{
							Version.TryParse(s, out MinVersion);
						}

						FileNames[FileName] = true;
						Assemblies[FileName] = MinVersion;
					}
				}

				if (Assets.TryGetValue("native", out Obj) && Obj is Dictionary<string, object> Native)
				{
					foreach (string AssetPath in Native.Keys)
						FileNames[Path.GetFileName(AssetPath)] = true;
				}
			}
		}

		internal static bool ConsoleOutput => consoleOutput;

		internal static async Task ConfigureXmpp(XmppConfiguration Configuration)
		{
			xmppCredentials = Configuration.GetCredentials();
			xmppClient = new XmppClient(xmppCredentials, "en", typeof(Gateway).Assembly);
			xmppClient.OnValidateSender += XmppClient_OnValidateSender;
			Types.SetModuleParameter("XMPP", xmppClient);

			if (!(awaitingXmppClient is null))
			{
				foreach (XmppEventSink Sink in awaitingXmppClient)
					Sink.SetXmppClient(xmppClient);

				awaitingXmppClient = null;
			}

			if (xmppCredentials.Sniffer)
			{
				ISniffer Sniffer;

				if (consoleOutput)
				{
					Sniffer = new ConsoleOutSniffer(BinaryPresentationMethod.ByteCount, LineEnding.PadWithSpaces);
					xmppClient.Add(Sniffer);
				}

				Sniffer = new XmlFileSniffer(appDataFolder + "XMPP" + Path.DirectorySeparatorChar +
					"XMPP Log %YEAR%-%MONTH%-%DAY%T%HOUR%.xml",
					appDataFolder + "Transforms" + Path.DirectorySeparatorChar + "SnifferXmlToHtml.xslt",
					7, BinaryPresentationMethod.ByteCount);
				xmppClient.Add(Sniffer);
			}

			if (!string.IsNullOrEmpty(xmppCredentials.Events))
			{
				string s = xmppCredentials.Events;
				int i = s.IndexOf('.');
				if (i > 0)
					s = s[(i + 1)..];

				if (!IsDomain(s, true))
				{
					Log.Register(new EventFilter("XMPP Event Filter",
						new XmppEventSink("XMPP Event Sink", xmppClient, xmppCredentials.Events, false),
						EventType.Critical, (Event) => string.IsNullOrEmpty(Event.Facility)));
				}
			}

			if (!string.IsNullOrEmpty(xmppCredentials.ThingRegistry))
			{
				thingRegistryClient = new ThingRegistryClient(xmppClient, xmppCredentials.ThingRegistry);
				thingRegistryClient.Claimed += ThingRegistryClient_Claimed;
				thingRegistryClient.Disowned += ThingRegistryClient_Disowned;
				thingRegistryClient.Removed += ThingRegistryClient_Removed;
			}

			if (!string.IsNullOrEmpty(xmppCredentials.Provisioning))
				provisioningClient = new ProvisioningClient(xmppClient, xmppCredentials.Provisioning);
			else
				provisioningClient = null;

			scheduler.Add(DateTime.Now.AddMinutes(1), CheckConnection, null);

			xmppClient.OnStateChanged += XmppClient_OnStateChanged;

			ibbClient = new Networking.XMPP.InBandBytestreams.IbbClient(xmppClient, MaxChunkSize);
			Types.SetModuleParameter("IBB", ibbClient);

			socksProxy = new Socks5Proxy(xmppClient);
			Types.SetModuleParameter("SOCKS5", socksProxy);

			sensorClient = new SensorClient(xmppClient);
			controlClient = new ControlClient(xmppClient);
			concentratorClient = new ConcentratorClient(xmppClient);
			synchronizationClient = new SynchronizationClient(xmppClient);
			pepClient = new PepClient(xmppClient, XmppConfiguration.Instance.PubSub);

			if (!string.IsNullOrEmpty(XmppConfiguration.Instance.LegalIdentities))
			{
				contractsClient = new ContractsClient(xmppClient, XmppConfiguration.Instance.LegalIdentities);
				contractsClient.SetKeySettingsInstance(string.Empty, true);

				await contractsClient.LoadKeys(true);
			}
			else
				contractsClient = null;

			if (!string.IsNullOrEmpty(XmppConfiguration.Instance.MultiUserChat))
				mucClient = new MultiUserChatClient(xmppClient, XmppConfiguration.Instance.MultiUserChat);
			else
				mucClient = null;

			if (!string.IsNullOrEmpty(XmppConfiguration.Instance.SoftwareUpdates))
			{
				string PackagesFolder = Path.Combine(appDataFolder, "Packages");
				if (!Directory.Exists(PackagesFolder))
					Directory.CreateDirectory(PackagesFolder);

				softwareUpdateClient = new SoftwareUpdateClient(xmppClient, XmppConfiguration.Instance.SoftwareUpdates, PackagesFolder);
			}
			else
				softwareUpdateClient = null;

			if (!string.IsNullOrEmpty(XmppConfiguration.Instance.Geo))
				geoClient = new GeoClient(xmppClient, XmppConfiguration.Instance.Geo);
			else
				geoClient = null;

			mailClient = new MailClient(xmppClient);
			mailClient.MailReceived += MailClient_MailReceived;
		}

		internal static async Task ConfigureDomain(DomainConfiguration Configuration)
		{
			int i, c = Configuration.AlternativeDomains?.Length ?? 0;

			domain = Configuration.Domain;
			alternativeDomains = new CaseInsensitiveString[c];

			for (i = 0; i < c; i++)
				alternativeDomains[i] = Configuration.AlternativeDomains[i];

			if (Configuration.UseDomainName)
			{
				if (Configuration.DynamicDns)
				{
					await Configuration.CheckDynamicIp();

					if (Configuration.DynDnsInterval > 0)
					{
						if (checkIp > DateTime.MinValue)
						{
							scheduler.Remove(checkIp);
							checkIp = DateTime.MinValue;
						}

						checkIp = scheduler.Add(DateTime.Now.AddSeconds(Configuration.DynDnsInterval), CheckIp, Configuration);
					}
				}

				if (Configuration.UseEncryption && Configuration.HasCertificate)
				{
					await UpdateCertificate(Configuration);

					if (checkCertificate > DateTime.MinValue)
					{
						scheduler.Remove(checkCertificate);
						checkCertificate = DateTime.MinValue;
					}

					checkCertificate = scheduler.Add(DateTime.Now.AddHours(0.5 + NextDouble()), CheckCertificate, Configuration);
				}
				else
					certificate = null;
			}
			else
				certificate = null;

			if (!Users.HashMethodLocked)
				Users.Register(ComputeUserPasswordHash, "DIGEST-SHA3-256", LoginAuditor, domain, true);

			await Privileges.LoadAll();
			await Roles.LoadAll();
		}

		/// <summary>
		/// Computes a hash digest based on a user name and a password, and the current domain.
		/// </summary>
		/// <param name="UserName">User Name</param>
		/// <param name="Password">Password</param>
		/// <returns>Hash Digest</returns>
		public static byte[] ComputeUserPasswordHash(string UserName, string Password)
		{
			SHA3_256 H = new SHA3_256();
			return H.ComputeVariable(System.Text.Encoding.UTF8.GetBytes(UserName + ":" + domain.Value + ":" + Password));
		}

		internal static async Task<bool> UpdateCertificate(DomainConfiguration Configuration)
		{
			try
			{
				if (!(Configuration.PFX is null))
					certificate = new X509Certificate2(Configuration.PFX, Configuration.Password);
				else
				{
					Log.Error("No PFX container available for the server certificate.");
					return false;
				}

				try
				{
					webServer?.UpdateCertificate(Certificate);

					foreach (IEventSink Sink in Log.Sinks)
					{
						if (Sink is ITlsCertificateEndpoint TlsCertificateEndpoint)
							TlsCertificateEndpoint.UpdateCertificate(Certificate);
					}

					await OnNewCertificate.Raise(typeof(Gateway), new Events.CertificateEventArgs(certificate));
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				return true;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			return false;
		}

		private static async void CheckCertificate(object P)
		{
			DomainConfiguration Configuration = (DomainConfiguration)P;
			DateTime Now = DateTime.Now;

			try
			{
				if (Now.AddDays(50) >= certificate.NotAfter)
				{
					Log.Notice("Updating certificate");

					if (await Configuration.CreateCertificate())
					{
						Log.Notice("Certificate created.");
						if (!await UpdateCertificate(Configuration))
							Log.Error("Unable to update gatetway with new certificate.");
					}
					else
					{
						int DaysLeft = (int)Math.Round((certificate.NotAfter - Now.Date).TotalDays);

						if (DaysLeft < 2)
							Log.Emergency("Unable to generate new certificate.", domain);
						else if (DaysLeft < 5)
							Log.Alert("Unable to generate new certificate.", domain);
						else if (DaysLeft < 10)
							Log.Critical("Unable to generate new certificate.", domain);
						else if (DaysLeft < 20)
							Log.Error("Unable to generate new certificate.", domain);
						else
							Log.Warning("Unable to generate new certificate.", domain);
					}
				}
			}
			catch (Exception ex)
			{
				int DaysLeft = (int)Math.Round((certificate.NotAfter - Now.Date).TotalDays);

				if (DaysLeft < 2)
					Log.Emergency(ex, domain);
				else if (DaysLeft < 5)
					Log.Alert(ex, domain);
				else
					Log.Exception(ex);
			}
			finally
			{
				checkCertificate = scheduler.Add(DateTime.Now.AddDays(0.5 + NextDouble()), CheckCertificate, Configuration);
			}
		}

		/// <summary>
		/// Event raised when a new server certificate has been generated.
		/// </summary>
		public static event EventHandlerAsync<Events.CertificateEventArgs> OnNewCertificate = null;

		private static async void CheckIp(object P)
		{
			DomainConfiguration Configuration = (DomainConfiguration)P;

			try
			{
				await Configuration.CheckDynamicIp();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
			finally
			{
				checkIp = scheduler.Add(DateTime.Now.AddSeconds(Configuration.DynDnsInterval), CheckIp, Configuration);
			}
		}

		private static async void DeleteOldDataSourceEvents(object P)
		{
			try
			{
				TimeSpan Limit = TimeSpan.FromDays(7);

				await MeteringTopology.DeleteOldEvents(Limit);
				await GroupSource.DeleteOldEvents(Limit);
				await JobSource.DeleteOldEvents(Limit);
				await ProcessorSource.DeleteOldEvents(Limit);
				await OutputSource.DeleteOldEvents(Limit);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
			finally
			{
				ScheduleEvent(DeleteOldDataSourceEvents, DateTime.Today.AddDays(1).AddHours(4), null);
			}
		}

		/// <summary>
		/// Event raised when the Gateway requires its database provider from the host.
		/// </summary>
		public static event GetDatabaseProviderEventHandler GetDatabaseProvider = null;

		/// <summary>
		/// Event raised when the Gateway requires a set of data sources to publish.
		/// </summary>
		public static event EventHandlerAsync<GetDataSourcesEventArgs> GetDataSources = null;

		/// <summary>
		/// Observable layer where first chance exceptions can be monitored.
		/// </summary>
		public static CommunicationLayer FirstChanceExceptions => firstChanceExceptions;

		/// <summary>
		/// Initializes the inventory engine by loading available assemblies in the installation folder (top directory only).
		/// </summary>
		private static void Initialize()
		{
			string Folder = Assembly.GetExecutingAssembly().Location;
			if (string.IsNullOrEmpty(Folder))
				Folder = AppDomain.CurrentDomain.BaseDirectory;

			runtimeFolder = Path.GetDirectoryName(Folder);

			Directory.SetCurrentDirectory(runtimeFolder);

			TypesLoader.Initialize(runtimeFolder, (FileName) =>
			{
				FileName = Path.GetFileName(FileName).ToLower();
				if (FileName.StartsWith("api-ms-win-") ||
					FileName.StartsWith("system.") ||
					FileName.StartsWith("microsoft.") ||
					FileName.StartsWith("windows.") ||
					FileName.StartsWith("waher.client.") ||
					FileName.StartsWith("waher.utility.") ||
					FileName.StartsWith("mscordaccore_x86_x86_") ||
					FileName.StartsWith("sos_x86_x86_"))
				{
					return false;
				}

				switch (FileName)
				{
					case "clrcompression.dll":
					case "clretwrc.dll":
					case "clrgc.dll":
					case "clrjit.dll":
					case "coreclr.dll":
					case "dbgshim.dll":
					case "hostpolicy.dll":
					case "hostfxr.dll":
					case "libegl.dll":
					case "libglesv2.dll":
					case "libskiasharp.dll":
					case "libzstd.dll":
					case "mongocrypt.dll":
					case "mscordaccore.dll":
					case "mscordbi.dll":
					case "mscorlib.dll":
					case "mscorrc.debug.dll":
					case "mscorrc.dll":
					case "msquic.dll":
					case "netstandard.dll":
					case "snappy32.dll":
					case "snappy64.dll":
					case "snappier.dll":
					case "sni.dll":
					case "sos.dll":
					case "sos.netcore.dll":
					case "ucrtbase.dll":
					case "windowsbase.dll":
					case "waher.persistence.fileslw.dll":
					case "waher.persistence.serialization.dll":
					case "zstdsharp.dll":
						return false;
				}

				return true;
			});
		}

		private static bool CopyFile(string From, string To, CopyOptions CopyOptions)
		{
			if (From == To)
				return false;

			if (!File.Exists(From))
				return false;

			if (CopyOptions != CopyOptions.Always && File.Exists(To))
			{
				if (CopyOptions == CopyOptions.IfNotExists)
					return false;
				else if (CopyOptions == CopyOptions.IfNewer)
				{
					DateTime ToTP = File.GetLastWriteTimeUtc(To);
					DateTime FromTP = File.GetLastWriteTimeUtc(From);

					if (ToTP >= FromTP)
						return false;
				}
			}

			File.Copy(From, To, true);

			return true;
		}

		private static void CopyFolder(string From, string To, string Mask, CopyOptions CopyOptions)
		{
			if (Directory.Exists(From))
			{
				if (!Directory.Exists(To))
					Directory.CreateDirectory(To);

				string[] Files = Directory.GetFiles(From, Mask, SearchOption.TopDirectoryOnly);

				foreach (string File in Files)
				{
					string FileName = Path.GetFileName(File);
					CopyFile(File, Path.Combine(To, FileName), CopyOptions);
				}
			}
		}

		private static void CopyFolders(string From, string To, CopyOptions CopyOptions)
		{
			if (Directory.Exists(From))
			{
				CopyFolder(From, To, "*.*", CopyOptions);

				string[] Folders = Directory.GetDirectories(From, "*.*", SearchOption.TopDirectoryOnly);

				foreach (string Folder in Folders)
				{
					string FolderName = Path.GetFileName(Folder);
					CopyFolders(Folder, Path.Combine(To, FolderName), CopyOptions);
				}
			}
		}

		/// <summary>
		/// Stops the gateway.
		/// </summary>
		public static async Task Stop()
		{
			if (stopped)
			{
				Log.Notice("Request to stop Gateway, but Gateway already stopped.");
				return;
			}

			Log.Informational("Server shutting down.");

			bool StopInternalProvider = !(internalProvider is null) && Database.Provider != internalProvider;

			stopped = true;
			try
			{
				SafeDispose(scheduler);
				scheduler = null;

				try
				{
					// A backup locks collections in the database, which prevents the database from being stopped.

					await Task.WhenAny(StartExport.AbortBackup(), Task.Delay(10000));
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				try
				{
					await PlantUml.Terminate();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				try
				{
					await GraphViz.Terminate();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				try
				{
					await Script.Threading.Functions.Background.TerminateTasks(10000);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				try
				{
					await Types.StopAllModules();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				Database.CollectionRepaired -= Database_CollectionRepaired;

				if (StopInternalProvider)
				{
					try
					{
						await internalProvider.Stop();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}

				if (!(configurations is null))
				{
					foreach (SystemConfiguration Configuration in configurations)
					{
						try
						{
							if (Configuration is IDisposableAsync DAsync)
								await SafeDispose(DAsync);
							else if (Configuration is IDisposable D)
								SafeDispose(D);
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					}

					configurations = null;
				}

				SafeDispose(ibbClient);
				ibbClient = null;

				SafeDispose(httpxProxy);
				httpxProxy = null;

				SafeDispose(httpxServer);
				httpxServer = null;

				SafeDispose(provisioningClient);
				provisioningClient = null;

				SafeDispose(thingRegistryClient);
				thingRegistryClient = null;

				SafeDispose(concentratorServer);
				concentratorServer = null;

				SafeDispose(avatarClient);
				avatarClient = null;

				SafeDispose(sensorClient);
				sensorClient = null;

				SafeDispose(controlClient);
				controlClient = null;

				SafeDispose(concentratorClient);
				concentratorClient = null;

				SafeDispose(synchronizationClient);
				synchronizationClient = null;

				SafeDispose(pepClient);
				pepClient = null;

				SafeDispose(mucClient);
				mucClient = null;

				SafeDispose(mailClient);
				mailClient = null;

				SafeDispose(contractsClient);
				contractsClient = null;

				SafeDispose(softwareUpdateClient);
				softwareUpdateClient = null;

				SafeDispose(geoClient);
				geoClient = null;

				if (!(xmppClient is null))
				{
					try
					{
						await xmppClient.OfflineAndDisposeAsync();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}

					xmppClient = null;
				}

				await SafeDispose(coapEndpoint);
				coapEndpoint = null;

				InternetContent.LocalDomainCheck -= InternetContent_LocalDomainCheck;

				await SafeDispose(mcpModelsManager);
				mcpModelsManager = null;

				if (!(webServer is null))
				{
					try
					{
						await webServer.RemoveRange(webServer.Sniffers, true);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}

					await SafeDispose(webServer);
					webServer = null;
				}

				SafeDispose(xmlFileSnifferCache);
				xmlFileSnifferCache = null;

				SafeDispose(jwtFactory);
				jwtFactory = null;

				SafeDispose(mcpSniffers);
				mcpSniffers = null;

				root = null;

				if (exportExceptions)
				{
					lock (exceptionFile)
					{
						exportExceptions = false;
						firstChanceExceptions = null;

						exceptionFile.WriteLine(new string('-', 80));
						exceptionFile.Write("End of export: ");
						exceptionFile.WriteLine(DateTime.Now.ToString());

						exceptionFile.Flush();
						exceptionFile.Close();
					}

					exceptionFile = null;
				}
			}
			finally
			{
				try
				{
					Persistence.LifeCycle.DatabaseModule.Flush().Wait(60000);

					if (StopInternalProvider)
						internalProvider.Flush().Wait(60000);
				}
				finally
				{
					// Released last, since the installation utility starts replacing files once it can
					// acquire them. (It also waits for the process to exit, but older versions do not.)

					await ReleaseMutex(startingServer);
					startingServer = null;

					await ReleaseMutex(gatewayRunning);
					gatewayRunning = null;
				}
			}
		}

		private static async Task ReleaseMutex(AsyncMutex Mutex)
		{
			if (Mutex is null)
				return;

			try
			{
				await Mutex.ReleaseMutex();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			SafeDispose(Mutex);
		}

		/// <summary>
		/// Disposes an object, catching and logging any exceptions.
		/// </summary>
		/// <param name="Object">Object to dispose.s</param>
		public static void SafeDispose(IDisposable Object)
		{
			if (!(Object is null))
			{
				try
				{
					Object.Dispose();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		/// <summary>
		/// Disposes an object, catching and logging any exceptions.
		/// </summary>
		/// <param name="Object">Object to dispose.s</param>
		public static async Task SafeDispose(IDisposableAsync Object)
		{
			if (!(Object is null))
			{
				try
				{
					await Object.DisposeAsync();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		/// <summary>
		/// Domain certificate.
		/// </summary>
		public static X509Certificate2 Certificate => certificate ?? Types.TryGetModuleParameter<X509Certificate2>("X509");

		/// <summary>
		/// Domain name.
		/// </summary>
		public static CaseInsensitiveString Domain => domain;

		/// <summary>
		/// If a domain name is configured.
		/// </summary>
		public static bool HasDomain
		{
			get
			{
				if (!(DomainConfiguration.Instance?.UseDomainName ?? false))
					return false;

				if (CaseInsensitiveString.IsNullOrEmpty(domain))
					return false;

				switch (domain.LowerCase)
				{
					case "localhost":
					case "example.com":
					case "example2.com":
					case "example3.com":
					case "example.org":
					case "example2.org":
					case "example3.org":
						return false;

					default:
						return true;
				}
			}
		}

		/// <summary>
		/// If the gateway uses its domain name in URLs. It does not, if a domain name is to be used, but the name is not
		/// known yet. This is the case during setup, until the domain settings have been completed.
		/// </summary>
		private static bool UsesDomainName =>
			(DomainConfiguration.Instance?.UseDomainName ?? false) && !CaseInsensitiveString.IsNullOrEmpty(domain);

		/// <summary>
		/// Alternative domain names
		/// </summary>
		public static CaseInsensitiveString[] AlternativeDomains => alternativeDomains;

		/// <summary>
		/// Name of the current instance. Default instance=<see cref="string.Empty"/>
		/// </summary>
		public static string InstanceName => instance;

		/// <summary>
		/// Application data folder.
		/// </summary>
		public static string AppDataFolder => appDataFolder ?? Types.TryGetModuleParameter<string>("AppData");

		/// <summary>
		/// Runtime folder.
		/// </summary>
		public static string RuntimeFolder => runtimeFolder ?? Types.TryGetModuleParameter<string>("Runtime");

		/// <summary>
		/// Web root folder.
		/// </summary>
		public static string RootFolder => rootFolder ?? Types.TryGetModuleParameter<string>("Root");

		/// <summary>
		/// Reports folder.
		/// </summary>
		public static string ReportsFolder => reportsFolder ?? Types.TryGetModuleParameter<string>("Reports");

		/// <summary>
		/// Root folder resource.
		/// </summary>
		public static HttpFolderResource Root => root;

		/// <summary>
		/// Application Name.
		/// </summary>
		public static string ApplicationName
		{
			get => applicationName;
			internal set => applicationName = value;
		}

		/// <summary>
		/// Emojis.
		/// </summary>
		public static Emoji1LocalFiles Emoji1_24x24 => emoji1_24x24;

		/// <summary>
		/// If the gateway is being configured.
		/// </summary>
		public static bool Configuring => configuring;

		/// <summary>
		/// Local Internal Encrypted Object Database provider.
		/// </summary>
		public static IDatabaseProvider InternalDatabase => internalProvider;

		/// <summary>
		/// Full path to Gateway.config file.
		/// </summary>
		public static string ConfigFilePath => Path.Combine(appDataFolder, GatewayConfigLocalFileName);

		/// <summary>
		/// JWT Factory, used to create and validate JWT tokens.
		/// </summary>
		public static JwtFactory JwtFactory => jwtFactory;

		/// <summary>
		/// Sniffer set used to monitor Agent activity on the MCP protocol.
		/// </summary>
		public static ISnifferSet McpSniffers => mcpSniffers;

		/// <summary>
		/// Gets the port numbers defined for a given protocol in the configuration file.
		/// </summary>
		/// <param name="Protocol">Protocol.</param>
		/// <returns>Defined port numbers.</returns>
		public static int[] GetConfigPorts(string Protocol)
		{
			List<int> Result = new List<int>();

			foreach (KeyValuePair<string, int> P in ports)
			{
				if (P.Key == Protocol)
					Result.Add(P.Value);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Gets the protocol names defined in the configuration file.
		/// </summary>
		/// <returns>Defined protocol names.</returns>
		public static string[] GetProtocols()
		{
			SortedDictionary<string, bool> Protocols = new SortedDictionary<string, bool>();

			foreach (KeyValuePair<string, int> P in ports)
				Protocols[P.Key] = true;

			string[] Result = new string[Protocols.Count];
			Protocols.Keys.CopyTo(Result, 0);

			return Result;
		}

		/// <summary>
		/// Raises the <see cref="OnTerminate"/> event handler, letting the container executable know the application
		/// needs to close.
		/// </summary>
		/// <exception cref="InvalidOperationException">If no <see cref="OnTerminate"/> event handler has been set.</exception>
		public static Task Terminate()
		{
			EventHandlerAsync h = OnTerminate ?? throw new InvalidOperationException("No OnTerminate event handler set.");
			return h.Raise(instance, EventArgs.Empty, false);
		}

		/// <summary>
		/// Event raised when the <see cref="Terminate"/> method has been called, letting the container exceutable know
		/// the application needs to close.
		/// </summary>
		public static event EventHandlerAsync OnTerminate = null;

		/// <summary>
		/// Tries to get the default page of a host.
		/// </summary>
		/// <param name="Request">HTTP Request object.</param>
		/// <param name="DefaultPage">Default page, if found.</param>
		/// <returns>If a default page was found.</returns>
		public static bool TryGetDefaultPage(HttpRequest Request, out string DefaultPage)
		{
			return TryGetDefaultPage(Request.Header.Host?.Value ?? string.Empty, out DefaultPage);
		}

		/// <summary>
		/// Tries to get the default page of a host.
		/// </summary>
		/// <param name="Host">Host name.</param>
		/// <param name="DefaultPage">Default page, if found.</param>
		/// <returns>If a default page was found.</returns>
		public static bool TryGetDefaultPage(string Host, out string DefaultPage)
		{
			if (defaultPageByHostName.TryGetValue(Host, out DefaultPage))
				return true;

			if (Host.StartsWith("www.", StringComparison.CurrentCultureIgnoreCase) && defaultPageByHostName.TryGetValue(Host[4..], out DefaultPage))
				return true;

			if (defaultPageByHostName.TryGetValue(string.Empty, out DefaultPage))
				return true;

			DefaultPage = string.Empty;
			return false;
		}

		internal static void SetDefaultPages(params KeyValuePair<string, string>[] DefaultPages)
		{
			Dictionary<string, string> List = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);

			foreach (KeyValuePair<string, string> P in DefaultPages)
				List[P.Key] = P.Value;

			defaultPageByHostName = List;
		}

		#endregion

		#region XMPP

		private static Task XmppClient_OnValidateSender(object Sender, ValidateSenderEventArgs e)
		{
			RosterItem Item;
			string BareJid = e.FromBareJID.ToLower();

			if (string.IsNullOrEmpty(BareJid) ||
				(!(xmppClient is null) &&
				(BareJid == xmppClient.Domain.ToLower() ||
				BareJid == xmppClient.BareJID.ToLower())))
			{
				e.Accept();
			}
			else if (BareJid.IndexOf('@') > 0 &&
				(xmppClient is null ||
				(Item = xmppClient.GetRosterItem(BareJid)) is null ||
				Item.State == SubscriptionState.None ||
				Item.State == SubscriptionState.Remove ||
				Item.State == SubscriptionState.Unknown))
			{
				if (e.IqStanza is null || !IsServiceDiscoveryRequest(e.Stanza))
					e.Reject();
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// If a stanza is a request for service discovery information. Anybody can make such a request. It must not contain anything else, as
		/// any of the elements in a stanza can be the one that is processed.
		/// </summary>
		/// <param name="Stanza">Stanza</param>
		/// <returns>If the stanza is such a request, and nothing else.</returns>
		private static bool IsServiceDiscoveryRequest(XmlElement Stanza)
		{
			bool Result = false;

			if (XML.Attribute(Stanza, "type") != "get")
				return false;

			foreach (XmlNode N in Stanza.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				if (Result || E.LocalName != "query" || E.NamespaceURI != XmppClient.NamespaceServiceDiscoveryInfo)
					return false;

				Result = true;
			}

			return Result;
		}

		private static async void CheckConnection(object State)
		{
			try
			{
				if (!stopped && !NetworkingModule.Stopping)
				{
					scheduler.Add(DateTime.Now.AddMinutes(1), CheckConnection, null);

					XmppState? State2 = xmppClient?.State;
					if (State2.HasValue &&
						(State2 == XmppState.Offline || State2 == XmppState.Error || State2 == XmppState.Authenticating) &&
						!(xmppClient is null))
					{
						try
						{
							await xmppClient.Reconnect();
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					}

					await CheckBackup();

					await MinuteTick.Raise(null, EventArgs.Empty);
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Event raised every minute.
		/// </summary>
		public static event EventHandlerAsync MinuteTick = null;

		private static async Task XmppClient_OnStateChanged(object _, XmppState NewState)
		{
			switch (NewState)
			{
				case XmppState.Connected:
					connected = true;

					MarkdownToHtmlConverter.BareJID = xmppClient.BareJID;

					if (!registered && !(thingRegistryClient is null))
					{
						_ = Task.Run(async () =>
						{
							try
							{
								await Register();
							}
							catch (Exception ex)
							{
								Log.Exception(ex);
							}
						});
					}

					if (!socksProxy.HasProxy)
						await socksProxy.StartSearch(null);
					break;

				case XmppState.Offline:
					immediateReconnect = connected;
					connected = false;

					if (immediateReconnect &&
						!(xmppClient is null) &&
						!NetworkingModule.Stopping)
					{
						await xmppClient.Reconnect();
					}
					break;
			}
		}

		/// <summary>
		/// Checks if a web request comes from the local host in the current session. If so, the user is automatically logged in.
		/// </summary>
		/// <param name="Request">Web request</param>
		public static async Task CheckLocalLogin(HttpRequest Request)
		{
			Profiler Profiler = new Profiler();
			Profiler.Start();

			ProfilerThread Thread = Profiler.CreateThread("Check Local Login", ProfilerThreadType.Sequential);

			Thread.Start();
			try
			{
				Thread.NewState("Checks");

				string RemoteEndpoint = Request.RemoteEndPoint;
				string From;
				int i;
				bool DoLog = false;

				if (Request.Header.TryGetQueryParameter("debug", out string s) &&
					CommonTypes.TryParse(s, out bool b))
				{
					DoLog = b;
				}

				if (Request.Session is null)
				{
					if (DoLog)
						Log.Debug("No local login: No session.");

					return;
				}

				if (Request.Session.TryGetVariable("from", out Variable v))
				{
					if (string.IsNullOrEmpty(From = v.ValueObject as string))
						From = "/";
				}
				else
					From = Request.Header.ResourcePart;

				if (Request.Session.TryGetVariable("User", out v) &&
					v.ValueObject is IUser &&
					!string.IsNullOrEmpty(From) &&
					!From.Contains("Login"))
				{
					if (DoLog)
						Log.Debug("Already logged in.");

					await Request.Response.SendResponse(new SeeOtherException(From));
					return;
				}

				if (CheckStartupToken(Request))
				{
					LoginAuditor.Success("User logged in by default, using startup token.",
						string.Empty, Request.RemoteEndPoint, "Web",
						Request.Header.ResourcePart);

					await Login.DoLogin(Request, From);
					return;
				}

				if (DoLog)
					Log.Debug("Checking for local login from: " + RemoteEndpoint);

				i = RemoteEndpoint.LastIndexOf(':');
				if (i < 0 || !int.TryParse(RemoteEndpoint[(i + 1)..], out int Port))
				{
					if (DoLog)
						Log.Debug("Invalid port number: " + RemoteEndpoint);

					return;
				}

				if (!IPAddress.TryParse(RemoteEndpoint[..i], out IPAddress Address))
				{
					if (DoLog)
						Log.Debug("Invalid IP Address: " + RemoteEndpoint);

					return;
				}

				if (!IsLocalCall(Address, Request, DoLog))
				{
					if (DoLog)
						Log.Debug("Request not local: " + RemoteEndpoint);

					return;
				}

#if !MONO
				if (XmppConfiguration.Instance is null || !XmppConfiguration.Instance.Complete || configuring)
#endif
				{
					LoginAuditor.Success("Local user logged in.", string.Empty,
						Request.RemoteEndPoint, "Web", Request.Header.ResourcePart);

					await Login.DoLogin(Request, From);
					return;
				}

#if !MONO
				try
				{
					string FileName;
					string Arguments;
					bool WaitForExit;

					switch (Environment.OSVersion.Platform)
					{
						case PlatformID.Win32S:
						case PlatformID.Win32Windows:
						case PlatformID.Win32NT:
						case PlatformID.WinCE:
							FileName = "netstat.exe";
							Arguments = "-a -n -o";
							WaitForExit = false;

							Thread.NewState("netstat.exe");
							break;

						case PlatformID.Unix:
						case PlatformID.MacOSX:
							FileName = "netstat";
							Arguments = "-anv -p tcp";
							WaitForExit = true;

							Thread.NewState("netstat");
							break;

						default:
							if (DoLog)
								Log.Debug("No local login: Unsupported operating system: " + Environment.OSVersion.Platform.ToString());

							return;
					}

					using Process Proc = new Process();
					ProcessStartInfo StartInfo = new ProcessStartInfo()
					{
						FileName = FileName,
						Arguments = Arguments,
						WindowStyle = ProcessWindowStyle.Hidden,
						UseShellExecute = false,
						RedirectStandardInput = true,
						RedirectStandardOutput = true,
						RedirectStandardError = true
					};

					DateTime Start = DateTime.Now;

					Proc.StartInfo = StartInfo;
					Proc.Start();

					if (WaitForExit)
					{
						Proc.WaitForExit(5000);
						if (!Proc.HasExited)
							return;
					}

					string Output = Proc.StandardOutput.ReadToEnd();
					DateTime Return = DateTime.Now;

					Thread.Interval(Start, Return, "Shell");

					if (DoLog)
						Log.Debug("Netstat output:\r\n\r\n" + Output);

					if (Proc.ExitCode != 0)
					{
						Thread.Exception(new Exception("Exit code: " + Proc.ExitCode.ToString()));

						if (DoLog)
							Log.Debug("Netstat exit code: " + Proc.ExitCode.ToString());

						return;
					}

					string[] Rows = Output.Split(CommonTypes.CRLF, StringSplitOptions.RemoveEmptyEntries);

					foreach (string Row in Rows)
					{
						string[] Tokens = Regex.Split(Row, @"\s+");

						switch (Environment.OSVersion.Platform)
						{
							case PlatformID.Win32S:
							case PlatformID.Win32Windows:
							case PlatformID.Win32NT:
							case PlatformID.WinCE:
								if (Tokens.Length < 6)
									break;

								if (Tokens[1] != "TCP")
									break;

								if (!SameEndpoint(Tokens[2], RemoteEndpoint))
									break;

								if (Tokens[4] != "ESTABLISHED")
									break;

								if (!int.TryParse(Tokens[5], out int PID))
									break;

								Process P = Process.GetProcessById(PID);
								int CurrentSession = WTSGetActiveConsoleSessionId();

								if (P.SessionId == CurrentSession)
								{
									LoginAuditor.Success("Local user logged in.",
										string.Empty, Request.RemoteEndPoint, "Web",
										Request.Header.ResourcePart);

									await Login.DoLogin(Request, From);
									return;
								}
								break;

							case PlatformID.Unix:
							case PlatformID.MacOSX:
								if (Tokens.Length < 9)
									break;

								if (Tokens[0] != "tcp4" && Tokens[0] != "tcp6")
									break;

								if (!SameEndpoint(Tokens[4], RemoteEndpoint))
									break;

								if (Tokens[5] != "ESTABLISHED")
									break;

								if (!int.TryParse(Tokens[8], out PID))
									break;

								P = Process.GetProcessById(PID);
								CurrentSession = Process.GetCurrentProcess().SessionId;

								if (P.SessionId == CurrentSession)
								{
									LoginAuditor.Success("Local user logged in.", string.Empty,
										Request.RemoteEndPoint, "Web", Request.Header.ResourcePart);

									await Login.DoLogin(Request, From);
									return;
								}
								break;

							default:
								if (DoLog)
									Log.Debug("No local login: Unsupported operating system: " + Environment.OSVersion.Platform.ToString());

								return;
						}
					}
				}
				catch (HttpException ex)
				{
					Thread.Exception(ex);

					if (DoLog)
						Log.Exception(ex);

					ExceptionDispatchInfo.Capture(ex).Throw();
				}
				catch (Exception ex)
				{
					Thread.Exception(ex);

					if (DoLog)
						Log.Exception(ex);

					return;
				}
#endif
			}
			finally
			{
				Thread.Stop();
				Profiler.Stop();

				double TotalSeconds = Profiler.ElapsedSeconds;

				if (TotalSeconds >= 1.0)
				{
					string Uml = Profiler.ExportPlantUml(TimeUnit.MilliSeconds);

					Log.Debug("Long local login check.\r\n\r\n```uml\r\n" + Uml + "\r\n```");
				}
			}
		}

		private static bool SameEndpoint(string EP1, string EP2)
		{
			if (string.Compare(EP1, EP2, true) == 0)
				return true;

			switch (Environment.OSVersion.Platform)
			{
				case PlatformID.Unix:
				case PlatformID.MacOSX:
					int i = EP1.LastIndexOf('.');
					if (i < 0)
						break;

					if (!int.TryParse(EP1[(i + 1)..], out int Port1))
						break;

					if (!IPAddress.TryParse(EP1[..i], out IPAddress Addr1))
						break;

					i = EP2.LastIndexOf(':');
					if (i < 0)
						break;

					if (!int.TryParse(EP2[(i + 1)..], out int Port2) || Port1 != Port2)
						break;

					if (!IPAddress.TryParse(EP2[..i], out IPAddress Addr2))
						break;

					string s1 = Addr1.ToString();
					string s2 = Addr2.ToString();

					if (string.Compare(s1, s2, true) == 0)
						return true;

					break;
			}

			return false;
		}

		private static readonly IPAddress ipv6Local = IPAddress.Parse("[::1]");
		private static readonly IPAddress ipv4Local = IPAddress.Parse("127.0.0.1");

		private static bool IsLocalCall(IPAddress Address, HttpRequest Request, bool DoLog)
		{
			// Web sites can make a browser on this computer call the gateway under a domain name of
			// theirs. Local users use localhost, or the IP address.

			string s = Request.Header.Host?.Value.RemovePortNumber() ?? string.Empty;

			if (string.Compare(s, "localhost", true) != 0)
			{
				if (!IPAddress.TryParse(s, out IPAddress IP) || !Address.Equals(IP))
				{
					if (DoLog)
						Log.Debug("Host is not localhost or an IP Address: " + (Request.Header.Host?.Value ?? string.Empty));

					return false;
				}
			}

			// A proxy on this computer forwards requests from others.

			if (Request.Header.TryGetHeaderField("X-Forwarded-For", out HttpField ForwardedFor))
			{
				if (DoLog)
					Log.Debug("Request forwarded by a proxy, for: " + ForwardedFor.Value);

				return false;
			}

			if (Address.Equals(ipv4Local) || Address.Equals(ipv6Local))
				return true;

			try
			{
				foreach (NetworkInterface Interface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (Interface.OperationalStatus != OperationalStatus.Up)
						continue;

					IPInterfaceProperties Properties = Interface.GetIPProperties();

					foreach (UnicastIPAddressInformation UnicastAddress in Properties.UnicastAddresses)
					{
						if (Address.Equals(UnicastAddress.Address))
							return true;
					}
				}

				if (DoLog)
					Log.Debug("IP Address not found among network adapters: " + Address.ToString());

				if (InternetGatewayRegistrator.IsPublicAddress(Address))
				{
					if (DoLog)
						Log.Debug("IP Address public: " + Address.ToString());

					return false;
				}

				if (CheckStartupToken(Request))
				{
					if (DoLog)
					{
						Log.Debug("Startup token used.",
							new KeyValuePair<string, object>("RemoteEndpoint", Request.RemoteEndPoint));
					}

					return true;
				}

				return false;
			}
			catch (Exception ex)
			{
				if (DoLog)
					Log.Debug(ex.Message);

				return false;
			}
		}

		private static bool CheckStartupToken(HttpRequest Request)
		{
			if (loopbackIntefaceAvailable && !RunsInContainer)
				return false;

			if (!configuring)
				return false;

			if (!Request.Header.TryGetQueryParameter("StartupToken", out string StartupToken))
				return false;

			string FileName = Path.Combine(appDataFolder, "StartupToken.txt");
			if (!File.Exists(FileName))
				return false;

			string Token = File.ReadAllText(FileName).Trim();
			string Endpoint = Request.RemoteEndPoint.RemovePortNumber();
			int i = Token.IndexOf('|');

			if (i > 0)
			{
				string Endpoint0 = Token[(i + 1)..];
				if (Endpoint0 != Endpoint)
					return false;

				Token = Token[..i];

				return StartupToken == Token;
			}
			else if (StartupToken == Token)
			{
				Token += "|" + Endpoint;
				File.WriteAllText(FileName, Token);
				return true;
			}
			else
				return false;
		}

		/// <summary>
		/// If the gateway is running inside a container.
		/// </summary>
		public static bool RunsInContainer
		{
			get
			{
				return Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";
			}
		}

#if !MONO
		[DllImport("kernel32.dll")]
		static extern int WTSGetActiveConsoleSessionId();
#endif

		/// <summary>
		/// Authentication mechanism that makes sure the call is made from a session with a valid authenticated user with
		/// the given set of privileges.
		/// </summary>
		/// <param name="Privileges">Required user privileges.</param>
		public static RequiredPrivileges LoggedIn(string[] Privileges)
		{
			return LoggedIn(SessionAuthentication.DefaultUserVariable, Privileges);
		}

		/// <summary>
		/// Authentication mechanism that makes sure the call is made from a session with a valid authenticated user with
		/// the given set of privileges.
		/// </summary>
		/// <param name="UserVariable">Name of user variable.</param>
		/// <param name="Privileges">Required user privileges.</param>
		public static RequiredPrivileges LoggedIn(string UserVariable, string[] Privileges)
		{
			return new RequiredPrivileges(
				new HttpAuthenticationScheme[]
				{
					new SessionAuthentication(UserVariable, webServer)
				},
				Privileges);
		}

		/// <summary>
		/// Authentication mechanism that makes sure the call is made from a session with a valid authenticated user with
		/// the given set of privileges.
		/// </summary>
		/// <param name="Authorization">Resource authorization</param>
		public static RequiredPrivileges LoggedIn(IAuthorization<HttpRequest> Authorization)
		{
			return LoggedIn(SessionAuthentication.DefaultUserVariable, Authorization);
		}

		/// <summary>
		/// Authentication mechanism that makes sure the call is made from a session with a valid authenticated user with
		/// the given set of privileges.
		/// </summary>
		/// <param name="UserVariable">Name of user variable.</param>
		/// <param name="Authorization">Resource authorization</param>
		public static RequiredPrivileges LoggedIn(string UserVariable, IAuthorization<HttpRequest> Authorization)
		{
			return new RequiredPrivileges(
				new HttpAuthenticationScheme[]
				{
					new SessionAuthentication(UserVariable, webServer)
				},
				Authorization);
		}

		/// <summary>
		/// Current Login Auditor. Should be used by modules accepting user logins, to protect the system from
		/// unauthorized access by malicious users.
		/// </summary>
		public static LoginAuditor LoginAuditor => loginAuditor;

		/// <summary>
		/// Makes sure a request is being made from a session with a successful user login.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Privilege">Required user privilege.</param>
		/// <returns>Logged in user.</returns>
		public static IUser AssertUserAuthenticated(HttpRequest Request, string Privilege)
		{
			return AssertUserAuthenticated(Request.Session, Privilege);
		}

		/// <summary>
		/// Makes sure a request is being made from a session with a successful user login.
		/// </summary>
		/// <param name="Session">Session Variables</param>
		/// <param name="Privilege">Required user privilege.</param>
		/// <returns>Logged in user.</returns>
		public static IUser AssertUserAuthenticated(Variables Session, string Privilege)
		{
			IUser User = null;

			if (Session is null ||
				!Session.TryGetVariable("User", out Variable v) ||
				((User = v.ValueObject as IUser) is null) ||
				!User.HasPrivilege(Privilege))
			{
				throw ForbiddenException.AccessDenied(string.Empty, User?.UserName, Privilege);
			}

			return User;
		}

		/// <summary>
		/// Makes sure a request is being made from a session with a successful user login.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Privileges">Required user privileges.</param>
		/// <returns>Logged in user.</returns>
		public static IUser AssertUserAuthenticated(HttpRequest Request, string[] Privileges)
		{
			return AssertUserAuthenticated(Request.Session, Privileges);
		}

		/// <summary>
		/// Makes sure a request is being made from a session with a successful user login.
		/// </summary>
		/// <param name="Session">Session Variables</param>
		/// <param name="Privileges">Required user privileges.</param>
		/// <returns>Logged in user.</returns>
		public static IUser AssertUserAuthenticated(Variables Session, string[] Privileges)
		{
			if (Session is null ||
				!Session.TryGetVariable("User", out Variable v) ||
				(!(v.ValueObject is IUser User)))
			{
				throw ForbiddenException.AccessDenied(string.Empty, string.Empty, string.Empty);
			}

			foreach (string Privilege in Privileges)
			{
				if (!User.HasPrivilege(Privilege))
					throw ForbiddenException.AccessDenied(string.Empty, User.UserName, Privilege);
			}

			return User;
		}

		private static Task SensorServer_AssignAuthority(object Sender, AuthorityEventArgs e)
		{
			if (e.Authority is null)
			{
				if (!string.IsNullOrEmpty(provisioningClient?.OwnerJid) &&
					provisioningClient.OwnerJid == e.BareJid)
				{
					e.Authority = new MaximumAuthority(e.BareJid);
				}
				else
				{
					RosterItem Item = xmppClient?.GetRosterItem(e.BareJid);

					if (!(Item is null) &&
						(Item.State == SubscriptionState.Both ||
						Item.State == SubscriptionState.From))
					{
						e.Authority = new ViewOnlyAuthority(e.BareJid, MeteringTopology.SourceID);
					}
				}
			}

			return Task.CompletedTask;
		}

		#endregion

		#region Thing Registry

		private static Task ThingRegistryClient_Claimed(object Sender, ClaimedEventArgs e)
		{
			if (e.Node.IsEmpty)
			{
				ownerJid = e.JID;
				Log.Informational("Gateway has been claimed.", ownerJid, new KeyValuePair<string, object>("Public", e.IsPublic));
			}

			return Task.CompletedTask;
		}

		private static Task ThingRegistryClient_Disowned(object Sender, Networking.XMPP.Provisioning.Events.NodeEventArgs e)
		{
			if (e.Node.IsEmpty)
			{
				Log.Informational("Gateway has been disowned.", ownerJid);
				ownerJid = string.Empty;
				Task.Run(Register);
			}

			return Task.CompletedTask;
		}

		private static Task ThingRegistryClient_Removed(object Sender, Networking.XMPP.Provisioning.Events.NodeEventArgs e)
		{
			if (e.Node.IsEmpty)
				Log.Informational("Gateway has been removed from the public registry.", ownerJid);

			return Task.CompletedTask;
		}

		private static async Task Register()
		{
			string Key = Guid.NewGuid().ToString().Replace("-", string.Empty);

			// For info on tag names, see: http://xmpp.org/extensions/xep-0347.html#tags
			MetaDataTag[] MetaData = new MetaDataTag[]
			{
				new MetaDataStringTag("KEY", Key),
				new MetaDataStringTag("CLASS", "Gateway"),
				new MetaDataStringTag("MAN", "waher.se"),
				new MetaDataStringTag("MODEL", "Waher.IoTGateway"),
				new MetaDataStringTag("PURL", "https://github.com/PeterWaher/IoTGateway#iotgateway"),
				new MetaDataNumericTag("V", 1.0)
			};

			if (!(GetMetaData is null))
				MetaData = await GetMetaData(MetaData);

			await thingRegistryClient.RegisterThing(MetaData, async (sender2, e2) =>
			{
				if (e2.Ok)
				{
					registered = true;

					if (e2.IsClaimed)
						ownerJid = e2.OwnerJid;
					else
						ownerJid = string.Empty;

					RegistrationEventHandler h = RegistrationSuccessful;
					if (!(h is null))
						await h(MetaData, e2);
				}
			}, null);
		}

		/// <summary>
		/// Event raised when meta data is compiled for registration.
		/// </summary>
		public static event GetRegistryMetaDataEventHandler GetMetaData = null;

		/// <summary>
		/// Event raised when the gateway has performed a successful registration in a thing registry.
		/// </summary>
		public static event RegistrationEventHandler RegistrationSuccessful = null;

		/// <summary>
		/// XMPP Client connection of gateway.
		/// </summary>
		public static XmppClient XmppClient => xmppClient ?? Types.TryGetModuleParameter<XmppClient>("XMPP");

		/// <summary>
		/// XMPP Thing Registry Client.
		/// </summary>
		public static ThingRegistryClient ThingRegistryClient => thingRegistryClient ?? Types.TryGetModuleParameter<ThingRegistryClient>("Registry");

		/// <summary>
		/// XMPP Provisioning Client.
		/// </summary>
		public static ProvisioningClient ProvisioningClient => provisioningClient ?? Types.TryGetModuleParameter<ProvisioningClient>("Provisioning");

		/// <summary>
		/// XMPP Concentrator Server.
		/// </summary>
		public static ConcentratorServer ConcentratorServer => concentratorServer ?? Types.TryGetModuleParameter<ConcentratorServer>("Concentrator");

		/// <summary>
		/// XMPP Concentrator Server.
		/// </summary>
		public static AvatarClient AvatarClient => avatarClient ?? Types.TryGetModuleParameter<AvatarClient>("Avatar");

		/// <summary>
		/// XMPP Sensor Client.
		/// </summary>
		public static SensorClient SensorClient => sensorClient;

		/// <summary>
		/// XMPP Control Client.
		/// </summary>
		public static ControlClient ControlClient => controlClient;

		/// <summary>
		/// XMPP Concentrator Client.
		/// </summary>
		public static ConcentratorClient ConcentratorClient => concentratorClient;

		/// <summary>
		/// XMPP Synchronization Client.
		/// </summary>
		public static SynchronizationClient SynchronizationClient => synchronizationClient;

		/// <summary>
		/// XMPP Personal Eventing Protocol (PEP) Client.
		/// </summary>
		public static PepClient PepClient => pepClient;

		/// <summary>
		/// XMPP Multi-User Chat Protocol (MUC) Client.
		/// </summary>
		public static MultiUserChatClient MucClient => mucClient;

		/// <summary>
		/// XMPP Publish/Subscribe (PubSub) Client, if such a component is available on the XMPP broker.
		/// </summary>
		public static PubSubClient PubSubClient => pepClient.PubSubClient;

		/// <summary>
		/// XMPP Software Updates Client, if such a compoent is available on the XMPP broker.
		/// </summary>
		public static SoftwareUpdateClient SoftwareUpdateClient => softwareUpdateClient;

		/// <summary>
		/// XMPP Geo-spatial Publish/Subscribe Client, if such a compoent is available on the XMPP broker.
		/// </summary>
		public static GeoClient GeoClient => geoClient;

		/// <summary>
		/// XMPP Mail Client, if support for mail-extensions is available on the XMPP broker.
		/// </summary>
		public static MailClient MailClient => mailClient;

		/// <summary>
		/// OAUTH2 environment reference.
		/// </summary>
		public static OAuth2Environment OAuthEnvironment => oauthEnvironment;

		/// <summary>
		/// HTTP Server
		/// </summary>
		public static HttpServer HttpServer => webServer ?? Types.TryGetModuleParameter<HttpServer>("HTTP");

		/// <summary>
		/// HTTPX Server
		/// </summary>
		public static HttpxServer HttpxServer => httpxServer ?? Types.TryGetModuleParameter<HttpxServer>("HTTPXS");

		/// <summary>
		/// HTTPX Proxy resource
		/// </summary>
		public static HttpxProxy HttpxProxy => httpxProxy ?? Types.TryGetModuleParameter<HttpxProxy>("HTTPX");

		/// <summary>
		/// SOCKS5 Proxy
		/// </summary>
		public static Socks5Proxy Socks5Proxy => socksProxy ?? Types.TryGetModuleParameter<Socks5Proxy>("SOCKS5");

		/// <summary>
		/// CoAP Endpoint
		/// </summary>
		public static CoapEndpoint CoapEndpoint => coapEndpoint ?? Types.TryGetModuleParameter<CoapEndpoint>("CoAP");

		// TODO: Teman: http://mmistakes.github.io/skinny-bones-jekyll/, http://jekyllrb.com/

		#endregion

		#region Service Commands

		/// <summary>
		/// Executes a service command.
		/// 
		/// Command must have been registered with <see cref="RegisterServiceCommand(EventHandlerAsync)"/> before being executed.
		/// </summary>
		/// <param name="CommandNr">Command number.</param>
		/// <returns>If a service command with the given number was found and executed.</returns>
		public static async Task<bool> ExecuteServiceCommand(int CommandNr)
		{
			EventHandlerAsync h;

			lock (serviceCommandByNr)
			{
				if (!serviceCommandByNr.TryGetValue(CommandNr, out h))
					h = null;
			}

			if (h is null)
			{
				Log.Warning("Service command lacking command handler invoked.", CommandNr.ToString());
				return false;
			}
			else
			{
				try
				{
					await h(null, EventArgs.Empty);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				return true;
			}
		}

		/// <summary>
		/// Registers an administrative service command.
		/// </summary>
		/// <param name="Callback">Method to call when service command is invoked.</param>
		/// <returns>Command number assigned to the command.</returns>
		public static int RegisterServiceCommand(EventHandlerAsync Callback)
		{
			int i;

			lock (serviceCommandByNr)
			{
				if (serviceCommandNrByCallback.TryGetValue(Callback, out i))
					return i;

				i = nextServiceCommandNr++;

				serviceCommandNrByCallback[Callback] = i;
				serviceCommandByNr[i] = Callback;
			}

			return i;
		}

		/// <summary>
		/// Unregisters an administrative service command.
		/// </summary>
		/// <param name="Callback">Method serving the service command.</param>
		/// <returns>If the command was found and unregistered.</returns>
		public static bool UnregisterServiceCommand(EventHandlerAsync Callback)
		{
			lock (serviceCommandByNr)
			{
				if (serviceCommandNrByCallback.TryGetValue(Callback, out int i))
				{
					serviceCommandByNr.Remove(i);
					serviceCommandNrByCallback.Remove(Callback);

					return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Service command number related to the BeforeUninstall Service command registered by the gateway.
		/// </summary>
		public static int BeforeUninstallCommandNr => beforeUninstallCommandNr;

		/// <summary>
		/// Event raised before the application is uninstalled.
		/// </summary>
		public static event EventHandlerAsync OnBeforeUninstall = null;

		private static Task BeforeUninstall(object Sender, EventArgs e)
		{
			return OnBeforeUninstall.Raise(Sender, e, false);
		}

		#endregion

		#region Scheduling

		/// <summary>
		/// Schedules a one-time event.
		/// </summary>
		/// <param name="Callback">Method to call when event is due.</param>
		/// <param name="When">When the event is to be executed.</param>
		/// <param name="State">State object</param>
		/// <returns>Timepoint of when event was scheduled.</returns>
		public static DateTime ScheduleEvent(Action<object> Callback, DateTime When, object State)
		{
			return scheduler?.Add(When, Callback, State) ?? DateTime.MinValue;
		}

		/// <summary>
		/// Schedules a one-time event.
		/// </summary>
		/// <param name="Callback">Method to call when event is due.</param>
		/// <param name="When">When the event is to be executed.</param>
		/// <param name="State">State object</param>
		/// <returns>Timepoint of when event was scheduled.</returns>
		public static DateTime ScheduleEvent(Func<object, Task> Callback, DateTime When, object State)
		{
			return scheduler?.Add(When, Callback, State) ?? DateTime.MinValue;
		}

		/// <summary>
		/// Cancels a scheduled event.
		/// </summary>
		/// <param name="When">When event is scheduled</param>
		/// <returns>If event was found and removed.</returns>
		public static bool CancelScheduledEvent(DateTime When)
		{
			return scheduler?.Remove(When) ?? false;
		}

		#endregion

		#region Random number generation

		/// <summary>
		/// Generates a new floating-point value between 0 and 1, using a cryptographic random number generator.
		/// </summary>
		/// <returns>Random number.</returns>
		public static double NextDouble()
		{
			byte[] b = new byte[8];

			lock (rnd)
			{
				rnd.GetBytes(b);
			}

			double d = BitConverter.ToUInt64(b, 0);
			d /= ulong.MaxValue;

			return d;
		}

		/// <summary>
		/// Returns a non-negative random integer that is less than the specified maximum.
		/// </summary>
		/// <param name="Max">The exclusive upper bound of the random number to be generated. maxValue must
		/// be greater than or equal to 0.</param>
		/// <returns>A 32-bit signed integer that is greater than or equal to 0, and less than <paramref name="Max"/>;
		/// that is, the range of return values ordinarily includes 0 but not <paramref name="Max"/>. However,
		/// if <paramref name="Max"/> equals 0, <paramref name="Max"/> is returned.</returns>
		public static int NextInteger(int Max)
		{
			if (Max < 0)
				throw new ArgumentOutOfRangeException("Must be non-negative.", nameof(Max));

			if (Max == 0)
				return 0;

			int Result;

			do
			{
				Result = (int)(NextDouble() * Max);
			}
			while (Result >= Max);

			return Result;
		}

		/// <summary>
		/// Generates an array of random bytes.
		/// </summary>
		/// <param name="NrBytes">Number of random bytes to generate.</param>
		/// <returns>Random bytes.</returns>
		public static byte[] NextBytes(int NrBytes)
		{
			if (NrBytes < 0)
				throw new ArgumentException("Number of bytes must be non-negative.", nameof(NrBytes));

			byte[] Result = new byte[NrBytes];

			lock (rnd)
			{
				rnd.GetBytes(Result);
			}

			return Result;
		}

		/// <summary>
		/// Generates random bytes into an array.
		/// </summary>
		/// <param name="Buffer">Buffer to receive the random bytes.</param>
		public static void NextBytes(byte[] Buffer)
		{
			NextBytes(Buffer, 0, Buffer.Length);
		}

		/// <summary>
		/// Generates random bytes into an array.
		/// </summary>
		/// <param name="Buffer">Buffer to receive the random bytes.</param>
		/// <param name="Offset">Offset of first byte.</param>
		/// <param name="Count">Number of bytes to generate</param>
		public static void NextBytes(byte[] Buffer, int Offset, int Count)
		{
			lock (rnd)
			{
				rnd.GetBytes(Buffer, Offset, Count);
			}
		}

		#endregion

		#region Momentary values

		/// <summary>
		/// Reports newly measured values.
		/// </summary>
		/// <param name="Values">New momentary values.</param>
		public static Task NewMomentaryValues(params Field[] Values)
		{
			return concentratorServer?.SensorServer?.NewMomentaryValues(Values) ?? Task.CompletedTask;
		}

		/// <summary>
		/// Reports newly measured values.
		/// </summary>
		/// <param name="Reference">Optional node reference</param>
		/// <param name="Values">New momentary values.</param>
		public static Task NewMomentaryValues(IThingReference Reference, params Field[] Values)
		{
			return concentratorServer?.SensorServer?.NewMomentaryValues(Reference, Values) ?? Task.CompletedTask;
		}

		/// <summary>
		/// Reports newly measured values.
		/// </summary>
		/// <param name="Values">New momentary values.</param>
		public static Task NewMomentaryValues(IEnumerable<Field> Values)
		{
			return concentratorServer?.SensorServer?.NewMomentaryValues(Values) ?? Task.CompletedTask;
		}

		/// <summary>
		/// Reports newly measured values.
		/// </summary>
		/// <param name="Reference">Optional node reference</param>
		/// <param name="Values">New momentary values.</param>
		public static Task NewMomentaryValues(IThingReference Reference, IEnumerable<Field> Values)
		{
			return concentratorServer?.SensorServer?.NewMomentaryValues(Reference, Values) ?? Task.CompletedTask;
		}

		#endregion

		#region Personal Eventing Protocol

		/// <summary>
		/// Publishes a personal event on the XMPP network.
		/// </summary>
		/// <param name="PersonalEvent">Personal event to publish.</param>
		public static Task PublishPersonalEvent(IPersonalEvent PersonalEvent)
		{
			if (pepClient is null)
				throw new Exception("No PEP client available.");

			return pepClient.Publish(PersonalEvent, null, null);
		}

		/// <summary>
		/// Registers an event handler of a specific type of personal events.
		/// </summary>
		/// <param name="PersonalEventType">Type of personal event.</param>
		/// <param name="Handler">Event handler.</param>
		public static void RegisterHandler(Type PersonalEventType, EventHandlerAsync<PersonalEventNotificationEventArgs> Handler)
		{
			pepClient?.RegisterHandler(PersonalEventType, Handler);
		}

		/// <summary>
		/// Unregisters an event handler of a specific type of personal events.
		/// </summary>
		/// <param name="PersonalEventType">Type of personal event.</param>
		/// <param name="Handler">Event handler.</param>
		/// <returns>If the event handler was found and removed.</returns>
		public static bool UnregisterHandler(Type PersonalEventType, EventHandlerAsync<PersonalEventNotificationEventArgs> Handler)
		{
			if (pepClient is null)
				return false;
			else
				return pepClient.UnregisterHandler(PersonalEventType, Handler);
		}

		/// <summary>
		/// Event raisen when an item notification has been received, that is not a personal event, but received from the
		/// Publish/Subscribe component.
		/// </summary>
		public static event EventHandlerAsync<ItemNotificationEventArgs> PubSubItemNotification
		{
			add => pepClient.NonPepItemNotification += value;
			remove => pepClient.NonPepItemNotification -= value;
		}

		#endregion

		#region Backups

		private static async Task<bool> CheckBackup()
		{
			bool Result = false;

			try
			{
				if (await Export.GetAutomaticBackupsAsync())
				{
					DateTime Now = DateTime.Now;
					TimeSpan Timepoint = await Export.GetBackupTimeAsync();
					DateTime EstimatedTime = Now.Date + Timepoint;
					DateTime LastBackup = await Export.GetLastBackupAsync();

					if ((Timepoint.Hours == Now.Hour && Timepoint.Minutes == Now.Minute) ||
						(lastBackupTimeCheck.HasValue && lastBackupTimeCheck.Value < EstimatedTime && Now >= EstimatedTime) ||
						LastBackup.AddDays(1) < EstimatedTime)
					{
						lastBackupTimeCheck = Now;
						await DoBackup();

						Result = true;
					}
				}
			}
			catch (OperationCanceledException)
			{
				// Backup aborted. Already logged.
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			return Result;
		}

		/// <summary>
		/// Performs a backup of the system. A running backup can be aborted using <see cref="StartExport.AbortBackup"/>.
		/// </summary>
		/// <exception cref="OperationCanceledException">If the backup was aborted.</exception>
		public static async Task DoBackup()
		{
			DateTime Now = DateTime.Now;

			await Export.SetLastBackupAsync(Now);

			List<string> Folders = new List<string>();

			foreach (Export.FolderCategory FolderCategory in Export.GetRegisteredFolders())
				Folders.AddRange(FolderCategory.Folders);

			StartExport.ExportInfo ExportInfo = await StartExport.BeginExport("Encrypted", false, Array.Empty<string>(), false);

			ExportFormat.UpdateClientsFileUpdated(ExportInfo.LocalBackupFileName, -1, Now);

			if (stopped)
				ExportInfo.Cancellation.Cancel();   // Gateway is being stopped, and may already have aborted running backups.

			if (!await StartExport.DoExport(ExportInfo, true, false, true, Folders.ToArray()))
				throw new OperationCanceledException("Backup was aborted.");

			long KeepDays = await Export.GetKeepDaysAsync();
			long KeepMonths = await Export.GetKeepMonthsAsync();
			long KeepYears = await Export.GetKeepYearsAsync();
			string ExportFolder = await Export.GetFullExportFolderAsync();
			string KeyFolder = await Export.GetFullKeyExportFolderAsync();

			DeleteOldFiles(ExportFolder, KeepDays, KeepMonths, KeepYears, Now, true);
			if (ExportFolder != KeyFolder)
				DeleteOldFiles(KeyFolder, KeepDays, KeepMonths, KeepYears, Now, true);

			DeleteOldFiles(Path.GetTempPath(), 7, 0, 0, Now, false);

			await OnAfterBackup.Raise(typeof(Gateway), EventArgs.Empty);
		}

		private static DateTime? lastBackupTimeCheck = null;

		/// <summary>
		/// Event raised after a backup has been performed. This event can be used by services to purge the system of old data, without
		/// affecting any ongoing backup.
		/// </summary>
		public static event EventHandlerAsync OnAfterBackup = null;

		/// <summary>
		/// Deletes old files in a folder.
		/// </summary>
		/// <param name="Path">Folder path.</param>
		/// <param name="KeepDays">Delete files that are older than this number of days.</param>
		public static void DeleteOldFiles(string Path, long KeepDays)
		{
			DeleteOldFiles(Path, KeepDays, 0, 0, DateTime.Now, false);
		}

		private static void DeleteOldFiles(string Path, long KeepDays, long KeepMonths,
			long KeepYears, DateTime Now, bool LogIndividualFileEvents)
		{
			int Count = 0;

			try
			{
				if (!Directory.Exists(Path))
					return;

				string[] Files = Directory.GetFiles(Path, "*.*", SearchOption.AllDirectories);
				DateTime CreationTime;

				foreach (string FileName in Files)
				{
					try
					{
						CreationTime = File.GetCreationTime(FileName);

						if (KeepMonths > 0 && CreationTime.Day == 1)
						{
							if (KeepYears > 0 && CreationTime.Month == 1)    // Yearly
							{
								if (Now.Year - CreationTime.Year <= KeepYears)
									continue;
							}
							else    // Monthly
							{
								if ((Now.Year * 12 + Now.Month - (CreationTime.Year * 12 + Now.Month)) <= KeepMonths)
									continue;
							}
						}
						else    // Daily
						{
							if ((Now.Date - CreationTime.Date).TotalDays <= KeepDays)
								continue;
						}

						File.Delete(FileName);
						Count++;

						if (LogIndividualFileEvents)
							Log.Informational("File deleted.", FileName);

						ExportFormat.UpdateClientsFileDeleted(System.IO.Path.GetFileName(FileName));
					}
					catch (Exception ex)
					{
						Log.Exception(ex, FileName);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
			finally
			{
				if (Count > 0 && !LogIndividualFileEvents)
				{
					if (Count == 1)
						Log.Informational("1 file deleted.", Path);
					else
						Log.Informational(Count.ToString() + " files deleted.", Path);
				}
			}
		}

		private static Task Database_CollectionRepaired(object Sender, CollectionRepairedEventArgs e)
		{
			StringBuilder Msg = new StringBuilder();

			Msg.Append("Collection repaired: ");
			Msg.AppendLine(e.Collection);

			if (!(e.Flagged is null))
			{
				foreach (FlagSource Source in e.Flagged)
				{
					Msg.AppendLine();
					Msg.Append("Reason: ");
					Msg.Append(MarkdownDocument.Encode(Source.Reason));

					if (Source.Count > 1)
					{
						Msg.Append(" (");
						Msg.Append(Source.Count.ToString());
						Msg.Append(" times)");
					}

					Msg.AppendLine();
					Msg.AppendLine();
					Msg.AppendLine("StackTrace:");
					Msg.AppendLine();
					Msg.AppendLine("```");
					Msg.AppendLine(Source.StackTrace);
					Msg.AppendLine("```");
				}
			}

			Log.Alert(Msg.ToString(), e.Collection);

			return Task.CompletedTask;
		}

		#endregion

		#region Notifications

		private static Task MailClient_MailReceived(object Sender, MailEventArgs e)
		{
			return MailReceived.Raise(Sender, e);
		}

		/// <summary>
		/// Event raised when a mail has been received.
		/// </summary>
		public static event EventHandlerAsync<MailEventArgs> MailReceived = null;

		/// <summary>
		/// Sends a graph as a notification message to configured notification recipients.
		/// </summary>
		/// <param name="Graph">Graph to send.</param>
		public static Task SendNotification(Graph Graph)
		{
			return SendNotification(Content.Markdown.Functions.ToMarkdown.GraphToMarkdown(Graph));
		}

		/// <summary>
		/// Sends an image as a notification message to configured notification recipients.
		/// </summary>
		/// <param name="Pixels">Pixels to send.</param>
		public static Task SendNotification(PixelInformation Pixels)
		{
			return SendNotification(Content.Markdown.Functions.ToMarkdown.PixelsToMarkdown(Pixels));
		}

		/// <summary>
		/// Sends a notification message to configured notification recipients.
		/// </summary>
		/// <param name="Markdown">Markdown of message.</param>
		public static Task SendNotification(string Markdown)
		{
			return SendNotification(Markdown, string.Empty, false);
		}

		/// <summary>
		/// Sends a notification message to configured notification recipients.
		/// </summary>
		/// <param name="Markdown">Markdown of message.</param>
		/// <param name="MessageId">Message ID</param>
		public static Task SendNotification(string Markdown, string MessageId)
		{
			return SendNotification(Markdown, MessageId, false);
		}

		/// <summary>
		/// Sends a notification message to configured notification recipients.
		/// </summary>
		/// <param name="Markdown">Markdown of message.</param>
		/// <param name="MessageId">Message ID</param>
		public static Task SendNotificationUpdate(string Markdown, string MessageId)
		{
			return SendNotification(Markdown, MessageId, true);
		}

		/// <summary>
		/// Sends a notification message to configured notification recipients.
		/// </summary>
		/// <param name="Markdown">Markdown of message.</param>
		/// <param name="MessageId">Message ID</param>
		/// <param name="Update">If its an update notification</param>
		private static async Task SendNotification(string Markdown, string MessageId, bool Update)
		{
			try
			{
				CaseInsensitiveString[] Addresses = GetNotificationAddresses();
				(string Text, string Html) = await ConvertMarkdown(Markdown);

				foreach (CaseInsensitiveString AdminAddress in Addresses)
				{
					try
					{
						await SendNotification(AdminAddress, Markdown, Text, Html, MessageId, Update);
					}
					catch (Exception ex)
					{
						Log.Exception(ex, AdminAddress);
					}
				}

				Addresses = GetNotificationWebHooks();
				if (Addresses.Length > 0)
				{
					Dictionary<string, object> Data = new Dictionary<string, object>()
					{
						{ "Markdown", Markdown },
						{ "Text", Text },
						{ "Html", Html }
					};

					foreach (CaseInsensitiveString AdminUrl in Addresses)
					{
						try
						{
							ContentResponse Response = await InternetContent.PostAsync(new Uri(AdminUrl), Data, certificate);
							if (Response.HasError)
								Log.Error(Response.Error, AdminUrl);
						}
						catch (Exception ex)
						{
							Log.Exception(ex, AdminUrl);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static Task<(string, string)> ConvertMarkdown(string Markdown)
		{
			return ConvertMarkdown(Markdown, true, true);
		}

		private static async Task<(string, string)> ConvertMarkdown(string Markdown, bool TextVersion, bool HtmlVersion)
		{
			if (TextVersion || HtmlVersion)
			{
				MarkdownSettings Settings = new MarkdownSettings()
				{
					ParseMetaData = false
				};
				HtmlSettings HtmlSettings = new HtmlSettings()
				{
					XmlEntitiesOnly = true
				};
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Settings);
				string Text = TextVersion ? await Doc.GeneratePlainText() : null;
				string Html = HtmlVersion ? HtmlDocument.GetBody(await Doc.GenerateHTML(HtmlSettings)) : null;

				return (Text, Html);
			}
			else
				return (null, null);
		}

		/// <summary>
		/// Returns configured notification addresses.
		/// </summary>
		/// <returns>Array of addresses</returns>
		public static CaseInsensitiveString[] GetNotificationAddresses()
		{
			return NotificationConfiguration.Instance?.Addresses ?? Array.Empty<CaseInsensitiveString>();
		}

		/// <summary>
		/// Returns configured notification webhooks.
		/// </summary>
		/// <returns>Array of URLs</returns>
		public static CaseInsensitiveString[] GetNotificationWebHooks()
		{
			return NotificationConfiguration.Instance?.Urls ?? Array.Empty<CaseInsensitiveString>();
		}

		private static async Task SendNotification(string To, string Markdown, string Text, string Html, string MessageId, bool Update)
		{
			if (!(XmppClient is null) && XmppClient.State == XmppState.Connected)
			{
				RosterItem Item = XmppClient.GetRosterItem(To);
				if (Item is null || (Item.State != SubscriptionState.To && Item.State != SubscriptionState.Both))
				{
					await xmppClient.RequestPresenceSubscription(To);
					ScheduleEvent(Resend, DateTime.Now.AddMinutes(15), new object[] { To, Markdown, Text, Html, MessageId, Update });
				}
				else
					await SendChatMessage(MessageType.Chat, Markdown, Text, Html, To, MessageId, string.Empty, Update);
			}
			else
				ScheduleEvent(Resend, DateTime.Now.AddSeconds(30), new object[] { To, Markdown, Text, Html, MessageId, Update });
		}

		/// <summary>
		/// Sends a chat message to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		public static Task SendChatMessage(string Markdown, string To)
		{
			return SendChatMessage(Markdown, To, string.Empty);
		}

		/// <summary>
		/// Sends a chat message to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID to use.</param>
		public static Task SendChatMessage(string Markdown, string To, string MessageId)
		{
			return SendChatMessage(Markdown, To, MessageId, string.Empty);
		}

		/// <summary>
		/// Sends a chat message to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID to use.</param>
		/// <param name="ThreadId">Thread ID</param>
		public static async Task SendChatMessage(string Markdown, string To, string MessageId, string ThreadId)
		{
			(string Text, string Html) = await ConvertMarkdown(Markdown);
			await SendChatMessage(MessageType.Chat, Markdown, Text, Html, To, MessageId, ThreadId, false);
		}

		/// <summary>
		/// Sends a chat message update to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID of message to update.</param>
		public static Task SendChatMessageUpdate(string Markdown, string To, string MessageId)
		{
			return SendChatMessageUpdate(Markdown, To, MessageId, string.Empty);
		}

		/// <summary>
		/// Sends a chat message update to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID of message to update.</param>
		/// <param name="ThreadId">Thread ID</param>
		public static async Task SendChatMessageUpdate(string Markdown, string To, string MessageId, string ThreadId)
		{
			(string Text, string Html) = await ConvertMarkdown(Markdown);
			await SendChatMessage(MessageType.Chat, Markdown, Text, Html, To, MessageId, ThreadId, true);
		}

		/// <summary>
		/// Sends a group chat message to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		public static Task SendGroupChatMessage(string Markdown, string To)
		{
			return SendGroupChatMessage(Markdown, To, string.Empty);
		}

		/// <summary>
		/// Sends a group chat message to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID to use.</param>
		public static Task SendGroupChatMessage(string Markdown, string To, string MessageId)
		{
			return SendGroupChatMessage(Markdown, To, MessageId, string.Empty);
		}

		/// <summary>
		/// Sends a group chat message to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID to use.</param>
		/// <param name="ThreadId">Thread ID</param>
		public static async Task SendGroupChatMessage(string Markdown, string To, string MessageId, string ThreadId)
		{
			(string Text, string Html) = await ConvertMarkdown(Markdown);
			await SendChatMessage(MessageType.GroupChat, Markdown, Text, Html, To, MessageId, ThreadId, false);
		}

		/// <summary>
		/// Sends a group chat message update to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID of message to update.</param>
		public static Task SendGroupChatMessageUpdate(string Markdown, string To, string MessageId)
		{
			return SendGroupChatMessageUpdate(Markdown, To, MessageId, string.Empty);
		}

		/// <summary>
		/// Sends a group chat message update to a recipient.
		/// </summary>
		/// <param name="Markdown">Markdown containing text to send.</param>
		/// <param name="To">Recipient of chat message.</param>
		/// <param name="MessageId">Message ID of message to update.</param>
		/// <param name="ThreadId">Thread ID</param>
		public static async Task SendGroupChatMessageUpdate(string Markdown, string To, string MessageId, string ThreadId)
		{
			(string Text, string Html) = await ConvertMarkdown(Markdown);
			await SendChatMessage(MessageType.GroupChat, Markdown, Text, Html, To, MessageId, ThreadId, true);
		}

		/// <summary>
		/// Gets XML for a multi-formatted chat message.
		/// </summary>
		/// <param name="Markdown">Markdown containing message text. Used to generate plain text and HTML copies of the same content.</param>
		/// <returns>Multi-format XML for chat message.</returns>
		public static Task<string> GetMultiFormatChatMessageXml(string Markdown)
		{
			return GetMultiFormatChatMessageXml(Markdown, true, true);
		}

		/// <summary>
		/// Gets XML for a multi-formatted chat message.
		/// </summary>
		/// <param name="Markdown">Markdown containing message text. Used to generate plain text and HTML copies of the same content.</param>
		/// <param name="TextVersion">If a Text version of the message should be included.</param>
		/// <param name="HtmlVersion">If a HTML version of the message should be included.</param>
		/// <returns>Multi-format XML for chat message.</returns>
		public static async Task<string> GetMultiFormatChatMessageXml(string Markdown, bool TextVersion, bool HtmlVersion)
		{
			(string Text, string Html) = await ConvertMarkdown(Markdown, TextVersion, HtmlVersion);
			return GetMultiFormatChatMessageXml(Text, Html, Markdown);
		}

		/// <summary>
		/// Gets XML for a multi-formatted chat message.
		/// </summary>
		/// <param name="Text">Plain-text version of message. If empty or null, plain text is excluded from message.</param>
		/// <param name="Html">HTML version of message. If empty or null, HTML is excluded from message.</param>
		/// <param name="Markdown">Markdown containing message text. If empty or null, markdown is excluded from message.</param>
		/// <returns>Multi-format XML for chat message.</returns>
		public static string GetMultiFormatChatMessageXml(string Text, string Html, string Markdown)
		{
			StringBuilder Xml = new StringBuilder();
			XmppMcpServer.AppendMultiFormatChatMessageXml(Xml, Text, Html, Markdown);
			return Xml.ToString();
		}

		/// <summary>
		/// Appends the XML for a multi-formatted chat message to a string being built.
		/// </summary>
		/// <param name="Xml">XML output.</param>
		/// <param name="Text">Plain-text version of message. If empty or null, plain text is excluded from message.</param>
		/// <param name="Html">HTML version of message. If empty or null, HTML is excluded from message.</param>
		/// <param name="Markdown">Markdown containing message text. If empty or null, markdown is excluded from message.</param>
		public static void AppendMultiFormatChatMessageXml(StringBuilder Xml, string Text, string Html, string Markdown)
		{
			XmppMcpServer.AppendMultiFormatChatMessageXml(Xml, Text, Html, Markdown);
		}

		private static async Task SendChatMessage(MessageType Type, string Markdown, string Text, string Html, string To, string MessageId, string ThreadId, bool Update)
		{
			if (!(XmppClient is null) && XmppClient.State == XmppState.Connected)
			{
				StringBuilder Xml = new StringBuilder();

				XmppMcpServer.AppendMultiFormatChatMessageXml(Xml, Text, Html, Markdown);

				if (Update && !string.IsNullOrEmpty(MessageId))
				{
					Xml.Append("<replace id='");
					Xml.Append(MessageId);
					Xml.Append("' xmlns='urn:xmpp:message-correct:0'/>");

					MessageId = string.Empty;
				}

				await xmppClient.SendMessage(QoSLevel.Unacknowledged, Type, MessageId, To, Xml.ToString(), string.Empty,
					string.Empty, string.Empty, ThreadId, string.Empty, null, null);
			}
		}

		/// <summary>
		/// Gets a URL for a resource.
		/// </summary>
		/// <param name="LocalResource">Local resource.</param>
		/// <returns>URL</returns>
		public static string GetUrl(string LocalResource)
		{
			return GetUrl(LocalResource, HttpServer);
		}

		/// <summary>
		/// Gets a URL for a resource.
		/// </summary>
		/// <param name="LocalResource">Local resource.</param>
		/// <param name="Server">HTTP Server to get URL to. (By default is equal to the HTTP Server hosted by the gateway.)</param>
		/// <returns>URL</returns>
		public static string GetUrl(string LocalResource, HttpServer Server)
		{
			if (LocalResource.StartsWith("http://") ||
				LocalResource.StartsWith("https://"))
			{
				return LocalResource;
			}

			StringBuilder sb = new StringBuilder();
			int DefaultPort;
			int[] Ports;

			sb.Append("http");

			if (certificate is null)
			{
				Ports = Server?.OpenHttpPorts ?? GetConfigPorts("HTTP");
				DefaultPort = 80;
			}
			else
			{
				sb.Append('s');
				Ports = Server?.OpenHttpsPorts ?? GetConfigPorts("HTTPS");
				DefaultPort = 443;
			}

			sb.Append("://");
			if (UsesDomainName)
				sb.Append(domain);
			/*else if (httpxProxy?.ServerlessMessaging?.Network.State == PeerToPeerNetworkState.Ready)
				sb.Append(httpxProxy.ServerlessMessaging.Network.ExternalAddress.ToString());
			
				TODO: P2P & Serverless messaging: Recognize HTTP request, and redirect to local HTTP Server, and return response.
			 */
			else
			{
				IPAddress IP4 = null;
				IPAddress IP6 = null;

				if (!(Server is null))
				{
					foreach (IPAddress Addr in Server.LocalIpAddresses)
					{
						if (IPAddress.IsLoopback(Addr))
							continue;

						switch (Addr.AddressFamily)
						{
							case System.Net.Sockets.AddressFamily.InterNetwork:
								IP4 ??= Addr;
								break;

							case System.Net.Sockets.AddressFamily.InterNetworkV6:
								IP6 ??= Addr;
								break;
						}
					}
				}

				if (!(IP4 is null))
					sb.Append(IP4.ToString());
				else if (!(IP6 is null))
					sb.Append(IP6.ToString());
				else
					sb.Append(Dns.GetHostName());
			}

			if (Array.IndexOf(Ports, DefaultPort) < 0 && Ports.Length > 0)
			{
				sb.Append(":");
				sb.Append(Ports[0].ToString());
			}

			sb.Append(LocalResource);

			return sb.ToString();
		}

		/// <summary>
		/// If a domain or host name represents the gateway.
		/// </summary>
		/// <param name="DomainOrHost">Domain or host name.</param>
		/// <param name="IncludeAlternativeDomains">If alternative domains are to be checked as well.</param>
		/// <returns>If the name represents the gateway.</returns>
		public static bool IsDomain(string DomainOrHost, bool IncludeAlternativeDomains)
		{
			if (UsesDomainName)
			{
				if (DomainOrHost == domain)
					return true;

				if (IncludeAlternativeDomains && !(alternativeDomains is null))
				{
					foreach (CaseInsensitiveString s in alternativeDomains)
					{
						if (s == DomainOrHost)
							return true;
					}
				}
			}
			else
			{
				if (DomainOrHost == "localhost" || string.IsNullOrEmpty(DomainOrHost))
					return true;

				if (!(webServer is null))
				{
					foreach (IPAddress Addr in webServer.LocalIpAddresses)
					{
						if (Addr.ToString() == DomainOrHost)
							return true;
					}
				}

				if (DomainOrHost == Dns.GetHostName())
					return true;
			}

			return false;
		}

		private static void InternetContent_LocalDomainCheck(object sender, LocalDomainEventArgs e)
		{
			e.IsLocal = IsDomain(e.DomainOrHost, e.IncludeAlternativeDomains);
		}

		private static async Task Resend(object P)
		{
			object[] P2 = (object[])P;
			await SendNotification((string)P2[0], (string)P2[1], (string)P2[2], (string)P2[3], (string)P2[4], (bool)P2[5]);
		}

		#endregion

		#region Settings

		/// <summary>
		/// Simplified configuration.
		/// </summary>
		internal static async Task SimplifiedConfiguration()
		{
			if (configurations is null)
			{
				simplifiedSetup = true;    // Called during startup. The configurations are simplified when they are loaded.
				return;
			}

			foreach (SystemConfiguration Configuration in configurations)
			{
				if (!Configuration.Complete)
				{
					bool Updated = await Configuration.EnvironmentConfiguration();

					if (!Configuration.Complete && await Configuration.SimplifiedConfiguration())
						Updated = true;

					if (Updated)
					{
						await Configuration.MakeCompleted();
						await Configuration.UpdateInDatabase();
					}
				}
			}
		}

		/// <summary>
		/// Gets the settings menu.
		/// </summary>
		/// <param name="Request">Current HTTP Request</param>
		/// <param name="UserVariable">Name of user variable</param>
		/// <returns>Array of web menu items.</returns>
		public static async Task<WebMenuItem[]> GetSettingsMenu(HttpRequest Request, string UserVariable)
		{
			ChunkedList<WebMenuItem> Result = new ChunkedList<WebMenuItem>();
			Variables Session = Request?.Session;
			if (Session is null)
				return Array.Empty<WebMenuItem>();

			Language Language = await ScriptExtensions.Constants.Language.GetLanguageAsync(Session)
				?? await Translator.GetDefaultLanguageAsync();

			if (Session is null ||
				!Session.TryGetVariable(UserVariable, out Variable v) ||
				!(v.ValueObject is IUser User))
			{
				Result.Add(new WebMenuItem("Login", "/Login.md"));
			}
			else
			{
				if (!(configurations is null))
				{
					foreach (SystemConfiguration Configuration in configurations)
					{
						if (User.HasPrivilege("Settings." + Configuration.GetType().FullName))
							Result.Add(new WebMenuItem(Configuration.Title(Language).Result, Configuration.Resource));
					}
				}

				if (!Session.TryGetVariable(Login.AutoLoginVariableName, out v) ||
					!(v.ValueObject is bool AutoLogin) || !AutoLogin)
				{
					Result.Add(new WebMenuItem("Logout", "/Logout"));
				}
			}

			return Result.ToArray();
		}

		#endregion

		#region Smart Contracts

		/// <summary>
		/// XMPP Contracts Client, if such a compoent is available on the XMPP broker.
		/// </summary>
		public static ContractsClient ContractsClient
		{
			get => contractsClient ?? Types.TryGetModuleParameter<ContractsClient>("Contracts");
			set
			{
				if (contractsClient is null ||
					contractsClient == value ||
					(value is null && LegalIdentityConfiguration.Instance is null))
				{
					contractsClient = value;
				}
				else
					throw new InvalidOperationException("Not allowed to set a new Contracts Client class.");
			}
		}

		/// <summary>
		/// Latest approved Legal Identity ID.
		/// </summary>
		public static string LatestApprovedLegalIdentityId => LegalIdentityConfiguration.LatestApprovedLegalIdentityId;

		/// <summary>
		/// Requests the operator to sign a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to sign. Must be ready to sign.</param>
		/// <param name="Role">Role to sign for. Must be available in contract.</param>
		/// <param name="Purpose">Purpose of contract. Must be one row.</param>
		/// <exception cref="ArgumentException">Any of the arguments are invalid.</exception>
		public static async Task RequestContractSignature(Contract Contract, string Role, string Purpose)
		{
			bool RoleFound = false;

			if (Contract is null)
				throw new ArgumentException("Contract cannot be null.", nameof(Contract));

			// TODO: Check contract server signature is valid.

			foreach (Networking.XMPP.Contracts.Role R in Contract.Roles)
			{
				if (R.Name == Role)
				{
					RoleFound = true;
					break;
				}
			}

			if (!RoleFound)
				throw new ArgumentException("Invalid role.", nameof(Role));

			if (string.IsNullOrEmpty(Purpose) || Purpose.IndexOfAny(CommonTypes.CRLF) >= 0)
				throw new ArgumentException("Invalid purpose.", nameof(Purpose));

			try
			{
				string Module = string.Empty;
				int Skip = 1;

				while (true)
				{
					StackFrame Frame = new StackFrame(Skip);
					MethodBase Method = Frame.GetMethod();
					if (Method is null)
						break;

					Type Type = Method.DeclaringType;
					Assembly Assembly = Type.Assembly;
					Module = Assembly.GetName().Name;

					if (Type != typeof(Gateway) && !Module.StartsWith("System."))
						break;

					Skip++;
				}

				string Markdown;
				ContractSignatureRequest Request = await Database.FindFirstIgnoreRest<ContractSignatureRequest>(new FilterAnd(
					new FilterFieldEqualTo("ContractId", Contract.ContractId),
					new FilterFieldEqualTo("Role", Role),
					new FilterFieldEqualTo("Module", Module),
					new FilterFieldEqualTo("Provider", Contract.Provider),
					new FilterFieldEqualTo("Purpose", Purpose)));


				if (Request is null)
				{
					Request = new ContractSignatureRequest()
					{
						Received = DateTime.Now,
						Signed = null,
						ContractId = Contract.ContractId,
						Role = Role,
						Module = Module,
						Provider = Contract.Provider,
						Purpose = Purpose
					};

					Request.SetContract(Contract);

					await Database.Insert(Request);

					Markdown = await Files.ReadAllTextAsync(Path.Combine(rootFolder, "SignatureRequest.md"));

					int i = Markdown.IndexOf("~~~~~~");
					int c = Markdown.Length;

					if (i >= 0)
					{
						i += 6;
						while (i < c && Markdown[i] == '~')
							i++;

						Markdown = Markdown[i..].TrimStart();
					}

					i = Markdown.IndexOf("~~~~~~");
					if (i > 0)
						Markdown = Markdown[..i].TrimEnd();

					Variables Variables = HttpServer.CreateSessionVariables();
					Variables["RequestId"] = Request.ObjectId;
					Variables["Page"] = new Variables()
					{
						{ "Request", Request }
					};

					MarkdownSettings Settings = new MarkdownSettings(emoji1_24x24, false, Variables);
					Markdown = await MarkdownDocument.Preprocess(Markdown, Settings);

					StringBuilder sb = new StringBuilder(Markdown);

					sb.AppendLine();
					sb.AppendLine();
					sb.Append("Link: [<code>");
					sb.Append(MarkdownDocument.Encode(Request.ContractId));
					sb.Append("</code>](");
					sb.Append(GetUrl("/SignatureRequest.md?RequestId=" + Request.ObjectId));
					sb.AppendLine(")");

					Markdown = sb.ToString();
				}
				else
				{
					Markdown = "**Reminder**: Smart Contract [" + MarkdownDocument.Encode(Request.ContractId) + "](" +
						GetUrl("/SignatureRequest.md?RequestId=" + Request.ObjectId) + ") is waiting for your signature.";
				}

				await SendNotification(Markdown);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Petitions information about a legal identity from its owner.
		/// </summary>
		/// <param name="LegalId">ID of petitioned legal identity.</param>
		/// <param name="PetitionId">A petition ID string used to identity request when response is returned.</param>
		/// <param name="Purpose">String containing purpose of petition. Can be seen by owner, as well as the legal identity of the current machine.</param>
		/// <param name="Callback">Method to call when response is returned. If timed out, or declined, identity will be null.</param>
		/// <param name="Timeout">Maximum time to wait for a response.</param>
		/// <param name="Request">Optional HTTP Request object.</param>
		/// <returns>If a legal identity was found that could be used to sign the petition.</returns>
		public static Task<bool> PetitionLegalIdentity(string LegalId, string PetitionId, string Purpose,
			EventHandlerAsync<LegalIdentityPetitionResponseEventArgs> Callback, TimeSpan Timeout,
			HttpRequest Request)
		{
			return LegalIdentityConfiguration.Instance.PetitionLegalIdentity(LegalId, PetitionId, Purpose, Callback, Timeout, Request);
		}

		/// <summary>
		/// Petitions information about a legal identity from its owner.
		/// </summary>
		/// <param name="LegalId">ID of petitioned legal identity.</param>
		/// <param name="PetitionId">A petition ID string used to identity request when response is returned.</param>
		/// <param name="Purpose">String containing purpose of petition. Can be seen by owner, as well as the legal identity of the current machine.</param>
		/// <param name="Password">Password of legal identity on the current machine used to sign the petition.</param>
		/// <param name="Callback">Method to call when response is returned. If timed out, or declined, identity will be null.</param>
		/// <param name="Timeout">Maximum time to wait for a response.</param>
		/// <returns>If a legal identity was found that could be used to sign the petition, and the password matched (if protected by password).</returns>
		public static Task<bool> PetitionLegalIdentity(string LegalId, string PetitionId, string Purpose, string Password,
			EventHandlerAsync<LegalIdentityPetitionResponseEventArgs> Callback, TimeSpan Timeout)
		{
			return LegalIdentityConfiguration.Instance.PetitionLegalIdentity(LegalId, PetitionId, Purpose, Password, Callback, Timeout);
		}

		/// <summary>
		/// Petitions information about a smart contract from its owner.
		/// </summary>
		/// <param name="ContractId">ID of petitioned smart contract.</param>
		/// <param name="PetitionId">A petition ID string used to contract request when response is returned.</param>
		/// <param name="Purpose">String containing purpose of petition. Can be seen by owner, as well as the smart contract of the current machine.</param>
		/// <param name="Callback">Method to call when response is returned. If timed out, or declined, identity will be null.</param>
		/// <param name="Timeout">Maximum time to wait for a response.</param>
		/// <param name="Request">Optional HTTP Request object.</param>
		/// <returns>If a smart contract was found that could be used to sign the petition.</returns>
		public static Task<bool> PetitionContract(string ContractId, string PetitionId, string Purpose,
			EventHandlerAsync<ContractPetitionResponseEventArgs> Callback, TimeSpan Timeout,
			HttpRequest Request)
		{
			return LegalIdentityConfiguration.Instance.PetitionContract(ContractId, PetitionId, Purpose, Callback, Timeout, Request);
		}

		/// <summary>
		/// Petitions information about a smart contract from its owner.
		/// </summary>
		/// <param name="ContractId">ID of petitioned smart contract.</param>
		/// <param name="PetitionId">A petition ID string used to contract request when response is returned.</param>
		/// <param name="Purpose">String containing purpose of petition. Can be seen by owner, as well as the smart contract of the current machine.</param>
		/// <param name="Password">Password of smart contract on the current machine used to sign the petition.</param>
		/// <param name="Callback">Method to call when response is returned. If timed out, or declined, identity will be null.</param>
		/// <param name="Timeout">Maximum time to wait for a response.</param>
		/// <returns>If a smart contract was found that could be used to sign the petition, and the password matched (if protected by password).</returns>
		public static Task<bool> PetitionContract(string ContractId, string PetitionId, string Purpose, string Password,
			EventHandlerAsync<ContractPetitionResponseEventArgs> Callback, TimeSpan Timeout)
		{
			return LegalIdentityConfiguration.Instance.PetitionContract(ContractId, PetitionId, Purpose, Password, Callback, Timeout);
		}

		#endregion

		#region Finding Files

		/// <summary>
		/// Finds files in a set of folders, and optionally, their subfolders. This method only finds files in folders
		/// the application as access rights to.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="IncludeSubfolders">If subfolders are to be included.</param>
		/// <param name="BreakOnFirst">If the search should break when it finds the first file.</param>
		/// <returns>Files matching the pattern found in the corresponding folders.</returns>
		public static string[] FindFiles(Environment.SpecialFolder[] Folders, string Pattern, bool IncludeSubfolders, bool BreakOnFirst)
		{
			return FileSystem.FindFiles(Folders, Pattern, IncludeSubfolders, BreakOnFirst);
		}

		/// <summary>
		/// Finds files in a set of folders, and optionally, their subfolders. This method only finds files in folders
		/// the application as access rights to.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="IncludeSubfolders">If subfolders are to be included.</param>
		/// <param name="BreakOnFirst">If the search should break when it finds the first file.</param>
		/// <returns>Files matching the pattern found in the corresponding folders.</returns>
		public static string[] FindFiles(string[] Folders, string Pattern, bool IncludeSubfolders, bool BreakOnFirst)
		{
			return FileSystem.FindFiles(Folders, Pattern, IncludeSubfolders, BreakOnFirst);
		}

		/// <summary>
		/// Finds files in a set of folders, and optionally, their subfolders. This method only finds files in folders
		/// the application as access rights to.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="IncludeSubfolders">If subfolders are to be included.</param>
		/// <param name="MaxCount">Maximum number of files to return.</param>
		/// <returns>Files matching the pattern found in the corresponding folders.</returns>
		public static string[] FindFiles(string[] Folders, string Pattern, bool IncludeSubfolders, int MaxCount)
		{
			return FileSystem.FindFiles(Folders, Pattern, IncludeSubfolders, MaxCount);
		}

		/// <summary>
		/// Finds files in a set of folders, and optionally, their subfolders. This method only finds files in folders
		/// the application as access rights to.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="SubfolderDepth">Maximum folder depth to search.</param>
		/// <param name="MaxCount">Maximum number of files to return.</param>
		/// <returns>Files matching the pattern found in the corresponding folders.</returns>
		public static string[] FindFiles(string[] Folders, string Pattern, int SubfolderDepth, int MaxCount)
		{
			return FileSystem.FindFiles(Folders, Pattern, SubfolderDepth, MaxCount);
		}

		/// <summary>
		/// Gets the physical locations of special folders.
		/// </summary>
		/// <param name="Folders">Special folders.</param>
		/// <param name="AppendWith">Append result with this array of folders.</param>
		/// <returns>Physical locations. Only the physical locations of defined special folders are returned.</returns>
		public static string[] GetFolders(Environment.SpecialFolder[] Folders, params string[] AppendWith)
		{
			return FileSystem.GetFolders(Folders, AppendWith);
		}

		/// <summary>
		/// Finds the latest file matching a search pattern, by searching in a set of folders, and optionally, their subfolders. 
		/// This method only finds files in folders the application as access rights to. If no file is found, the empty string
		/// is returned.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="IncludeSubfolders">If subfolders are to be included.</param>
		/// <returns>Latest file if found, empty string if not.</returns>
		public static string FindLatestFile(Environment.SpecialFolder[] Folders, string Pattern, bool IncludeSubfolders)
		{
			return FileSystem.FindLatestFile(Folders, Pattern, IncludeSubfolders);
		}

		/// <summary>
		/// Finds the latest file matching a search pattern, by searching in a set of folders, and optionally, their subfolders. 
		/// This method only finds files in folders the application as access rights to. If no file is found, the empty string
		/// is returned.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="IncludeSubfolders">If subfolders are to be included.</param>
		/// <returns>Latest file if found, empty string if not.</returns>
		public static string FindLatestFile(string[] Folders, string Pattern, bool IncludeSubfolders)
		{
			return FileSystem.FindLatestFile(Folders, Pattern, IncludeSubfolders);
		}

		/// <summary>
		/// Finds the latest file matching a search pattern, by searching in a set of folders, and optionally, their subfolders. 
		/// This method only finds files in folders the application as access rights to. If no file is found, the empty string
		/// is returned.
		/// </summary>
		/// <param name="Folders">Folders to search in.</param>
		/// <param name="Pattern">Pattern to search for.</param>
		/// <param name="SubfolderDepth">Maximum folder depth to search.</param>
		/// <returns>Latest file if found, empty string if not.</returns>
		public static string FindLatestFile(string[] Folders, string Pattern, int SubfolderDepth)
		{
			return FileSystem.FindLatestFile(Folders, Pattern, SubfolderDepth);
		}

		#endregion

		#region Custom Errors

		private static readonly Dictionary<string, KeyValuePair<DateTime, MarkdownDocument>> defaultDocuments = new Dictionary<string, KeyValuePair<DateTime, MarkdownDocument>>();

		private static async Task WebServer_CustomError(object Sender, CustomErrorEventArgs e)
		{
			HttpFieldAccept Accept = e.Request?.Header?.Accept;
			if (Accept is null || Accept.Value == "*/*")
				return;

			if (Accept.IsAcceptable(HtmlCodec.DefaultContentType))
			{
				string Html = await GetCustomErrorHtml(e.Request, e.StatusCode.ToString() + ".md", e.ContentType, e.Content);

				if (!string.IsNullOrEmpty(Html))
					e.SetContent("text/html; charset=utf-8", System.Text.Encoding.UTF8.GetBytes(Html));
			}
		}

		/// <summary>
		/// Gets a custom error HTML document.
		/// </summary>
		/// <param name="Request">Request for which the error document is to be prepared.</param>
		/// <param name="LocalFileName">Local file name of the custom error markdown document.</param>
		/// <param name="ContentType">Content-Type of embedded content.</param>
		/// <param name="Content">Binary encoding of embedded content.</param>
		/// <returns>HTML document, if it could be found and generated, or null otherwise.</returns>
		public static async Task<string> GetCustomErrorHtml(HttpRequest Request, string LocalFileName, string ContentType, byte[] Content)
		{
			bool IsText;
			bool IsMarkdown;
			bool IsEmpty;

			if (string.IsNullOrEmpty(ContentType))
			{
				IsText = IsMarkdown = false;
				IsEmpty = true;
			}
			else
			{
				IsText = ContentType.StartsWith(PlainTextCodec.DefaultContentType);
				IsMarkdown = ContentType.StartsWith(MarkdownCodec.ContentType);
				IsEmpty = false;
			}

			if (IsEmpty || IsText || IsMarkdown)
			{
				MarkdownDocument Doc;
				DateTime TP;

				lock (defaultDocuments)
				{
					if (defaultDocuments.TryGetValue(LocalFileName, out KeyValuePair<DateTime, MarkdownDocument> P))
					{
						TP = P.Key;
						Doc = P.Value;
					}
					else
					{
						TP = DateTime.MinValue;
						Doc = null;
					}
				}

				string FullFileName = Path.Combine(appDataFolder, "Default", LocalFileName);

				if (File.Exists(FullFileName))
				{
					DateTime TP2 = File.GetLastWriteTimeUtc(FullFileName);
					SessionVariables SessionVariables = null;
					MarkdownSettings Settings;
					MarkdownDocument Detail;
					string Markdown;
					bool SessionLocked = false;

					try
					{
						if (Doc is null || TP2 > TP)
						{
							Markdown = await Files.ReadAllTextAsync(FullFileName);
							Settings = new MarkdownSettings(emoji1_24x24, true)
							{
								RootFolder = rootFolder,
								Variables = SessionVariables = Request.Session ?? HttpServer.CreateSessionVariables()
							};

							if (!SessionVariables.Locked)
							{
								await SessionVariables.LockAsync();
								SessionLocked = true;

								SessionVariables.CurrentRequest = Request;
								SessionVariables.CurrentResponse = Request.Response;
							}

							Doc = await MarkdownDocument.CreateAsync(Markdown, Settings, RootFolder, string.Empty, string.Empty);

							lock (defaultDocuments)
							{
								defaultDocuments[LocalFileName] = new KeyValuePair<DateTime, MarkdownDocument>(TP2, Doc);
							}
						}

						if (IsEmpty || Content is null)
							Detail = null;
						else
						{
							InternetContent.ParseContentType(ref ContentType,
								out System.Text.Encoding Encoding, out _);

							Encoding ??= System.Text.Encoding.UTF8;

							Markdown = Strings.GetString(Content, Encoding);
							if (IsText)
							{
								// Note: The text can contain parts of the request. It is encoded, to avoid it ending the code 
								// block, and starting other types of blocks, containing script.

								MarkdownSettings Settings2 = new MarkdownSettings(null, false)
								{
									AllowInlineScript = false
								};

								Detail = await MarkdownDocument.CreateAsync("```base64\r\n" +
									Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(Markdown)) +
									"\r\n```", Settings2);
							}
							else
								Detail = await MarkdownDocument.CreateAsync(Markdown, Doc.Settings);
						}

						if (!(Doc.Tag is MultiReadSingleWriteObject DocSynchObj))
						{
							DocSynchObj = new MultiReadSingleWriteObject(Doc);
							Doc.Tag = DocSynchObj;
						}

						if (await DocSynchObj.TryBeginWrite(30000))
						{
							try
							{
								Doc.Detail = Detail;
								return await Doc.GenerateHTML();
							}
							finally
							{
								await DocSynchObj.EndWrite();
							}
						}
						else
							throw new ServiceUnavailableException("Unable to generate custom HTML error document.");
					}
					finally
					{
						if (SessionLocked)
						{
							SessionVariables.CurrentRequest = null;
							SessionVariables.CurrentResponse = null;

							SessionVariables?.Release();
						}
					}
				}
				else
				{
					if (!(Doc is null))
					{
						lock (defaultDocuments)
						{
							defaultDocuments.Remove(LocalFileName);
						}
					}
				}
			}

			return null;
		}

		#endregion

		#region Sniffers & Events

		/// <summary>
		/// Creates a web sniffer, and adds it to a sniffable object.
		/// </summary>
		/// <param name="SnifferId">Sniffer ID</param>
		/// <param name="Request">Current HTTP request fetching a page displaying the sniffer.</param>
		/// <param name="ComLayer">Object being sniffed</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer Markdown.</returns>
		public static string AddWebSniffer(string SnifferId, HttpRequest Request, ICommunicationLayer ComLayer, string UserVariable, params string[] Privileges)
		{
			return AddWebSniffer(SnifferId, Request, BinaryPresentationMethod.ByteCount, ComLayer, UserVariable, Privileges);
		}

		/// <summary>
		/// Creates a web sniffer, and adds it to a sniffable object.
		/// </summary>
		/// <param name="SnifferId">Sniffer ID</param>
		/// <param name="Request">Current HTTP request fetching a page displaying the sniffer.</param>
		/// <param name="BinaryPresentationMethod">How binary data is to be presented.</param>
		/// <param name="ComLayer">Object being sniffed</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer Markdown.</returns>
		public static string AddWebSniffer(string SnifferId, HttpRequest Request, BinaryPresentationMethod BinaryPresentationMethod,
			ICommunicationLayer ComLayer, string UserVariable, params string[] Privileges)
		{
			return AddWebSniffer(SnifferId, Request, TimeSpan.FromHours(1), BinaryPresentationMethod, ComLayer, UserVariable, Privileges);
		}

		/// <summary>
		/// Creates a web sniffer, and adds it to a sniffable object.
		/// </summary>
		/// <param name="SnifferId">Sniffer ID</param>
		/// <param name="Request">Current HTTP request fetching a page displaying the sniffer.</param>
		/// <param name="MaxLife">Maximum life of sniffer.</param>
		/// <param name="BinaryPresentationMethod">How binary data is to be presented.</param>
		/// <param name="ComLayer">Object being sniffed</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer Markdown.</returns>
		public static string AddWebSniffer(string SnifferId, HttpRequest Request, TimeSpan MaxLife,
			BinaryPresentationMethod BinaryPresentationMethod, ICommunicationLayer ComLayer, string UserVariable, params string[] Privileges)
		{
			string Resource = Request.Header.ResourcePart;
			int i = Resource.IndexOfAny(new char[] { '?', '#' });
			if (i > 0)
				Resource = Resource[..i];

			return AddWebSniffer(SnifferId, Resource, MaxLife, BinaryPresentationMethod, ComLayer, UserVariable, Privileges);
		}

		/// <summary>
		/// Creates a web sniffer, and adds it to a sniffable object.
		/// </summary>
		/// <param name="SnifferId">Sniffer ID</param>
		/// <param name="PageResource">Resource of page displaying the sniffer.</param>
		/// <param name="MaxLife">Maximum life of sniffer.</param>
		/// <param name="BinaryPresentationMethod">How binary data is to be presented.</param>
		/// <param name="ComLayer">Object being sniffed</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer Markdown.</returns>
		public static string AddWebSniffer(string SnifferId, string PageResource, TimeSpan MaxLife,
			BinaryPresentationMethod BinaryPresentationMethod, ICommunicationLayer ComLayer, string UserVariable, params string[] Privileges)
		{
			bool Found = false;

			foreach (ISniffer Sniffer in ComLayer)
			{
				if (Sniffer is WebSniffer WebSniffer && WebSniffer.SnifferId == SnifferId)
				{
					Found = true;
					break;
				}
			}

			if (!Found)
			{
				WebSniffer Sniffer = new WebSniffer(SnifferId, PageResource, MaxLife, BinaryPresentationMethod, ComLayer, UserVariable, Privileges);
				ComLayer.Add(Sniffer);
			}

			return "\r\n\r\n![Sniffer](/Sniffers/Sniffer.md)\r\n\r\n";
		}

		/// <summary>
		/// Creates a web event sink, and registers it with <see cref="Log"/>.
		/// </summary>
		/// <param name="SinkId">Event Sink ID</param>
		/// <param name="Request">Current HTTP request fetching a page displaying the sniffer.</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer object.</returns>
		public static void AddWebEventSink(string SinkId, HttpRequest Request, string UserVariable, params string[] Privileges)
		{
			AddWebEventSink(SinkId, Request, TimeSpan.FromHours(1), UserVariable, Privileges);
		}

		/// <summary>
		/// Creates a web event sink, and registers it with <see cref="Log"/>.
		/// </summary>
		/// <param name="SinkId">Event Sink ID</param>
		/// <param name="Request">Current HTTP request fetching a page displaying the sniffer.</param>
		/// <param name="MaxLife">Maximum life of event sink.</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer object.</returns>
		public static void AddWebEventSink(string SinkId, HttpRequest Request, TimeSpan MaxLife, string UserVariable, params string[] Privileges)
		{
			string Resource = Request.Header.ResourcePart;
			int i = Resource.IndexOfAny(new char[] { '?', '#' });
			if (i > 0)
				Resource = Resource[..i];

			AddWebEventSink(SinkId, Resource, MaxLife, UserVariable, Privileges);
		}

		/// <summary>
		/// Creates a web event sink, and registers it with <see cref="Log"/>.
		/// </summary>
		/// <param name="SinkId">Event Sink ID</param>
		/// <param name="PageResource">Resource of page displaying the events.</param>
		/// <param name="MaxLife">Maximum life of event sink.</param>
		/// <param name="UserVariable">Event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Event is only pushed to clients with a user variable having the following set of privileges.</param>
		/// <returns>Web Sniffer object.</returns>
		public static void AddWebEventSink(string SinkId, string PageResource, TimeSpan MaxLife, string UserVariable, params string[] Privileges)
		{
			bool Found = false;

			foreach (IEventSink Sink in Log.Sinks)
			{
				if (Sink is WebEventSink WebEventSink && WebEventSink.ObjectID == SinkId)
				{
					Found = true;
					break;
				}
			}

			if (!Found)
			{
				WebEventSink Sink = new WebEventSink(SinkId, PageResource, MaxLife, UserVariable, Privileges);
				Log.Register(Sink);
			}
		}

		#endregion

		#region Script Resources

		/// <summary>
		/// Adds a script resource to the web server hosted by the gateway.
		/// </summary>
		/// <param name="ResourceName">Resource name of script resource.</param>
		/// <param name="Expression">Expression to be executed when resource is accessed.</param>
		/// <param name="ReferenceFileName">Optional reference file name for script.</param>
		/// <returns>If script resource could be added.</returns>
		public static async Task<bool> AddScriptResource(string ResourceName, Expression Expression, string ReferenceFileName)
		{
			if (!await RemoveScriptResource(ResourceName, true))
				return false;

			webServer.Register(new HttpScriptResource(ResourceName, Expression, ReferenceFileName, true));

			await RuntimeSettings.SetAsync("Gateway.ScriptResource." + ResourceName, ReferenceFileName + " ||| " + Expression.Script);

			return true;
		}

		/// <summary>
		/// Adds a script resource to the web server hosted by the gateway.
		/// </summary>
		/// <param name="ResourceName">Resource name of script resource.</param>
		/// <param name="Expression">Expression to be executed when resource is accessed.</param>
		/// <param name="ReferenceFileName">Optional reference file name for script.</param>
		/// <returns>If script resource could be added.</returns>
		public static async Task<bool> AddScriptResource(string ResourceName, ScriptNode Expression, string ReferenceFileName)
		{
			if (!await RemoveScriptResource(ResourceName, true))
				return false;

			webServer.Register(new HttpScriptResource(ResourceName, Expression, ReferenceFileName, true));

			await RuntimeSettings.SetAsync("Gateway.ScriptResource." + ResourceName, ReferenceFileName + " ||| " + Expression.SubExpression);

			return true;
		}

		/// <summary>
		/// Removes a script resource from the web server hosted by the gateway.
		/// </summary>
		/// <param name="ResourceName">Resource name of script resource.</param>
		/// <returns>If a script resource with the given resource name was found and removed.</returns>
		public static Task<bool> RemoveScriptResource(string ResourceName)
		{
			return RemoveScriptResource(ResourceName, false);
		}

		/// <summary>
		/// Removes a script resource from the web server hosted by the gateway.
		/// </summary>
		/// <param name="ResourceName">Resource name of script resource.</param>
		/// <param name="ConsiderNonexistantRemoved">How to treat the case if a resource does not exist.</param>
		/// <returns>If a script resource with the given resource name was found and removed.</returns>
		private static async Task<bool> RemoveScriptResource(string ResourceName, bool ConsiderNonexistantRemoved)
		{
			if (!webServer.TryGetResource(ref ResourceName, false, out HttpResource Resource, out string SubPath))
				return ConsiderNonexistantRemoved;

			if (!string.IsNullOrEmpty(SubPath))
				return ConsiderNonexistantRemoved;

			if (!(Resource is HttpScriptResource))
				return false;

			webServer.Unregister(Resource);

			await RuntimeSettings.DeleteAsync("Gateway.ScriptResource." + ResourceName);

			return true;
		}

		private static async Task LoadScriptResources()
		{
			Dictionary<string, object> Settings = await RuntimeSettings.GetWhereKeyLikeAsync("Gateway.ScriptResource.*", "*");

			foreach (KeyValuePair<string, object> Setting in Settings)
			{
				if (!(Setting.Value is string Value))
				{
					Log.Error("Invalid Runtime setting found and ignored.",
						new KeyValuePair<string, object>("Key", Setting.Key),
						new KeyValuePair<string, object>("Value", Setting.Value));

					continue;
				}

				string ResourceName = Setting.Key[23..];
				string ReferenceFileName;
				int i;
				Expression Exp;

				i = Value.IndexOf(" ||| ");
				if (i < 0)
					ReferenceFileName = string.Empty;
				else
				{
					ReferenceFileName = Value[..i];
					Value = Value[(i + 5)..];
				}

				try
				{
					Exp = new Expression(Value);
					webServer.Register(new HttpScriptResource(ResourceName, Exp, ReferenceFileName, true));
				}
				catch (Exception ex)
				{
					Log.Error("Invalid Runtime setting script. Resource could not be added.",
						LoginAuditor.ResourceTag(ResourceName),
						new KeyValuePair<string, object>("Error", ex.Message),
						new KeyValuePair<string, object>("ReferenceFileName", ReferenceFileName),
						new KeyValuePair<string, object>("Script", Value));

					continue;
				}
			}
		}

		/// <summary>
		/// Processes new Service Configuration Files. This method should be called after installation of new
		/// services (or updating such services) containg such service configuration files in the root application 
		/// data folder.
		/// </summary>
		/// <returns>Number of configuration files executed.</returns>
		public static Task<int> ProcessNewServiceConfigurations()
		{
			return ProcessServiceConfigurations(true);
		}

		private static async Task<int> ProcessServiceConfigurations(bool OnlyIfChanged)
		{
			string[] ConfigurationFiles = Directory.GetFiles(appDataFolder, "*.config", SearchOption.TopDirectoryOnly);
			int NrExecuted = 0;

			foreach (string ConfigurationFile in ConfigurationFiles)
			{
				if (await ProcessServiceConfigurationFile(ConfigurationFile, OnlyIfChanged))
					NrExecuted++;
			}

			return NrExecuted;
		}

		private const string ServiceConfigurationRoot = "ServiceConfiguration";
		private const string ServiceConfigurationNamespace = "http://waher.se/Schema/ServiceConfiguration.xsd";

		/// <summary>
		/// Processes a Service Configuration File. This method should be called for each service configuration file,
		/// either when service starts, or when file is updated or is installed.
		/// </summary>
		/// <param name="ConfigurationFileName">File Name of Service Configuration file.</param>
		/// <param name="OnlyIfChanged">Only execute contents in file, if file has changed.</param>
		/// <returns>If file was successfully loaded and executed.</returns>
		public static async Task<bool> ProcessServiceConfigurationFile(string ConfigurationFileName, bool OnlyIfChanged)
		{
			try
			{
				ConfigurationFileName = Path.GetFullPath(ConfigurationFileName);

				string DirectoryName = Path.GetDirectoryName(ConfigurationFileName);
				if (!DirectoryName.EndsWith(new string(Path.DirectorySeparatorChar, 1)))
					DirectoryName += Path.DirectorySeparatorChar;

				if (string.Compare(DirectoryName, appDataFolder, true) != 0)
					return false;

				if (!File.Exists(ConfigurationFileName))
					return false;

				XmlDocument Doc = XML.LoadFromFile(ConfigurationFileName);

				if (Doc.DocumentElement.LocalName != ServiceConfigurationRoot || Doc.DocumentElement.NamespaceURI != ServiceConfigurationNamespace)
					return false;

				XSL.Validate(Path.GetFileName(ConfigurationFileName), Doc, ServiceConfigurationRoot, ServiceConfigurationNamespace,
					XSL.LoadSchema(typeof(Gateway).Namespace + ".Schema.ServiceConfiguration.xsd", typeof(Gateway).Assembly));

				bool ExecuteInitScript = await Content.Markdown.Functions.InitScriptFile.NeedsExecution(ConfigurationFileName);

				if (OnlyIfChanged && !ExecuteInitScript)
					return false;

				Log.Notice("Applying Service Configurations.", ConfigurationFileName);

				webServer.UnregisterVanityResources(ConfigurationFileName);

				foreach (XmlNode N in Doc.DocumentElement.ChildNodes)
				{
					if (!(N is XmlElement E))
						continue;

					switch (E.LocalName)
					{
						case "VanityResources":
							foreach (XmlNode N2 in E.ChildNodes)
							{
								if (N2 is XmlElement E2 && E2.LocalName == "VanityResource")
								{
									string RegEx = XML.Attribute(E2, "regex");
									string Url = XML.Attribute(E2, "url");

									try
									{
										webServer.RegisterVanityResource(RegEx, Url, ConfigurationFileName);
									}
									catch (Exception ex)
									{
										Log.Error("Unable to register vanity resource: " + ex.Message,
											new KeyValuePair<string, object>("RegEx", RegEx),
											new KeyValuePair<string, object>("Url", Url));
									}
								}
							}
							break;

						case "StartupScript":           // Always execute
							Expression Exp = new Expression(E.InnerText);
							Variables v = HttpServer.CreateSessionVariables();
							await Exp.EvaluateAsync(v);
							break;

						case "InitializationScript":    // Execute, only if changed
							if (ExecuteInitScript)
							{
								Exp = new Expression(E.InnerText);
								v = HttpServer.CreateSessionVariables();
								await Exp.EvaluateAsync(v);
							}
							break;
					}
				}

				return true;
			}
			catch (Exception ex)
			{
				Log.Exception(ex, ConfigurationFileName);
				return false;
			}
		}

		#endregion

		#region Profiling

		private static async Task WebServer_ConnectionProfiled(object Sender, ProfilingEventArgs e)
		{
			try
			{
				Profiler Profiler = e.Profiler;
				DateTime Now = DateTime.UtcNow;
				StringBuilder sb = new StringBuilder();

				sb.Append("Profiling ");
				sb.Append(Now.Year.ToString("D4"));
				sb.Append('-');
				sb.Append(Now.Month.ToString("D2"));
				sb.Append('-');
				sb.Append(Now.Day.ToString("D2"));
				sb.Append('T');
				sb.Append(Now.Hour.ToString("D2"));
				sb.Append('_');
				sb.Append(Now.Minute.ToString("D2"));
				sb.Append('_');
				sb.Append(Now.Second.ToString("D2"));
				sb.Append('_');
				sb.Append(Now.Millisecond.ToString("D3"));
				sb.Append(".uml");

				string Folder = Path.Combine(appDataFolder, "HTTP");

				if (!httpProfilingFolderChecked)
				{
					if (!Directory.Exists(Folder))
						Directory.CreateDirectory(Folder);

					httpProfilingFolderChecked = true;
				}

				int NrNodes = 0;
				string BaseFileName = sb.ToString();
				string FileName = Path.Combine(Folder, BaseFileName);
				string Uml = Profiler.ExportPlantUml(TimeUnit.Seconds);
				string Uml2 = e.FlowControl?.ExportPlantUml(out NrNodes);

				await Files.WriteAllTextAsync(FileName, Uml);

				if (NrNodes > 0)
				{
					FileName = Path.Combine(Folder, BaseFileName.Replace("Profiling ", "States "));
					await Files.WriteAllTextAsync(FileName, Uml2);
				}

				StringBuilder Markdown = new StringBuilder();

				Markdown.AppendLine("```uml");
				Markdown.AppendLine(Uml.TrimEnd());
				Markdown.AppendLine("```");

				await SendNotification(Markdown.ToString());

				if (NrNodes > 0)
				{
					Markdown.Clear();
					Markdown.AppendLine("```uml");
					Markdown.AppendLine(Uml.TrimEnd());
					Markdown.AppendLine("```");

					await SendNotification(Markdown.ToString());
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				httpProfilingFolderChecked = false;
			}
		}

		private static bool httpProfilingFolderChecked = false;

		#endregion

		#region Local, Temporary, and short URLs

		/// <summary>
		/// Shortens a URL temporarily. Shortened URLs are available at most for 24 hours
		/// (if used) and 1h if not used, or until the next server restart, or until it
		/// is used once if <paramref name="OneTimeUse"/> is true.
		/// </summary>
		/// <param name="Url">URL</param>
		/// <param name="OneTimeUse">If the shortened URL can be used only once.</param>
		/// <returns>Shortened URL</returns>
		public static string GetShortUrl(string Url, bool OneTimeUse)
		{
			return UrlShortener.GetShortUrl(Url, OneTimeUse);
		}

		/// <summary>
		/// Tries to get a file name for a resource, if local.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <param name="Host">Optional host, if available.</param>
		/// <param name="FileName">File name, if resource identified as a local resource.</param>
		/// <returns>If successful in identifying a local file name for the resource.</returns>
		public static bool TryGetLocalResourceFileName(string Resource, string Host, out string FileName)
		{
			if (!Uri.TryCreate(Resource, UriKind.RelativeOrAbsolute, out Uri ParsedResource))
			{
				FileName = null;
				return false;
			}

			if (ParsedResource.IsAbsoluteUri)
			{
				if (!IsDomain(ParsedResource.Host, true))
				{
					FileName = null;
					return false;
				}

				Resource = ParsedResource.LocalPath;
			}

			if (!string.IsNullOrEmpty(Host) &&
				HttpServer.TryGetFileName("/" + Host + Resource, out FileName))
			{
				return true;
			}

			return HttpServer.TryGetFileName(Resource, out FileName);
		}

		#endregion

		#region Nonce values

		/// <summary>
		/// Checks if a Nonce value has been used.
		/// </summary>
		/// <param name="Nonce">Nonce value.</param>
		/// <returns>If Nonce value has been used.</returns>
		public static Task<bool> HasNonceBeenUsed(string Nonce)
		{
			return nonceValues?.ContainsKeyAsync(Nonce) ?? Task.FromResult(false);
		}

		/// <summary>
		/// Registers a nonce value.
		/// </summary>
		/// <param name="Nonce">Nonce value.</param>
		public static Task RegisterNonceValue(string Nonce)
		{
			return nonceValues?.AddAsync(Nonce, true) ?? Task.CompletedTask;
		}

		#endregion

	}
}
