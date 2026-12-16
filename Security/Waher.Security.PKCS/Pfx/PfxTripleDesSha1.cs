using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;

namespace Waher.Security.PKCS.Pfx
{
	/// <summary>
	/// Private keys and certificates are encrypted using pbeWithSHAAnd3-KeyTripleDES-CBC
	/// (RFC 7292, Appendix C). The integrity of the file is protected using HMAC-SHA1. Legacy
	/// algorithms, required by older versions of Windows.
	/// </summary>
	public class PfxTripleDesSha1 : PfxEncryption
	{
		/// <summary>
		/// Private keys and certificates are encrypted using pbeWithSHAAnd3-KeyTripleDES-CBC
		/// (RFC 7292, Appendix C). The integrity of the file is protected using HMAC-SHA1.
		/// </summary>
		public PfxTripleDesSha1()
			: base(new PbeWithShaAnd3KeyTripleDesCbc(), new Sha1())
		{
		}

		/// <summary>
		/// Security strength of the algorithms, in bits, as defined in NIST SP 800-57: 112
		/// bits, given by three-key Triple DES.
		/// </summary>
		public override int SecurityStrength => 112;
	}
}
