using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;
using Waher.Runtime.Console;

namespace Waher.Networking.DNS.Test
{
	/// <summary>
	/// DNSSEC-aware queries, against Google Public DNS over HTTPS, which validates. Needs network access, and
	/// depends on live zones: ietf.org and the root zone are signed, dnssec-failed.org is signed with a broken
	/// chain on purpose, and google.com is not signed.
	/// </summary>
	[TestClass]
	public class DnsSecTests
	{
		private static readonly Uri dohUri = new("https://dns.google/dns-query");
		private static Uri prevDohUri = null;
		private DnsClient client;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			prevDohUri = DnsResolver.DnsOverHttpsUri;
			DnsResolver.DnsOverHttpsUri = dohUri;
		}

		[ClassCleanup]
		public static void ClassCleanup()
		{
			DnsResolver.DnsOverHttpsUri = prevDohUri;
		}

		[TestInitialize]
		public void TestInitialize()
		{
			this.client = new DnsHttpsClient(dohUri);
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;
		}

		private Task<DnsMessage> Query(string Name, QTYPE Type, bool DnssecOk)
		{
			return this.client.QueryAsync([new Question(Name, Type, QCLASS.IN)], null, 10000, DnssecOk);
		}

		[TestMethod]
		public async Task Test_01_DO_Signatures_And_AD()
		{
			DnsMessage Message = await this.Query("ietf.org", QTYPE.A, true);
			Print(Message);

			Assert.AreEqual(RCode.NoError, Message.RCode);
			Assert.IsTrue(Message.AuthenticData);
			Assert.IsNotNull(Message.Edns);
			Assert.IsTrue(Message.Edns.DnsSecOk);
			Assert.IsTrue(Signatures(Message.Answer, TYPE.A).Count > 0, "No signature of the A records.");
		}

		[TestMethod]
		public async Task Test_02_No_DO_No_Signatures()
		{
			DnsMessage Message = await this.Query("ietf.org", QTYPE.A, false);
			Print(Message);

			Assert.AreEqual(RCode.NoError, Message.RCode);
			Assert.IsNull(Message.Edns);
			Assert.AreEqual(0, Signatures(Message.Answer, TYPE.A).Count);
		}

		[TestMethod]
		public async Task Test_03_DS_And_RRSIG_Match_DNSKEY()
		{
			DnsMessage Keys = await this.Query("ietf.org", QTYPE.DNSKEY, true);
			DnsMessage Delegation = await this.Query("ietf.org", QTYPE.DS, true);
			Print(Keys);
			Print(Delegation);

			Assert.IsTrue(Keys.AuthenticData);
			Assert.IsTrue(Delegation.AuthenticData);

			AssertKeyTagsMatch(Keys, Delegation);
		}

		[TestMethod]
		public async Task Test_04_Root_DNSKEY()
		{
			DnsMessage Keys = await this.Query(string.Empty, QTYPE.DNSKEY, true);
			Print(Keys);

			Assert.IsTrue(Keys.AuthenticData);
			AssertKeyTagsMatch(Keys, null);
		}

		[TestMethod]
		public async Task Test_05_Bogus_Is_ServFail()
		{
			DnsMessage Message = await this.Query("dnssec-failed.org", QTYPE.A, true);
			Print(Message);

			Assert.AreEqual(RCode.ServFail, Message.RCode);
			Assert.IsFalse(Message.AuthenticData);
		}

		[TestMethod]
		public async Task Test_06_Resolver_AuthenticData()
		{
			DnsResponse Response = await DnsResolver.TryQuery("ietf.org", QTYPE.A, QCLASS.IN, true);
			Assert.IsNotNull(Response);
			ConsoleOut.WriteLine(Response.ToString());

			Assert.IsTrue(Response.DnsSecOk);
			Assert.IsTrue(Response.AuthenticData);
		}

		[TestMethod]
		public async Task Test_07_Resolver_Unsigned()
		{
			DnsResponse Response = await DnsResolver.TryQuery("google.com", QTYPE.A, QCLASS.IN, true);
			Assert.IsNotNull(Response);
			ConsoleOut.WriteLine(Response.ToString());

			Assert.IsTrue(Response.DnsSecOk);
			Assert.IsFalse(Response.AuthenticData);
		}

		[TestMethod]
		public async Task Test_08_TLSA()
		{
			TLSA[] Records = await DnsResolver.TryLookupTlsa("mail.ietf.org", 25, "tcp");
			Assert.IsNotNull(Records);

			foreach (TLSA Rec in Records)
				ConsoleOut.WriteLine(Rec.ToString());

			Assert.IsTrue(Records.Length > 0);
		}

		[TestMethod]
		public async Task Test_09_TLSA_Unsigned()
		{
			TLSA[] Records = await DnsResolver.TryLookupTlsa("google.com", 443, "tcp");
			Assert.IsNotNull(Records);
			Assert.AreEqual(0, Records.Length);
		}

		[TestMethod]
		public async Task Test_10_TLSA_Bogus()
		{
			TLSA[] Records = await DnsResolver.TryLookupTlsa("dnssec-failed.org", 443, "tcp");
			Assert.IsNull(Records);

			await Assert.ThrowsExactlyAsync<System.IO.IOException>(() => DnsResolver.LookupTlsa("dnssec-failed.org", 443, "tcp"));
		}

		// Every signature over the DNSKEY records must be made by one of them, and, if given, a DS record of the
		// parent must refer to one of them that is a secure entry point.
		private static void AssertKeyTagsMatch(DnsMessage Keys, DnsMessage Delegation)
		{
			Dictionary<ushort, DNSKEY> ByTag = [];

			foreach (ResourceRecord RR in Keys.Answer)
			{
				if (RR is DNSKEY Key)
					ByTag[Key.KeyTag] = Key;
			}

			Assert.IsTrue(ByTag.Count > 0, "No DNSKEY records.");

			List<RRSIG> Signatures = DnsSecTests.Signatures(Keys.Answer, TYPE.DNSKEY);
			Assert.IsTrue(Signatures.Count > 0, "No signature of the DNSKEY records.");

			foreach (RRSIG Sig in Signatures)
				Assert.IsTrue(ByTag.ContainsKey(Sig.KeyTag), "No DNSKEY with key tag " + Sig.KeyTag.ToString() + ".");

			if (Delegation is not null)
			{
				bool Found = false;

				foreach (ResourceRecord RR in Delegation.Answer)
				{
					if (RR is DS Ds && ByTag.TryGetValue(Ds.KeyTag, out DNSKEY Key) && Key.SecureEntryPoint)
						Found = true;
				}

				Assert.IsTrue(Found, "No DS record refers to a DNSKEY record.");
			}
		}

		private static List<RRSIG> Signatures(ResourceRecord[] Records, TYPE Covered)
		{
			List<RRSIG> Result = [];

			foreach (ResourceRecord RR in Records)
			{
				if (RR is RRSIG Sig && Sig.TypeCovered == Covered)
					Result.Add(Sig);
			}

			return Result;
		}

		private static void Print(DnsMessage Message)
		{
			ConsoleOut.WriteLine("RCode: " + Message.RCode.ToString() + ", AD: " + Message.AuthenticData.ToString());

			if (Message.Edns is not null)
				ConsoleOut.WriteLine(Message.Edns.ToString());

			foreach (ResourceRecord RR in Message.Answer)
				ConsoleOut.WriteLine(RR.ToString());

			ConsoleOut.WriteLine();
		}
	}
}
