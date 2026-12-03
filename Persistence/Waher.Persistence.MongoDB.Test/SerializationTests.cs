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
	}
}
