using Waher.Security.PKCS.EncryptionSchemes;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Encryption scheme defined outside of the library, that is not supported by the
	/// operating system. Used to test that such schemes are not selected, even if their Object
	/// Identifiers match.
	/// </summary>
	public class UnsupportedEncryptionScheme : AesCbc
	{
		public const string UnsupportedOid = "2.999.6";

		public UnsupportedEncryptionScheme()
			: base(32)
		{
		}

		public override string AlgorithmOID => UnsupportedOid;

		public override bool SupportedByOS => false;
	}
}
