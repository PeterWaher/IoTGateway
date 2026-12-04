using System;

namespace Waher.Security.ACME.Test
{
	/// <summary>
	/// Domain names used by the unit tests.
	/// </summary>
	internal static class TestDomains
	{
		/// <summary>
		/// Domain under which random domain names are created. Let's Encrypt only receives orders
		/// for such names, which are never validated, so no DNS records are required. (Let's
		/// Encrypt refuses to issue certificates for example.com.)
		/// </summary>
		public const string BaseDomain = "acme-test.waher.se";

		/// <summary>
		/// Creates a new random domain name, under <see cref="BaseDomain"/>.
		/// </summary>
		/// <returns>Domain name.</returns>
		public static string NewDomainName()
		{
			return "t" + Guid.NewGuid().ToString("N")[..12] + "." + BaseDomain;
		}
	}
}
