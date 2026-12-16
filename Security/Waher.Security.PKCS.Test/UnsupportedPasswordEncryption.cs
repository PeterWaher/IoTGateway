using Waher.Security.PKCS.Passwords;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Password-based encryption algorithm defined outside of the library, that is not
	/// supported by the operating system. Used to test that such algorithms are not selected,
	/// even if their Object Identifiers match.
	/// </summary>
	public class UnsupportedPasswordEncryption : PbeWithShaAnd3KeyTripleDesCbc
	{
		public const string UnsupportedOid = "2.999.2";

		public UnsupportedPasswordEncryption()
			: this(string.Empty, PfxEncoder.DefaultIterations)
		{
		}

		public UnsupportedPasswordEncryption(string Password, int Iterations)
			: base(Password, Iterations)
		{
		}

		public override string AlgorithmOID => UnsupportedOid;

		public override bool SupportedByOS => false;

		public override IPasswordEncryption Create(string Password, int Iterations)
		{
			return new UnsupportedPasswordEncryption(Password, Iterations);
		}
	}
}
