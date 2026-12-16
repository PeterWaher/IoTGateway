using System;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;

namespace Waher.Security.PKCS.Pfx
{
	/// <summary>
	/// Private keys and certificates are encrypted using PBES2 (RFC 8018), with PBKDF2 using
	/// HMAC-SHA256 as key derivation function, and AES-256 in CBC mode. The integrity of the
	/// file is protected using HMAC-SHA256. Supported by Windows 11, Windows Server 2019 and
	/// later versions of Windows, as well as by other operating systems.
	/// </summary>
	public class PfxAes256Sha256 : PfxEncryption
	{
		private static readonly Version windowsServer2019 = new Version(10, 0, 17763);

		/// <summary>
		/// Private keys and certificates are encrypted using PBES2 (RFC 8018), with PBKDF2
		/// using HMAC-SHA256 as key derivation function, and AES-256 in CBC mode. The integrity
		/// of the file is protected using HMAC-SHA256.
		/// </summary>
		public PfxAes256Sha256()
			: base(new Pbes2Aes256Cbc(), new Sha256())
		{
		}

		/// <summary>
		/// Security strength of the algorithms, in bits, as defined in NIST SP 800-57: 256
		/// bits, given by AES-256.
		/// </summary>
		public override int SecurityStrength => 256;

		/// <summary>
		/// If the operating system should be able to load files protected using the
		/// algorithms. Windows loads PKCS#12 files protected using PBES2 from build 17763
		/// (Windows Server 2019). Other operating systems supported by .NET load such files.
		/// </summary>
		public override bool SupportedByOS
		{
			get
			{
				if (!base.SupportedByOS)
					return false;

				OperatingSystem OS = Environment.OSVersion;

				return OS.Platform != PlatformID.Win32NT || OS.Version >= windowsServer2019;
			}
		}
	}
}
