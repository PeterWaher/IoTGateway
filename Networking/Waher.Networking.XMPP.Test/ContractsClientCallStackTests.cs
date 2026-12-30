using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.XMPP.Contracts;
using Waher.Networking.XMPP.StanzaErrors;
using Waher.Persistence;
using Waher.Persistence.Attributes;
using Waher.Persistence.Files;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;
using Waher.Runtime.Inventory;
using Waher.Security;
using CallStack = Waher.Security.CallStack;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Private keys of legal identities are only available to approved callers. A caller can only be seen on the stack until its first asynchronous
	/// call that has to wait. Approved callers must be able to sign anyway, the database must be able to save identities, and nobody else must get
	/// access.
	/// </summary>
	[TestClass]
	public class ContractsClientCallStackTests
	{
		private const string Account = "signer@example.org";
		private const string Component = "legal.example.org";
		private const string LegalId = "1@legal.example.org";
		private const string RemoteComponent = "legal.example.net";
		private const string RemoteLegalId = "2@legal.example.net";
		private const string Identities = "LegalIdentityStates";
		private const string KeyReaders = "KeyReaders";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(30);
		private static readonly byte[] data = Encoding.UTF8.GetBytes("Text to sign");

		private FilesProvider provider;
		private NestingTests.TestTransport transport;
		private XmppClient client;
		private ContractsClient contractsClient;
		private LegalIdentityState identity;
		private string dataFolder;
		private bool refuseNextPetition;
		private int nrPetitions;

		[TestInitialize]
		public async Task TestInitialize()
		{
			this.dataFolder = Path.Combine("Data", "ContractsClientCallStackTests");
			this.DeleteDatabase();     // If an earlier test was interrupted.

			this.provider = await FilesProvider.CreateAsync(this.dataFolder, "Default", 8192, 1000, 8192, Encoding.UTF8, 10000, false);
			Database.Register(this.provider, false);

			this.transport = new NestingTests.TestTransport();

			this.client = new XmppClient(this.transport, XmppState.Connected,
				"<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>", "</stream:stream>", Account,
				typeof(ContractsClientCallStackTests).Assembly);

			this.refuseNextPetition = false;
			this.nrPetitions = 0;

			this.transport.OnTextSent += (_, Text) =>
			{
				Match Id = Regex.Match(Text, "^<iq [^>]*id='([^']*)'");
				Match To = Regex.Match(Text, "^<iq [^>]*to='([^']*)'");

				if (Id.Success)
				{
					string Attributes = "' id='" + Id.Groups[1].Value + "' from='" + To.Groups[1].Value + "'";
					string Response = "<iq type='result" + Attributes + "/>";

					if (Text.Contains("<petitionSignature "))
					{
						this.nrPetitions++;

						if (this.refuseNextPetition)
						{
							this.refuseNextPetition = false;
							Response = "<iq type='error" + Attributes + "><error type='cancel'>" +
								"<remote-server-not-found xmlns='urn:ietf:params:xml:ns:xmpp-stanzas'/></error></iq>";
						}
					}

					Task.Run(() => this.transport.Receive(Response));
				}

				return Task.FromResult(true);
			};

			this.contractsClient = new ContractsClient(this.client, Component);
			Assert.IsTrue(await this.contractsClient.LoadKeys(true));

			using IE2eEndpoint Endpoint = await this.CreateIdentity();

			ResetAllowedSources();
			this.contractsClient.SetAllowedSources([new CallStack.ApproveType(typeof(Approved))]);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			ResetAllowedSources();

			this.contractsClient.Dispose();
			await this.client.DisposeAsync();

			Types.UnregisterSingleton(this.identity, LegalId);

			Database.Register(new NullDatabaseProvider(), false);
			await this.provider.DisposeAsync();

			this.DeleteDatabase();
		}

		/// <summary>
		/// Approved code can sign, export and import keys, even if the database has to be waited for.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_01_ApprovedCallerWaiting()
		{
			byte[] Signature = null;
			string Xml = null;
			bool Imported = false;

			await this.WhileLocked(Identities, async () => Signature = await Approved.Sign(this.contractsClient));

			using IE2eEndpoint Endpoint = CreatePublicEndpoint(this.identity);
			Assert.IsTrue(Endpoint.Verify(data, Signature));

			await this.WhileLocked(Identities, async () => Xml = await Approved.Export(this.contractsClient));
			Assert.Contains(" privateKey=\"", Xml);

			await this.WhileLocked(Identities, async () => Imported = await Approved.Import(this.contractsClient, Xml));
			Assert.IsTrue(Imported);
		}

		/// <summary>
		/// The database can read the key when saving an identity, even if it has to wait for others.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_02_SavingWhileWaiting()
		{
			this.identity.State = IdentityState.Obsoleted;
			await this.WhileLocked(Identities, () => Database.Update(this.identity));

			LegalIdentityState Saved = await Database.FindFirstIgnoreRest<LegalIdentityState>(new FilterFieldEqualTo("LegalId", LegalId));

			Assert.AreEqual(IdentityState.Obsoleted, Saved.State);
			Assert.IsTrue(Saved.HasPrivateKey);

			LegalIdentityState New = new("3@legal.example.org")
			{
				BareJid = Account,
				PrivateKey = [1, 2, 3],
				Timestamp = DateTime.UtcNow
			};

			await this.WhileLocked(Identities, () => Database.Insert(New));
			Assert.IsFalse(string.IsNullOrEmpty(New.ObjectId));
		}

		/// <summary>
		/// Others do not get access.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_03_Others()
		{
			await AssertRefused(() => Task.FromResult(this.identity.PrivateKey));
			await AssertRefused(() => { this.identity.PrivateKey = [1, 2, 3]; return Task.CompletedTask; });
			await AssertRefused(() => this.contractsClient.SignAsync(data, SignWith.LatestApprovedId));
			await AssertRefused(() => this.contractsClient.ExportKeys());
			await AssertRefused(() => this.contractsClient.ImportKeys("<LegalId/>"));
		}

		/// <summary>
		/// The methods of the database that save objects also call others, when they are done. These must not get access.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_04_CalledByDatabase()
		{
			await this.AssertRefusedWhenSaved(() => Task.FromResult(this.identity.PrivateKey));
			await this.AssertRefusedWhenSaved(() => this.contractsClient.SignAsync(data, SignWith.LatestApprovedId));
		}

		/// <summary>
		/// The database reads properties and lists of others, when it saves their objects. These must not get access.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_05_SavingObjectsOfOthers()
		{
			KeyReader Obj = new();
			await Database.Insert(Obj);

			Obj.SetIdentity(this.identity);
			await AssertRefused(() => this.WhileLocked(KeyReaders, () => Database.Update(Obj)));

			// The list calls the property directly when it is saved. No method of the test is then on the stack.

			Func<LegalIdentityState, byte[]> GetKey = typeof(LegalIdentityState).GetProperty(nameof(LegalIdentityState.PrivateKey)).
				GetMethod.CreateDelegate<Func<LegalIdentityState, byte[]>>();
			bool ReadKey = false;

			GenericObject Obj2 = new(KeyReaders, string.Empty, Guid.Empty, new LegalIdentityState[] { this.identity }.
				Where(_ => ReadKey).Select(GetKey).Select(Key => new KeyValuePair<string, object>("Key", Key)));

			await Database.Insert(Obj2);

			ReadKey = true;
			await AssertRefused(() => this.WhileLocked(KeyReaders, () => Database.Update(Obj2)));
		}

		/// <summary>
		/// A petition that could not be sent, can be sent again. A petition that has been sent, is not sent twice.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_06_PetitionAgain()
		{
			this.refuseNextPetition = true;

			await Assert.ThrowsAsync<RemoteServerNotFoundException>(() => Approved.Petition(this.contractsClient, "P").WaitAsync(timeout));
			Assert.AreEqual(1, this.nrPetitions);

			await Approved.Petition(this.contractsClient, "P").WaitAsync(timeout);
			Assert.AreEqual(2, this.nrPetitions);

			await Approved.Petition(this.contractsClient, "P").WaitAsync(timeout);
			Assert.AreEqual(2, this.nrPetitions);
		}

		/// <summary>
		/// A petition that failed may have been received anyway, for instance if there was no answer in time. The response to it is accepted.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_CallStack_Test_07_ResponseAfterFailure()
		{
			TaskCompletionSource<string> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.contractsClient.PetitionedSignatureResponseReceived += (_, e) =>
			{
				Response.TrySetResult(e.PetitionId);
				return Task.CompletedTask;
			};

			this.refuseNextPetition = true;
			await Assert.ThrowsAsync<RemoteServerNotFoundException>(() => Approved.Petition(this.contractsClient, "P").WaitAsync(timeout));

			await this.transport.Receive("<message from='" + RemoteComponent + "' to='" + Account + "'><petitionSignatureResponseMsg xmlns='" +
				ContractsClient.NamespaceLegalIdentitiesCurrent + "' pid='P' response='false' clientEp=''/></message>");

			Assert.AreEqual("P", await Response.Task.WaitAsync(timeout));
		}

		/// <summary>
		/// Code that is approved.
		/// </summary>
		private static class Approved
		{
			public static async Task<byte[]> Sign(ContractsClient Client)
			{
				return await Client.SignAsync(data, SignWith.LatestApprovedId);
			}

			public static async Task<string> Export(ContractsClient Client)
			{
				return await Client.ExportKeys();
			}

			public static async Task<bool> Import(ContractsClient Client, string Xml)
			{
				return await Client.ImportKeys(Xml);
			}

			public static async Task Petition(ContractsClient Client, string PetitionId)
			{
				await Client.PetitionSignatureAsync(RemoteLegalId, data, PetitionId, "Purpose");
			}
		}

		/// <summary>
		/// Object with a property that reads the key of an identity.
		/// </summary>
		[CollectionName(KeyReaders)]
		[TypeName(TypeNameSerialization.None)]
		public class KeyReader
		{
			private LegalIdentityState identity = null;

			[ObjectId]
			public string ObjectId { get; set; }

			public byte[] Key
			{
				get => this.identity?.PrivateKey;
				set { }
			}

			public void SetIdentity(LegalIdentityState Identity)
			{
				this.identity = Identity;
			}
		}

		/// <summary>
		/// Lets the thread pool continue all code that has waited, separately. Callers waiting for the code are then never available on the stack.
		/// Otherwise, this only occurs if a response is available before the caller has started waiting for it, for instance the first time, when
		/// the code to wait has to be compiled.
		/// </summary>
		private class ThreadPoolContext : SynchronizationContext
		{
			// Method is called when a thread is about to continue the code.

			private static readonly AsyncLocal<bool> active = new(e =>
			{
				if (e.CurrentValue)
					SetSynchronizationContext(new ThreadPoolContext());
			});

			public static void Start()
			{
				active.Value = true;
			}

			public override void Post(SendOrPostCallback Callback, object State)
			{
				ThreadPool.UnsafeQueueUserWorkItem(new WaitCallback(Callback), State);     // Without methods of the test on the stack.
			}
		}

		private static Task RunInThreadPool(Func<Task> Operation)
		{
			return Task.Run(async () =>
			{
				ThreadPoolContext.Start();
				await Task.Yield();     // Continues without a task on the stack.
				await Operation();
			}).WaitAsync(timeout);
		}

		private async Task WhileLocked(string CollectionName, Func<Task> Operation)
		{
			ObjectBTreeFile File = await this.provider.GetFile(CollectionName);
			TaskCompletionSource<bool> Waiting = new(TaskCreationOptions.RunContinuationsAsynchronously);
			Task Result;

			await File.BeginWrite();
			try
			{
				Result = RunInThreadPool(() =>
				{
					Task Result = Operation();
					Waiting.TrySetResult(!Result.IsCompleted);
					return Result;
				});

				Assert.IsTrue(await Waiting.Task.WaitAsync(timeout));
			}
			finally
			{
				await File.EndWrite();
			}

			await Result;
		}

		private static async Task AssertRefused(Func<Task> Operation)
		{
			await Assert.ThrowsAsync<CallStack.UnauthorizedCallstackException>(() => Task.Run(Operation).WaitAsync(timeout));
		}

		private async Task AssertRefusedWhenSaved(Func<Task> Operation)
		{
			TaskCompletionSource<Exception> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);
			KeyReader Obj = new();

			await Database.Insert(Obj);

			await RunInThreadPool(() => this.provider.UpdateLazy(Obj, async _ =>
			{
				try
				{
					await Operation();
					Result.TrySetResult(null);
				}
				catch (Exception ex)
				{
					Result.TrySetResult(ex);
				}
			}));

			Assert.IsInstanceOfType<CallStack.UnauthorizedCallstackException>(await Result.Task.WaitAsync(timeout));
		}

		private async Task<IE2eEndpoint> CreateIdentity()
		{
			Assert.IsTrue(Security.E2EE.E2eEndpoint.TryCreateEndpoint("ed448", Security.E2EE.E2eEndpoint.IoTHarmonizationE2ECurrent,
				out IE2eEndpoint Endpoint));

			this.identity = new LegalIdentityState(LegalId)
			{
				BareJid = Account,
				PublicKey = (byte[])Endpoint.PublicKey.Clone(),
				KeyName = Endpoint.LocalName,
				KeyNamespace = Endpoint.Namespace,
				PrivateKey = GetPrivateKey(Endpoint),
				State = IdentityState.Approved,
				Timestamp = DateTime.UtcNow
			};

			await Database.Insert(this.identity);

			return Endpoint;
		}

		private static byte[] GetPrivateKey(IE2eEndpoint Endpoint)
		{
			string Xml = ((Security.EllipticCurves.E2EE.EllipticCurveEndpoint)Endpoint).Curve.Export();
			return Convert.FromBase64String(Regex.Match(Xml, " d=[\"']([^\"']*)[\"']").Groups[1].Value);
		}

		private static IE2eEndpoint CreatePublicEndpoint(LegalIdentityState Identity)
		{
			Assert.IsTrue(Security.E2EE.E2eEndpoint.TryGetEndpoint(Identity.KeyName, Identity.KeyNamespace, out IE2eEndpoint Template));
			return Template.CreatePublic(Identity.PublicKey);
		}

		private static void ResetAllowedSources()
		{
			typeof(LegalIdentityState).GetField("approvedSources", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, null);
			typeof(ContractSharedSecretState).GetField("approvedSources", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, null);
		}

		private void DeleteDatabase()
		{
			if (Directory.Exists(this.dataFolder))
				Directory.Delete(this.dataFolder, true);
		}
	}
}
