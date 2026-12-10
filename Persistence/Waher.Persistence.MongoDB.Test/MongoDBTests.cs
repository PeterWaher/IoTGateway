using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Bson;
using MongoDB.Driver;
using Waher.Persistence.Filters;
using Waher.Runtime.Console;
using Waher.Runtime.Inventory;
using Waher.Things;
using Waher.Things.SensorData;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[DoNotParallelize]
	public class MongoDBTests
	{
		private static readonly string databaseName = "WaherMongoTest_" + Guid.NewGuid().ToString("N");
		private static MongoDBProvider provider;

		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(MongoDBProvider).Assembly, 
				typeof(MongoDBTests).Assembly, 
				typeof(Types).Assembly,
				typeof(ThingReference).Assembly,
				typeof(Database).Assembly,
				typeof(Waher.Content.Duration).Assembly,
				typeof(Waher.Script.Expression).Assembly);

			MongoClientSettings Settings = MongoClientSettings.FromConnectionString(
				Environment.GetEnvironmentVariable("MONGODB_TEST_URI") ?? "mongodb://127.0.0.1:27017");
			provider = new MongoDBProvider(Settings, databaseName, "Default");
			Database.Register(provider, false);
		}

		[AssemblyCleanup]
		public static async Task AssemblyCleanup()
		{
			await provider.Stop();
			await provider.Client.DropDatabaseAsync(databaseName);
			provider.Client.Dispose();
		}

		[TestMethod]
		public void Test_01_Serializer()
		{
			Assert.IsNotNull(((MongoDBProvider)Database.Provider).GetObjectSerializer(typeof(ThingReference)));
		}

		[TestMethod]
		public async Task Test_02_Insert()
		{
			ThingReference Node = new("Node1");
			await Database.Insert(Node);
			Assert.Contains("Node1", (await Database.Find<ThingReference>()).Select(Ref => Ref.NodeId));
		}

		[TestMethod]
		public async Task Test_03_InsertMany()
		{
			await Database.Insert(new ThingReference("Node2"), new ThingReference("Node3"), new ThingReference("Node4"));
			Assert.Contains("Node4", (await Database.Find<ThingReference>()).Select(Ref => Ref.NodeId));
		}

		[TestMethod]
		public async Task Test_04_InsertManyDifferent()
		{
			ThingReference Ref = new("Node1");
			DateTime TP = DateTime.Now;

			await Database.Insert(
				new QuantityField(Ref, TP, "Temperature", 12.3, 1, "°C", FieldType.Momentary, FieldQoS.AutomaticReadout, "TestModule", 1, 2, 3),
				new BooleanField(Ref, TP, "Error", false, FieldType.Status, FieldQoS.AutomaticReadout, "TestModule", 2),
				new DateTimeField(Ref, TP, "Last Battery Change", new DateTime(2016, 2, 13, 10, 50, 25), FieldType.Status, FieldQoS.AutomaticReadout, "TestModule", 3),
				new Int32Field(Ref, TP, "Nr Restarts", 123, FieldType.Status, FieldQoS.AutomaticReadout, "TestModule", 4),
				new TimeField(Ref, TP, "Time of day", TP.TimeOfDay, FieldType.Status, FieldQoS.AutomaticReadout, "TestModule", 5),
				new StringField(Ref, TP, "Serial Number", "1234567890", FieldType.Identity, FieldQoS.AutomaticReadout, "TestModule", 6));
			Assert.IsTrue((await Database.Find<Field>()).Any(Field => Field.Name == "Temperature"));
		}

		[TestMethod]
		public async Task Test_05_Find()
		{
			await Database.Insert(new ThingReference("FindSample"));
			IEnumerable<ThingReference> ThingReferences = await Database.Find<ThingReference>();
			Assert.IsTrue(ThingReferences.Any(Ref => Ref.NodeId == "FindSample"));

			foreach (ThingReference ThingReference in ThingReferences)
				ConsoleOut.WriteLine(ThingReference.ToString());
		}

		[TestMethod]
		public async Task Test_06_FindFilter()
		{
			await Database.Insert(new ThingReference("Node2"));
			IEnumerable<ThingReference> ThingReferences = await Database.Find<ThingReference>(new FilterFieldEqualTo("NodeId", "Node2"));
			Assert.IsTrue(ThingReferences.Any() && ThingReferences.All(Ref => Ref.NodeId == "Node2"));

			foreach (ThingReference ThingReference in ThingReferences)
				ConsoleOut.WriteLine(ThingReference.ToString());
		}

		[TestMethod]
		public async Task Test_07_FindFilterSort()
		{
			await Database.Insert(new ThingReference("Node2"), new ThingReference("Node3"));
			IEnumerable<ThingReference> ThingReferences = await Database.Find<ThingReference>(new FilterFieldLikeRegEx("NodeId", "Node(2|3)"), "-NodeId");
			Assert.AreEqual("Node3", ThingReferences.First().NodeId);
			Assert.AreEqual("Node2", ThingReferences.Last().NodeId);

			foreach (ThingReference ThingReference in ThingReferences)
				ConsoleOut.WriteLine(ThingReference.ToString());
		}

		[TestMethod]
		public async Task Test_08_FindInherited()
		{
			await Database.Insert(new BooleanField(new ThingReference("Node1"), DateTime.Now, "Inherited sample",
				true, FieldType.Status, FieldQoS.AutomaticReadout));
			IEnumerable<Field> Fields = await Database.Find<Field>();
			Assert.IsTrue(Fields.Any(Field => Field is BooleanField && Field.Name == "Inherited sample"));

			foreach (Field Field in Fields)
				ConsoleOut.WriteLine(Field.ToString());
		}

		[TestMethod]
		public async Task Test_09_Update()
		{
			await Database.Insert(new ThingReference("UpdateSample"));
			IEnumerable<ThingReference> ThingReferences = await Database.Find<ThingReference>();

			foreach (ThingReference ThingReference in ThingReferences)
				ThingReference.SourceId = "Source 1";

			await Database.Update(ThingReferences);

			ThingReferences = await Database.Find<ThingReference>();
			Assert.IsTrue(ThingReferences.All(Ref => Ref.SourceId == "Source 1"));

			foreach (ThingReference ThingReference in ThingReferences)
				ConsoleOut.WriteLine(ThingReference.ToString());
		}

		[TestMethod]
		public async Task Test_10_Delete()
		{
			await Database.Insert(new BooleanField(new ThingReference("Node1"), DateTime.Now, "Delete sample",
				true, FieldType.Status, FieldQoS.AutomaticReadout));
			IEnumerable<Field> Fields = await Database.Find<Field>();
			await Database.Delete(Fields);
			Assert.IsEmpty(await Database.Find<Field>());
		}

		[TestMethod]
		public async Task Test_11_Process()
		{
			await Database.Insert(new ThingReference("ProcessSample"));
			ConsoleOutProcessor<ThingReference> Processor = new();
			Assert.IsTrue(await Database.Process(Processor));
			Assert.IsTrue(Processor.Count > 0);
		}

		private class ConsoleOutProcessor<T> : IProcessor<T>
		{
			public ConsoleOutProcessor()
			{
			}

			public int Count { get; private set; }
			public bool IsAsynchronous => false;
			public bool Process(T Object)
			{
				this.Count++;
				ConsoleOut.WriteLine(Object.ToString());
				return true;
			}

			public Task<bool> ProcessAsync(T Object) => Task.FromResult(false);
			public bool Flush() => true;
			public Task<bool> FlushAsync() => Task.FromResult(true);
		}

		[TestMethod]
		public async Task Test_12_ProcessFilter()
		{
			await Database.Insert(new ThingReference("Node2"));
			ConsoleOutProcessor<ThingReference> Processor = new();
			Assert.IsTrue(await Database.Process(Processor,
				new FilterFieldEqualTo("NodeId", "Node2")));
			Assert.IsTrue(Processor.Count > 0);
		}

		[TestMethod]
		public async Task Test_13_ProcessFilterSort()
		{
			await Database.Insert(new ThingReference("Node2"), new ThingReference("Node3"));
			ConsoleOutProcessor<ThingReference> Processor = new();
			Assert.IsTrue(await Database.Process(Processor,
				new FilterFieldLikeRegEx("NodeId", "Node(2|3)"), "-NodeId"));
			Assert.IsTrue(Processor.Count > 0);
		}

		[TestMethod]
		public async Task Test_14_ProcessInherited()
		{
			await Database.Insert(new BooleanField(new ThingReference("Node1"), DateTime.Now, "Processor sample",
				true, FieldType.Status, FieldQoS.AutomaticReadout));
			ConsoleOutProcessor<Field> Processor = new();
			Assert.IsTrue(await Database.Process(Processor));
			Assert.IsTrue(Processor.Count > 0);
		}

		[TestMethod]
		public void Test_15_DefaultConnectionConstructors()
		{
			AssertConnectionSettings(new(databaseName, "Default"), new MongoClientSettings().Server, false);
			AssertConnectionSettings(new("127.0.0.1", databaseName, "Default"), new("127.0.0.1"), false);
			AssertConnectionSettings(new("127.0.0.1", 27018, databaseName, "Default"), new("127.0.0.1", 27018), false);
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public void Test_16_ConnectionConstructorsWithTlsOption(bool UseTls)
		{
			AssertConnectionSettings(new(databaseName, "Default", UseTls), new MongoClientSettings().Server, UseTls);
			AssertConnectionSettings(new("127.0.0.1", databaseName, "Default", UseTls), new("127.0.0.1"), UseTls);
			AssertConnectionSettings(new("127.0.0.1", 27018, databaseName, "Default", UseTls), new("127.0.0.1", 27018), UseTls);
		}

		private static void AssertConnectionSettings(MongoDBProvider Provider, MongoServerAddress Server, bool UseTls)
		{
			using MongoClient Client = Provider.Client;
			Assert.AreEqual(Server, Client.Settings.Server);
			Assert.AreEqual(UseTls, Client.Settings.UseTls);
			Assert.IsFalse(Client.Settings.AllowInsecureTls);
		}

		[TestMethod]
		public async Task Test_17_EncryptedConnection()
		{
			if (!provider.Client.Settings.UseTls)
				Assert.Inconclusive("Set MONGODB_TEST_URI to a TLS-enabled MongoDB server with a trusted certificate.");

			MongoUrl Url = new(Environment.GetEnvironmentVariable("MONGODB_TEST_URI"));
			MongoServerAddress Server = (await Url.ResolveAsync()).Servers.First();
			MongoDBProvider Secure = new(Server.Host, Server.Port, databaseName, "Default", true);
			using MongoClient Client = Secure.Client;
			BsonDocument Reply = await Client.GetDatabase(databaseName).RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
			Assert.AreEqual(1.0, Reply["ok"].ToDouble());
		}

	}
}
