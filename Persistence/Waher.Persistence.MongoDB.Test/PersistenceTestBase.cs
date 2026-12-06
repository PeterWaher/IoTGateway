using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	public abstract class PersistenceTestBase : MongoDBTestBase
	{
		protected IDatabaseProvider Provider => this.provider;

		protected const int LargeObjectMaxStringLength = 5010;
		protected virtual int MaxStringLength => 100;

		// Use a repeatable sequence and include fractional milliseconds in round-trip tests.
		private readonly Random gen = new(1793);
		protected static readonly DateTime SampleTime = new DateTime(2021, 6, 10, 12, 34, 56, DateTimeKind.Utc).AddTicks(4321);
		protected static readonly DateTimeOffset SampleOffset = new DateTimeOffset(SampleTime).ToOffset(TimeSpan.FromHours(-3));

		protected async Task CreateIndices()
		{
			await this.Provider.AddIndex("Default", ["Byte", "-DateTime"]);
			await this.Provider.AddIndex("Default", ["ShortString"]);
			await this.Provider.AddIndex("Default", [nameof(Simple.CIString)]);
		}

		protected async Task AssertObjectWindows(Simple[] Ordered, params string[] SortOrder)
		{
			string[] Reverse = SortOrder.Select(Field => Field.StartsWith('-') ? Field[1..] : "-" + Field).ToArray();

			for (int i = 0; i < Ordered.Length; i++)
			{
				bool Forward = i < 10 || (i % 2 == 0 && i < Ordered.Length - 10);
				int Offset = Forward ? i : Ordered.Length - 1 - i;
				int Count = Math.Min(11, Ordered.Length - Offset);
				IEnumerable<Simple> Page = await this.Provider.Find<Simple>(Offset, Count, Forward ? SortOrder : Reverse);
				int j = 0;

				foreach (Simple Obj in Page)
				{
					Assert.IsTrue(j < Count);
					Assert.AreEqual(Ordered[Forward ? i + j : i - j].ObjectId, Obj.ObjectId);
					j++;
				}

				Assert.AreEqual(Count, j);
			}
		}

		protected static void AssertEqual(Simple Obj, Simple Obj2)
		{
			AssertEx.Same(Obj.Boolean1, Obj2.Boolean1);
			AssertEx.Same(Obj.Boolean2, Obj2.Boolean2);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.ShortString, Obj2.ShortString);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.DateTimeOffset, Obj2.DateTimeOffset);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
			AssertEx.Same(Obj.CIString, Obj2.CIString);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		protected static void AssertEqual(Default Obj, Default Obj2)
		{
			AssertEx.Same(Obj.Boolean1, Obj2.Boolean1);
			AssertEx.Same(Obj.Boolean2, Obj2.Boolean2);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
			AssertEx.Same(Obj.String2, Obj2.String2);
		}

		protected async Task AssertGeneralizedSimple(Simple Obj, GenericObject GenObj)
		{
			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.DateTimeOffset),
				nameof(Obj.TimeSpan), nameof(Obj.Guid), nameof(Obj.NormalEnum), nameof(Obj.FlagsEnum),
				nameof(Obj.CIString));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean1, GenObj["Boolean1"]);
			AssertEx.Same(Obj.Boolean2, GenObj["Boolean2"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.String, GenObj["String"]);
			AssertEx.Same(Obj.ShortString, GenObj["ShortString"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);
			AssertEx.Same(Obj.ObjectId, GenObj.ObjectId);
		}

		protected async Task AssertGeneralizedFields(object Object, GenericObject Stored, params string[] Properties)
		{
			GenericObject Expected = await this.Provider.Generalize(Object);

			foreach (string Property in Properties)
			{
				bool Present = Expected.TryGetFieldValue(Property, out object ExpectedValue);
				Assert.AreEqual(Present, Stored.TryGetFieldValue(Property, out object Value), Property);
				if (Present)
					AssertEx.Same(ExpectedValue, Value);
			}
		}

		protected Simple CreateSimple(int MaxStringLength)
		{
			Simple Result = new()
			{
				Boolean1 = this.gen.Next(2) == 1,
				Boolean2 = this.gen.Next(2) == 1,
				Byte = (byte)(this.gen.NextDouble() * 256),
				Short = (short)(this.gen.NextDouble() * ((double)short.MaxValue - (double)short.MinValue + 1) + short.MinValue),
				Int = (int)(this.gen.NextDouble() * ((double)int.MaxValue - (double)int.MinValue + 1) + int.MinValue),
				Long = (long)(this.gen.NextDouble() * ((double)long.MaxValue - (double)long.MinValue + 1) + long.MinValue),
				SByte = (sbyte)(this.gen.NextDouble() * ((double)sbyte.MaxValue - (double)sbyte.MinValue + 1) + sbyte.MinValue),
				UShort = (ushort)(this.gen.NextDouble() * ((double)short.MaxValue + 1)),
				UInt = (uint)(this.gen.NextDouble() * ((double)short.MaxValue + 1)),
				ULong = (ulong)(this.gen.NextDouble() * ((double)short.MaxValue + 1)),
				Char = (char)(this.gen.Next(char.MaxValue)),
				Decimal = (decimal)this.gen.NextDouble(),
				Double = this.gen.NextDouble(),
				Single = (float)this.gen.NextDouble(),
				DateTime = new DateTime(1900, 1, 1).AddDays(this.gen.NextDouble() * 73049),
				DateTimeOffset = new DateTimeOffset(new DateTime(1900, 1, 1), TimeSpan.Zero).AddDays(this.gen.NextDouble() * 73049),
				TimeSpan = new TimeSpan((long)(this.gen.NextDouble() * 36000000000)),
				Guid = Guid.NewGuid(),
				String = this.GenerateRandomString(MaxStringLength),
				ShortString = this.GenerateRandomString(10)
			};

			Result.CIString = Result.ShortString;

			switch (this.gen.Next(4))
			{
				case 0:
					Result.NormalEnum = NormalEnum.Option1;
					break;

				case 1:
					Result.NormalEnum = NormalEnum.Option2;
					break;

				case 2:
					Result.NormalEnum = NormalEnum.Option3;
					break;

				case 3:
					Result.NormalEnum = NormalEnum.Option4;
					break;
			}

			Result.FlagsEnum = (FlagsEnum)this.gen.Next(16);

			return Result;
		}

		protected string GenerateRandomString(int MaxStringLength)
		{
			int i, c = this.gen.Next(10, MaxStringLength);
			char[] ch = new char[c];

			for (i = 0; i < c; i++)
				ch[i] = (char)this.gen.Next(32, 127);

			return new string(ch);
		}

		protected Default CreateDefault(int MaxStringLength)
		{
			Default Result = new()
			{
				Boolean1 = this.gen.Next(2) == 1,
				Boolean2 = this.gen.Next(2) == 1,
				Byte = (byte)(this.gen.NextDouble() * 256),
				Short = (short)(this.gen.NextDouble() * ((double)short.MaxValue - (double)short.MinValue + 1) + short.MinValue),
				Int = (int)(this.gen.NextDouble() * ((double)int.MaxValue - (double)int.MinValue + 1) + int.MinValue),
				Long = (long)(this.gen.NextDouble() * ((double)long.MaxValue - (double)long.MinValue + 1) + long.MinValue),
				SByte = (sbyte)(this.gen.NextDouble() * ((double)sbyte.MaxValue - (double)sbyte.MinValue + 1) + sbyte.MinValue),
				UShort = (ushort)(this.gen.NextDouble() * ((double)short.MaxValue + 1)),
				UInt = (uint)(this.gen.NextDouble() * ((double)short.MaxValue + 1)),
				ULong = (ulong)(this.gen.NextDouble() * ((double)short.MaxValue + 1)),
				Char = (char)(this.gen.Next(char.MaxValue)),
				Decimal = (decimal)this.gen.NextDouble(),
				Double = this.gen.NextDouble(),
				Single = (float)this.gen.NextDouble(),
				DateTime = new DateTime(1900, 1, 1).AddDays(this.gen.NextDouble() * 73049),
				TimeSpan = new TimeSpan((long)(this.gen.NextDouble() * 36000000000)),
				Guid = Guid.NewGuid(),
				String = this.GenerateRandomString(MaxStringLength)
			};

			switch (this.gen.Next(4))
			{
				case 0:
					Result.NormalEnum = NormalEnum.Option1;
					break;

				case 1:
					Result.NormalEnum = NormalEnum.Option2;
					break;

				case 2:
					Result.NormalEnum = NormalEnum.Option3;
					break;

				case 3:
					Result.NormalEnum = NormalEnum.Option4;
					break;
			}

			Result.FlagsEnum = (FlagsEnum)this.gen.Next(16);

			return Result;
		}
	}
}
