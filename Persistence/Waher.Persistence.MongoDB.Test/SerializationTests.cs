using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using SkiaSharp;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Serialization;
using Waher.Persistence.Serialization;
using Waher.Test.MongoDB.Classes;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[DoNotParallelize]
	public class SerializationTests : MongoDBTestBase
	{
		public enum Mode : byte { Off, On }
		[Flags]
		public enum Bits : long { A = 1, B = 1L << 33 }
		private static readonly DateTimeOffset EpochOffset = new(2023, 4, 2, 12, 12, 0, TimeSpan.FromHours(-3));

		public static IEnumerable<object[]> ScalarValues()
		{
			object[] Values = [true, (byte)253, (sbyte)-125, (short)-31111, (ushort)64444, -1234567, uint.MaxValue,
				long.MinValue + 1, ulong.MaxValue, 0.1234567890123456789012345678m, -2.5f, 1.25d, 'ø', "Hello",
				new DateTime(1960, 1, 2, 3, 4, 5, 123, DateTimeKind.Utc), EpochOffset, TimeSpan.FromTicks(-12345),
				Guid.Parse("f38cf86a-6f14-4236-b216-d4c27305ed19"), (CaseInsensitiveString)"MiXeD", Mode.On, Bits.A | Bits.B];
			foreach (object Value in Values)
			{
				yield return [Value.GetType(), Value];
				if (Value.GetType().IsValueType)
					yield return [typeof(Nullable<>).MakeGenericType(Value.GetType()), Value];
			}
		}

		private object RoundTrip(Type Type, object Value)
		{
			IObjectSerializer Serializer = this.provider.GetObjectSerializer(Type);
			BsonDocument Doc = new();
			using (BsonDocumentWriter Writer = new(Doc))
			{
				Writer.WriteStartDocument();
				Writer.WriteName("v");
				Serializer.Serialize(Writer, true, true, Value);
				Writer.WriteEndDocument();
			}
			using BsonDocumentReader Reader = new(Doc);
			Reader.ReadStartDocument();
			Reader.ReadName();
			return Serializer.Deserialize(Reader, Reader.CurrentBsonType, true);
		}

		[TestMethod]
		[DynamicData(nameof(ScalarValues))]
		public void Test_01_ScalarsNullableValuesAndTheirArraysRoundTrip(Type Type, object Value)
		{
			Assert.AreEqual(Type, this.provider.GetObjectSerializer(Type).ValueType);
			Assert.AreEqual(Value, this.RoundTrip(Type, Value));
			bool Nullable = !Type.IsValueType || System.Nullable.GetUnderlyingType(Type) is not null;
			if (Nullable)
				Assert.IsNull(this.RoundTrip(Type, null));
			Array Values = Array.CreateInstance(Type, Nullable ? 2 : 1);
			Values.SetValue(Value, 0);
			CollectionAssert.AreEqual(Values, (Array)this.RoundTrip(Type.MakeArrayType(), Values));
		}

		[CollectionName("Rich"), NoBackup("Rebuildable"), ArchivingTime(nameof(ArchiveDays)), ObsoleteMethod(nameof(ReadLegacy))]
		public class Rich
		{
			[ObjectId]
			public ObjectId Id;
			[Created]
			public DateTime Created;
			[Updated]
			public DateTime Updated;
			[ShortName("s")]
			public CaseInsensitiveString Text;
			public Dictionary<string, int[]> Map;
			public SortedDictionary<string, Detail> Sorted;
			public Regex Pattern;
			public BsonJavaScriptWithScope Script;
			public BsonRegularExpression NativePattern;
			public BsonBinaryData Binary;
			public int[][] Jagged;
			public object Any;
			[IgnoreMember]
			public string Ignored;
			public int ArchiveDays;
			[IgnoreMember]
			public Dictionary<string, object> Legacy;
			public Task ReadLegacy(Dictionary<string, object> Fields)
			{
				this.Legacy = Fields;
				return Task.CompletedTask;
			}

		}

		[TestMethod]
		public async Task Test_02_NativeTypesMapsAndPersistenceAttributesRoundTrip()
		{
			Rich R = new() { Text = "Hello", Map = new() { ["a.b"] = [1, 2], ["$literal"] = null },
				Sorted = new() { ["key"] = new() { Value = "nested" } },
				Pattern = new Regex("a+b", RegexOptions.IgnoreCase), NativePattern = new("x", "m"),
				Script = new("return x;", new BsonDocument("x", 5)),
				Binary = new BsonBinaryData([0, 1, 255], BsonBinarySubType.UserDefined),
				Jagged = [[1], [], null], Any = EpochOffset, ArchiveDays = 10, Ignored = "discard" };
			await this.provider.Insert(R);
			BsonDocument Doc = await this.provider.GetCollection("Rich").Find(new BsonDocument()).SingleAsync();
			Assert.IsFalse(Doc.Contains("Ignored"));
			Assert.AreEqual("hello", Doc["s_L"].AsString);
			Assert.AreEqual(BsonType.JavaScriptWithScope, Doc["Script"].BsonType);
			Assert.AreEqual(BsonType.RegularExpression, Doc["Pattern"].BsonType);
			Assert.AreNotEqual(default, R.Created);
			Assert.AreEqual(R.Created, R.Updated);
			await this.provider.GetCollection("Rich").UpdateOneAsync(new BsonDocument("_id", R.Id), new BsonDocument("$set", new BsonDocument("old", 42)));
			Rich Loaded = await this.provider.TryLoadObject<Rich>(R.Id);
			Assert.AreEqual(42, Loaded.Legacy["old"]);
			CollectionAssert.AreEqual(new[] { 1, 2 }, Loaded.Map["a.b"]);
			Assert.IsNull(Loaded.Map["$literal"]);
			Assert.AreEqual("nested", Loaded.Sorted["key"].Value);
			Assert.AreEqual(R.Script, Loaded.Script);
			Assert.AreEqual(R.Binary, Loaded.Binary);
			Assert.AreEqual(R.NativePattern, Loaded.NativePattern);
			Assert.IsTrue(Loaded.Pattern.IsMatch("AAB"));
			Assert.IsInstanceOfType<DateTimeOffset>(Loaded.Any);
			Assert.AreEqual(EpochOffset.Offset, ((DateTimeOffset)Loaded.Any).Offset);
			Assert.IsNull(Loaded.Jagged[2]);
			DateTime Created = Loaded.Created;
			await this.provider.Update(Loaded);
			Assert.AreEqual(Created, Loaded.Created);
			Assert.IsTrue(Loaded.Updated >= Created);
			Assert.Contains("Rich", this.provider.GetExcludedCollections());
			GenericObject Generic = await this.provider.Generalize(Loaded);
			Assert.AreEqual("Rich", Generic.CollectionName);
			Assert.AreEqual(10, Generic.ArchivingTime);
			Assert.AreEqual(R.Id, ((Rich)await this.provider.Specialize(Generic)).Id);
			Assert.IsNull(await this.provider.Generalize(null));
			Assert.IsNull(await this.provider.Specialize(null));
		}

		[TestMethod]
		public void Test_03_DriverMemberMetadataUsesThePersistedFieldAndNominalType()
		{
			ObjectSerializer Serializer = this.provider.GetObjectSerializerEx(typeof(Record));
			Assert.IsTrue(Serializer.TryGetMemberSerializationInfo("Group", out BsonSerializationInfo Group));
			Assert.AreEqual("g", Group.ElementName);
			Assert.AreEqual(typeof(string), Group.NominalType);
			Assert.IsTrue(Serializer.TryGetMemberSerializationInfo("Id", out BsonSerializationInfo Id));
			Assert.AreEqual("_id", Id.ElementName);
			Assert.IsFalse(Serializer.TryGetMemberSerializationInfo("missing", out _));
			Assert.IsTrue(Serializer.TryGetFieldValue("Group", Row(2), out object Value));
			Assert.AreEqual("a", Value);
			Assert.AreEqual("d.v", Serializer.ToShortName("Detail.Value"));
		}

		[TestMethod]
		public void Test_04_ImagesAndBitmapsRetainDimensionsAndPixelValues()
		{
			using SKBitmap Bitmap = new(2, 3);
			Bitmap.Erase(SKColors.Blue);
			Bitmap.SetPixel(0, 1, SKColors.Red);
			using SKBitmap Copy = (SKBitmap)this.RoundTrip(typeof(SKBitmap), Bitmap);
			Assert.AreEqual(SKColors.Red, Copy.GetPixel(0, 1));
			Assert.AreEqual(SKColors.Blue, Copy.GetPixel(1, 2));
			using SKImage Image = SKImage.FromBitmap(Bitmap);
			using SKImage Restored = (SKImage)this.RoundTrip(typeof(SKImage), Image);
			Assert.AreEqual(2, Restored.Width);
			Assert.AreEqual(3, Restored.Height);
		}

		public class SecretRecord
		{
			[ObjectId]
			public string Id;
			[Encrypted(160)]
			public CaseInsensitiveString Password;
			[Encrypted]
			public byte[] Bytes;
		}

		[TestMethod]
		public async Task Test_05_EncryptedFieldsUsePaddingAndFreshAuthenticatedCiphertext()
		{
			SecretRecord Item = new() { Password = "PrivateValue", Bytes = [1, 2, 3] };
			await this.provider.Insert(Item);
			IMongoCollection<BsonDocument> Col = this.provider.DefaultCollection;
			BsonDocument Filter = new("_id", ObjectId.Parse(Item.Id));
			BsonDocument Doc = await Col.Find(Filter).SingleAsync();
			Assert.IsFalse(Doc.Contains("Password_L"));
			Assert.DoesNotContain("PrivateValue", Doc.ToJson());
			byte[] First = Doc["Password"].AsBsonBinaryData.Bytes;
			Assert.IsTrue(First.Length >= 160);
			await this.provider.Update(Item);
			Doc = await Col.Find(Filter).SingleAsync();
			Assert.IsFalse(First.SequenceEqual(Doc["Password"].AsBsonBinaryData.Bytes));
			MongoDBProvider Reopened = new(this.settings, this.databaseName, "Default", this.options);
			try
			{
				SecretRecord Read = await Reopened.TryLoadObject<SecretRecord>(Item.Id);
				Assert.AreEqual("PrivateValue", Read.Password.Value);
				CollectionAssert.AreEqual(Item.Bytes, Read.Bytes);
			}
			finally
			{
				Reopened.Client.Dispose();
			}
			byte[] Damaged = Doc["Password"].AsBsonBinaryData.Bytes.ToArray();
			Damaged[^1] ^= 1;
			await Col.UpdateOneAsync(Filter, new BsonDocument("$set", new BsonDocument("Password", new BsonBinaryData(Damaged, BsonBinarySubType.UserDefined))));
			await Assert.ThrowsAsync<CryptographicException>(() => this.provider.TryLoadObject<SecretRecord>(Item.Id));
			MongoDBProvider Unkeyed = new(this.settings, this.databaseName, "Default");
			try
			{
				SecretRecord Failed = new() { Password = "must fail" };
				await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => Unkeyed.Insert(Failed));
				Assert.IsNull(Failed.Id);
			}
			finally
			{
				Unkeyed.Client.Dispose();
			}
		}

		[Flags]
		public enum UnsignedBits : ulong
		{
			First = 1,
			Last = 1UL << 63
		}

		public class NumericRecord
		{
			[ObjectId]
			public ObjectId Id;
			public decimal Amount;
			public ulong Counter;
			public Guid Reference;
			public DateTime Timestamp;
			public DateTimeOffset Offset;
			public DateTimeOffset? NullableOffset;
			public float Single;
			public double Double;
			public Bits Flags;
			public UnsignedBits? UnsignedFlags;
		}

		[TestMethod]
		public async Task Test_06_GeneratedSerializerReadsLegacyAndCurrentBsonValues()
		{
			ObjectId Id = ObjectId.GenerateNewId();
			ObjectId Reference = ObjectId.GenerateNewId();
			DateTime Timestamp = new(1960, 1, 2, 3, 4, 5, 123, DateTimeKind.Utc);
			BsonDocument Legacy = new()
			{
				{ "_id", Id },
				{ "_type", typeof(NumericRecord).FullName },
				{ "Amount", 1.5 },
				{ "Counter", -1L },
				{ "Reference", Reference },
				{ "Timestamp", Timestamp },
				{ "Offset", EpochOffset.ToString() },
				{ "Flags", 1 },
				{ "UnsignedFlags", 1 }
			};
			await this.provider.DefaultCollection.InsertOneAsync(Legacy);
			NumericRecord Item = await this.provider.TryLoadObject<NumericRecord>(Id);
			Assert.AreEqual(1.5m, Item.Amount);
			Assert.AreEqual(ulong.MaxValue, Item.Counter);
			Assert.AreEqual(GeneratedObjectSerializerBase.ObjectIdToGuid(Reference), Item.Reference);
			Assert.AreEqual(Timestamp, Item.Timestamp);
			Assert.IsTrue(Item.Offset.EqualsExact(EpochOffset));
			Assert.AreEqual(Bits.A, Item.Flags);
			Assert.AreEqual(UnsignedBits.First, Item.UnsignedFlags);

			Item.Amount = 0.1234567890123456789012345678m;
			Item.Flags |= Bits.B;
			Item.UnsignedFlags |= UnsignedBits.Last;
			await this.provider.Update(Item);
			BsonDocument Doc = await this.provider.DefaultCollection.Find(new BsonDocument("_id", Id)).SingleAsync();
			Assert.AreEqual(BsonType.Decimal128, Doc["Amount"].BsonType);
			Assert.AreEqual(BsonType.Decimal128, Doc["Counter"].BsonType);
			Assert.AreEqual(BsonType.Int64, Doc["Flags"].BsonType);
			Assert.AreEqual(BsonType.Decimal128, Doc["UnsignedFlags"].BsonType);
			NumericRecord Loaded = await this.provider.TryLoadObject<NumericRecord>(Id);
			Assert.AreEqual(Item.Amount, Loaded.Amount);
			Assert.AreEqual(Item.Counter, Loaded.Counter);
			Assert.AreEqual(Item.Reference, Loaded.Reference);
			Assert.AreEqual(Timestamp, Loaded.Timestamp);
			Assert.IsTrue(Loaded.Offset.EqualsExact(EpochOffset));
			Assert.AreEqual(Item.Flags, Loaded.Flags);
			Assert.AreEqual(Item.UnsignedFlags, Loaded.UnsignedFlags);
		}

		public class AttributeDefaults
		{
			[ObjectId]
			public ObjectId Id;

			[DefaultValue(11)]
			public int Count;

			[DefaultValue(Mode.On)]
			public Mode Mode;

			[DefaultValue(1.5f)]
			public float Factor;

			[DefaultValue('\n')]
			public char Separator;

			[Created]
			public DateTime? Created;

			[Updated]
			public DateTimeOffset? Updated;
		}

		[TestMethod]
		public async Task Test_07_DeclaredDefaultsAndNullableTimestamps()
		{
			BsonSerializer.LookupSerializer<AttributeDefaults>();
			AttributeDefaults Item = new() { Count = 11, Mode = Mode.On, Factor = 1.5f, Separator = '\n' };
			await this.provider.Insert(Item);
			Assert.IsTrue(Item.Created.HasValue);
			Assert.AreEqual(Item.Created.Value, Item.Updated.Value.UtcDateTime);
			BsonDocument Doc = await this.provider.DefaultCollection.Find(new BsonDocument("_id", Item.Id)).SingleAsync();
			Assert.IsFalse(Doc.Contains("Count"));
			Assert.IsFalse(Doc.Contains("Mode"));
			Assert.IsFalse(Doc.Contains("Factor"));
			Assert.IsFalse(Doc.Contains("Separator"));
			AttributeDefaults Read = await this.provider.TryLoadObject<AttributeDefaults>(Item.Id);
			Assert.AreEqual(Item.Count, Read.Count);
			Assert.AreEqual(Item.Mode, Read.Mode);
			Assert.AreEqual(Item.Factor, Read.Factor);
			Assert.AreEqual(Item.Separator, Read.Separator);
			Assert.AreEqual(Item.Created, Read.Created);
			Assert.AreEqual(Item.Updated, Read.Updated);
		}

		public class InheritedSecret : SecretRecord
		{
			[Encrypted]
			public string Message;
		}

		[TestMethod]
		public async Task Test_08_InheritedEncryptedMembersAndLegacyPlaintext()
		{
			InheritedSecret Item = new() { Password = "inherited", Bytes = [1], Message = "derived" };
			await this.provider.Insert(Item);
			SecretRecord Result = (await this.provider.Find<SecretRecord>(0, 1)).Single();
			Assert.IsInstanceOfType<InheritedSecret>(Result);
			Assert.AreEqual("inherited", Result.Password.Value);
			Assert.AreEqual("derived", ((InheritedSecret)Result).Message);
			ObjectId LegacyId = ObjectId.GenerateNewId();
			await this.provider.DefaultCollection.InsertOneAsync(new BsonDocument
			{
				{ "_id", LegacyId },
				{ "_type", typeof(SecretRecord).FullName },
				{ "Password", "legacy" },
				{ "Bytes", new BsonBinaryData(new byte[] { 2, 3 }) }
			});
			SecretRecord Legacy = await this.provider.TryLoadObject<SecretRecord>(LegacyId);
			Assert.AreEqual("legacy", Legacy.Password.Value);
			CollectionAssert.AreEqual(new byte[] { 2, 3 }, Legacy.Bytes);
		}

		[TestMethod]
		public async Task Test_09_OffsetComparisonsUseInstantsAcrossStorageFormats()
		{
			NumericRecord SameInstant = new() { Offset = EpochOffset.ToOffset(TimeSpan.FromHours(9)) };
			NumericRecord Later = new() { Offset = EpochOffset.AddMinutes(10) };
			await this.provider.Insert(SameInstant, Later);
			ObjectId LegacyId = ObjectId.GenerateNewId();
			await this.provider.DefaultCollection.InsertOneAsync(new BsonDocument
			{
				{ "_id", LegacyId },
				{ "_type", typeof(NumericRecord).FullName },
				{ "Offset", EpochOffset.ToString() }
			});
			IEnumerable<NumericRecord> Equal = await this.provider.Find<NumericRecord>(0, 10, new FilterFieldEqualTo("Offset", EpochOffset));
			CollectionAssert.AreEquivalent(new[] { SameInstant.Id, LegacyId }, Equal.Select(Item => Item.Id).ToArray());
			IEnumerable<NumericRecord> Greater = await this.provider.Find<NumericRecord>(0, 10, new FilterFieldGreaterThan("Offset", EpochOffset));
			Assert.AreEqual(Later.Id, Greater.Single().Id);
		}

		public class Number<T> where T : struct
		{
			public T Value;
			public T? Optional;
		}

		[TestMethod]
		public void Test_10_NumericReadersAndGeneratedMembersAcceptBsonRepresentations()
		{
			this.CheckNumber<sbyte>(1, sbyte.MinValue, sbyte.MaxValue,
				GeneratedObjectSerializerBase.ReadSByte, GeneratedObjectSerializerBase.ReadNullableSByte);
			this.CheckNumber<byte>(1, byte.MinValue, byte.MaxValue,
				GeneratedObjectSerializerBase.ReadByte, GeneratedObjectSerializerBase.ReadNullableByte);
			this.CheckNumber<short>(1, short.MinValue, short.MaxValue,
				GeneratedObjectSerializerBase.ReadInt16, GeneratedObjectSerializerBase.ReadNullableInt16);
			this.CheckNumber<ushort>(1, ushort.MinValue, ushort.MaxValue,
				GeneratedObjectSerializerBase.ReadUInt16, GeneratedObjectSerializerBase.ReadNullableUInt16);
			this.CheckNumber<int>(1, int.MinValue, int.MaxValue,
				GeneratedObjectSerializerBase.ReadInt32, GeneratedObjectSerializerBase.ReadNullableInt32);
			this.CheckNumber<uint>(1, uint.MinValue, uint.MaxValue,
				GeneratedObjectSerializerBase.ReadUInt32, GeneratedObjectSerializerBase.ReadNullableUInt32);
			this.CheckNumber<long>(1, long.MinValue, long.MaxValue,
				GeneratedObjectSerializerBase.ReadInt64, GeneratedObjectSerializerBase.ReadNullableInt64);
			this.CheckNumber<ulong>(1, ulong.MinValue, ulong.MaxValue,
				GeneratedObjectSerializerBase.ReadUInt64, GeneratedObjectSerializerBase.ReadNullableUInt64);
			this.CheckNumber<decimal>(1, decimal.MinValue, decimal.MaxValue,
				GeneratedObjectSerializerBase.ReadDecimal, GeneratedObjectSerializerBase.ReadNullableDecimal);
			this.CheckNumber<float>(1, float.MinValue, float.MaxValue,
				GeneratedObjectSerializerBase.ReadSingle, GeneratedObjectSerializerBase.ReadNullableSingle);
			this.CheckNumber<double>(1, double.MinValue, double.MaxValue,
				GeneratedObjectSerializerBase.ReadDouble, GeneratedObjectSerializerBase.ReadNullableDouble);
			this.CheckNumber<bool>(true, false, true,
				GeneratedObjectSerializerBase.ReadBoolean, GeneratedObjectSerializerBase.ReadNullableBoolean);
		}

		private void CheckNumber<T>(T One, T Min, T Max, Func<IBsonReader, BsonType, T> Read,
			Func<IBsonReader, BsonType, T?> ReadNullable) where T : struct
		{
			IObjectSerializer Scalar = this.provider.GetObjectSerializer(typeof(T));
			IObjectSerializer Nullable = this.provider.GetObjectSerializer(typeof(T?));
			List<BsonValue> Values = [true, new BsonDecimal128(1), 1.0, 1, 1L];
			if (typeof(T) != typeof(bool))
				Values.Add("1");

			foreach (BsonValue Value in Values)
			{
				this.CheckNumberValue(Value, One, Read, ReadNullable, Scalar, Nullable);
			}

			this.CheckNumberValue(BsonMinKey.Value, Min, Read, ReadNullable, Scalar, Nullable);
			this.CheckNumberValue(BsonMaxKey.Value, Max, Read, ReadNullable, Scalar, Nullable);
			Assert.IsNull(ReadBson(BsonNull.Value, ReadNullable));
			Assert.IsNull(ReadBson(BsonNull.Value, (Reader, Type) => Nullable.Deserialize(Reader, Type, true)));
			Assert.ThrowsExactly<ArgumentException>(() => ReadBson(new BsonDocument(), Read));

			Number<T> Number = new() { Value = Max, Optional = Min };
			Number<T> Copy = (Number<T>)this.RoundTrip(typeof(Number<T>), Number);
			Assert.AreEqual(Max, Copy.Value);
			Assert.AreEqual(Min, Copy.Optional);
			Number.Optional = null;
			Copy = (Number<T>)this.RoundTrip(typeof(Number<T>), Number);
			Assert.IsNull(Copy.Optional);
		}

		private void CheckNumberValue<T>(BsonValue Value, T Expected, Func<IBsonReader, BsonType, T> Read,
			Func<IBsonReader, BsonType, T?> ReadNullable, IObjectSerializer Scalar, IObjectSerializer Nullable) where T : struct
		{
			Assert.AreEqual(Expected, ReadBson(Value, Read));
			Assert.AreEqual(Expected, ReadBson(Value, ReadNullable));
			Assert.AreEqual(Expected, ReadBson(Value, (Reader, Type) => Scalar.Deserialize(Reader, Type, true)));
			Assert.AreEqual(Expected, ReadBson(Value, (Reader, Type) => Nullable.Deserialize(Reader, Type, true)));
		}

		private static T ReadBson<T>(BsonValue Value, Func<IBsonReader, BsonType, T> Read)
		{
			using BsonDocumentReader Reader = new(new BsonDocument("v", Value));
			Reader.ReadStartDocument();
			Reader.ReadName();
			T Result = Read(Reader, Reader.CurrentBsonType);
			Assert.AreEqual(BsonType.EndOfDocument, Reader.ReadBsonType());
			Reader.ReadEndDocument();
			return Result;
		}

		[TestMethod]
		public void Test_11_TextDateBinaryAndArrayReaderCompatibility()
		{
			DateTime Timestamp = new(2022, 4, 6, 10, 0, 0, DateTimeKind.Utc);
			BsonDateTime BsonTime = new(Timestamp);
			Assert.AreEqual(Timestamp, ReadBson(BsonTime, GeneratedObjectSerializerBase.ReadDateTime));
			Assert.AreEqual(Timestamp, ReadBson(BsonTime, GeneratedObjectSerializerBase.ReadNullableDateTime));
			Assert.IsNull(ReadBson(BsonNull.Value, GeneratedObjectSerializerBase.ReadNullableDateTime));
			BsonDocument Offset = new()
			{
				{ "tz", EpochOffset.Offset.ToString() },
				{ "tp", DateTime.SpecifyKind(EpochOffset.DateTime, DateTimeKind.Utc) },
				{ "extra", true }
			};
			Assert.IsTrue(ReadBson(Offset, GeneratedObjectSerializerBase.ReadDateTimeOffset).EqualsExact(EpochOffset));
			Assert.AreEqual(EpochOffset, ReadBson(Offset, GeneratedObjectSerializerBase.ReadNullableDateTimeOffset));
			Assert.IsNull(ReadBson(BsonNull.Value, GeneratedObjectSerializerBase.ReadNullableDateTimeOffset));
			TimeSpan Span = TimeSpan.FromSeconds(321);
			Assert.AreEqual(Span, ReadBson(Span.ToString(), GeneratedObjectSerializerBase.ReadTimeSpan));
			Assert.AreEqual(Span, ReadBson(Span.ToString(), GeneratedObjectSerializerBase.ReadNullableTimeSpan));
			Assert.IsNull(ReadBson(BsonNull.Value, GeneratedObjectSerializerBase.ReadNullableTimeSpan));
			Guid Guid = new("292a5e21-207b-455a-91ef-5990fb6cd613");
			Assert.AreEqual(Guid, ReadBson(Guid.ToString(), GeneratedObjectSerializerBase.ReadGuid));
			Assert.AreEqual(Guid, ReadBson(Guid.ToString(), GeneratedObjectSerializerBase.ReadNullableGuid));
			Assert.IsNull(ReadBson(BsonNull.Value, GeneratedObjectSerializerBase.ReadNullableGuid));
			Assert.IsFalse(GeneratedObjectSerializerBase.TryConvertToObjectId(Guid, out _));
			ObjectId Id = ObjectId.GenerateNewId();
			Assert.IsTrue(GeneratedObjectSerializerBase.TryConvertToObjectId(GeneratedObjectSerializerBase.ObjectIdToGuid(Id), out ObjectId Converted));
			Assert.AreEqual(Id, Converted);
			Assert.AreEqual('A', ReadBson("ABC", GeneratedObjectSerializerBase.ReadChar));
			Assert.AreEqual('A', ReadBson(65, GeneratedObjectSerializerBase.ReadNullableChar));
			Assert.IsNull(ReadBson(BsonNull.Value, GeneratedObjectSerializerBase.ReadNullableChar));
			Assert.AreEqual(Mode.On, ReadBson("On", (Reader, Type) => GeneratedObjectSerializerBase.ReadNullableEnum(Reader, Type, typeof(Mode))));

			BsonJavaScriptWithScope Script = new("return x;", new BsonDocument("x", 1));
			Assert.AreEqual(Script.Code, ReadBson(Script, GeneratedObjectSerializerBase.ReadString));
			foreach (Type Type in new[] { typeof(string), typeof(CaseInsensitiveString) })
			{
				IObjectSerializer Serializer = this.provider.GetObjectSerializer(Type);
				Assert.AreEqual(Script.Code, ReadBson(Script, (Reader, DataType) => Serializer.Deserialize(Reader, DataType, true)).ToString());
			}

			byte[] Bytes = [1, 2, 3];
			BsonBinaryData Binary = new(Bytes);
			CollectionAssert.AreEqual(Bytes, ReadBson(Binary, GeneratedObjectSerializerBase.ReadByteArray));
			CollectionAssert.AreEqual(new[] { 1, 2, 3 }, ReadBson(Binary, (Reader, Type) => GeneratedObjectSerializerBase.ReadArray<int>(this.provider, Reader, Type)));
			BsonDocument Arrays = new();
			using (BsonDocumentWriter Writer = new(Arrays))
			{
				Writer.WriteStartDocument();
				Writer.WriteName("Typed");
				GeneratedObjectSerializerBase.WriteArray(this.provider, Writer, new[] { 1, 2 });
				Writer.WriteName("Untyped");
				GeneratedObjectSerializerBase.WriteArray(typeof(string), this.provider, Writer, new string[] { "v", null });
				Writer.WriteEndDocument();
			}
			CollectionAssert.AreEqual(new[] { 1, 2 }, ReadBson(Arrays["Typed"], (Reader, Type) => GeneratedObjectSerializerBase.ReadArray<int>(this.provider, Reader, Type)));
			CollectionAssert.AreEqual(new string[] { "v", null }, ReadBson(Arrays["Untyped"], (Reader, Type) => GeneratedObjectSerializerBase.ReadArray(typeof(string), this.provider, Reader, Type)));
		}

		[TestMethod]
		public async Task Test_12_ClosedGenericTypesSurviveUntypedReads()
		{
			Number<int> Item = new() { Value = 3, Optional = 4 };
			await this.provider.Insert(Item);
			MongoDBProvider Reopened = new(this.settings, this.databaseName, "Default");
			try
			{
				object Loaded = (await Reopened.Find("Default", 0, 1)).Single();
				Assert.IsInstanceOfType<Number<int>>(Loaded);
				Assert.AreEqual(3, ((Number<int>)Loaded).Value);
				GenericObject Generic = await Reopened.Generalize(Loaded);
				object Specialized = await Reopened.Specialize(Generic);
				Assert.IsInstanceOfType<Number<int>>(Specialized);
				Assert.AreEqual(4, ((Number<int>)Specialized).Optional);
			}
			finally
			{
				await Reopened.Stop();
				Reopened.Client.Dispose();
			}
		}
		[TestMethod]
		public async Task Test_13_TimestampsAndFloatingPointValuesRetainTheirStoragePrecision()
		{
			DateTime[] Times = [DateTime.MinValue, DateTime.UnixEpoch.AddTicks(-10001), DateTime.UnixEpoch.AddTicks(-1),
				DateTime.UnixEpoch.AddTicks(9999).ToLocalTime(), new DateTime(9000, 6, 15).AddTicks(9999), DateTime.MaxValue];
			float[] Singles = [float.Epsilon, -0.0f, float.MaxValue, 0.1f, float.MinValue, -float.Epsilon];
			double[] Doubles = [double.Epsilon, -0.0d, double.MaxValue, Math.BitIncrement(1.0), double.MinValue, -double.Epsilon];

			for (int i = 0; i < Times.Length; i++)
			{
				DateTime WallTime = DateTime.SpecifyKind(i == 0 || i == Times.Length - 1 ? DateTime.UnixEpoch : Times[i], DateTimeKind.Unspecified);
				DateTimeOffset Offset = new(WallTime, TimeSpan.FromMinutes(i % 2 == 0 ? 345 : -210));
				NumericRecord Item = new() { Timestamp = Times[i], Offset = Offset, NullableOffset = Offset, Single = Singles[i], Double = Doubles[i] };
				await this.provider.Insert(Item);
				NumericRecord Loaded = await this.provider.TryLoadObject<NumericRecord>(Item.Id);

				DateTime Utc = Times[i] == DateTime.MinValue || Times[i] == DateTime.MaxValue ? Times[i] : Times[i].ToUniversalTime();
				long Ticks = Utc.Ticks - DateTime.UnixEpoch.Ticks;
				Assert.AreEqual(Utc.Ticks - Ticks % TimeSpan.TicksPerMillisecond, Loaded.Timestamp.Ticks);
				Assert.AreEqual(DateTimeKind.Utc, Loaded.Timestamp.Kind);

				Ticks = WallTime.Ticks - DateTime.UnixEpoch.Ticks;
				DateTimeOffset Expected = new(WallTime.AddTicks(-(Ticks % TimeSpan.TicksPerMillisecond)), Offset.Offset);
				Assert.IsTrue(Expected.EqualsExact(Loaded.Offset));
				Assert.IsTrue(Expected.EqualsExact(Loaded.NullableOffset.Value));
				// The BSON document writer normalizes signed zero. Every numeric value must still compare exactly.
				Assert.AreEqual(Singles[i], Loaded.Single);
				Assert.AreEqual(Doubles[i], Loaded.Double);

				Assert.IsTrue((await this.provider.Find<NumericRecord>(0, int.MaxValue,
					new FilterFieldEqualTo(nameof(Item.Timestamp), Times[i]))).Any(Found => Found.Id == Item.Id));
			}
		}
		[TypeName(TypeNameSerialization.FullName)]
		public class EncryptedPropertyRecord : SecretRecord
		{
			[Encrypted, ShortName("note")]
			public string Message { get; set; }
		}

		[TestMethod]
		public async Task Test_14_EncryptedPropertiesRemainCiphertextInGenericReads()
		{
			EncryptedPropertyRecord Item = new()
			{
				Message = "A message with its original casing.",
				Password = "MiXeD Password",
				Bytes = [1, 2, 3, 4]
			};
			await this.provider.Insert(Item);

			string Collection = await this.provider.GetCollection(Item);
			BsonDocument Stored = await this.provider.GetCollection(Collection).Find(new BsonDocument("_id", ObjectId.Parse(Item.Id))).SingleAsync();
			Assert.AreEqual(typeof(EncryptedPropertyRecord).FullName, Stored["_type"].AsString);
			Assert.DoesNotContain(Item.Message, Stored.ToJson());
			Assert.IsFalse(Stored.Contains("Password_L"));

			MongoDBProvider Unkeyed = new(this.settings, this.databaseName, "Default");
			try
			{
				foreach (MongoDBProvider Reader in new[] { this.provider, Unkeyed })
				{
					GenericObject Generic = await Reader.TryLoadObject<GenericObject>(Collection, Item.Id);
					Assert.IsNotNull(Generic);
					Assert.AreEqual(typeof(EncryptedPropertyRecord).FullName, Generic.TypeName);
					foreach (string Name in new[] { "note", nameof(Item.Password), nameof(Item.Bytes) })
					{
						BsonBinaryData Raw = Stored[Name].AsBsonBinaryData;
						BsonBinaryData Encrypted = Assert.IsInstanceOfType<BsonBinaryData>(Generic[Name]);
						Assert.AreEqual(BsonBinarySubType.UserDefined, Raw.SubType, Name);
						Assert.AreEqual(Raw.SubType, Encrypted.SubType, Name);
						CollectionAssert.AreEqual(Raw.Bytes, Encrypted.Bytes, Name);
					}
				}

				EncryptedPropertyRecord Typed = await this.provider.TryLoadObject<EncryptedPropertyRecord>(Collection, Item.Id);
				Assert.IsNotNull(Typed);
				Assert.AreEqual(Item.Message, Typed.Message);
				Assert.AreEqual(Item.Password.Value, Typed.Password.Value);
				CollectionAssert.AreEqual(Item.Bytes, Typed.Bytes);

				EncryptedPropertyRecord Automatic = Assert.IsInstanceOfType<EncryptedPropertyRecord>(await this.provider.TryLoadObject(Collection, Item.Id));
				Assert.AreEqual(Item.Message, Automatic.Message);
				await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => Unkeyed.TryLoadObject<EncryptedPropertyRecord>(Collection, Item.Id));
			}
			finally
			{
				await Unkeyed.Stop();
				Unkeyed.Client.Dispose();
			}
		}

		[TestMethod]
		public void Test_15_ObjectIdsAreExtendedWithZeroesAndGuidsTruncated()
		{
			ObjectId Id = ObjectId.Parse("0102030405060708090a0b0c");
			Guid Guid = new([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 0, 0, 0, 0]);

			Assert.AreEqual(Guid, GeneratedObjectSerializerBase.ObjectIdToGuid(Id));
			Assert.AreEqual(Id, GeneratedObjectSerializerBase.GuidToObjectId(Guid));
			Assert.IsTrue(GeneratedObjectSerializerBase.TryConvertToObjectId(Guid, out ObjectId Converted));
			Assert.AreEqual(Id, Converted);
			Assert.AreEqual(Guid.Empty, GeneratedObjectSerializerBase.ObjectIdToGuid(ObjectId.Empty));
			Assert.AreEqual(ObjectId.Empty, GeneratedObjectSerializerBase.GuidToObjectId(Guid.Empty));

			object[] Values = [Id, Id.ToString(), Id.ToString().ToUpper(), Id.ToByteArray(), Guid, Guid.ToString(), Guid.ToString().ToUpper(),
				Guid.ToString("N"), Guid.ToString("B"), Guid.ToByteArray()];
			foreach (object Value in Values)
				Assert.AreEqual(Id, GeneratedObjectSerializerBase.ToObjectId(Value));

			for (int i = 12; i < 16; i++)
			{
				byte[] Bin = Guid.ToByteArray();
				Bin[i] = 1;
				Guid TooLong = new(Bin);

				Assert.IsFalse(GeneratedObjectSerializerBase.TryConvertToObjectId(TooLong, out Converted));
				Assert.AreEqual(ObjectId.Empty, Converted);
				Assert.Contains(TooLong.ToString(),
					Assert.ThrowsExactly<ArgumentException>(() => GeneratedObjectSerializerBase.GuidToObjectId(TooLong)).Message);

				foreach (object Value in new object[] { TooLong, TooLong.ToString(), Bin })
				{
					Assert.Contains(TooLong.ToString(),
						Assert.ThrowsExactly<ArgumentException>(() => GeneratedObjectSerializerBase.ToObjectId(Value)).Message);
				}
			}

			foreach (object Value in new object[] { string.Empty, "Hello", "0102030405060708090a0b", "0102030405060708090a0b0g", Array.Empty<byte>(), new byte[11], new byte[13], new byte[17] })
				Assert.Contains("Not a valid Object ID", Assert.ThrowsExactly<ArgumentException>(() => GeneratedObjectSerializerBase.ToObjectId(Value)).Message);

			Assert.ThrowsExactly<ArgumentNullException>(() => GeneratedObjectSerializerBase.ToObjectId(null));
			Assert.ThrowsExactly<NotSupportedException>(() => GeneratedObjectSerializerBase.ToObjectId(12));
		}

		[TestMethod]
		public async Task Test_16_CaseInsensitiveDefaultsInOtherNamespaces()
		{
			DefaultsInOtherNamespace Default = new();
			DefaultsInOtherNamespace Changed = new() { Empty = "Changed", Text = CaseInsensitiveString.Empty };
			await this.provider.Insert(Default, Changed);

			BsonDocument Stored = await this.provider.DefaultCollection.Find(new BsonDocument("_id",
				GeneratedObjectSerializerBase.GuidToObjectId(Default.ObjectId))).SingleAsync();
			Assert.IsFalse(Stored.Contains(nameof(Default.Empty)));
			Assert.IsFalse(Stored.Contains(nameof(Default.Text)));

			Default = await this.provider.TryLoadObject<DefaultsInOtherNamespace>(Default.ObjectId);
			Assert.AreEqual(string.Empty, Default.Empty.Value);
			Assert.AreEqual("Default \"Text\"", Default.Text.Value);

			Changed = await this.provider.TryLoadObject<DefaultsInOtherNamespace>(Changed.ObjectId);
			Assert.AreEqual("Changed", Changed.Empty.Value);
			Assert.AreEqual(string.Empty, Changed.Text.Value);
		}

		[CollectionName("Untyped"), TypeName(TypeNameSerialization.None)]
		public class UntypedSecretRecord : IEncryptedProperties
		{
			[ObjectId]
			public string Id;
			public string Name;
			[Encrypted]
			public string Secret;
			public string[] EncryptedProperties => [nameof(this.Secret)];
		}

		[TestMethod]
		public async Task Test_17_EncryptedPropertiesCanBeExportedAndImported()
		{
			EncryptedPropertyRecord Typed = new() { Message = "Message", Password = "PassWord", Bytes = [1, 2, 3] };
			UntypedSecretRecord Untyped = new() { Name = "Name", Secret = "Secret" };
			await this.provider.Insert(Typed);
			await this.provider.Insert(Untyped);

			ObjectExport Export = new();
			Assert.IsTrue(await this.provider.Export(Export, null));
			Assert.HasCount(2, Export.Objects);

			// Exports and ledgers do not depend on MongoDB. Encrypted values are not decrypted.
			foreach (GenericObject Exported in Export.Objects)
			{
				object Original = string.IsNullOrEmpty(Exported.TypeName) ? Untyped : Typed;
				string[] Encrypted = Original == Untyped ? [nameof(Untyped.Secret)] : ["note", nameof(Typed.Password), nameof(Typed.Bytes)];
				GenericObject Generalized = await this.provider.Generalize(Original);

				foreach (string Name in Encrypted)
				{
					Assert.IsTrue(Assert.IsInstanceOfType<byte[]>(Exported[Name]).Length > 29, Name);
					Assert.IsTrue(Assert.IsInstanceOfType<byte[]>(Generalized[Name]).Length > 29, Name);
				}
			}

			string TypedCollection = await this.provider.GetCollection(Typed);
			await this.provider.Clear(TypedCollection);
			await this.provider.Clear("Untyped");

			// Encrypted values can only be imported to a database with the same name, using the same key.
			MongoDBProvider OtherKey = new(this.settings, this.databaseName, "Default",
				new MongoDBProviderOptions { EncryptionKey = RandomNumberGenerator.GetBytes(32) });
			MongoDBProvider OtherName = new(this.settings, this.databaseName + "B", "Default", this.options);
			try
			{
				foreach (MongoDBProvider Other in new[] { OtherKey, OtherName })
				{
					foreach (GenericObject Exported in Export.Objects)
					{
						string Message = (await Assert.ThrowsExactlyAsync<CryptographicException>(() => Other.Insert((IEnumerable<object>)[Exported]))).Message;
						Assert.Contains("cannot be decrypted", Message);
						Assert.IsNull(await Other.TryLoadObject<GenericObject>(Exported.CollectionName, Exported.ObjectId));
					}
				}
			}
			finally
			{
				await OtherKey.Stop();
				OtherKey.Client.Dispose();
				await OtherName.Stop();
				await OtherName.Client.DropDatabaseAsync(this.databaseName + "B");
				OtherName.Client.Dispose();
			}

			foreach (GenericObject Exported in Export.Objects)
				await this.provider.Insert((IEnumerable<object>)[Exported]);

			EncryptedPropertyRecord Typed2 = await this.provider.TryLoadObject<EncryptedPropertyRecord>(TypedCollection, Typed.Id);
			Assert.AreEqual(Typed.Message, Typed2.Message);
			Assert.AreEqual(Typed.Password.Value, Typed2.Password.Value);
			CollectionAssert.AreEqual(Typed.Bytes, Typed2.Bytes);

			UntypedSecretRecord Untyped2 = await this.provider.TryLoadObject<UntypedSecretRecord>(Untyped.Id);
			Assert.AreEqual(Untyped.Name, Untyped2.Name);
			Assert.AreEqual(Untyped.Secret, Untyped2.Secret);
		}

		private sealed class ObjectExport : IDatabaseExport
		{
			private readonly List<KeyValuePair<string, object>> properties = [];
			private string collection;
			private string typeName;
			private Guid id;

			public List<GenericObject> Objects { get; } = [];
			public Task<bool> StartDatabase(IDatabaseProvider Provider) => Task.FromResult(true);
			public Task<bool> EndDatabase() => Task.FromResult(true);
			public Task<bool> StartCollection(string CollectionName)
			{
				this.collection = CollectionName;
				return Task.FromResult(true);
			}

			public Task<bool> EndCollection() => Task.FromResult(true);
			public Task<bool> StartIndex() => Task.FromResult(true);
			public Task<bool> EndIndex() => Task.FromResult(true);
			public Task<bool> ReportIndexField(string FieldName, bool Ascending) => Task.FromResult(true);
			public Task<string> StartObject(string ObjectId, string TypeName)
			{
				this.id = Guid.Parse(ObjectId);
				this.typeName = TypeName;
				this.properties.Clear();
				return Task.FromResult(ObjectId);
			}

			public Task<bool> EndObject()
			{
				this.Objects.Add(new GenericObject(this.collection, this.typeName, this.id, this.properties.ToArray()));
				return Task.FromResult(true);
			}

			public Task<bool> ReportProperty(string PropertyName, object PropertyValue)
			{
				this.properties.Add(new KeyValuePair<string, object>(PropertyName, PropertyValue));
				return Task.FromResult(true);
			}

			public Task<bool> ReportError(string Message) => throw new AssertFailedException(Message);
			public Task<bool> ReportException(Exception Exception) => throw new AssertFailedException(Exception.Message);
		}
	}
}
