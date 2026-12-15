using Waher.Security.PKCS.EncryptionSchemes;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Encryption scheme defined outside of the library, identified by an Object Identifier in
	/// the arc for examples (2.999). Encrypts data using AES-256 in CBC mode. Used to test that
	/// other libraries can add support for more encryption schemes.
	/// </summary>
	public class ExampleEncryptionScheme : AesCbc
	{
		public const string ExampleOid = "2.999.5";

		public ExampleEncryptionScheme()
			: base(32)
		{
		}

		public override string AlgorithmOID => ExampleOid;
	}
}
