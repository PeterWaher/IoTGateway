using Waher.Security.PKCS.Passwords;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Password-based encryption algorithm defined outside of the library, identified by an
	/// Object Identifier in the arc for examples (2.999). Used to test that other libraries
	/// can add support for more algorithms.
	/// </summary>
	public class ExamplePasswordEncryption : PbeWithShaAnd3KeyTripleDesCbc
	{
		public const string ExampleOid = "2.999.1";

		public ExamplePasswordEncryption()
			: this(string.Empty, PfxEncoder.DefaultIterations)
		{
		}

		public ExamplePasswordEncryption(string Password, int Iterations)
			: base(Password, Iterations)
		{
		}

		public override string AlgorithmOID => ExampleOid;

		public override IPasswordEncryption Create(string Password, int Iterations)
		{
			return new ExamplePasswordEncryption(Password, Iterations);
		}
	}
}
