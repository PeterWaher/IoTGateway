using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;
using Waher.Networking.XMPP.Events;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Security;
using Waher.Security.E2EE;

[assembly: TestDataSourceDiscovery(TestDataSourceDiscoveryOption.DuringDiscovery)]

namespace Waher.Networking.XMPP.Test
{
	public enum AsymmetricCipher
	{
		BrainpoolP160,
		BrainpoolP192,
		BrainpoolP224,
		BrainpoolP256,
		BrainpoolP320,
		BrainpoolP384,
		BrainpoolP512,
		NistP192,
		NistP224,
		NistP256,
		NistP384,
		NistP521,
		Edwards25519,
		Edwards448,
		Curve25519,
		Curve448,
		Rsa,
		ModuleLattice128,
		ModuleLattice192,
		ModuleLattice256,
		Ephemeral
	}

	public enum SymmetricCipher
	{
		Aes256,
		ChaCha20,
		AeadChaCha20Poly1305
	}

	[TestClass]
	public class XmppE2eTests : E2eTests.E2eTests
	{
		private static FilesProvider provider;
		private static string dataFolder;

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			dataFolder = Path.Combine("Data", "XmppE2eTests");

			provider = await FilesProvider.CreateAsync(dataFolder, "Default", 8192, 1000, 8192, Encoding.UTF8, 10000, false);
			Database.Register(provider, false);

			SetupSnifferAndLog();
		}

		[ClassCleanup]
		public static async Task ClassCleanup()
		{
			await DisposeSnifferAndLog();

			if (provider is not null)
			{
				Database.Register(new NullDatabaseProvider(), false);
				await provider.DisposeAsync();
				provider = null;
			}

			if (!string.IsNullOrEmpty(dataFolder) && Directory.Exists(dataFolder))
				Directory.Delete(dataFolder, true);
		}

		public override async Task DisposeClients()
		{
			await base.DisposeClients();
			
			this.endpointSecurity1?.Dispose();
			this.endpointSecurity2?.Dispose();
		}

		[TestMethod]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		public async Task Test_01_Message_AES(AsymmetricCipher AsymmetricCipherType, 
			int SecurityStrength, SymmetricCipher SymmetricCipherType, bool P2p)
		{
			this.PrepareEndpoints(AsymmetricCipherType, SecurityStrength, SymmetricCipherType);

			try
			{
				await this.ConnectClients(SecurityStrength, P2p);
				
				ManualResetEvent Done = new(false);
				ManualResetEvent Error = new(false);

				this.client2.OnNormalMessage += (Sender, e) =>
				{
					if (e.UsesE2eEncryption && e.Body == "Test message" && e.Subject == "Subject" && e.Id == "1")
						Done.Set();
					else
						Error.Set();

					return Task.CompletedTask;
				};

				await this.endpointSecurity1.SendMessage(this.client1, E2ETransmission.AssertE2E,
					QoSLevel.Unacknowledged, MessageType.Normal, "1", this.client2.FullJID,
					"<test/>", "Test message", "Subject", "en", string.Empty, string.Empty,
					null, null);

				Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 5000));
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		[TestMethod]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		public Task Test_02_IQ_Get(AsymmetricCipher AsymmetricCipherType, 
			int SecurityStrength, SymmetricCipher SymmetricCipherType, bool P2p)
		{
			this.PrepareEndpoints(AsymmetricCipherType, SecurityStrength, SymmetricCipherType);

			return this.Test_IQ_Get("Hello", "Hello", true, SecurityStrength, P2p);
		}

