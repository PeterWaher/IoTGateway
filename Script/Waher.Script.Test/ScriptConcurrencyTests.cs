using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Persistence.FullTextSearch;
using Waher.Persistence.FullTextSearch.PropertyEvaluators;
using Waher.Script.Exceptions;

namespace Waher.Script.Test
{
	/// <summary>
	/// Parsed script is often kept, and evaluated by different threads at the same time. Requests to a web server, for
	/// instance, have their own variables, but can share the same parsed script. Values from one evaluation must never be used
	/// in another.
	/// </summary>
	[TestClass]
	public class ScriptConcurrencyTests
	{
		private const int NrTasks = 8;

		private static async Task RunInParallel(Func<int, Task> Action)
		{
			Task[] Tasks = new Task[NrTasks];

			for (int i = 0; i < NrTasks; i++)
			{
				int Index = i;
				Tasks[i] = Task.Run(() => Action(Index));
			}

			await Task.WhenAll(Tasks);
		}

		[TestMethod]
		[DataRow("X.Trim()")]
		[DataRow("System.String.Concat(X,\"\")")]
		[DataRow("D:={\"a\":X};V:=null;D.TryGetValue(\"a\",V);V")]
		[DataRow("[X,X].Trim()[0]")]
		[DataRow("X.Substring([0,1])[0]")]
		[DataRow("F:=X.ToUpperInvariant;F()")]
		[DataRow("Create(System.Text.StringBuilder,X).ToString()")]
		[DataRow("Create(System.Collections.Generic.KeyValuePair,System.String,System.String,X,\"\").Key")]
		public async Task Test_01_SharedScript(string Script)
		{
			Expression Exp = new(Script);

			await RunInParallel(async (Index) =>
			{
				string Value = "VALUE" + Index.ToString();
				Variables Variables = new() { ["X"] = Value };

				for (int i = 0; i < 5000; i++)
					Assert.AreEqual(Value, await Exp.EvaluateAsync(Variables));
			});
		}

		[TestMethod]
		[Timeout(30000)]
		public async Task Test_02_RecursiveCreate()
		{
			Expression Exp = new("F(n):=(if n<=0 then \"\" else Create(System.Text.StringBuilder,F(n-1)+\"x\").ToString());F(5)");
			Assert.AreEqual("xxxxx", await Exp.EvaluateAsync(new Variables()));
		}

		[TestMethod]
		public async Task Test_03_CreateDifferentTypes()
		{
			Expression Exp = new("Create(System.Collections.Generic.KeyValuePair,A,B,X,Y)");
			Variables Variables = [];

			for (int i = 0; i < 2; i++)
			{
				Variables["A"] = typeof(string);
				Variables["B"] = typeof(int);
				Variables["X"] = "a";
				Variables["Y"] = 1;

				Assert.AreEqual(new System.Collections.Generic.KeyValuePair<string, int>("a", 1), await Exp.EvaluateAsync(Variables));

				Variables["A"] = typeof(bool);
				Variables["B"] = typeof(string);
				Variables["X"] = true;
				Variables["Y"] = "b";

				Assert.AreEqual(new System.Collections.Generic.KeyValuePair<bool, string>(true, "b"), await Exp.EvaluateAsync(Variables));
			}
		}

		[TestMethod]
		public async Task Test_04_MethodOfOtherInstance()
		{
			Expression Exp = new("F:=X.ToUpperInvariant;F()");

			Assert.AreEqual("A", await Exp.EvaluateAsync(new Variables() { ["X"] = "a" }));
			Assert.AreEqual("B", await Exp.EvaluateAsync(new Variables() { ["X"] = "b" }));
		}

		[TestMethod]
		public async Task Test_05_MethodOfInstanceAndType()
		{
			Expression Exp = new("X.IsNormalized()");

			Assert.IsTrue((bool)await Exp.EvaluateAsync(new Variables() { ["X"] = "a" }));

			ScriptRuntimeException ex = await Assert.ThrowsExactlyAsync<ScriptRuntimeException>(
				() => Exp.EvaluateAsync(new Variables() { ["X"] = typeof(string) }));

			Assert.Contains("Invalid number or type of parameters.", ex.Message);
		}

		public class ObjectWithHiddenValue
		{
			public string Hidden { private get; set; } = "Hidden value";
		}

		[TestMethod]
		public async Task Test_06_PropertyNotAccessible()
		{
			Expression Exp = new("X.Hidden");
			Variables Variables = new() { ["X"] = new ObjectWithHiddenValue() };

			for (int i = 0; i < 3; i++)
			{
				ScriptRuntimeException ex = await Assert.ThrowsExactlyAsync<ScriptRuntimeException>(
					() => Exp.EvaluateAsync(Variables));

				Assert.Contains("Property not accessible: Hidden", ex.Message);
			}
		}

		[TestMethod]
		public async Task Test_07_Update()
		{
			Expression Insert = new("insert into ConcurrentUpdates (Key,Value) values (K,0)");
			Expression Update = new("update ConcurrentUpdates set Value=V where Key=K");
			Expression Select = new("select top 1 Value from ConcurrentUpdates where Key=K");

			await Database.Clear("ConcurrentUpdates");

			for (int i = 0; i < NrTasks; i++)
				await Insert.EvaluateAsync(new Variables() { ["K"] = i });

			await RunInParallel(async (Index) =>
			{
				Variables Variables = new() { ["K"] = Index };

				for (int i = 1; i <= 50; i++)
				{
					Variables["V"] = 1000 * Index + i;

					Assert.AreEqual(1.0, await Update.EvaluateAsync(Variables));
					Assert.AreEqual(1000.0 * Index + i, Convert.ToDouble(await Select.EvaluateAsync(Variables)));
				}
			});
		}

		public class ObjectWithTitle
		{
			public string Title { get; set; }
		}

		[TestMethod]
		[DataRow(typeof(ExpressionEvaluator), "s:=Title;s.Trim()")]
		[DataRow(typeof(LambdaEvaluator), "(Obj)->(s:=Obj.Title;s.Trim())")]
		public async Task Test_08_FullTextSearchProperties(Type EvaluatorType, string Definition)
		{
			IPropertyEvaluator Evaluator = (IPropertyEvaluator)Activator.CreateInstance(EvaluatorType);
			await Evaluator.Prepare(Definition);

			await RunInParallel(async (Index) =>
			{
				ObjectWithTitle Object = new() { Title = "Title " + Index.ToString() };

				for (int i = 0; i < 2000; i++)
					Assert.AreEqual(Object.Title, await Evaluator.Evaluate(Object));
			});
		}
	}
}
