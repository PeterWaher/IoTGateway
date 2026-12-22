using System.Security.Cryptography;
using Waher.Security.PQC.E2EE;

namespace Waher.Security.PQC.Test
{
	/// <summary>
	/// Tests the endpoints used for End-to-End encryption.
	/// </summary>
	[TestClass]
	public sealed class EndpointTests
	{
		/// <summary>
		/// An endpoint created from an exported private key exports the same private key, and
		/// can replace the original endpoint, also after the key has been exported again.
		/// </summary>
		[TestMethod]
		[DataRow(typeof(ModuleLattice128Endpoint))]
		[DataRow(typeof(ModuleLattice192Endpoint))]
		[DataRow(typeof(ModuleLattice256Endpoint))]
		public void Test_01_ExportPrivateKey(Type EndpointType)
		{
			using ModuleLatticeEndpoint Original = (ModuleLatticeEndpoint)Activator.CreateInstance(EndpointType)!;
			using ModuleLatticeEndpoint Remote = (ModuleLatticeEndpoint)Activator.CreateInstance(EndpointType)!;
			byte[] Data = RandomNumberGenerator.GetBytes(100);
			byte[] PrivateKey = Original.ExportPrivateKey();
			byte[] Copy = (byte[])PrivateKey.Clone();

			for (int i = 0; i < 2; i++)
			{
				using ModuleLatticeEndpoint Endpoint = (ModuleLatticeEndpoint)Original.CreatePrivate(PrivateKey);

				CollectionAssert.AreEqual(Copy, PrivateKey);
				Assert.AreEqual(Original.PublicKeyBase64, Endpoint.PublicKeyBase64);
				Assert.IsTrue(Original.Verify(Data, Endpoint.Sign(Data)));

				byte[] Secret = Remote.GetSharedSecretForEncryption(Original, Remote.DefaultSymmetricCipher, out byte[] CipherText);
				CollectionAssert.AreEqual(Secret, Endpoint.GetSharedSecretForDecryption(Remote, CipherText));

				PrivateKey = Endpoint.ExportPrivateKey();
				CollectionAssert.AreEqual(Copy, PrivateKey);
			}
		}

		/// <summary>
		/// Endpoints cannot be created from private keys whose ML-DSA seed has been replaced by
		/// zeros, as exported by version 1.3.0 and earlier, since anyone can calculate their
		/// signing keys. Seeds that only contain some zeros are accepted.
		/// </summary>
		[TestMethod]
		[DataRow(typeof(ModuleLattice128Endpoint))]
		[DataRow(typeof(ModuleLattice192Endpoint))]
		[DataRow(typeof(ModuleLattice256Endpoint))]
		public void Test_02_MissingSignatureSeed(Type EndpointType)
		{
			using ModuleLatticeEndpoint Template = (ModuleLatticeEndpoint)Activator.CreateInstance(EndpointType)!;
			byte[] PrivateKey = Template.ExportPrivateKey();

			Array.Clear(PrivateKey, 64, 32);
			Assert.Throws<ArgumentException>(() => Template.CreatePrivate(PrivateKey));

			foreach (int Index in new int[] { 64, 95 })
			{
				PrivateKey[Index] = 1;

				using IE2eEndpoint Endpoint = Template.CreatePrivate(PrivateKey);
				CollectionAssert.AreEqual(PrivateKey, ((ModuleLatticeEndpoint)Endpoint).ExportPrivateKey());

				PrivateKey[Index] = 0;
			}
		}
	}
}
