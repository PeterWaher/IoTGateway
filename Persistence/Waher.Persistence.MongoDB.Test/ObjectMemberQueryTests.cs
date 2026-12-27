using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Core.Events;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;
using Waher.Script;
using Waher.Script.Abstraction.Elements;

namespace Waher.Persistence.MongoDB.Test
{
	/// <summary>
	/// Tests searches on members of type object. If BSON cannot represent the type of a value, the value is stored in a document
	/// together with the name of its type.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class ObjectMemberQueryTests : MongoDBTestBase
	{
		private const string Holders = "Holders";

		// Names have the same order as values, since MongoDB compares the names.
		public enum Mode { Auto, Off, On }

		[Flags]
		public enum Bits { A = 1, B = 2 }

		[CollectionName(Holders), Index(nameof(Group), nameof(Value))]
		public class Holder
		{
			[ObjectId]
			public Guid Id;
			public string Group;
			public int Nr;
			[ShortName("v")]
			public object Value;
			public IElement Element;
		}

		/// <summary>
		/// Two values of each type, in ascending order.
		/// </summary>
		private static readonly (object, object)[] values =
		[
			("a", "b"),
			(false, true),
			(1, 2),
			(1L, 2L),
			(1.5, 2.5),
			(1.5M, 2.5M),
			(new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc)),
			((byte)1, (byte)2),
			((sbyte)1, (sbyte)2),
			((short)1, (short)2),
			((ushort)1, (ushort)2),
			(1U, 2U),
			(1UL, 2UL),
			(1.5F, 2.5F),
			('a', 'b'),
			(TimeSpan.FromHours(1), TimeSpan.FromHours(2)),
			(Mode.Auto, Mode.On),
			(Bits.A, Bits.A | Bits.B),
			(new DateTimeOffset(2026, 12, 24, 0, 0, 0, TimeSpan.FromHours(1)), new DateTimeOffset(2026, 12, 24, 0, 0, 0, TimeSpan.Zero)),
			(Guid.Parse("0d3f2b1c-6f14-4236-b216-d4c27305ed19"), Guid.Parse("f38cf86a-6f14-4236-b216-d4c27305ed19")),
			(ObjectId.Parse("0d3f2b1c6f144236b216d4c2"), ObjectId.Parse("f38cf86a6f144236b216d4c2"))
		];

		private Task Insert(string Group, params object[] Values)
		{
			return this.provider.Insert(Values.Select((Value, Nr) => new Holder() { Group = Group, Nr = Nr, Value = Value }).ToArray());
		}

		/// <summary>
		/// Checks what objects are found, when searching by class or by collection.
		/// </summary>
		/// <param name="Group">Group of objects.</param>
		/// <param name="Filter">Filter</param>
		/// <param name="Expected">Numbers of objects expected to be found.</param>
		private async Task Check(string Group, Filter Filter, params int[] Expected)
		{
			await this.CheckClass(Group, Filter, Expected);

			foreach (Filter InGroup in Variants(Group, Filter))
			{
				IEnumerable<object> Objects = await this.provider.Find(Holders, 0, 100, InGroup, "Nr");
				CollectionAssert.AreEqual(Expected, Objects.Select(Obj => ((Holder)Obj).Nr).ToArray(), Group + ", by collection: " + InGroup);

				IEnumerable<GenericObject> Generic = await this.provider.Find<GenericObject>(Holders, 0, 100, InGroup, "Nr");
				CollectionAssert.AreEqual(Expected, Generic.Select(Obj => (int)Obj["Nr"]).ToArray(), Group + ", generic: " + InGroup);
			}
		}

		private async Task CheckClass(string Group, Filter Filter, params int[] Expected)
		{
			foreach (Filter InGroup in Variants(Group, Filter))
			{
				IEnumerable<Holder> Found = await this.provider.Find<Holder>(0, 100, InGroup, "Nr");
				CollectionAssert.AreEqual(Expected, Found.Select(Obj => Obj.Nr).ToArray(), Group + ", by class: " + InGroup);
			}
		}

		/// <summary>
		/// Filters with the same result. The first is evaluated by MongoDB, the second by the provider.
		/// </summary>
		private static Filter[] Variants(string Group, Filter Filter)
		{
			return
			[
				new FilterAnd(new FilterFieldEqualTo("Group", Group), Filter),
				new FilterAnd(new FilterFieldEqualTo("Group", Group), new FilterOr(Filter, new FilterCustom<object>(_ => false)))
			];
		}

