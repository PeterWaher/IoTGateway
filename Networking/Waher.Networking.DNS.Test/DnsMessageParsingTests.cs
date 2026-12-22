using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;

namespace Waher.Networking.DNS.Test
{
	/// <summary>
	/// Parses DNS messages built by hand, without network access. Malformed names must be rejected
	/// with an exception. Earlier versions recursed until the process died of a stack overflow.
	/// </summary>
	[TestClass]
	public class DnsMessageParsingTests
	{
		[TestMethod]
		public void Test_01_Query()
		{
			DnsMessage Message = Parse("12 34 01 00 00 01 00 00 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 01 00 01");

			Assert.AreEqual(1, Message.Questions.Length);
			Assert.AreEqual("example.com", Message.Questions[0].QNAME);
		}

		[TestMethod]
		public void Test_02_Compressed_Names()
		{
			// Question: example.com MX, at offset 12.
			// Answer: owner name is a pointer to the question name. The MX exchange name is the label
			// "mail" (offset 43) followed by a pointer to offset 12.
			// Additional: A record whose owner name points to offset 43, i.e. a chain of two pointers.

			DnsMessage Message = Parse("12 34 81 80 00 01 00 01 00 00 00 01 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 0F 00 01 " +
				"C0 0C 00 0F 00 01 00 00 0E 10 00 09 00 0A 04 6D 61 69 6C C0 0C " +
				"C0 2B 00 01 00 01 00 00 0E 10 00 04 0A 00 00 01");

			Assert.AreEqual("example.com", Message.Questions[0].QNAME);

			Assert.AreEqual(1, Message.Answer.Length);
			MX Mx = Message.Answer[0] as MX;
			Assert.IsNotNull(Mx);
			Assert.AreEqual("example.com", Mx.Name);
			Assert.AreEqual((ushort)10, Mx.Preference);
			Assert.AreEqual("mail.example.com", Mx.Exchange);

			Assert.AreEqual(1, Message.Additional.Length);
			A Rec = Message.Additional[0] as A;
			Assert.IsNotNull(Rec);
			Assert.AreEqual("mail.example.com", Rec.Name);
			Assert.AreEqual(IPAddress.Parse("10.0.0.1"), Rec.Address);
		}

		[TestMethod]
		public void Test_03_Missing_Question()
		{
			AssertRejected("00 00 01 00 00 01 00 00 00 00 00 00");
		}

		[TestMethod]
		public void Test_04_Missing_Answer()
		{
			AssertRejected("12 34 81 80 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 01 00 01");
		}

		[TestMethod]
		public void Test_05_Pointer_To_Itself()
		{
			AssertRejected("00 00 01 00 00 01 00 00 00 00 00 00 C0 0C 00 01 00 01");
		}

		[TestMethod]
		public void Test_06_Pointer_Into_Own_Name()
		{
			// Label "a", then a pointer back to that label: a loop made of a backwards pointer.
			AssertRejected("00 00 01 00 00 01 00 00 00 00 00 00 01 61 C0 0C 00 01 00 01");
		}

		[TestMethod]
		public void Test_07_Forward_Pointer()
		{
			AssertRejected("00 00 01 00 00 01 00 00 00 00 00 00 C0 0E 00 00 01 00 01");
		}

		[TestMethod]
		public void Test_08_Pointer_Cut_Off()
		{
			AssertRejected("00 00 01 00 00 01 00 00 00 00 00 00 C0");
		}

		[TestMethod]
		public void Test_09_Label_Cut_Off()
		{
			AssertRejected("00 00 01 00 00 01 00 00 00 00 00 00 07 65 78 61 6D");
		}

		[TestMethod]
		public void Test_10_TTL_86400()
		{
			// The TTL is 32 bits: 00 01 51 80. Earlier versions kept only the lower 16 bits, and read 20864.

			DnsMessage Message = Parse("12 34 81 80 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 01 00 01 " +
				"C0 0C 00 01 00 01 00 01 51 80 00 04 0A 00 00 01");

			Assert.AreEqual(1, Message.Answer.Length);
			Assert.AreEqual(86400u, Message.Answer[0].Ttl);
		}

		[TestMethod]
		public void Test_11_TTL_65536()
		{
			// Only the upper 16 bits are set: 00 01 00 00. Earlier versions read 0.

			DnsMessage Message = Parse("12 34 81 80 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 01 00 01 " +
				"C0 0C 00 01 00 01 00 01 00 00 00 04 0A 00 00 01");

			Assert.AreEqual(1, Message.Answer.Length);
			Assert.AreEqual(65536u, Message.Answer[0].Ttl);
		}

