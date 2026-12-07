using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class PersistentDictionaryTests : PersistenceTestBase
	{
		private IPersistentDictionary dictionary;

		[TestInitialize]
		public async Task OpenDictionary()
		{
			this.dictionary = await this.Provider.GetDictionary("Dictionary");
		}

		[TestMethod]
		public async Task Test_01_SetValues()
		{
			await this.Test_Set(100);
		}

		[TestMethod]
		public async Task Test_02_SetLargeValues()
		{
			await this.Test_Set(100000);
		}

		private async Task Test_Set(int MaxLen)
		{
			byte[] ByteArray = GetBytes(MaxLen, 0);
			Simple Obj = this.CreateSimple(MaxLen);

			this.dictionary["Key1"] = "Value1";
			this.dictionary["Key2"] = "Value2";
			this.dictionary["Key3"] = "Value3";
			this.dictionary["Key4"] = null;
			this.dictionary["Key5"] = Obj;
			this.dictionary["Key6"] = ByteArray;
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key6"));
			AssertEx.Same(this.dictionary["Key1"], "Value1");
			AssertEx.Same(this.dictionary["Key2"], "Value2");
			AssertEx.Same(this.dictionary["Key3"], "Value3");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);
		}

		private static byte[] GetBytes(int NrBytes, int Offset)
		{
			byte[] Result = new byte[NrBytes];
			int i;

			for (i = 0; i < NrBytes; i++)
				Result[i] = (byte)(i + Offset);

			return Result;
		}

		[TestMethod]
		public async Task Test_03_AddValues()
		{
			await this.Test_Add(100);
		}

		[TestMethod]
		public async Task Test_04_AddLargeValues()
		{
			await this.Test_Add(100000);
		}

		private async Task Test_Add(int MaxLen)
		{
			byte[] ByteArray = GetBytes(MaxLen, 0);
			Simple Obj = this.CreateSimple(MaxLen);

			await this.dictionary.AddAsync("Key1", "Value1");
			await this.dictionary.AddAsync("Key2", "Value2");
			await this.dictionary.AddAsync("Key3", "Value3");
			await this.dictionary.AddAsync("Key4", null);
			await this.dictionary.AddAsync("Key5", Obj);
			await this.dictionary.AddAsync("Key6", ByteArray);
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key6"));
			AssertEx.Same(this.dictionary["Key1"], "Value1");
			AssertEx.Same(this.dictionary["Key2"], "Value2");
			AssertEx.Same(this.dictionary["Key3"], "Value3");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);
		}

		[TestMethod]
		public async Task Test_05_ReplaceValues()
		{
			await this.Test_Reset(100);
		}

		[TestMethod]
		public async Task Test_06_ReplaceLargeValues()
		{
			await this.Test_Reset(100000);
		}

		private async Task Test_Reset(int MaxLen)
		{
			byte[] ByteArray1 = GetBytes(MaxLen, 0);
			byte[] ByteArray2 = GetBytes(MaxLen, MaxLen);
			Simple Obj1 = this.CreateSimple(MaxLen);
			Simple Obj2 = this.CreateSimple(MaxLen);

			this.dictionary["Key1"] = "Value1_1";
			this.dictionary["Key2"] = "Value2_1";
			this.dictionary["Key3"] = "Value3_1";
			this.dictionary["Key4"] = null;
			this.dictionary["Key5"] = Obj1;
			this.dictionary["Key6"] = ByteArray1;
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key6"));
			AssertEx.Same(this.dictionary["Key1"], "Value1_1");
			AssertEx.Same(this.dictionary["Key2"], "Value2_1");
			AssertEx.Same(this.dictionary["Key3"], "Value3_1");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj1);
			AssertEx.Same(this.dictionary["Key6"], ByteArray1);

			this.dictionary["Key1"] = "Value1_2";
			this.dictionary["Key2"] = "Value2_2";
			this.dictionary["Key3"] = "Value3_2";
			this.dictionary["Key4"] = null;
			this.dictionary["Key5"] = Obj2;
			this.dictionary["Key6"] = ByteArray2;
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key6"));
			AssertEx.Same(this.dictionary["Key1"], "Value1_2");
			AssertEx.Same(this.dictionary["Key2"], "Value2_2");
			AssertEx.Same(this.dictionary["Key3"], "Value3_2");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj2);
			AssertEx.Same(this.dictionary["Key6"], ByteArray2);
		}

		[TestMethod]
		public async Task Test_07_RejectDuplicateKey()
		{
			await this.TestDuplicateKey(100);
		}

		[TestMethod]
		public async Task Test_08_RejectDuplicateKeyWithLargeValues()
		{
			await this.TestDuplicateKey(100000);
		}

		private async Task TestDuplicateKey(int Length)
		{
			byte[] Original = GetBytes(Length, 0);
			await this.dictionary.AddAsync("Key1", Original);

			await Assert.ThrowsAsync<ArgumentException>(() => this.dictionary.AddAsync("Key1", GetBytes(Length, 1)));
			AssertEx.Same(Original, this.dictionary["Key1"]);
		}

		[TestMethod]
		public async Task Test_09_RemoveKeys()
		{
			await this.Test_Remove(100);
		}

		[TestMethod]
		public async Task Test_10_RemoveKeysWithLargeValues()
		{
			await this.Test_Remove(100000);
		}

		private async Task Test_Remove(int MaxLen)
		{
			byte[] ByteArray = GetBytes(MaxLen, 0);
			Simple Obj = this.CreateSimple(MaxLen);

			await this.dictionary.AddAsync("Key1", "Value1");
			await this.dictionary.AddAsync("Key2", "Value2");
			await this.dictionary.AddAsync("Key3", "Value3");
			await this.dictionary.AddAsync("Key4", null);
			await this.dictionary.AddAsync("Key5", Obj);
			await this.dictionary.AddAsync("Key6", ByteArray);
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key6"));
			AssertEx.Same(this.dictionary["Key1"], "Value1");
			AssertEx.Same(this.dictionary["Key2"], "Value2");
			AssertEx.Same(this.dictionary["Key3"], "Value3");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			Assert.IsTrue(await this.dictionary.RemoveAsync("Key2"));
			Assert.IsFalse(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsFalse(await this.dictionary.RemoveAsync("Key2"));
			AssertEx.Same(this.dictionary["Key1"], "Value1");
			AssertEx.Same(this.dictionary["Key3"], "Value3");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			Assert.IsTrue(await this.dictionary.RemoveAsync("Key1"));
			Assert.IsFalse(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsFalse(await this.dictionary.RemoveAsync("Key1"));
			AssertEx.Same(this.dictionary["Key3"], "Value3");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			Assert.IsTrue(await this.dictionary.RemoveAsync("Key3"));
			Assert.IsFalse(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsFalse(await this.dictionary.RemoveAsync("Key3"));
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			Assert.IsTrue(await this.dictionary.RemoveAsync("Key4"));
			Assert.IsFalse(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsFalse(await this.dictionary.RemoveAsync("Key4"));
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			Assert.IsTrue(await this.dictionary.RemoveAsync("Key5"));
			Assert.IsFalse(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsFalse(await this.dictionary.RemoveAsync("Key5"));
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			Assert.IsTrue(await this.dictionary.RemoveAsync("Key6"));
			Assert.IsFalse(await this.dictionary.ContainsKeyAsync("Key6"));
			Assert.IsFalse(await this.dictionary.RemoveAsync("Key6"));
		}

		[TestMethod]
		public async Task Test_11_CopyEntries()
		{
			await this.Test_CopyTo(100);
		}

		[TestMethod]
		public async Task Test_12_CopyLargeEntries()
		{
			await this.Test_CopyTo(100000);
		}

		private async Task Test_CopyTo(int MaxLen)
		{
			byte[] ByteArray = GetBytes(MaxLen, 0);
			Simple Obj = this.CreateSimple(MaxLen);

			this.dictionary["Key1"] = "Value1";
			this.dictionary["Key2"] = "Value2";
			this.dictionary["Key3"] = "Value3";
			this.dictionary["Key4"] = null;
			this.dictionary["Key5"] = Obj;
			this.dictionary["Key6"] = ByteArray;
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key1"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key2"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key3"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key4"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key5"));
			Assert.IsTrue(await this.dictionary.ContainsKeyAsync("Key6"));
			AssertEx.Same(this.dictionary["Key1"], "Value1");
			AssertEx.Same(this.dictionary["Key2"], "Value2");
			AssertEx.Same(this.dictionary["Key3"], "Value3");
			Assert.IsNull(this.dictionary["Key4"]);
			AssertEqual(this.dictionary["Key5"] as Simple, Obj);
			AssertEx.Same(this.dictionary["Key6"], ByteArray);

			int c = this.dictionary.Count;
			AssertEx.Same(6, c);

			KeyValuePair<string, object>[] A = new KeyValuePair<string, object>[c];
			this.dictionary.CopyTo(A, 0);

			Dictionary<string, object> Entries = new(A);
			AssertEx.Same("Value1", Entries["Key1"]);
			AssertEx.Same("Value2", Entries["Key2"]);
			AssertEx.Same("Value3", Entries["Key3"]);
			Assert.IsNull(Entries["Key4"]);
			AssertEqual(Obj, Assert.IsInstanceOfType<Simple>(Entries["Key5"]));
			AssertEx.Same(ByteArray, Entries["Key6"]);
		}

		[TestMethod]
		public void Test_13_RoundTripDataTypes()
		{
			DateTime DT = SampleTime;
			DateTimeOffset DTO = SampleOffset;

			this.dictionary["Key1"] = true;
			this.dictionary["Key2"] = (byte)1;
			this.dictionary["Key3"] = (short)2;
			this.dictionary["Key4"] = (int)3;
			this.dictionary["Key5"] = (long)4;
			this.dictionary["Key6"] = (sbyte)5;
			this.dictionary["Key7"] = (ushort)6;
			this.dictionary["Key8"] = (uint)7;
			this.dictionary["Key9"] = (ulong)8;
			this.dictionary["Key10"] = (decimal)9;
			this.dictionary["Key11"] = (double)10;
			this.dictionary["Key12"] = (float)11;
			this.dictionary["Key13"] = DT;
			this.dictionary["Key14"] = TimeSpan.Zero;
			this.dictionary["Key15"] = 'a';
			this.dictionary["Key16"] = "Hello";
			this.dictionary["Key17"] = NormalEnum.Option2;
			this.dictionary["Key18"] = Guid.Empty.ToByteArray();
			this.dictionary["Key19"] = Guid.Empty;
			this.dictionary["Key20"] = DTO;
			this.dictionary["Key21"] = new CaseInsensitiveString("Hello");
			this.dictionary["Key22"] = null;

			AssertEx.Same(this.dictionary["Key1"], true);
			AssertEx.Same(this.dictionary["Key2"], (byte)1);
			AssertEx.Same(this.dictionary["Key3"], (short)2);
			AssertEx.Same(this.dictionary["Key4"], (int)3);
			AssertEx.Same(this.dictionary["Key5"], (long)4);
			AssertEx.Same(this.dictionary["Key6"], (sbyte)5);
			AssertEx.Same(this.dictionary["Key7"], (ushort)6);
			AssertEx.Same(this.dictionary["Key8"], (uint)7);
			AssertEx.Same(this.dictionary["Key9"], (ulong)8);
			AssertEx.Same(this.dictionary["Key10"], (decimal)9);
			AssertEx.Same(this.dictionary["Key11"], (double)10);
			AssertEx.Same(this.dictionary["Key12"], (float)11);
			AssertEx.Same(this.dictionary["Key13"], DT);
			AssertEx.Same(this.dictionary["Key14"], TimeSpan.Zero);
			AssertEx.Same(this.dictionary["Key15"], 'a');
			AssertEx.Same(this.dictionary["Key16"], "Hello");
			Assert.AreEqual(NormalEnum.Option2, this.dictionary["Key17"]);
			AssertEx.Same(this.dictionary["Key18"], Guid.Empty.ToByteArray());
			AssertEx.Same(this.dictionary["Key19"], Guid.Empty);
			AssertEx.Same(this.dictionary["Key20"], DTO);
			AssertEx.Same(this.dictionary["Key21"], new CaseInsensitiveString("Hello"));
			Assert.IsNull(this.dictionary["Key22"]);
		}

		[TestMethod]
		public async Task Test_14_GetAllEntries()
		{
			string[] Keys =
			[
				"Default", "ObjectId", "Boolean1", "Boolean2", "Byte", "Short",
				"Int", "Long", "SByte", "UShort", "UInt", "ULong",
				"Char", "Decimal", "Double", "Single", "String", "ShortString",
				"DateTime", "TimeSpan", "Guid", "NormalEnum", "FlagsEnum", typeof(Simple).FullName
			];

			for (int i = 0; i < Keys.Length; i++)
				this.dictionary[Keys[i]] = (ulong)(i + 1);

			KeyValuePair<string, object>[] Records = await this.dictionary.GetEntriesAsync(null, null);
			Dictionary<string, object> Entries = new(Records);
			Assert.HasCount(Keys.Length, Entries);

			for (int i = 0; i < Keys.Length; i++)
				AssertEx.Same((ulong)(i + 1), Entries[Keys[i]]);
		}

		[TestMethod]
		public void Test_15_InsertTenThousandValues()
		{
			int i;

			for (i = 1; i <= 10000; i++)
				this.dictionary["Key" + i.ToString()] = i;

			Assert.AreEqual(10000, this.dictionary.Count);

			for (i = 1; i <= 10000; i++)
				AssertEx.Same(this.dictionary["Key" + i.ToString()], i);
		}

		[TestMethod]
		public void Test_16_InsertTenThousandLargeValues()
		{
			int i;

			for (i = 1; i <= 10000; i++)
				this.dictionary["Key" + i.ToString()] = GetBytes(10000, i);

			Assert.AreEqual(10000, this.dictionary.Count);

			for (i = 1; i <= 10000; i++)
				AssertEx.Same(this.dictionary["Key" + i.ToString()], GetBytes(10000, i));
		}

		[TestMethod]
		public void Test_17_ReplaceTenThousandValues()
		{
			int[] Last = new int[1024];
			int i;

			for (i = 1; i <= 10000; i++)
				this.dictionary["Key" + (i & 1023).ToString()] = Last[i & 1023] = i;

			Assert.AreEqual(1024, this.dictionary.Count);

			for (i = 0; i <= 1023; i++)
				AssertEx.Same(this.dictionary["Key" + i.ToString()], Last[i]);
		}

		[TestMethod]
		public void Test_18_ReplaceTenThousandLargeValues()
		{
			byte[][] Last = new byte[1024][];
			int i;

			for (i = 1; i <= 10000; i++)
				this.dictionary["Key" + (i & 1023).ToString()] = Last[i & 1023] = GetBytes(10000, i);

			Assert.AreEqual(1024, this.dictionary.Count);

			for (i = 0; i <= 1023; i++)
				AssertEx.Same(this.dictionary["Key" + i.ToString()], Last[i]);
		}

		[TestMethod]
		[TestCategory("Stress")]
		public void Test_19_ReplaceRandomBinaryValues()
		{
			Random Rnd = new(1793);
			byte[][] Last = new byte[1024][];
			byte[] Value;
			string Key;
			int i, j;

			for (i = 0; i < 100000; i++)
			{
				j = i < Last.Length ? i : Rnd.Next(Last.Length);
				Key = "Key" + j.ToString();
				Value = new byte[Rnd.Next(20480)];
				Rnd.NextBytes(Value);

				this.dictionary[Key] = Last[j] = Value;
			}

			Assert.AreEqual(1024, this.dictionary.Count);

			for (i = 0; i <= 1023; i++)
				CollectionAssert.AreEqual(Last[i], Assert.IsInstanceOfType<byte[]>(this.dictionary["Key" + i.ToString()]));
		}
	}
}
