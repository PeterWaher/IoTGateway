using System.Security.Cryptography;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;

namespace Waher.IoTGateway.Setup
{
	/// <summary>
	/// Contains the private key of the account at a Certificate Authority. Only used if the
	/// operating system does not have a key store for such keys, as is the case on Linux.
	/// </summary>
	[CollectionName("AcmeAccountKeys")]
	[TypeName(TypeNameSerialization.None)]
	[Index("DirectoryUrl")]
	public class AcmeAccountKey : IEncryptedProperties
	{
		private string objectId = null;
		private string directoryUrl = string.Empty;
		private byte[] key = null;

		/// <summary>
		/// Contains the private key of the account at a Certificate Authority. Only used if the
		/// operating system does not have a key store for such keys, as is the case on Linux.
		/// </summary>
		public AcmeAccountKey()
		{
		}

		/// <summary>
		/// Object ID.
		/// </summary>
		[ObjectId]
		public string ObjectId
		{
			get => this.objectId;
			set => this.objectId = value;
		}

		/// <summary>
		/// URL of the ACME directory of the Certificate Authority.
		/// </summary>
		public string DirectoryUrl
		{
			get => this.directoryUrl;
			set => this.directoryUrl = value;
		}

		/// <summary>
		/// Private key, as an RSA CSP key blob, encrypted when persisted.
		/// </summary>
		[DefaultValueNull]
		[Encrypted]
		public byte[] Key
		{
			get => this.key;
			set => this.key = value;
		}

		/// <summary>
		/// Array of properties that are encrypted.
		/// </summary>
		public string[] EncryptedProperties => new string[]
		{
			nameof(this.Key)
		};

		/// <summary>
		/// Gets the private key of the account at a Certificate Authority. If there is no key
		/// for the Certificate Authority, a new key is created and saved.
		/// </summary>
		/// <param name="DirectoryUrl">URL of the ACME directory of the Certificate Authority.</param>
		/// <returns>Private key.</returns>
		internal static async Task<RSAParameters> GetKey(string DirectoryUrl)
		{
			AcmeAccountKey Item = await Find(DirectoryUrl);

			if (Item?.key is null)
			{
				using RSACryptoServiceProvider NewKey = new RSACryptoServiceProvider(4096);
				RSAParameters Parameters = NewKey.ExportParameters(true);

				await SetKey(DirectoryUrl, Parameters);

				return Parameters;
			}

			using RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
			RSA.ImportCspBlob(Item.key);

			return RSA.ExportParameters(true);
		}

		/// <summary>
		/// Saves the private key of the account at a Certificate Authority.
		/// </summary>
		/// <param name="DirectoryUrl">URL of the ACME directory of the Certificate Authority.</param>
		/// <param name="Key">Private key.</param>
		internal static async Task SetKey(string DirectoryUrl, RSAParameters Key)
		{
			using RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
			RSA.ImportParameters(Key);

			AcmeAccountKey Item = await Find(DirectoryUrl);

			if (Item is null)
			{
				await Database.Insert(new AcmeAccountKey()
				{
					directoryUrl = DirectoryUrl,
					key = RSA.ExportCspBlob(true)
				});
			}
			else
			{
				Item.key = RSA.ExportCspBlob(true);
				await Database.Update(Item);
			}
		}

		private static Task<AcmeAccountKey> Find(string DirectoryUrl)
		{
			return Database.FindFirstIgnoreRest<AcmeAccountKey>(new FilterFieldEqualTo("DirectoryUrl", DirectoryUrl));
		}
	}
}
