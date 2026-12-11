using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Networking.Sniffers;
using Waher.Networking.LWM2M;

namespace Waher.Networking.CoAP.Test
{
	[TestClass]
	public class CoapLwm2mReadTests : CoapLwm2mBootstrapBaseTests
	{
		private CoapEndpoint coapClient;
		private Lwm2mClient lwm2mClient;

		[TestInitialize]
		public async Task TestInitialize()
		{
			this.coapClient = new CoapEndpoint([CoapEndpoint.DefaultCoapPort],
				[CoapEndpoint.DefaultCoapsPort], null, null, false, false,
				new ConsoleOutSniffer(BinaryPresentationMethod.Hexadecimal, LineEnding.NewLine));

			this.lwm2mClient = await Lwm2mClient.Create(endpointName, this.coapClient,
				new Lwm2mSecurityObject(),
				new Lwm2mServerObject(),
				new Lwm2mAccessControlObject(),
				new Lwm2mDeviceObject("Waher Data AB", "Unit Test", Environment.MachineName,
					Environment.OSVersion.VersionString, "PC", Environment.OSVersion.Platform.ToString(),
					Environment.Version.ToString()));

			await this.lwm2mClient.LoadBootstrapInfo();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.lwm2mClient is not null)
			{
				await this.lwm2mClient.DisposeAsync();
				this.lwm2mClient = null;
			}

			if (this.coapClient is not null)
			{
				CoapResource[] Resources = this.coapClient.GetRegisteredResources();

				await this.coapClient.DisposeAsync();
				this.coapClient = null;

				Assert.HasCount(1, Resources, "There are resources still registered on the CoAP client.");
			}
		}

		[TestMethod]
		public async Task LWM2M_Read_Test_01_WaitForReboot()
		{
			ManualResetEvent Done = new(false);
			ManualResetEvent Error = new(false);
			ManualResetEvent Registered = new(false);

			this.lwm2mClient.OnRegistrationSuccessful += (Sender, e) =>
			{
				Registered.Set();
				return Task.CompletedTask;
			};
			this.lwm2mClient.OnRegistrationFailed += (Sender, e) =>
			{
				Error.Set();
				return Task.CompletedTask;
			};
			this.lwm2mClient.OnRebootRequest += (Sender, e) =>
			{
				Done.Set();
				return Task.CompletedTask;
			};

			await this.lwm2mClient.RequestBootstrap(new Lwm2mServerReference("leshan.eclipseprojects.io", 5783));

			Assert.AreEqual(0, WaitHandle.WaitAny([Registered, Error], 20000));

			// Requesting a reboot, by executing the Reboot resource (/3/0/4) of the client,
			// using the REST API of the Leshan server:

			using HttpClient Client = new();
			using StringContent Content = new(string.Empty);
			using HttpResponseMessage Response = await Client.PostAsync(
				"https://leshan.eclipseprojects.io/api/clients/" + endpointName + "/3/0/4", Content,
				this.TestContext.CancellationToken);

			string ResponseContent = await Response.Content.ReadAsStringAsync(
				this.TestContext.CancellationToken);

			Assert.IsTrue(Response.IsSuccessStatusCode, Response.StatusCode.ToString() + " " +
				Response.ReasonPhrase + ": " + ResponseContent);

			Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 10000));
		}

		public TestContext TestContext { get; set; }
	}
}
