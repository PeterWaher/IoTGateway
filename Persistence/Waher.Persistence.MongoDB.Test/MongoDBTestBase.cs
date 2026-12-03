using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Bson;
using MongoDB.Driver;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;
using Waher.Persistence.Processors;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	public abstract class MongoDBTestBase
	{
		protected string databaseName;
		protected MongoDBProvider provider;
		protected MongoClientSettings settings;
		protected MongoDBProviderOptions options;
		protected const string Records = "Records";

		[TestInitialize]
		public void OpenDatabase()
		{
			this.databaseName = "WaherMongoTest_" + Guid.NewGuid().ToString("N");
			this.settings = MongoClientSettings.FromConnectionString(Environment.GetEnvironmentVariable("MONGODB_TEST_URI") ?? "mongodb://127.0.0.1:27017");
			this.settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
			this.options = new() { EncryptionKey = RandomNumberGenerator.GetBytes(32) };
			this.provider = new(this.settings, this.databaseName, "Default", this.options);
		}

		[TestCleanup]
		public async Task CloseDatabase()
		{
			await this.provider.Stop();
			await this.provider.Client.DropDatabaseAsync(this.databaseName);
			this.provider.Client.Dispose();
		}

		[CollectionName(Records), Index(nameof(Group), "-" + nameof(Rank))]
		public class Record
		{
			[ObjectId]
			public Guid Id { get; set; }
			[ShortName("g")]
			public string Group { get; set; }
			public int Rank { get; set; }
			[DefaultValue(7)]
			public int Priority { get; set; } = 7;
			public CaseInsensitiveString Title { get; set; }
			[ShortName("d")]
			public Detail Detail { get; set; }
		}

		public class Detail
		{
			[ShortName("v")]
			public string Value { get; set; }
		}

		public class Derived : Record
		{
			public string Extra { get; set; }
		}

		public class DefaultRecord
		{
			[ObjectId]
			public byte[] Id;
			public string Name;
		}

		public class RefRecord
		{
			[ObjectId]
			public string Id;

			[ByReference]
			public Record Target;
		}

		protected static Record Row(int Rank, string Group = "a") => new() { Rank = Rank, Group = Group, Title = "MiXeD" };
	}
}