		[TestMethod]
		public async Task Test_01_ValuesOfAllTypesAreFound()
		{
			foreach ((object Value, object Larger) in values)
			{
				string Group = Value.GetType().Name;
				await this.Insert(Group, Value, Larger, null, Value);

				Filter Equal = new FilterFieldEqualTo("v", Value);
				Filter NotEqual = new FilterFieldNotEqualTo("v", Value);

				await this.Check(Group, Equal, 0, 3);
				await this.Check(Group, NotEqual, 1, 2);
				await this.Check(Group, new FilterNot(Equal), 1, 2);
				await this.Check(Group, new FilterNot(NotEqual), 0, 3);
				await this.Check(Group, new FilterAnd(Equal, new FilterFieldGreaterThan("Nr", 0)), 3);
				await this.Check(Group, new FilterOr(Equal, new FilterFieldEqualTo("Nr", 2)), 0, 2, 3);
				await this.Check(Group, new FilterFieldGreaterThan("v", Value), 1);
				await this.Check(Group, new FilterFieldGreaterOrEqualTo("v", Value), 0, 1, 3);
				await this.Check(Group, new FilterFieldLesserThan("v", Larger), 0, 3);
				await this.Check(Group, new FilterFieldLesserOrEqualTo("v", Value), 0, 3);
				await this.CheckClass(Group, new FilterFieldEqualTo(nameof(Holder.Value), Value), 0, 3);
			}
		}

		[TestMethod]
		public async Task Test_02_ValuesStoredByEarlierVersionsAreFound()
		{
			// Versions before 3.0.0 only stored the value. Versions 3.0.0-3.0.2 included the version of the assembly in the name of the type.
			Guid Id = Guid.Parse("0d3f2b1c-6f14-4236-b216-d4c27305ed19");
			ObjectId Id2 = ObjectId.Parse("0d3f2b1c6f144236b216d4c2");
			(object, BsonValue, object)[] Values =
			[
				(Id, Id.ToString(), Guid.Parse("f38cf86a-6f14-4236-b216-d4c27305ed19")),
				(Id2, Id2, ObjectId.Parse("f38cf86a6f144236b216d4c2")),
				(TimeSpan.FromHours(1), "01:00:00", TimeSpan.FromHours(2)),
				(Mode.Auto, "Auto", Mode.On),
				('a', "a", 'b'),
				((byte)5, 5, (byte)6),
				(1.5F, 1.5, 2.5F)
			];

			foreach ((object Value, BsonValue Stored, object Larger) in Values)
			{
				string Group = Value.GetType().Name;
				await this.Insert(Group, Value, Larger);

				BsonDocument Typed = new() { { "_valueType", Value.GetType().AssemblyQualifiedName }, { "_value", Stored } };
				await this.provider.GetCollection(Holders).InsertManyAsync(new[] { Stored, Typed }.Select((v, i) =>
					new BsonDocument { { "_type", typeof(Holder).FullName }, { "Group", Group }, { "Nr", i + 2 }, { "v", v } }));

				await this.Check(Group, new FilterFieldEqualTo("v", Value), 0, 2, 3);
				await this.Check(Group, new FilterFieldNotEqualTo("v", Value), 1);
				await this.Check(Group, new FilterFieldGreaterThan("v", Value), 1);
				await this.Check(Group, new FilterFieldLesserOrEqualTo("v", Value), 0, 2, 3);

				Holder Loaded = (await this.provider.Find<Holder>(0, 100, new FilterAnd(new FilterFieldEqualTo("Group", Group), new FilterFieldEqualTo("Nr", 3)))).Single();
				Assert.AreEqual(Value, Loaded.Value);
			}
		}

