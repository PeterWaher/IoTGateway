using System;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Algorithms protecting PKCS#12 (PFX) files, defined outside of the library: PBES2 with
	/// AES-128 and HMAC-SHA256, and HMAC-SHA256 protecting the integrity of the file. Used to
	/// test that other libraries can add support for more algorithms, and that algorithms are
	/// ordered by security strength.
	/// </summary>
	public class ExamplePfxEncryption : PfxEncryption
	{
		public ExamplePfxEncryption()
			: base(new Pbes2Aes128Cbc(), new Sha256())
		{
		}

		public override int SecurityStrength => 128;

		/// <summary>
		/// Windows loads PKCS#12 files protected using PBES2 from build 17763 (Windows Server
		/// 2019).
		/// </summary>
		public override bool SupportedByOS
		{
			get
			{
				return base.SupportedByOS &&
					(!OperatingSystem.IsWindows() || OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763));
			}
		}

		/// <summary>
		/// Files protected using PBES2 are preferably associated with <see cref="PfxAes256Sha256"/>,
		/// when algorithms are found by Object Identifier.
		/// </summary>
		public override Grade Supports(ObjectId Oid)
		{
			Grade Result = base.Supports(Oid);

			if (Result > Grade.Barely)
				Result = Grade.Barely;

			return Result;
		}
	}
}
