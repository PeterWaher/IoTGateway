using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.DNS.Enumerations;

namespace Waher.Networking.DNS.Test
{
	/// <summary>
	/// Mail exchange look-ups. If a domain has no MX records, but has an address, mail to it goes to that
	/// address, and the look-up returns the domain itself (implicit MX, RFC 5321, section 5.1). Not if the
	/// look-up fails, or the domain does not exist. These tests run without network access (see
	/// <see cref="DnsResolverCacheTests"/>).
	/// </summary>
	[TestClass]
	public class DnsMailExchangeTests : DnsResolverCacheTests
	{
		[TestMethod]
		public async Task Test_01_Mail_Exchanges()
		{
			// The domain's MX records are used, and not its address.

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Answer: [MailExchange(Zone, 10, "mx1." + Zone), MailExchange(Zone, 20, "mx2." + Zone)]);
			await this.Cache(Zone, QTYPE.A, Answer: [Address(Zone, "192.0.2.10")]);

			AssertExchanges(await DnsResolver.TryLookupMailExchange(Zone), "mx1." + Zone, "mx2." + Zone);
		}

		[TestMethod]
		public async Task Test_02_Implicit_Mail_Exchange()
		{
			// The domain has no MX records: the answer is empty, with the zone's SOA record (NODATA). It has
			// an address.

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Zone, QTYPE.A, Answer: [Address(Zone, "192.0.2.10")]);

			AssertExchanges(await DnsResolver.TryLookupMailExchange(Zone), Zone);
			AssertExchanges(await DnsResolver.LookupMailExchange(Zone), Zone);
		}

		[TestMethod]
		public async Task Test_03_Implicit_Mail_Exchange_IPv6()
		{
			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Zone, QTYPE.A, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Zone, QTYPE.AAAA, Answer: [Address(Zone, "2001:db8::10")]);

			AssertExchanges(await DnsResolver.TryLookupMailExchange(Zone), Zone);
		}

		[TestMethod]
		public async Task Test_04_No_Address()
		{
			// No MX records, and no address: there is nowhere to deliver mail to.

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Zone, QTYPE.A, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Zone, QTYPE.AAAA, Authority: [ZoneAuthority(Zone)]);

			Assert.IsNull(await DnsResolver.TryLookupMailExchange(Zone));
			await Assert.ThrowsAsync<GenericException>(() => DnsResolver.LookupMailExchange(Zone));
		}

		[TestMethod]
		public async Task Test_05_Without_Implicit_Mail_Exchange()
		{
			// The mx mechanism of SPF does without the implicit MX (RFC 7208, section 5.4).

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Zone, QTYPE.A, Answer: [Address(Zone, "192.0.2.10")]);

			Assert.IsNull(await DnsResolver.TryLookupMailExchange(Zone, false));
			await Assert.ThrowsAsync<GenericException>(() => DnsResolver.LookupMailExchange(Zone, false));
		}

		[TestMethod]
		public async Task Test_06_Alias()
		{
			// The domain is an alias. The name it points to has no MX records, but has an address. The alias
			// is returned: its address is that of the name it points to.

			string Zone = NewZone();
			string Name = "mail." + Zone;
			string Target = "www." + Zone;

			await this.Cache(Name, QTYPE.MX, Answer: [Alias(Name, Target)]);
			await this.Cache(Target, QTYPE.MX, Authority: [ZoneAuthority(Zone)]);
			await this.Cache(Name, QTYPE.A, Answer: [Alias(Name, Target)]);
			await this.Cache(Target, QTYPE.A, Answer: [Address(Target, "192.0.2.10")]);

			AssertExchanges(await DnsResolver.TryLookupMailExchange(Name), Name);
		}

		[TestMethod]
		public async Task Test_07_No_Mail_Exchange_At_Name_Server()
		{
			// The cache holds a referral for the domain's MX records. The name server it points to answers
			// that there are none.

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX,
				Authority: [NameServer(Zone, "ns1." + Zone)],
				Additional: [Address("ns1." + Zone, "192.0.2.55")]);
			await this.Cache(Zone, QTYPE.A, Answer: [Address(Zone, "192.0.2.10")]);

			using TestNameServer Ns1 = new("192.0.2.55", RCode.NoError);

			AssertExchanges(await DnsResolver.TryLookupMailExchange(Zone), Zone);
			Assert.AreEqual(1, Ns1.NrQueries);
		}

		[TestMethod]
		[DataRow(RCode.ServFail)]
		[DataRow(RCode.NXDomain)]
		public async Task Test_08_Failed_Look_Up(RCode Code)
		{
			// The domain's name server fails, or answers that the domain does not exist. The address in the
			// cache is not used: after a failure, the domain may still have MX records.

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX,
				Authority: [NameServer(Zone, "ns1." + Zone)],
				Additional: [Address("ns1." + Zone, "192.0.2.56")]);
			await this.Cache(Zone, QTYPE.A, Answer: [Address(Zone, "192.0.2.10")]);

			using TestNameServer Ns1 = new("192.0.2.56", Code);

			Assert.IsNull(await DnsResolver.TryLookupMailExchange(Zone));
			Assert.AreEqual(1, Ns1.NrQueries);
		}

		[TestMethod]
		public async Task Test_09_Most_Preferred_First()
		{
			// The most preferred mail exchange, with the lowest preference value, comes first (RFC 5321,
			// section 5.1).

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Answer: [MailExchange(Zone, 20, "mx2." + Zone),
				MailExchange(Zone, 10, "mx1." + Zone), MailExchange(Zone, 30, "mx3." + Zone)]);

			string[] Exchanges = await DnsResolver.TryLookupMailExchange(Zone);

			Assert.IsNotNull(Exchanges, "No mail exchanges returned.");
			Assert.AreEqual("mx1." + Zone + " mx2." + Zone + " mx3." + Zone, string.Join(" ", Exchanges));
		}

		[TestMethod]
		public async Task Test_10_Same_Preference_In_Random_Order()
		{
			// Mail exchanges with the same preference come in random order, to spread the load among them
			// (RFC 5321, section 5.1). In 50 look-ups, each of the two comes first at least once.

			string Zone = NewZone();

			await this.Cache(Zone, QTYPE.MX, Answer: [MailExchange(Zone, 20, "mx3." + Zone),
				MailExchange(Zone, 10, "mx1." + Zone), MailExchange(Zone, 10, "mx2." + Zone)]);

			HashSet<string> First = [];

			for (int i = 0; i < 50; i++)
			{
				string[] Exchanges = await DnsResolver.TryLookupMailExchange(Zone);

				Assert.IsNotNull(Exchanges, "No mail exchanges returned.");
				Assert.AreEqual(3, Exchanges.Length);
				Assert.AreEqual("mx3." + Zone, Exchanges[2]);

				First.Add(Exchanges[0]);
			}

			Assert.AreEqual(2, First.Count, "Mail exchanges with the same preference always came in the same order.");
		}

		// The mail exchanges returned, in any order.
		private static void AssertExchanges(string[] Exchanges, params string[] Expected)
		{
			Assert.IsNotNull(Exchanges, "No mail exchanges returned.");
			Assert.AreEqual(string.Join(" ", Expected.Order()), string.Join(" ", Exchanges.Order()));
		}
	}
}
