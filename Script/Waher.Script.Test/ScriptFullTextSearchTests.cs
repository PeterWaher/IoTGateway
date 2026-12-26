using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence;
using Waher.Persistence.FullTextSearch;
using Waher.Persistence.FullTextSearch.PropertyEvaluators;
using Waher.Script.Abstraction.Elements;

namespace Waher.Script.Test
{
	[TestClass]
	public class ScriptFullTextSearchTests
	{
		[ClassInitialize]
		public static async Task Initialize(TestContext _)
		{
			await Database.Clear("Test");
			await (await Database.GetDictionary("TestIndex")).ClearAsync();

			await Database.Clear("FullTextSearchObjects");
			await Database.Clear("FullTextSearchFiles");
			await (await Database.GetDictionary("FullTextSearchCollections")).ClearAsync();
		}

		[TestMethod]
		[Priority(1)]
		public async Task Test_01_FtsCollection_1()
		{
			Assert.AreEqual(true, await Test("FtsCollection('TestIndex','Test')"));
		}

		[TestMethod]
		[Priority(2)]
		public async Task Test_02_FtsCollection_2()
		{
			Assert.AreEqual(false, await Test("FtsCollection('TestIndex','Test')"));
		}

		[TestMethod]
		[Priority(3)]
		public async Task Test_03_AddFtsProperties_1()
		{
			Assert.AreEqual(true, await Test("AddFtsProperties('Test',[Parse('\"Hello World nr \"+Str(P1)'),(Obj)->Obj.P2,'P3','P4'])"));
		}

		[TestMethod]
		[Priority(4)]
		public async Task Test_04_AddFtsProperties_2()
		{
			Assert.AreEqual(false, await Test("AddFtsProperties('Test',[Parse('\"Hello World nr \"+Str(P1)'),(Obj)->Obj.P2,'P3','P4'])"));
		}

		[TestMethod]
		[Priority(5)]
		public async Task Test_05_RemoveFtsProperties_1()
		{
			Assert.AreEqual(true, await Test("RemoveFtsProperties('Test',['P4'])"));
		}

		[TestMethod]
		[Priority(6)]
		public async Task Test_06_RemoveFtsProperties_2()
		{
			Assert.AreEqual(false, await Test("RemoveFtsProperties('Test',['P4'])"));
		}

		[TestMethod]
		[Priority(7)]
		public async Task Test_07_GetFtsProperties_1()
		{
			object Obj = await Test("GetFtsProperties('Test')");
			PropertyDefinition Def;
			Array Properties;

			Assert.IsNotNull(Properties = Obj as Array);
			Assert.AreEqual(3, Properties.Length);

			Assert.IsNotNull(Def = Properties.GetValue(0) as PropertyDefinition);
			Assert.AreEqual("\"Hello World nr \"+Str(P1)", Def.Definition);
			Assert.AreEqual(typeof(ExpressionEvaluator).FullName, Def.ExternalSource);
			Assert.AreEqual(PropertyType.External, Def.Type);

			Assert.IsNotNull(Def = Properties.GetValue(1) as PropertyDefinition);
			Assert.AreEqual("(Obj)->Obj.P2", Def.Definition);
			Assert.AreEqual(typeof(LambdaEvaluator).FullName, Def.ExternalSource);
			Assert.AreEqual(PropertyType.External, Def.Type);

			Assert.IsNotNull(Def = Properties.GetValue(2) as PropertyDefinition);
			Assert.AreEqual("P3", Def.Definition);
			Assert.AreEqual(null, Def.ExternalSource);
			Assert.AreEqual(PropertyType.Label, Def.Type);
		}

		[TestMethod]
		[Priority(8)]
		public async Task Test_08_GetFtsProperties_2()
		{
			object Obj = await Test("GetFtsProperties()");
			Dictionary<string, IElement> ByCollection;
			PropertyDefinition Def;
			Array Properties;

			Assert.IsNotNull(ByCollection = Obj as Dictionary<string, IElement>);
			Assert.AreEqual(1, ByCollection.Count);

			Assert.IsTrue(ByCollection.TryGetValue("Test", out IElement E));

			Assert.IsNotNull(Properties = E.AssociatedObjectValue as Array);
			Assert.AreEqual(3, Properties.Length);

			Assert.IsNotNull(Def = Properties.GetValue(0) as PropertyDefinition);
			Assert.AreEqual("\"Hello World nr \"+Str(P1)", Def.Definition);
			Assert.AreEqual(typeof(ExpressionEvaluator).FullName, Def.ExternalSource);
			Assert.AreEqual(PropertyType.External, Def.Type);

			Assert.IsNotNull(Def = Properties.GetValue(1) as PropertyDefinition);
			Assert.AreEqual("(Obj)->Obj.P2", Def.Definition);
			Assert.AreEqual(typeof(LambdaEvaluator).FullName, Def.ExternalSource);
			Assert.AreEqual(PropertyType.External, Def.Type);

			Assert.IsNotNull(Def = Properties.GetValue(2) as PropertyDefinition);
			Assert.AreEqual("P3", Def.Definition);
			Assert.AreEqual(null, Def.ExternalSource);
			Assert.AreEqual(PropertyType.Label, Def.Type);
		}

		[TestMethod]
		[Priority(9)]
		public async Task Test_09_GetFtsCollections_1()
		{
			object Obj = await Test("GetFtsCollections('TestIndex')");
			Array Collections;

			Assert.IsNotNull(Collections = Obj as Array);
			Assert.AreEqual(1, Collections.Length);
			Assert.AreEqual("Test", Collections.GetValue(0));
		}