		[TestMethod]
		public async Task Test_03_NumbersAndStringsAreComparedAcrossTypes()
		{
			object[] Numbers = [(byte)5, (sbyte)5, (short)5, (ushort)5, 5, 5U, 5L, 5UL, 5F, 5.0, 5M];
			int[] Expected = Enumerable.Range(0, Numbers.Length).ToArray();
			await this.Insert("Numbers", [.. Numbers, (byte)4, 6]);

			foreach (object Number in Numbers)
			{
				await this.Check("Numbers", new FilterFieldEqualTo("v", Number), Expected);
				await this.Check("Numbers", new FilterFieldNotEqualTo("v", Number), Numbers.Length, Numbers.Length + 1);
				await this.Check("Numbers", new FilterFieldGreaterThan("v", Number), Numbers.Length + 1);
				await this.Check("Numbers", new FilterFieldLesserThan("v", Number), Numbers.Length);
			}

			Guid Id = Guid.NewGuid();
			await this.Insert("Strings", Id, Id.ToString(), Mode.On, "On", TimeSpan.FromHours(1), "01:00:00");

			foreach (object Value in new object[] { Id, Id.ToString() })
			{
				await this.Check("Strings", new FilterFieldEqualTo("v", Value), 0, 1);
				await this.Check("Strings", new FilterFieldNotEqualTo("v", Value), 2, 3, 4, 5);
			}

			foreach (object Value in new object[] { Mode.On, "On" })
				await this.Check("Strings", new FilterFieldEqualTo("v", Value), 2, 3);

			foreach (object Value in new object[] { TimeSpan.FromHours(1), "01:00:00" })
				await this.Check("Strings", new FilterFieldEqualTo("v", Value), 4, 5);
		}

		[TestMethod]
		public async Task Test_04_DatesAreComparedWithDatesHavingAnOffset()
		{
			DateTime TP = new(2026, 12, 24, 12, 0, 0, DateTimeKind.Utc);
			DateTimeOffset TPO = new DateTimeOffset(TP).ToOffset(TimeSpan.FromHours(5));
			await this.Insert("Dates", TP, TPO, TP.AddHours(1), TPO.AddHours(1), TP.AddHours(-1), TPO.AddHours(-1));

			foreach (object Value in new object[] { TP, TP.ToLocalTime(), TPO })
			{
				await this.CheckClass("Dates", new FilterFieldEqualTo("v", Value), 0, 1);
				await this.CheckClass("Dates", new FilterFieldNotEqualTo("v", Value), 2, 3, 4, 5);
				await this.CheckClass("Dates", new FilterFieldGreaterThan("v", Value), 2, 3);
				await this.CheckClass("Dates", new FilterFieldLesserOrEqualTo("v", Value), 0, 1, 4, 5);
			}

			await this.Check("Dates", new FilterFieldEqualTo("v", TPO), 0, 1);
		}

		[TestMethod]
		public async Task Test_05_CaseInsensitiveStrings()
		{
			await this.Insert("Strings", (CaseInsensitiveString)"Abc", "ABC", (CaseInsensitiveString)"b", "c", null, Mode.Off);

			await this.CheckClass("Strings", new FilterFieldEqualTo("v", (CaseInsensitiveString)"aBC"), 0, 1);
			await this.CheckClass("Strings", new FilterFieldNotEqualTo("v", (CaseInsensitiveString)"aBC"), 2, 3, 4, 5);
			await this.CheckClass("Strings", new FilterFieldGreaterThan("v", (CaseInsensitiveString)"B"), 3, 5);
			await this.CheckClass("Strings", new FilterFieldEqualTo("v", (CaseInsensitiveString)"off"), 5);
			await this.Check("Strings", new FilterFieldLikeRegEx("v", "[Aa].*"), 0, 1);
		}

		[TestMethod]
		public async Task Test_06_PagesAndSelectedObjects()
		{
			foreach (object Value in new object[] { Guid.NewGuid(), ObjectId.GenerateNewId(), (byte)5 })
			{
				string Group = Value.GetType().Name;
				await this.Insert(Group, Enumerable.Range(0, 25).Select(i => i % 5 == 4 ? null : Value).ToArray());
				int[] Expected = Enumerable.Range(0, 25).Where(i => i % 5 != 4).ToArray();
				Filter Filter = new FilterAnd(new FilterFieldEqualTo("Group", Group), new FilterFieldEqualTo("v", Value));

				foreach (string[] Order in new string[][] { ["Nr"], ["Value", "Nr"] })
				{
					List<int> Found = [];
					IPage<Holder> Page = await this.provider.FindFirst<Holder>(7, Filter, Order);
					Found.AddRange(Page.Items.Select(Obj => Obj.Nr));

					while (Page.More)
					{
						Page = await this.provider.FindNext(Page);
						Found.AddRange(Page.Items.Select(Obj => Obj.Nr));
					}

					CollectionAssert.AreEqual(Expected, Found);
				}

				Assert.AreEqual(1, (await this.provider.Find<Holder>(1, 1, Filter, "Nr")).Single().Nr);
				Assert.HasCount(20, await this.provider.FindDelete<Holder>(0, 100, Filter));
				await this.Check(Group, new FilterFieldNotEqualTo("Nr", -1), 4, 9, 14, 19, 24);
			}
		}