		[TestMethod]
		public void Test_12_Checking_Disabled()
		{
			// The response code is the lower 4 bits of the fourth byte. The CD bit (0x10) above it is not part of
			// it. Earlier versions read these responses as BADVERS (16) and BADMODE (19).

			DnsMessage Message = Parse("12 34 81 90 00 00 00 00 00 00 00 00");
			Assert.AreEqual(RCode.NoError, Message.RCode);

			Message = Parse("12 34 81 93 00 00 00 00 00 00 00 00");
			Assert.AreEqual(RCode.NXDomain, Message.RCode);
		}

		[TestMethod]
		public void Test_13_Authentic_Data()
		{
			// AD is 0x20 of the fourth byte, CD 0x10.

			DnsMessage Message = Parse("12 34 81 A0 00 00 00 00 00 00 00 00");
			Assert.IsTrue(Message.AuthenticData);
			Assert.IsFalse(Message.CheckingDisabled);
			Assert.AreEqual(RCode.NoError, Message.RCode);

			Message = Parse("12 34 81 B0 00 00 00 00 00 00 00 00");
			Assert.IsTrue(Message.AuthenticData);
			Assert.IsTrue(Message.CheckingDisabled);

			Message = Parse("12 34 81 80 00 00 00 00 00 00 00 00");
			Assert.IsFalse(Message.AuthenticData);
			Assert.IsFalse(Message.CheckingDisabled);
		}

		[TestMethod]
		public void Test_14_OPT_Kept_Apart()
		{
			// Additional: OPT, with UDP payload size 1232 (04 D0) and the DO bit (00 00 80 00 in the TTL field).
			// It must not appear among the additional records, where its TTL field would shorten caching.

			DnsMessage Message = Parse("12 34 81 A0 00 01 00 01 00 00 00 01 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 01 00 01 " +
				"C0 0C 00 01 00 01 00 00 0E 10 00 04 0A 00 00 01 " +
				"00 00 29 04 D0 00 00 80 00 00 00");

			Assert.AreEqual(1, Message.Answer.Length);
			Assert.AreEqual(0, Message.Additional.Length);

			Assert.IsNotNull(Message.Edns);
			Assert.AreEqual((ushort)1232, Message.Edns.UdpPayloadSize);
			Assert.AreEqual((byte)0, Message.Edns.Version);
			Assert.IsTrue(Message.Edns.DnssecOk);
			Assert.AreEqual(RCode.NoError, Message.RCode);
		}

		[TestMethod]
		public void Test_15_Extended_RCode()
		{
			// The OPT record holds the upper 8 bits of the response code: 1, with 0 in the header, is BADVERS (16).

			DnsMessage Message = Parse("12 34 81 80 00 00 00 00 00 00 00 01 " +
				"00 00 29 04 D0 01 00 00 00 00 00");

			Assert.AreEqual(RCode.BADVERS, Message.RCode);
			Assert.IsFalse(Message.Edns.DnssecOk);
		}

		[TestMethod]
		public void Test_16_DS()
		{
			DnsMessage Message = Parse("12 34 81 A0 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 2B 00 01 " +
				"C0 0C 00 2B 00 01 00 01 51 80 00 18 EC 45 05 01 " +
				"2B B1 83 AF 5F 22 58 81 79 A5 3B 0A 98 63 1F AD 1A 29 21 18");

			DS Ds = Message.Answer[0] as DS;
			Assert.IsNotNull(Ds);
			Assert.AreEqual((ushort)60485, Ds.KeyTag);
			Assert.AreEqual(DnsSecAlgorithm.RSASHA1, Ds.Algorithm);
			Assert.AreEqual(DsDigestType.SHA1, Ds.DigestType);
			Assert.AreEqual("2BB183AF5F22588179A53B0A98631FAD1A292118", Convert.ToHexString(Ds.Digest));
		}

		[TestMethod]
		public void Test_17_DNSKEY()
		{
			// Flags 257 (zone key, secure entry point), protocol 3, algorithm 13, key 01 02 03.
			// Key tag: 0x0101 + 0x030D + 0x0102 + 0x0300 = 0x0810 = 2064 (RFC 4034, appendix B).

			DnsMessage Message = Parse("12 34 81 A0 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 30 00 01 " +
				"C0 0C 00 30 00 01 00 00 0E 10 00 07 01 01 03 0D 01 02 03");

			DNSKEY Key = Message.Answer[0] as DNSKEY;
			Assert.IsNotNull(Key);
			Assert.AreEqual((ushort)257, Key.Flags);
			Assert.AreEqual((byte)3, Key.Protocol);
			Assert.AreEqual(DnsSecAlgorithm.ECDSAP256SHA256, Key.Algorithm);
			Assert.AreEqual("010203", Convert.ToHexString(Key.PublicKey));
			Assert.IsTrue(Key.ZoneKey);
			Assert.IsTrue(Key.SecureEntryPoint);
			Assert.IsFalse(Key.Revoked);
			Assert.AreEqual((ushort)2064, Key.KeyTag);
		}

