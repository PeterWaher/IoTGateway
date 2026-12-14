using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Threading.Tasks;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;

namespace Waher.Networking.DNS.Test
{
	/// <summary>
	/// How the resolver follows aliases and referrals. These tests run without network access (see
	/// <see cref="DnsResolverCacheTests"/>).
	/// </summary>
	[TestClass]
	public class DnsResolverReferralTests : DnsResolverCacheTests
	{
		[TestMethod]
		public async Task Test_01_Cached_Answer()
		{
			string Zone = NewZone();
			await this.Cache("www." + Zone, QTYPE.A, Answer: [Address("www." + Zone, "192.0.2.10")]);

			ResourceRecord[] Records = await DnsResolver.TryResolve("www." + Zone, QTYPE.A, QCLASS.IN);

			Assert.IsNotNull(Records);
			Assert.AreEqual(IPAddress.Parse("192.0.2.10"), ((A)Records[0]).Address);
		}

		[TestMethod]
		public async Task Test_02_Cached_Alias()
		{
			string Zone = NewZone();
			await this.Cache("alias." + Zone, QTYPE.A, Answer: [Alias("alias." + Zone, "www." + Zone)]);
			await this.Cache("www." + Zone, QTYPE.A, Answer: [Address("www." + Zone, "192.0.2.10")]);

			ResourceRecord[] Records = await DnsResolver.TryResolve("alias." + Zone, QTYPE.A, QCLASS.IN);

			Assert.IsNotNull(Records);
			Assert.AreEqual("www." + Zone, Records[0].Name);
		}

		[TestMethod]
		public async Task Test_03_Referral_Followed_To_Name_Server()
		{
			// The cache holds a referral to ns1 and ns2, with ns2's address listed first. The resolver must
			// ask ns1, at ns1's address, rather than the cache (which gives the referral back: this used to
			// loop forever), and store ns1's answer in place of the referral.

			string Zone = NewZone();
			string Name = "www." + Zone;

			await this.Cache(Name, QTYPE.A,
				Authority: [NameServer(Zone, "ns1." + Zone), NameServer(Zone, "ns2." + Zone)],
				Additional: [Address("ns2." + Zone, "192.0.2.2"), Address("ns1." + Zone, "192.0.2.53")]);

			using TestNameServer Ns1 = new("192.0.2.53", "192.0.2.10");

			ResourceRecord[] Records = await DnsResolver.TryResolve(Name, QTYPE.A, QCLASS.IN);

			Assert.IsNotNull(Records);
			Assert.AreEqual(IPAddress.Parse("192.0.2.10"), ((A)Records[0]).Address);
			Assert.AreEqual(1, Ns1.NrQueries);

			// The answer has replaced the referral in the cache, so ns1 is not asked again.

			Records = await DnsResolver.TryResolve(Name, QTYPE.A, QCLASS.IN);

			Assert.IsNotNull(Records);
			Assert.AreEqual(IPAddress.Parse("192.0.2.10"), ((A)Records[0]).Address);
			Assert.AreEqual(1, Ns1.NrQueries);
		}

		[TestMethod]
		public async Task Test_04_Name_Server_Cycle()
		{
			// The zone's name server ns.a can only be found through ns.b, and ns.b only through ns.a, and no
			// addresses (glue) are given. Each look-up of a name server address starts another one. This
			// used to recurse without end.

			string Zone = NewZone();
			string NsA = "ns.a." + Zone;
			string NsB = "ns.b." + Zone;

			await this.Cache(Zone, QTYPE.A, Authority: [NameServer(Zone, NsA)]);

			foreach (QTYPE Type in new QTYPE[] { QTYPE.A, QTYPE.AAAA })
			{
				await this.Cache(NsA, Type, Authority: [NameServer("a." + Zone, NsB)]);
				await this.Cache(NsB, Type, Authority: [NameServer("b." + Zone, NsA)]);
			}

			Assert.IsNull(await DnsResolver.TryResolve(Zone, QTYPE.A, QCLASS.IN));
		}

		[TestMethod]
		public async Task Test_05_Negative_Answer_Not_Followed()
		{
			// A negative answer (NODATA) may name the zone's name servers too, but it has an SOA record, which
			// a referral lacks. The resolver must not ask those servers.

			string Zone = NewZone();
			string Name = "www." + Zone;

			await this.Cache(Name, QTYPE.A,
				Authority: [ZoneAuthority(Zone), NameServer(Zone, "ns1." + Zone)],
				Additional: [Address("ns1." + Zone, "192.0.2.54")]);

			using TestNameServer Ns1 = new("192.0.2.54", null);

			Assert.IsNull(await DnsResolver.TryResolve(Name, QTYPE.A, QCLASS.IN));
			Assert.AreEqual(0, Ns1.NrQueries);
		}
	}
}
