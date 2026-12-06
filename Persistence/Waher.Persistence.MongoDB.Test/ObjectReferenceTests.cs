using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class ObjectReferenceTests : PersistenceTestBase
	{
		[TestMethod]
		public async Task Test_01_PersistAndResolveObjectReferences()
		{
			ByReference Obj = new()
			{
				Default = this.CreateDefault(100),
				Simple = this.CreateSimple(100)
			};
			await this.Provider.Insert(Obj);
			Assert.HasCount(3, await this.Provider.Find("Default", 0, int.MaxValue));
			Assert.AreNotEqual(Guid.Empty, Obj.ObjectId);
			Assert.AreNotEqual(Guid.Empty, Obj.Default.ObjectId);
			Assert.AreNotEqual(Guid.Empty, Obj.Simple.ObjectId);
			ByReference Loaded = await this.Provider.TryLoadObject<ByReference>(Obj.ObjectId);
			Assert.IsNotNull(Loaded);
			AssertEqual(Loaded.Default, Obj.Default);
			AssertEqual(Loaded.Simple, Obj.Simple);
		}
	}
}