		[TestMethod]
		public async Task Test_07_ScriptElements()
		{
			Guid Id = Guid.NewGuid();
			await this.provider.Insert(new object[] { Id, 5.0, "a" }.Select((Value, Nr) =>
				new Holder() { Group = "Elements", Nr = Nr, Element = Expression.Encapsulate(Value) }).ToArray());

			await this.CheckClass("Elements", new FilterFieldEqualTo(nameof(Holder.Element), Id), 0);
			await this.CheckClass("Elements", new FilterFieldEqualTo(nameof(Holder.Element), (byte)5), 1);
			await this.CheckClass("Elements", new FilterFieldNotEqualTo(nameof(Holder.Element), Id), 1, 2);
		}

		[TestMethod]
		public async Task Test_08_IndexIsUsed()
		{
			const int NrObjects = 1000;
			Guid[] Ids = Enumerable.Range(0, NrObjects).Select(_ => Guid.NewGuid()).ToArray();
			ObjectId[] Ids2 = Enumerable.Range(0, NrObjects).Select(_ => ObjectId.GenerateNewId()).ToArray();
			await this.Insert("Ids", [.. Ids, .. Ids2]);

			BsonDocument Command = null;
			MongoClientSettings Settings = this.settings.Clone();
			Settings.ClusterConfigurator = Cluster => Cluster.Subscribe<CommandStartedEvent>(e =>
			{
				if (e.CommandName == "find")
					Command = new BsonDocument(e.Command.Where(Element => Element.Name is "find" or "filter" or "sort").Select(Element => Element.DeepClone()));
			});

			MongoDBProvider Provider = new(Settings, this.databaseName, "Default", this.options);
			try
			{
				foreach (object Id in new object[] { Ids[10], Ids2[20] })
				{
					Holder Found = (await Provider.Find<Holder>(0, 2, new FilterAnd(new FilterFieldEqualTo("Group", "Ids"), new FilterFieldEqualTo("v", Id)))).Single();
					Assert.AreEqual(Id, Found.Value);

					BsonDocument Plan = await this.provider.Client.GetDatabase(this.databaseName).RunCommandAsync<BsonDocument>(
						new BsonDocument { { "explain", Command }, { "verbosity", "executionStats" } });
					BsonDocument Statistics = Plan["executionStats"].AsBsonDocument;
					Assert.AreEqual(1, Statistics["nReturned"].ToInt32());
					Assert.IsTrue(Statistics["totalKeysExamined"].ToInt32() <= 10, Plan["queryPlanner"].ToString());
					Assert.IsTrue(Statistics["totalDocsExamined"].ToInt32() <= 10, Plan["queryPlanner"].ToString());
				}
			}
			finally
			{
				Provider.Client.Dispose();
			}
		}

		[TestMethod]
		public async Task Test_09_DictionaryEntriesAreRemovedByValue()
		{
			Guid Id = Guid.NewGuid();
			using IPersistentDictionary Dictionary = await this.provider.GetDictionary("Ids");

			await Dictionary.AddAsync("a", Id);
			await Dictionary.AddAsync("b", Id);
			await Dictionary.AddAsync("c", 5);

			// As stored until version 3.0.2
			await this.provider.GetCollection(DictionaryEntry.CollectionName).UpdateOneAsync(new BsonDocument("k", "b"), new BsonDocument("$set",
				new BsonDocument("v", new BsonDocument { { "_valueType", typeof(Guid).AssemblyQualifiedName }, { "_value", Id.ToString() } })));

			foreach (string Key in new string[] { "a", "b" })
			{
				Assert.AreEqual(Id, Dictionary[Key]);
				Assert.IsFalse(Dictionary.Remove(new KeyValuePair<string, object>(Key, Guid.NewGuid())));
				Assert.IsFalse(Dictionary.Remove(new KeyValuePair<string, object>(Key, Id.ToString())));
				Assert.IsTrue(Dictionary.Remove(new KeyValuePair<string, object>(Key, Id)));
			}

			Assert.IsFalse(Dictionary.Remove(new KeyValuePair<string, object>("c", (byte)5)));
			Assert.IsTrue(Dictionary.Remove(new KeyValuePair<string, object>("c", 5)));
			Assert.IsEmpty(Dictionary);
		}
	}
}
