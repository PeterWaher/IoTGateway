using System.Security.Cryptography;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Signature algorithm defined outside of the library, identified by an Object Identifier
	/// in the arc for examples (2.999). Signs data using RSA with SHA-256. Used to test that
	/// other libraries can add support for more signature algorithms.
	/// </summary>
	public class ExampleSignatureAlgorithm : RsaSha256
	{
		public const string ExampleOid = "2.999.7";

		public ExampleSignatureAlgorithm()
			: base()
		{
		}

		public ExampleSignatureAlgorithm(RSA RSA)
			: base(RSA)
		{
		}

		public override string HashAlgorithmOID => ExampleOid;

		public override Rsa Create(RSA RSA)
		{
			return new ExampleSignatureAlgorithm(RSA);
		}

		/// <summary>
		/// The example is only selected by its Object Identifier, not for RSA keys in general.
		/// </summary>
		public override Grade Supports(AsymmetricAlgorithm Key)
		{
			return Grade.NotAtAll;
		}
	}
}
