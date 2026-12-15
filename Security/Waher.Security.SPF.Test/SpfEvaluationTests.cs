using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Waher.Networking.DNS;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;
using Waher.Runtime.Inventory;

namespace Waher.Security.SPF.Test
{
	[TestClass]
	public class SpfEvaluationTests
	{
		private static FilesProvider filesProvider = null;

		[AssemblyInitialize]
		public static async Task AssemblyInitialize(TestContext _)
		{
			Types.Initialize(
				typeof(Database).Assembly,
				typeof(FilesProvider).Assembly,
				typeof(ObjectSerializer).Assembly,
				typeof(DnsResolver).Assembly);

			filesProvider = await FilesProvider.CreateAsync("Data", "Default", 8192, 10000, 8192, Encoding.UTF8, 10000, true);
			Database.Register(filesProvider);
		}

		[AssemblyCleanup]
		public static async Task AssemblyCleanup()
		{
			if (filesProvider is not null)
			{
				await filesProvider.DisposeAsync();
				filesProvider = null;
			}
		}

		[TestMethod]
		public async Task Test_01_SPF_Evaluation_1()
		{
			KeyValuePair<SpfResult, string> Result = await SpfResolver.CheckHost(
				IPAddress.Parse("20.105.198.113"), "cybercity.online",
				"testaccount@cybercity.online", "smtp.outgoing.loopia.se", "cybercity.online");
			Assert.AreEqual(SpfResult.Pass, Result.Key, Result.Value);
		}

		[TestMethod]
		public async Task Test_02_SPF_Evaluation_2()
		{
			await TestSpfString("v=spf1 include:_spf.google.com ~all",
				"mobilgirot.com", "testaccount@mobilgirot.com",
				IPAddress.Parse("209.85.221.49"), "mail-wr1-f49.google.com",
                "cybercity.online");
		}

		[TestMethod]
		public async Task Test_03_SPF_Evaluation_3()
		{
			string Domain = Guid.NewGuid().ToString("N") + ".test";
			IPAddress Address = IPAddress.Parse("192.0.2.85");
			string Reverse = DnsResolver.AddressToName(Address, "IN-ADDR.ARPA", "IP6.ARPA");
			const string Caller = "smtp.provider.test";

			try
			{
				// No published SPF record, so CheckHost evaluates the supplied ptr mechanism.
				await CacheResponse(Domain, QTYPE.TXT, null);
				await CacheResponse(Reverse, QTYPE.PTR, new PTR()
				{
					Name = Reverse,
					Type = TYPE.PTR,
					Class = CLASS.IN,
					Ttl = 3600,
					Name2 = Caller
				});
				await CacheResponse(Caller, QTYPE.A, new A()
				{
					Name = Caller,
					Type = TYPE.A,
					Class = CLASS.IN,
					Ttl = 3600,
					Address = Address
				});

				await TestSpfString("v=spf1 ptr:provider.test ~all", Domain, "test@" + Domain,
					Address, Caller, "localhost");
			}
			finally
			{
				foreach (string Name in new[] { Domain, Reverse, Caller })
					await Database.FindDelete<DnsResponse>(new FilterFieldEqualTo("Name", Name));
			}
		}

		[TestMethod]
		public async Task Test_04_SPF_Mx_Without_Implicit_Mx()
		{
			// The domain has no MX records, but has an address. The mx mechanism does not match that address:
			// the implicit MX of mail delivery does not apply to it (RFC 7208, section 5.4). The a mechanism
			// does. The DNS responses are stored in the resolver's cache, so no network access is needed.

			string Domain = Guid.NewGuid().ToString("N") + ".test";
			IPAddress Address = IPAddress.Parse("192.0.2.10");

			try
			{
				await CacheResponse(Domain, QTYPE.TXT, null);
				await CacheResponse(Domain, QTYPE.MX, null);
				await CacheResponse(Domain, QTYPE.A, new A()
				{
					Name = Domain,
					Type = TYPE.A,
					Class = CLASS.IN,
					Ttl = 3600,
					Address = Address
				});

				KeyValuePair<SpfResult, string> Result = await SpfResolver.CheckHost(
					Address, Domain, "test@" + Domain, "mail." + Domain, "localhost",
					new SpfExpression(Domain, false, "v=spf1 mx -all"));

				Assert.AreEqual(SpfResult.Fail, Result.Key, Result.Value);

				Result = await SpfResolver.CheckHost(
					Address, Domain, "test@" + Domain, "mail." + Domain, "localhost",
					new SpfExpression(Domain, false, "v=spf1 a -all"));

				Assert.AreEqual(SpfResult.Pass, Result.Key, Result.Value);
			}
			finally
			{
				await Database.FindDelete<DnsResponse>(new FilterFieldEqualTo("Name", Domain));
			}
		}

		[TestMethod]
		public async Task Test_05_SPF_Multiple_Strings_In_One_Txt_Record()
		{
			string Domain = Guid.NewGuid().ToString("N") + ".test";

			try
			{
				await CacheResponse(Domain, QTYPE.TXT, new TXT()
				{
					Name = Domain,
					Type = TYPE.TXT,
					Class = CLASS.IN,
					Ttl = 3600,
					Text = ["v=spf1 ip4:192.0.2.", "0/24 -all"]
				});

				KeyValuePair<SpfResult, string> Result = await SpfResolver.CheckHost(
					IPAddress.Parse("192.0.2.85"), Domain, "test@" + Domain, "mail." + Domain, "localhost");

				Assert.AreEqual(SpfResult.Pass, Result.Key, Result.Value);
			}
			finally
			{
				await Database.FindDelete<DnsResponse>(new FilterFieldEqualTo("Name", Domain));
			}
		}

		// A response for the resolver's cache: an answer, or, if null, no records of the type (NODATA).
		private static Task CacheResponse(string Name, QTYPE Type, ResourceRecord Answer)
		{
			return Database.Insert(new DnsResponse()
			{
				Name = Name,
				Type = Type,
				Class = QCLASS.IN,
				Answer = Answer is null ? null : [Answer],
				Raw = [0],
				Expires = DateTime.Now.AddHours(1)
			});
		}

		private static async Task TestSpfString(string SpfString, string Domain,
			string Sender, IPAddress Address, string CallerHost, string Host)
		{
			KeyValuePair<SpfResult, string> Result = await SpfResolver.CheckHost(
				Address, Domain, Sender, CallerHost, Host,
				new SpfExpression(Domain, false, SpfString));

			Assert.AreEqual(SpfResult.Pass, Result.Key, Result.Value);
		}
	}
}
