using System;
using System.IO;
using System.Security.Cryptography;

namespace Waher.Security.ACME.Test
{
	/// <summary>
	/// Manages the account keys used by the unit tests.
	/// </summary>
	internal static class AccountKeys
	{
		/// <summary>
		/// Gets the account key used for an ACME server. The key is created the first time
		/// it is requested, and persisted in the local application data folder of the current
		/// user, so that the same account is used every time the tests are run.
		/// </summary>
		/// <param name="DirectoryEndpoint">HTTP endpoint for the ACME directory resource.</param>
		/// <returns>RSA key parameters.</returns>
		public static RSAParameters GetPersistedKey(string DirectoryEndpoint)
		{
			string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
				"Waher.Security.ACME.Test");
			string FileName = Path.Combine(Folder, new Uri(DirectoryEndpoint).Host + ".pem");

			if (File.Exists(FileName))
			{
				using RSA RSA = RSA.Create();
				RSA.ImportFromPem(File.ReadAllText(FileName));

				return RSA.ExportParameters(true);
			}
			else
			{
				using RSA RSA = RSA.Create(4096);

				Directory.CreateDirectory(Folder);
				File.WriteAllText(FileName, RSA.ExportPkcs8PrivateKeyPem());

				return RSA.ExportParameters(true);
			}
		}

		/// <summary>
		/// Creates a new account key, for accounts that are only used by one test.
		/// </summary>
		/// <returns>RSA key parameters.</returns>
		public static RSAParameters CreateKey()
		{
			using RSA RSA = RSA.Create(2048);
			return RSA.ExportParameters(true);
		}
	}
}