		[TestMethod]
		[Priority(10)]
		public async Task Test_10_GetFtsCollections_2()
		{
			object Obj = await Test("GetFtsCollections()");
			Dictionary<string, IElement> ByCollection;
			Array Collections;

			Assert.IsNotNull(ByCollection = Obj as Dictionary<string, IElement>);
			Assert.AreEqual(1, ByCollection.Count);

			Assert.IsTrue(ByCollection.TryGetValue("TestIndex", out IElement E));

			Assert.IsNotNull(Collections = E.AssociatedObjectValue as Array);
			Assert.AreEqual(1, Collections.Length);
			Assert.AreEqual("Test", Collections.GetValue(0));
		}

		[TestMethod]
		[Priority(11)]
		public async Task Test_11_Insert_Search_1()
		{
			object Obj = await Test("insert into Test object {'P1':1,'P2':'Kilroy was here.','P3':'Pelé contains an accent.','P4':'Fitzroy also'};Sleep(1000);Search('TestIndex','+Kilroy -Fitzroy +\"Hello World 1\" +Pele',false)");
			Array ResultSet;

			Assert.IsNotNull(ResultSet = Obj as Array);
			Assert.IsTrue(ResultSet.Length > 0);
		}

		[TestMethod]
		[Priority(12)]
		public async Task Test_12_Reindex_Search_1()
		{
			object Obj = await Test("insert into Test object {'P1':1,'P2':'Kilroy was here.','P3':'Pelé contains an accent.','P4':'Fitzroy also'};Sleep(1000);ReindexFts('TestIndex');Sleep(1000);Search('TestIndex','+Kilroy -Fitzroy +\"Hello World 1\" +Pele',false)");
			Array ResultSet;

			Assert.IsNotNull(ResultSet = Obj as Array);
			Assert.IsTrue(ResultSet.Length > 0);
		}

		[TestMethod]
		[Priority(13)]
		public async Task Test_13_FtsFolder_Search_1()
		{
			object Obj = await Test("FtsFolder('TestIndex','Files',true);Sleep(1000);Search('TestIndex','+Kilroy -Fitzroy',false)");
			Array ResultSet;

			Assert.IsNotNull(ResultSet = Obj as Array);
			Assert.IsTrue(ResultSet.Length >= 10, "Only " + ResultSet.Length.ToString() + " objects found. Expected at least 10.");
		}

		[TestMethod]
		[Priority(14)]
		public async Task Test_14_FtsFile_Search_1()
		{
			object Obj = await Test("Search('TestIndex','+Kilroy -Fitzroy',false)");
			Array ResultSet;

			Assert.IsNotNull(ResultSet = Obj as Array);
			int c = ResultSet.Length;

			Obj = await Test("FtsFile('TestIndex','File/1.txt');Sleep(1000);Search('TestIndex','+Kilroy -Fitzroy',false)");
			Assert.IsNotNull(ResultSet = Obj as Array);

			Assert.AreEqual(c + 1, ResultSet.Length);
		}

		[TestMethod]
		[Priority(15)]
		public async Task Test_15_Reindex_Search_2()
		{
			int NrFound = await Count("Search('TestIndex','+Kilroy',false)");
			Assert.IsTrue(NrFound > 0);

			await (await Database.GetDictionary("TestIndex")).ClearAsync();
			Assert.AreEqual(0, await Count("Search('TestIndex','Kilroy',false)"));

			double NrObjects = (double)await Test("ReindexFts()");
			Assert.IsTrue(NrObjects >= NrFound, "Only " + NrObjects.ToString() + " objects reindexed. Expected at least " + NrFound.ToString() + ".");
			Assert.AreEqual(NrFound, await Count("Search('TestIndex','Kilroy',false)"));
		}

		private static async Task<int> Count(string Script)
		{
			return ((Array)await Test(Script)).Length;
		}

		[TestMethod]
		[Priority(16)]
		public Task Test_16_SimultaneousEvaluations_Lambda()
		{
			return TestSimultaneousEvaluations(new LambdaEvaluator(), "(Obj)->(Sleep(20);Obj.P2)");
		}

		[TestMethod]
		[Priority(17)]
		public Task Test_17_SimultaneousEvaluations_Expression()
		{
			return TestSimultaneousEvaluations(new ExpressionEvaluator(), "Sleep(20);P2");
		}

		private static async Task TestSimultaneousEvaluations(IPropertyEvaluator Evaluator, string Definition)
		{
			await Evaluator.Prepare(Definition);

			List<Task<object>> Evaluations = [];
			int i;

			for (i = 0; i < 10; i++)
				Evaluations.Add(Evaluator.Evaluate(new TestObject() { P2 = "Text " + i.ToString() }));

			object[] Values = await Task.WhenAll(Evaluations);

			for (i = 0; i < 10; i++)
				Assert.AreEqual("Text " + i.ToString(), Values[i]);

			Assert.AreEqual("Last", await Evaluator.Evaluate(new TestObject() { P2 = "Last" }));
		}

		private class TestObject
		{
			public string P2 { get; set; }
		}

		private static async Task<object> Test(string Script)
		{
			Variables v = new();
			Expression Exp = new(Script);
			object Obj = await Exp.EvaluateAsync(v);

			return Obj;
		}
	}
}
