using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Hash algorithm defined outside of the library, identified by an Object Identifier in the
	/// arc for examples (2.999). Computes SHA-256 hash values. Used to test that other libraries
	/// can add support for more hash algorithms.
	/// </summary>
	public class ExampleHashAlgorithm : Sha256
	{
		public const string ExampleOid = "2.999.3";

		public override string AlgorithmOID => ExampleOid;
	}
}