		[TestMethod]
		public void Test_18_RRSIG()
		{
			// Covers A, algorithm 13, 2 labels, original TTL 3600, expires 2027-01-01, incepted 2026-12-01,
			// key tag 2064, signer example.com (not compressed), signature AA BB CC DD.

			DnsMessage Message = Parse("12 34 81 A0 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 2E 00 01 " +
				"C0 0C 00 2E 00 01 00 00 0E 10 00 23 " +
				"00 01 0D 02 00 00 0E 10 6B 36 EC 80 6B 0E 0E 00 08 10 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 AA BB CC DD");

			RRSIG Sig = Message.Answer[0] as RRSIG;
			Assert.IsNotNull(Sig);
			Assert.AreEqual(TYPE.A, Sig.TypeCovered);
			Assert.AreEqual(DnsSecAlgorithm.ECDSAP256SHA256, Sig.Algorithm);
			Assert.AreEqual((byte)2, Sig.Labels);
			Assert.AreEqual(3600u, Sig.OriginalTtl);
			Assert.AreEqual(new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc), Sig.SignatureExpiration);
			Assert.AreEqual(new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc), Sig.SignatureInception);
			Assert.AreEqual((ushort)2064, Sig.KeyTag);
			Assert.AreEqual("example.com", Sig.SignerName);
			Assert.AreEqual("AABBCCDD", Convert.ToHexString(Sig.Signature));
		}

		[TestMethod]
		public void Test_19_TLSA()
		{
			// _443._tcp.example.com TLSA 3 1 1 DEADBEEF

			DnsMessage Message = Parse("12 34 81 A0 00 01 00 01 00 00 00 00 " +
				"04 5F 34 34 33 04 5F 74 63 70 07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 34 00 01 " +
				"C0 0C 00 34 00 01 00 00 0E 10 00 07 03 01 01 DE AD BE EF");

			TLSA Tlsa = Message.Answer[0] as TLSA;
			Assert.IsNotNull(Tlsa);
			Assert.AreEqual("_443._tcp.example.com", Tlsa.Name);
			Assert.AreEqual(TlsaCertificateUsage.DANE_EE, Tlsa.CertificateUsage);
			Assert.AreEqual(TlsaSelector.SPKI, Tlsa.Selector);
			Assert.AreEqual(TlsaMatchingType.SHA2_256, Tlsa.MatchingType);
			Assert.AreEqual("DEADBEEF", Convert.ToHexString(Tlsa.CertificateAssociationData));
		}

		[TestMethod]
		public void Test_20_Record_Shorter_Than_Its_Fields()
		{
			// A DS record with 2 bytes of data: the key tag only. Its other fields would be read from the A record
			// after it.

			AssertRejected("12 34 81 A0 00 01 00 01 00 00 00 01 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 2B 00 01 " +
				"C0 0C 00 2B 00 01 00 01 51 80 00 02 EC 45 " +
				"C0 0C 00 01 00 01 00 00 0E 10 00 04 0A 00 00 01");
		}

		[TestMethod]
		public void Test_21_Record_Past_End_Of_Message()
		{
			// An A record whose length (4) goes past the end of the message.

			AssertRejected("12 34 81 80 00 01 00 01 00 00 00 00 " +
				"07 65 78 61 6D 70 6C 65 03 63 6F 6D 00 00 01 00 01 " +
				"C0 0C 00 01 00 01 00 00 0E 10 00 04 0A 00");
		}

		private static DnsMessage Parse(string Hex)
		{
			return new DnsMessage(FromHex(Hex));
		}

		private static void AssertRejected(string Hex)
		{
			byte[] Bin = FromHex(Hex);
			Assert.ThrowsExactly<IOException>(() => { new DnsMessage(Bin); });
		}

		private static byte[] FromHex(string Hex)
		{
			string[] Parts = Hex.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			byte[] Result = new byte[Parts.Length];
			int i;

			for (i = 0; i < Parts.Length; i++)
				Result[i] = Convert.ToByte(Parts[i], 16);

			return Result;
		}
	}
}