		private async Task Test_IQ_Get(string Send, string Check, bool ExpectOk, int SecurityStrength, bool P2p)
		{
			try
			{
				await this.ConnectClients(SecurityStrength, P2p);
				
				ManualResetEvent Done = new(false);
				ManualResetEvent Error = new(false);

				this.client2.RegisterIqGetHandler("test", "testns", async (Sender, e) =>
				{
					if (e.UsesE2eEncryption &&
						e.E2eEncryption is not null &&
						!string.IsNullOrEmpty(e.E2eReference) &&
						e.E2eSymmetricCipher is not null &&
						e.Query.InnerText == Check)
					{
						await e.IqResult("<test xmlns='testns'>World</test>");
					}
					else
						await e.IqError(new StanzaErrors.BadRequestException("Bad request", e.IQ));
				}, true);

				await this.endpointSecurity1.SendIqGet(this.client1, E2ETransmission.AssertE2E,
					this.client2.FullJID, "<test xmlns='testns'>" + Send + "</test>", (Sender, e) =>
					{
						if (e.UsesE2eEncryption &&
							e.E2eEncryption is not null &&
							!string.IsNullOrEmpty(e.E2eReference) &&
							e.E2eSymmetricCipher is not null &&
							e.Ok == ExpectOk &&
							(!ExpectOk || e.FirstElement is not null &&
							e.FirstElement.LocalName == "test" &&
							e.FirstElement.NamespaceURI == "testns" &&
							e.FirstElement.InnerText == "World"))
						{
							Done.Set();
						}
						else
							Error.Set();

						return Task.CompletedTask;
					}, null);

				Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 5000));
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		[TestMethod]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		public async Task Test_03_IQ_Set(AsymmetricCipher AsymmetricCipherType, 
			int SecurityStrength, SymmetricCipher SymmetricCipherType, bool P2p)
		{
			this.PrepareEndpoints(AsymmetricCipherType, SecurityStrength, SymmetricCipherType);

			try
			{
				await this.ConnectClients(SecurityStrength, P2p);
				
				ManualResetEvent Done = new(false);
				ManualResetEvent Error = new(false);

				this.client2.RegisterIqSetHandler("test", "testns", async (Sender, e) =>
				{
					if (e.UsesE2eEncryption &&
						e.E2eEncryption is not null &&
						!string.IsNullOrEmpty(e.E2eReference) &&
						e.E2eSymmetricCipher is not null &&
						e.Query.InnerText == "Hello")
					{
						await e.IqResult("<test xmlns='testns'>World</test>");
					}
					else
						await e.IqError(new StanzaErrors.BadRequestException("Bad request", e.IQ));
				}, true);

				await this.endpointSecurity1.SendIqSet(this.client1, E2ETransmission.AssertE2E,
					this.client2.FullJID, "<test xmlns='testns'>Hello</test>", (Sender, e) =>
					{
						if (e.E2eEncryption is not null &&
							!string.IsNullOrEmpty(e.E2eReference) &&
							e.E2eSymmetricCipher is not null &&
							e.Ok &&
							e.FirstElement is not null &&
							e.FirstElement.LocalName == "test" &&
							e.FirstElement.NamespaceURI == "testns" &&
							e.FirstElement.InnerText == "World")
						{
							Done.Set();
						}
						else
							Error.Set();

						return Task.CompletedTask;
					}, null);

				Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 5000));
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		[TestMethod]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, false)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, false)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20, true)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305, true)]
		public Task Test_04_IQ_Error(AsymmetricCipher AsymmetricCipherType, 
			int SecurityStrength, SymmetricCipher SymmetricCipherType, bool P2p)
		{
			this.PrepareEndpoints(AsymmetricCipherType, SecurityStrength, SymmetricCipherType);

			return this.Test_IQ_Get("Hello", "Bye", false, SecurityStrength, P2p);
		}

		[TestMethod]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		public void Test_05_Binary(AsymmetricCipher AsymmetricCipherType, 
			int SecurityStrength, SymmetricCipher SymmetricCipherType)
		{
			this.PrepareEndpoints(AsymmetricCipherType, SecurityStrength, SymmetricCipherType);

			byte[] Data = new byte[1024];
			using (RandomNumberGenerator Rnd = RandomNumberGenerator.Create())
			{
				Rnd.GetBytes(Data);
			}

			foreach ((IE2eEndpoint Endpoint1, IE2eEndpoint Endpoint2, IE2eSymmetricCipher Cipher) in
				this.GetEndpointPairs(SecurityStrength, SymmetricCipherType))
			{
				byte[] Encrypted = Cipher.Encrypt(
					"ID", "Type", "From", "To", 1, Data, Endpoint1, Endpoint2);
				byte[] Decrypted = Cipher.Decrypt(
					"ID", "Type", "From", "To", Encrypted, Endpoint1, Endpoint2);

				Assert.IsNotNull(Decrypted, "Decryption failed: " + Endpoint1.LocalName);

				int i, c = Data.Length;
				Assert.HasCount(c, Decrypted, "Length mismatch: " + Endpoint1.LocalName);

				for (i = 0; i < c; i++)
					Assert.AreEqual(Data[i], Decrypted[i], "Encryption/Decryption failed: " + Endpoint1.LocalName);
			}
		}

		[TestMethod]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP160, 80, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP192, 96, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP224, 112, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP256, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP320, 160, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP384, 192, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.BrainpoolP512, 256, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP192, 96, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP224, 112, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP256, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP384, 192, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.NistP521, 256, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Edwards25519, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Edwards448, 224, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Curve25519, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Curve448, 224, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Rsa, 96, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Rsa, 112, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Rsa, 140, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.ModuleLattice128, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.ModuleLattice192, 192, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.ModuleLattice256, 256, SymmetricCipher.AeadChaCha20Poly1305)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.ChaCha20)]
		[DataRow(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.AeadChaCha20Poly1305)]
		public async Task Test_06_Stream_AES(AsymmetricCipher AsymmetricCipherType, 
			int SecurityStrength, SymmetricCipher SymmetricCipherType)
		{
			this.PrepareEndpoints(AsymmetricCipherType, SecurityStrength, SymmetricCipherType);

			MemoryStream Data = new();
			byte[] Temp = new byte[1024];
			byte[] Temp2 = new byte[1024];
			int i;

			using (RandomNumberGenerator Rnd = RandomNumberGenerator.Create())
			{
				for (i = 0; i < 1024; i++)
				{
					Rnd.GetBytes(Temp);
					Data.Write(Temp, 0, Temp.Length);
				}
			}

			foreach ((IE2eEndpoint Endpoint1, IE2eEndpoint Endpoint2, IE2eSymmetricCipher Cipher) in
				this.GetEndpointPairs(SecurityStrength, SymmetricCipherType))
			{
				MemoryStream Encrypted = new();

				Data.Position = 0;
				await Cipher.Encrypt(
					"ID", "Type", "From", "To", 1, Data, Encrypted, Endpoint1, Endpoint2);

				Encrypted.Position = 0;
				Stream Decrypted = await Cipher.Decrypt(
					"ID", "Type", "From", "To", Encrypted, Endpoint1, Endpoint2);

				Assert.IsNotNull(Decrypted, "Decryption failed: " + Endpoint1.LocalName);

				long c = Data.Length;
				Assert.AreEqual(c, Decrypted.Length, "Length mismatch: " + Endpoint1.LocalName);

				Decrypted.Position = 0;
				Data.Position = 0;

				while (true)
				{
					i = await Data.ReadAsync(Temp, 0, Temp.Length, CancellationToken.None);
					Assert.AreEqual(i, await Decrypted.ReadAsync(Temp2, 0, Temp2.Length,
						CancellationToken.None));

					if (i <= 0)
						break;

					while (i > 0)
					{
						i--;
						Assert.AreEqual(Temp[i], Temp2[i], "Encryption/Decryption failed: " + Endpoint1.LocalName);
					}
				}
			}
		}

		/// <summary>
		/// The recipient cannot read the request, as it does not have the keys of the sender, or has
		/// new keys itself. Keys are exchanged, and the request is sent again. It is executed once.
		/// </summary>
		[TestMethod]
		[DataRow(false, false, false)]
		[DataRow(false, true, false)]
		[DataRow(true, false, false)]
		[DataRow(true, true, false)]
		[DataRow(false, false, true)]
		[DataRow(true, true, true)]
		public async Task Test_07_IQ_RequestNotReadable(bool NewKeys, bool Set, bool P2p)
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, P2p);

				if (NewKeys)
				{
					this.endpointSecurity2.GenerateNewKey();
					this.endpointSecurity2.GenerateNewKey();	// Twice, as the previous keys can still be used.
				}
				else
					Assert.IsTrue(this.endpointSecurity2.RemovePeerPkiInfo(this.client1.FullJID));

				int NrExecuted = 0;
				IqResultEventArgs Response = await this.SendRequest(Set, (Sender, e) =>
				{
					NrExecuted++;
					return e.IqResult("<test xmlns='testns'>World</test>");
				});

				Assert.IsTrue(Response.Ok, Response.ErrorText);
				Assert.IsTrue(Response.UsesE2eEncryption);
				Assert.AreEqual("World", Response.FirstElement?.InnerText);
				Assert.AreEqual(1, NrExecuted);
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// The sender is informed, if the response cannot be read. The request is not sent again, as
		/// it has been executed.
		/// </summary>
		[TestMethod]
		public async Task Test_08_IQ_ResponseNotReadable()
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, false);

				int NrExecuted = 0;
				IqResultEventArgs Response = await this.SendRequest(false, (Sender, e) =>
				{
					NrExecuted++;
					this.endpointSecurity2.GenerateNewKey();
					this.endpointSecurity2.GenerateNewKey();
					return e.IqResult("<test xmlns='testns'>World</test>");
				});

				Assert.IsFalse(Response.Ok);
				Assert.IsInstanceOfType<StanzaErrors.UndefinedConditionException>(Response.StanzaError);
				Assert.AreEqual(1, NrExecuted);
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// The sender is informed, if a request or a message cannot be sent, as the recipient does not
		/// return any keys.
		/// </summary>
		[TestMethod]
		public async Task Test_09_NoKeys()
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, false);

				this.endpointSecurity2.Dispose();
				this.endpointSecurity1.RemovePeerPkiInfo(this.client2.FullJID);

				foreach (string Namespace in E2eEndpoint.NamespacesIoTHarmonizationE2E)
				{
					this.client2.RegisterIqSetHandler("synchE2e", Namespace, (Sender, e) =>
						e.IqResult("<synchE2e xmlns='" + Namespace + "'/>"), false);
				}

				int NrExecuted = 0;
				IqResultEventArgs Response = await this.SendRequest(false, (Sender, e) =>
				{
					NrExecuted++;
					return e.IqResult("<test xmlns='testns'>World</test>");
				});

				Assert.IsFalse(Response.Ok);
				Assert.IsInstanceOfType<StanzaErrors.FeatureNotImplementedException>(Response.StanzaError);
				Assert.AreEqual(0, NrExecuted);

				TaskCompletionSource<bool> Sent = new(TaskCreationOptions.RunContinuationsAsynchronously);

				await this.endpointSecurity1.SendMessage(this.client1, E2ETransmission.AssertE2E,
					QoSLevel.Unacknowledged, MessageType.Normal, string.Empty, this.client2.FullJID,
					"<test xmlns='testns'>Hello</test>", string.Empty, string.Empty, string.Empty,
					string.Empty, string.Empty, (Sender, e) =>
					{
						Sent.TrySetResult(e.Ok);
						return Task.CompletedTask;
					}, null);

				Assert.IsFalse(await Sent.Task.WaitAsync(TimeSpan.FromSeconds(15)));
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// The recipient cannot read the message, as it does not have the keys of the sender, or has
		/// new keys itself. Keys are exchanged, and the message is sent again. It is received once.
		/// </summary>
		[TestMethod]
		[DataRow(QoSLevel.Unacknowledged, false, false)]
		[DataRow(QoSLevel.Unacknowledged, true, false)]
		[DataRow(QoSLevel.Acknowledged, false, false)]
		[DataRow(QoSLevel.Acknowledged, true, false)]
		[DataRow(QoSLevel.Assured, false, false)]
		[DataRow(QoSLevel.Assured, true, false)]
		[DataRow(QoSLevel.Unacknowledged, false, true)]
		[DataRow(QoSLevel.Acknowledged, true, true)]
		public async Task Test_10_Message_NotReadable(QoSLevel QoS, bool NewKeys, bool P2p)
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, P2p);

				if (NewKeys)
				{
					this.endpointSecurity2.GenerateNewKey();
					this.endpointSecurity2.GenerateNewKey();	// Twice, as the previous keys can still be used.
				}
				else
					Assert.IsTrue(this.endpointSecurity2.RemovePeerPkiInfo(this.client1.FullJID));

				(string Received, string NotDelivered, int NrSent) = await this.SendMessages(QoS, 1);

				Assert.AreEqual("1 ", Received);
				Assert.AreEqual(string.Empty, NotDelivered);
				Assert.AreEqual(2, NrSent);
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// Keys are exchanged, but the recipient still cannot read the message. It is not sent a third
		/// time, and the sender is informed.
		/// </summary>
		[TestMethod]
		[DataRow(QoSLevel.Unacknowledged)]
		[DataRow(QoSLevel.Acknowledged)]
		[DataRow(QoSLevel.Assured)]
		public async Task Test_11_Message_NeverReadable(QoSLevel QoS)
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, false);

				this.endpointSecurity2.PeerUpdated += (Sender, e) =>
				{
					this.endpointSecurity2.RemovePeerPkiInfo(e.FullJID);
					return Task.CompletedTask;
				};

				Assert.IsTrue(this.endpointSecurity2.RemovePeerPkiInfo(this.client1.FullJID));

				(string Received, string NotDelivered, int NrSent) = await this.SendMessages(QoS, 1);

				Assert.AreEqual(string.Empty, Received);
				Assert.AreEqual("1:ForbiddenException ", NotDelivered);
				Assert.AreEqual(2, NrSent);
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// Messages are received in the order they were sent, also if the recipient cannot read the
		/// first ones, and they have to be sent again.
		/// </summary>
		[TestMethod]
		[DataRow(QoSLevel.Unacknowledged)]
		[DataRow(QoSLevel.Acknowledged)]
		public async Task Test_12_Message_Order(QoSLevel QoS)
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, false);

				Assert.IsTrue(this.endpointSecurity2.RemovePeerPkiInfo(this.client1.FullJID));

				(string Received, string NotDelivered, int NrSent) = await this.SendMessages(QoS, 10);

				Assert.AreEqual("1 2 3 4 5 6 7 8 9 10 ", Received);
				Assert.AreEqual(string.Empty, NotDelivered);
				Assert.IsLessThanOrEqualTo(20, NrSent);
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// A recipient cannot make the sender repeat itself, by claiming that it cannot read messages.
		/// A message is sent again once. Other claims are processed as any other error.
		/// </summary>
		[TestMethod]
		public async Task Test_13_Message_FalseErrors()
		{
			this.PrepareEndpoints(AsymmetricCipher.Ephemeral, 128, SymmetricCipher.Aes256);

			try
			{
				await this.ConnectClients(128, false);

				int NrReceived = 0;
				int NrErrors = 0;
				int NrExchanges = 0;

				this.client2.OnNormalMessage += (Sender, e) =>
				{
					Interlocked.Increment(ref NrReceived);
					return Task.CompletedTask;
				};

				this.client1.OnErrorMessage += (Sender, e) =>
				{
					Interlocked.Increment(ref NrErrors);
					return Task.CompletedTask;
				};

				this.endpointSecurity2.PeerUpdated += (Sender, e) =>
				{
					Interlocked.Increment(ref NrExchanges);
					return Task.CompletedTask;
				};

				await this.SendMessage(QoSLevel.Unacknowledged, "1", null);
				await WaitFor(() => NrReceived == 1);

				foreach (string Id in new string[] { "1", "1", "1", "2", "2" })		// The second message has not been sent.
				{
					await this.client2.SendMessage(QoSLevel.Unacknowledged, MessageType.Error, Id, this.client1.FullJID,
						"<unreadable xmlns='" + E2eEndpoint.IoTHarmonizationE2ECurrent + "'/><error type='auth'>" +
						"<forbidden xmlns='urn:ietf:params:xml:ns:xmpp-stanzas'/></error>", string.Empty, string.Empty,
						string.Empty, string.Empty, string.Empty, null, null);
				}

				await WaitFor(() => NrReceived >= 2 && NrErrors >= 4);
				await Task.Delay(1000);

				Assert.AreEqual(2, NrReceived);
				Assert.AreEqual(4, NrErrors);
				Assert.AreEqual(1, NrExchanges);
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// Sends encrypted messages, and waits until the result of each one is known.
		/// </summary>
		/// <param name="QoS">Quality of Service.</param>
		/// <param name="Count">Number of messages to send.</param>
		/// <returns>Identities of messages received, messages that the sender has been informed have not been
		/// delivered, and number of times messages were sent.</returns>
		private async Task<(string, string, int)> SendMessages(QoSLevel QoS, int Count)
		{
			List<string> Received = [];
			List<string> NotDelivered = [];
			InMemorySniffer Sniffer = new("Messages");

			Sniffer.DisableMask();      // Encrypted contents can contain any word.
			this.client1.Add(Sniffer);

			this.client2.OnNormalMessage += (Sender, e) =>
			{
				lock (Received)
				{
					Received.Add(e.Id + (e.UsesE2eEncryption ? " " : ":Unencrypted "));
				}

				return Task.CompletedTask;
			};

			this.client1.OnErrorMessage += (Sender, e) =>
			{
				Add(e.Id, e.StanzaError);
				return Task.CompletedTask;
			};

			for (int i = 1; i <= Count; i++)
			{
				string Id = i.ToString();

				await this.SendMessage(QoS, Id, (Sender, e) =>
				{
					if (!e.Ok)
						Add(Id, (e as MessageDeliveryEventArgs)?.StanzaError);

					return Task.CompletedTask;
				});
			}

			void Add(string Id, XmppException Error)
			{
				lock (NotDelivered)
				{
					NotDelivered.Add(Id + ":" + Error?.GetType().Name + " ");
				}
			}

			await WaitFor(() => Received.Count + NotDelivered.Count >= Count);
			await Task.Delay(1000);		// Messages must not be sent again after this.

			int NrSent = 0;

			foreach (SnifferEvent Event in Sniffer.ToArray())
			{
				if (Event is SnifferTxText Tx && Regex.IsMatch(Tx.Text, "<message[^>]*><(aes|acp|cha) "))
					NrSent++;
			}

			this.client1.Remove(Sniffer);
			await Sniffer.DisposeAsync();

			return (string.Concat(Received), string.Concat(NotDelivered), NrSent);
		}

		private Task SendMessage(QoSLevel QoS, string Id, EventHandlerAsync<DeliveryEventArgs> Callback)
		{
			return this.endpointSecurity1.SendMessage(this.client1, E2ETransmission.AssertE2E, QoS,
				MessageType.Normal, Id, this.client2.FullJID, "<test xmlns='testns'>Hello</test>", "Hello",
				string.Empty, string.Empty, string.Empty, string.Empty, Callback, null);
		}

		private static async Task WaitFor(Func<bool> Condition)
		{
			DateTime Timeout = DateTime.Now.AddSeconds(15);

			while (!Condition() && DateTime.Now < Timeout)
				await Task.Delay(50);
		}

		private async Task<IqResultEventArgs> SendRequest(bool Set, EventHandlerAsync<IqEventArgs> Handler)
		{
			const string Xml = "<test xmlns='testns'>Hello</test>";
			TaskCompletionSource<IqResultEventArgs> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Task Callback(object Sender, IqResultEventArgs e)
			{
				Response.TrySetResult(e);
				return Task.CompletedTask;
			}

			// The client does not repeat the request by itself, if the response takes time.

			if (Set)
			{
				this.client2.RegisterIqSetHandler("test", "testns", Handler, true);
				await this.endpointSecurity1.SendIqSet(this.client1, E2ETransmission.AssertE2E,
					this.client2.FullJID, Xml, Callback, null, 10000, 0);
			}
			else
			{
				this.client2.RegisterIqGetHandler("test", "testns", Handler, true);
				await this.endpointSecurity1.SendIqGet(this.client1, E2ETransmission.AssertE2E,
					this.client2.FullJID, Xml, Callback, null, 10000, 0);
			}

			return await Response.Task.WaitAsync(TimeSpan.FromSeconds(15));
		}

	}
}
