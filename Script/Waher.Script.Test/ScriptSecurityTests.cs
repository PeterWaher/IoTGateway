using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Functions.Analytic;
using Waher.Script.Graphs;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Objects.Matrices;
using Waher.Script.Objects.VectorSpaces;
using Waher.Script.Operators.Assignments;
using Waher.Script.Operators.Membership;

namespace Waher.Script.Test
{
	/// <summary>
	/// Tests with script written by others, trying to end the process, or to avoid checks of what is permitted.
	/// </summary>
	[TestClass]
	public class ScriptSecurityTests
	{
		[TestMethod]
		[DataRow("1", 1)]
		[DataRow("1+2", 2)]
		[DataRow("1+2+3", 3)]
		[DataRow("1+2*3", 3)]
		[DataRow("a:=sin(1+2)", 4)]
		[DataRow("[1,2,[3,4]]", 3)]
		[DataRow("a.b.c", 3)]
		[DataRow("a;b;c;d", 2)]
		public void Test_01_Depth(string Script, int ExpectedDepth)
		{
			Assert.AreEqual(ExpectedDepth, new Expression(Script).Depth);
		}

		[TestMethod]
		public void Test_02_DepthOfLongScript()
		{
			StringBuilder sb = new();

			sb.Append('1');

			for (int i = 1; i < 2000; i++)
				sb.Append("+1");

			Assert.AreEqual(2000, new Expression(sb.ToString()).Depth);
		}

		[TestMethod]
		[DataRow("Evaluate('x:=1')", "x:=1")]
		[DataRow("eval('x:=1')", "x:=1")]
		[DataRow("Evaluate(\"Evaluate('x:=1')\")", "Evaluate('x:=1')", "x:=1")]
		[DataRow("Parse('x:=1')", "x:=1")]
		[DataRow("s:='x:=';Evaluate(s+'1')", "x:=1")]
		[DataRow("]]a((x:=1))b[[", "x:=1")]
		public async Task Test_03_NestedScript_Prohibited(string Script, params string[] ExpectedChecked)
		{
			List<string> Checked = [];
			Variables Variables = [];
			using StringWriter Output = new();
			Variables.ConsoleOut = Output;

			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) =>
				{
					Checked.Add(Nested.Script);
					return FindAssignment(Nested, "x");
				}
			};

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Exp.EvaluateAsync(Variables));

			Assert.IsFalse(Variables.ContainsVariable("x"));
			CollectionAssert.AreEqual(ExpectedChecked, Checked);
		}

		[TestMethod]
		[DataRow("Evaluate('6*7')", "42")]
		[DataRow("Evaluate(\"Evaluate('6*7')\")", "42")]
		[DataRow("]]a((6*7))b[[", "a42b")]
		public async Task Test_04_NestedScript_Permitted(string Script, string Expected)
		{
			Variables Variables = [];
			using StringWriter Output = new();
			Variables.ConsoleOut = Output;

			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => FindAssignment(Nested, "x")
			};

			object Result = await Exp.EvaluateAsync(Variables);
			Output.Flush();

			string Printed = Output.ToString();
			Assert.AreEqual(Expected, string.IsNullOrEmpty(Printed) ? Expression.ToExpressionString(Result) : Printed);
		}

		[TestMethod]
		public async Task Test_05_NestedScript_NoCheck()
		{
			Variables Variables = [];
			Expression Exp = new("Evaluate('x:=1')");

			await Exp.EvaluateAsync(Variables);

			Assert.AreEqual(1.0, Variables["x"]);
		}

		[TestMethod]
		public async Task Test_06_Transform_Check()
		{
			Variables Variables = [];
			List<string> Checked = [];

			string Result = await Expression.TransformAsync("a((6*7))b((x:=1))c", "((", "))", Variables, null, (Exp) =>
			{
				Checked.Add(Exp.Script);
				return Task.CompletedTask;
			});

			Assert.AreEqual("a42b1c", Result);
			CollectionAssert.AreEqual(new string[] { "6*7", "x:=1" }, Checked);

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() =>
				Expression.TransformAsync("((y:=1))", "((", "))", Variables, null, (_) => throw new UnauthorizedAccessException()));

			Assert.IsFalse(Variables.ContainsVariable("y"));
		}

		[TestMethod]
		public async Task Test_07_LongScriptInGraph()
		{
			StringBuilder sb = new();

			for (int i = 0; i < Expression.MaxNestingDepth; i++)
				sb.Append("1+");

			sb.Append('1');

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Graph.ParseAsync(sb.ToString(), []));
		}

		[TestMethod]
		public async Task Test_08_ScriptInGraph()
		{
			Variables Variables = [];

			IElement Result = await Graph.ParseAsync("X1:=[1,5,-4]", Variables);
			CollectionAssert.AreEqual(new double[] { 1, 5, -4 }, (double[])Result.AssociatedObjectValue);

			Result = await Graph.ParseAsync("X1", Variables);
			CollectionAssert.AreEqual(new double[] { 1, 5, -4 }, (double[])Result.AssociatedObjectValue);
		}

		[TestMethod]
		[DataRow("0")]
		[DataRow("\"A\"")]
		[DataRow("Color(\"FF0000\")")]
		[DataRow("P1:=[Color(\"FF000080\"), 5, \"Red\", null, ⊤]")]
		[DataRow("[[1, 2], [3, 4]]")]
		[DataRow("[1 m, -20.5 m/s^2]")]
		[DataRow("[1 ± 0.1, 2 ± 0.1]")]
		[DataRow("[Infinity, -Infinity]")]
		[DataRow("[DateTime(2026,12,01), DateTimeUtc(2026,12,01,01,02,03)]")]
		[DataRow("[TimeSpan(0,01,00,00)]")]
		[DataRow("[System.DayOfWeek.Monday, System.DayOfWeek.Friday]")]
		public async Task Test_09_GraphDefinition_Permitted(string Script)
		{
			IElement Result = await Graph.ParseAsync(Script, []);
			Assert.IsNotNull(Result.AssociatedObjectValue);
		}

		[TestMethod]
		[DataRow("f:=Evaluate")]
		[DataRow("f:=Evaluate;f('x:=1')")]
		[DataRow("f('x:=1')")]
		[DataRow("f:=System.IO.Path.GetTempPath")]
		[DataRow("f:=System.IO.Path.GetTempPath;f()")]
		[DataRow("System.IO.Path.GetTempPath()")]
		[DataRow("[System.Environment.MachineName]")]
		[DataRow("X1:=System.Environment.MachineName")]
		[DataRow("Color(System.Environment.MachineName)")]
		[DataRow("[System.DayOfWeek]")]
		[DataRow("[System.DayOfWeek.Friday.GetType]")]
		[DataRow("[System.DayOfWeek.ToString]")]
		[DataRow("[X1]")]
		[DataRow("X1+=1")]
		[DataRow("[Variables]")]
		[DataRow("[1,2].Length")]
		[DataRow("[sin(1)]")]
		[DataRow("1..1000000000")]
		[DataRow("while true do 1")]
		[DataRow("s:=0;for i:=1 to 1000 do s+=i;[s]")]
		[DataRow("if 1=1 then [1] else [2]")]
		[DataRow("x->x")]
		[DataRow("]]a[[")]
		public async Task Test_10_GraphDefinition_Prohibited(string Script)
		{
			Variables Variables = [];
			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Graph.ParseAsync(Script, Variables));
			Assert.IsFalse(Variables.ContainsVariable("x"));
		}

		[TestMethod]
		[DataRow("X1+=[1,2,3]")]
		[DataRow("X1*=[1,2,3]")]
		[DataRow("X1-=X1")]
		public async Task Test_19_GraphDefinition_Growth(string Script)
		{
			Variables Variables = [];
			await Graph.ParseAsync("X1:=[1,2]", Variables);
			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Graph.ParseAsync(Script, Variables));
		}

		[TestMethod]
		[DataRow("x:=0..5;plot2dline(x,x)")]
		[DataRow("plot2dline([1,2,3],[-1,2.5,3],'Red',5)")]
		[DataRow("plot2dcurve([1,2,3],[1,3,2],Color('Blue'))")]
		[DataRow("plot2darea([1,2,3],[1,2,3],Alpha('Red',128))")]
		[DataRow("x:=[1,2,3];plot2dlayeredarea(x,x,Alpha('Blue',64))+plot2dlayeredarea(x,2*x,Alpha('Red',64))")]
		[DataRow("x:=[1,2,3];plot2dline(x,x)+scatter2d(x,x,'Red',4)")]
		[DataRow("plot2dline([DateTime(2026,12,1),DateTime(2026,12,2)],[1,2])")]
		[DataRow("plot2dline([DateTimeUtc(2026,12,1,1,2,3),DateTimeUtc(2026,12,2,1,2,3)],[1,2])")]
		[DataRow("plot2dline([TimeSpan(1,0,0),TimeSpan(2,0,0)],[1,2])")]
		[DataRow("plot2dline([1 s,2 s],[20.5 m/s^2,-21 m/s^2])")]
		[DataRow("plot2dline([1,2,3],[1±0.1,2±0.1,3±0.1])")]
		[DataRow("plot2dline([1,2,3],[1,-Infinity,Infinity])")]
		[DataRow("verticalbars(['A','B'],[1,2])")]
		[DataRow("horizontalbars([System.DayOfWeek.Friday,System.DayOfWeek.Monday],[1,2])")]
		[DataRow("G:=plot2dline([1,2,3],[1,2,3]);G.MinX:=0;G.MaxX:=5;G.Title:='T';G")]
		[DataRow("C:=Canvas(100,50,'Red','White');C.LineTo(10,20);C")]
		public async Task Test_11_ExportImport(string Script)
		{
			Graph Graph = (Graph)await Expression.EvalAsync(Script);
			string Exported = Graph.ToXml();

			XmlDocument Doc = new();
			Doc.LoadXml(Exported);

			Graph Imported = await Graph.Import(Doc.DocumentElement);
			Assert.AreEqual(Exported, Imported.ToXml());
		}

		[TestMethod]
		[DataRow("f:=sin;f(1)", "sin(x1)")]
		[DataRow("sin", "sin(x1)")]
		[DataRow("[sin][0]", "sin(x1)")]
		[DataRow("Evaluate('sin')", "sin", "sin(x1)")]
		[DataRow("f:=System.IO.Path.GetTempPath;f()")]	// Static methods are never permitted. The check is not asked.
		[DataRow("'a'.ToUpper", "x.ToUpper()")]
		[DataRow("['a','b'].ToUpper", "x.ToUpper()")]
		[DataRow("'a'.('ToUpper')", "x.ToUpper()")]
		public async Task Test_12_References_Prohibited(string Script, params string[] ExpectedChecked)
		{
			List<string> Checked = [];

			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) =>
				{
					Checked.Add(Nested.Script);
					return FindCall(Nested);
				}
			};

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Exp.EvaluateAsync([]));
			CollectionAssert.AreEqual(ExpectedChecked, Checked);
		}

		[TestMethod]
		public async Task Test_13_References_AllVersionsChecked()
		{
			List<string> Checked = [];

			Expression Exp = new("DateTime")
			{
				NestedScriptCheck = (Nested) =>
				{
					Checked.Add(Nested.Script);
					return null;
				}
			};

			await Exp.EvaluateAsync([]);

			CollectionAssert.Contains(Checked, "DateTime(x1,x2,x3)");
			CollectionAssert.AllItemsAreUnique(Checked);
			Assert.HasCount(Expression.GetOverloads("DateTime").Length, Checked);
		}

		[TestMethod]
		public async Task Test_14_References_Methods()
		{
			Expression Exp = new("Methods('a')");
			Assert.IsNotNull(await Exp.EvaluateAsync([]));

			Exp.NestedScriptCheck = (Nested) => FindCall(Nested);
			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Exp.EvaluateAsync([]));
		}

		[TestMethod]
		[DataRow("f:=cos;f(0)", 1)]
		[DataRow("sin:=2;sin+1", 3)]
		[DataRow("'abc'.Length", 3)]
		public async Task Test_15_References_Permitted(string Script, double Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => FindCall(Nested)
			};

			Assert.AreEqual(Expected, Expression.ToDouble(await Exp.EvaluateAsync([])));
		}

		[TestMethod]
		[DataRow("f:=sin;f(0)", 0)]
		[DataRow("f:=System.Math.Exp;f(0)", 1)]
		public async Task Test_16_References_NoCheck(string Script, double Expected)
		{
			Assert.AreEqual(Expected, Expression.ToDouble(await Expression.EvalAsync(Script)));
		}

		[TestMethod]
		[DataRow("f(x):=f(x+1);f(1)")]
		[DataRow("f(x):=f(x+1)+1+1+1+1+1+1+1+1+1+1;f(1)")]
		[DataRow("f:=x->f(x+1);f(1)")]
		[DataRow("f(x):=[f(x+1),f(x+2)];f(1)")]
		[DataRow("o:={'f':x->o.f(x+1)};o.f(1)")]
		[DataRow("s:='Evaluate(s)';Evaluate(s)")]
		[DataRow("s:='((((((((((((((((((((Evaluate(s)))))))))))))))))))))';Evaluate(s)")]
		[DataRow("f(x):=Evaluate('((((((((((f(x+1)))))))))))');f(1)")]
		public async Task Test_17_EndlessRecursion(string Script)
		{
			await Assert.ThrowsExactlyAsync<InsufficientExecutionStackException>(() => Expression.EvalAsync(Script));
		}

		[TestMethod]
		public async Task Test_18_Recursion()
		{
			Assert.AreEqual(125250.0, await Expression.EvalAsync("f(x):=if x<=0 then 0 else x+f(x-1);f(500)"));
		}

		[TestMethod]
		[DataRow("System.Environment.MachineName", "System.Environment.MachineName")]
		[DataRow("T:=System.Environment;T.MachineName", "System.Environment.MachineName")]
		[DataRow("[System.Environment,System.Math].MachineName", "System.Environment.MachineName")]
		[DataRow("System.Environment.('MachineName')", "System.Environment.MachineName")]
		[DataRow("Evaluate('System.Environment.MachineName')", "System.Environment.MachineName")]
		[DataRow("]]a((System.Environment.MachineName))b[[", "System.Environment.MachineName")]
		[DataRow("System.Globalization.CultureInfo.InvariantCulture.NumberFormat.NumberGroupSeparator:=' '", "System.Globalization.CultureInfo.InvariantCulture")]
		[DataRow("System.String.Empty", "System.String.Empty")]
		[DataRow("System.String.Length", "System.String.Length")]
		[DataRow("System.DateTime.Date", "System.DateTime.Date")]
		[DataRow("System.Threading.Tasks.TaskScheduler.UnobservedTaskException", "System.Threading.Tasks.TaskScheduler.UnobservedTaskException")]
		[DataRow("T:=System.Threading.Tasks.TaskScheduler;[T,T].UnobservedTaskException", "System.Threading.Tasks.TaskScheduler.UnobservedTaskException")]
		public async Task Test_19_TypeMembers_Prohibited(string Script, string ExpectedMember)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};
			Variables Variables = [];
			using StringWriter Output = new();
			Variables.ConsoleOut = Output;

			UnauthorizedAccessException ex = await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Exp.EvaluateAsync(Variables));
			Assert.AreEqual("Expression not permitted: " + ExpectedMember, ex.Message);
		}

		[TestMethod]
		[DataRow("System.DayOfWeek.Monday", "Monday")]
		[DataRow("T:=System.DayOfWeek;T.Friday", "Friday")]
		[DataRow("[System.DayOfWeek,System.DayOfWeek].Monday[1]", "Monday")]
		[DataRow("System.DayOfWeek.('Sunday')", "Sunday")]
		[DataRow("Evaluate('System.DayOfWeek.Monday')", "Monday")]
		[DataRow("System.Math.PI>3", "True")]
		[DataRow("System.Int32.MaxValue", "2147483647")]
		[DataRow("System.Guid.Empty", "00000000-0000-0000-0000-000000000000")]
		[DataRow("System.TimeSpan.Zero", "00:00:00")]
		[DataRow("System.DateTime.MinValue.Year", "1")]
		[DataRow("System.DateTime.Today.Hour", "0")]
		[DataRow("1.5 is System.Double", "True")]
		public async Task Test_20_TypeMembers_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync([]))?.ToString());
		}

		[TestMethod]
		public async Task Test_21_TypeMembers_NoCheck()
		{
			Assert.AreEqual(Environment.MachineName, await Expression.EvalAsync("System.Environment.MachineName"));
			Assert.AreEqual(string.Empty, await Expression.EvalAsync("System.String.Empty"));
		}

		[TestMethod]
		[DataRow("F:=O.Script.Root;F(1)", "2")]
		[DataRow("F:=O.Root;F(1)", "2")]
		[DataRow("F:=O.('Root');F(1)", "2")]
		[DataRow("F:=O.Field;F(1)", "2")]
		[DataRow("F:=O.('Field');F(1)", "2")]
		[DataRow("F:=O.Async;F(1)", "2")]
		[DataRow("F:=O[0];F(1)", "2")]
		[DataRow("F:=O.Array[0];F(1)", "2")]
		[DataRow("F:=O.Vector[0];F(1)", "2")]
		[DataRow("F:=O.Matrix[0,0];F(1)", "2")]
		[DataRow("F:=O.Names.A;F(1)", "2")]
		[DataRow("F:=O.Names.('A');F(1)", "2")]
		[DataRow("F:=O.Names['A'];F(1)", "2")]
		[DataRow("F:=[O,O].Root;G:=F[1];G(1)", "2")]
		[DataRow("M:=Properties(P);F:=M[1,0];F(1)", "2")]
		[DataRow("M:=Fields(P);F:=M[1,0];F(1)", "2")]
		[DataRow("O.Root(1)", "2")]
		[DataRow("O.Names.A(1)", "2")]
		[DataRow("F:=null;O.Names.TryGetValue('A',F);F(1)", "2")]
		[DataRow("{'A':F,'B':S}:=O.Names;F(1)", "2")]
		[DataRow("{'A':F}:=O.Elements;F(1)", "2")]
		[DataRow("foreach F in O.List do F(1)", "2")]
		[DataRow("foreach F in O.Objects do F(1)", "2")]
		[DataRow("foreach F in O.Set do F(1)", "2")]
		[DataRow("foreach F in O.Elements.Values do F(1)", "2")]
		[DataRow("foreach F in O.Named.Values do F(1)", "2")]
		[DataRow("F:=O.Nested[0][0][0];F(1)", "2")]
		[DataRow("F:=O.GetRoot();F(1)", "2")]
		[DataRow("Sort([3,1,2],O.Sorter)[0]", "1")]
		[DataRow("O.Script.Script", "a->a+1")]
		[DataRow("F:=x->x;F.NrArguments", "1")]
		[DataRow("F:=x->x;F.('NrArguments')", "1")]
		[DataRow("F:=x->x;F.Expression.Script.Length>0", "True")]
		[DataRow("F:=x->x;Properties(F).Rows>0", "True")]
		[DataRow("F:=x->x;Fields(F);1", "1")]
		[DataRow("E:=Parse('a->a+1');E.Script", "a->a+1")]
		[DataRow("E:=Parse('a->a+1');E.Tag:='B'", "B")]
		[DataRow("E:=Parse('a->a+1');E.('Tag'):='B'", "B")]
		[DataRow("try (1).Foo catch Exception.Node.Length>0", "True")]
		[DataRow("try (1).Foo catch (M:=Properties(Exception);R:=0;for i:=0 to M.Rows-1 do (if M[0,i]='Node' then R:=Properties(M[1,i]).Rows);R>0)", "True")]
		public async Task Test_22_ScriptInObjects_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync(ScriptInObjects()))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null;	// Permits everything it is asked about.

			await AssertNotPermitted(Exp, ScriptInObjects());
		}

		private static async Task AssertNotPermitted(Expression Exp, Variables Variables)
		{
			Exception ex = await Assert.ThrowsAsync<Exception>(() => Exp.EvaluateAsync(Variables));
			Assert.IsInstanceOfType<UnauthorizedAccessException>(ex.GetBaseException());
		}

		[TestMethod]
		[DataRow("O.Text", "Hello")]
		[DataRow("O.Texts[1]", "B")]
		[DataRow("O.Names['B']", "C")]
		[DataRow("O.Text.Length", "5")]
		[DataRow("A:={\"F\":a->a+1};G:=A.F;G(1)", "2")]
		[DataRow("A:=[a->a+1,a->a+2];G:=A[1];G(1)", "3")]
		[DataRow("{'F':G}:={'F':a->a+1};G(1)", "2")]
		[DataRow("F:=null;O.Names.TryGetValue('B',F);F", "C")]
		[DataRow("Sort([3,1,2],(a,b)->a-b)[0]", "1")]
		[DataRow("try (1).Foo catch Exception.Message.Length>0", "True")]
		[DataRow("try (1).Foo catch Properties(Exception).Rows>0", "True")]
		public async Task Test_23_ScriptInObjects_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync(ScriptInObjects()))?.ToString());
		}

		[TestMethod]
		[DataRow("Evaluate('x:=1')")]
		[DataRow("F:=a->a;F.Expression.NestedScriptCheck:=null;Evaluate('x:=1')")]
		[DataRow("F:=a->a;F.Expression.('NestedScriptCheck'):=null;Evaluate('x:=1')")]
		[DataRow("F:=a->a;(F.Expression.NestedScriptCheck:=null) ??? 1;Evaluate('x:=1')")]
		[DataRow("E:=Parse('a->Evaluate(a)');F:=E.Root;E.NestedScriptCheck:=null;F('x:=1')")]
		[DataRow("try (1).Foo catch (Exception.Node.Expression.NestedScriptCheck:=null;Evaluate('x:=1'))")]
		[DataRow("try (1).Foo catch (M:=Properties(Exception);M.Rows);Evaluate('x:=1')")]
		public async Task Test_24_RemovingTheCheck(string Script)
		{
			Variables Variables = [];
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => FindAssignment(Nested, "x")
			};

			await AssertNotPermitted(Exp, Variables);

			Assert.IsFalse(Variables.ContainsVariable("x"));
			Assert.IsNotNull(Exp.NestedScriptCheck);
			Assert.ThrowsExactly<InvalidOperationException>(() => Exp.NestedScriptCheck = null);

			Exp.NestedScriptCheck = (Nested) => null;	// The application can replace the check.
		}

		[TestMethod]
		[DataRow("F:=V.F;F(1)")]
		[DataRow("F:=V['F'];F(1)")]
		[DataRow("F(1)")]
		public async Task Test_25_FunctionsOfTheApplication(string Script)
		{
			ILambdaExpression Function = (ILambdaExpression)new Expression("a->a+1").Root;
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Variables Variables = new()
			{
				["V"] = new Variables()
				{
					["F"] = Function
				}
			};

			if (Script == "F(1)")
				Variables["F"] = Function;

			Assert.AreEqual("2", (await Exp.EvaluateAsync(Variables))?.ToString());
		}

		[TestMethod]
		[Timeout(60000)]
		[DataRow("A:=[[1,'b'],['c','d']];A[0,0]:=A;X:={'M':A};X.M;1", "1")]
		[DataRow("A:=['a','b'];A[0]:=A;X:={'M':A};X.M;1", "1")]
		[DataRow("A:=['a','b'];B:=['a','b'];A[0]:=B;B[0]:=A;X:={'M':A};X.M;1", "1")]
		[DataRow("X:={'M':1};A:=[X,X];X.M:=A;{'M':B}:=X;X.M;1", "1")]
		[DataRow("A:=['a'];foreach i in 1..60 do A:=[A,A,'b'];X:={'M':A};X.M;1", "1")]
		[DataRow("A:=['a'];foreach i in 1..20000 do A:=[A,'b'];X:={'M':A};X.M;1", "1")]
		[DataRow("A:=['a','b'];A[0]:='c';X:={'M':A};X.M[0]", "c")]
		public async Task Test_26_CollectionsInCollections(string Script, string Expected)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync([]))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null;

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync([]))?.ToString());
		}

		[TestMethod]
		[DataRow("O.Password", "Secret")]
		[DataRow("O.('Password')", "Secret")]
		[DataRow("O.PasswordField", "Secret")]
		[DataRow("O.('PasswordField')", "Secret")]
		[DataRow("[O,O].Password[0]", "Secret")]
		[DataRow("O.Password:='Secret'", "Secret")]
		[DataRow("O.('Password'):='Secret'", "Secret")]
		[DataRow("O.PasswordField:='Secret'", "Secret")]
		[DataRow("O.('PasswordField'):='Secret'", "Secret")]
		[DataRow("(O.PasswordChanged;1)", "1")]
		[DataRow("(O.('PasswordChanged');1)", "1")]
		[DataRow("Properties(O);1", "1")]
		[DataRow("Fields(O);1", "1")]
		[DataRow("S.Default.Value", "7")]
		[DataRow("S.Default:=S;1", "1")]
		public async Task Test_27_StaticMembersOfObjects_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync(StaticMembers()))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null;	// Permits everything it is asked about.

			await AssertNotPermitted(Exp, StaticMembers());
		}

		[TestMethod]
		[DataRow("O.Name", "Name")]
		[DataRow("O.('Name')", "Name")]
		[DataRow("O.Constant", "5")]
		[DataRow("O.('Constant')", "5")]
		[DataRow("S.Value", "7")]
		[DataRow("S.Zero.Value", "0")]
		[DataRow("D.MinValue.Year", "1")]
		[DataRow("Properties(D).Rows>0", "True")]
		[DataRow("Fields(D).Rows>0", "True")]
		[DataRow("Count(Properties(System.DateTime))>0", "True")]
		[DataRow("Count(Fields(System.DateTime))>0", "True")]
		public async Task Test_28_MembersOfObjects_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync(StaticMembers()))?.ToString());
		}

		/// <summary>
		/// A check only sees the name of a method, not the type it belongs to. System.IO.File.Replace has the same name as a harmless
		/// method of strings, for instance.
		/// </summary>
		[TestMethod]
		[DataRow("System.IO.Path.GetFileName('A/B')", "B")]
		[DataRow("T:=System.IO.Path;T.GetFileName('A/B')", "B")]
		[DataRow("[System.IO.Path,System.IO.Path].GetFileName('A/B')[1]", "B")]
		[DataRow("F:=System.String.IsNullOrEmpty;F('')", "True")]
		[DataRow("F:=System.IO.Path.GetTempPath;Count(F())>0", "True")]
		[DataRow("F:=[System.String].IsNullOrEmpty[0];F('')", "True")]
		[DataRow("F:=O.RaisePasswordChanged;F();1", "1")]
		public async Task Test_29_StaticMethods_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync(StaticMembers()))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null;	// Permits everything it is asked about.

			await AssertNotPermitted(Exp, StaticMembers());
		}

		[TestMethod]
		[DataRow("O.Name.ToUpper()", "NAME")]
		[DataRow("[O.Name,'a'].ToUpper()[1]", "A")]
		[DataRow("O.Twice(4)", "8")]
		[DataRow("F:=O.Twice;F(4)", "8")]
		[DataRow("D.AddDays(1)>D", "True")]
		[DataRow("D-D.AddDays(-1)", "1.00:00:00")]
		public async Task Test_30_MethodsOfObjects_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync(StaticMembers()))?.ToString());
		}

		/// <summary>
		/// A reference to a method can be called. It is therefore checked as a call to the method, with its arguments.
		/// </summary>
		[TestMethod]
		[DataRow("F:=O.Twice;F(4)")]
		[DataRow("F:=[O,O].Twice;F[0](4)")]
		public async Task Test_31_MethodReferences_Checked(string Script)
		{
			HashSet<string> Checked = [];
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) =>
				{
					Checked.Add(Nested.Script);
					return null;
				}
			};

			Assert.AreEqual(8.0, await Exp.EvaluateAsync(StaticMembers()));
			Assert.HasCount(1, Checked);
			Assert.Contains("x.Twice(x1)", Checked);

			Exp.NestedScriptCheck = FindCall;

			await AssertNotPermitted(Exp, StaticMembers());
		}

		private static Variables StaticMembers()
		{
			return new Variables()
			{
				["O"] = new ObjectWithStaticMembers(),
				["S"] = new ValueWithStaticMembers(7),
				["D"] = DateTime.Today
			};
		}

		/// <summary>
		/// Objects of the application, such as its settings, or the current machine, cannot be changed by script that is checked.
		/// </summary>
		[TestMethod]
		[DataRow("O.Name:='Other';O.Name", "Other")]
		[DataRow("O.('Name'):='Other';O.Name", "Other")]
		[DataRow("O.Name+='Other';O.Name", "NameOther")]
		[DataRow("O.Items[0]:=5;O.Items[0]", "5")]
		[DataRow("[O][0].Name:='Other';O.Name", "Other")]
		public async Task Test_32_ChangingObjects_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync(StaticMembers()))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null; // Permits everything it is asked about.

			Variables Variables = StaticMembers();
			await AssertNotPermitted(Exp, Variables);

			ObjectWithStaticMembers Object = (ObjectWithStaticMembers)Variables["O"];
			Assert.AreEqual("Name", Object.Name);
			Assert.AreEqual(1.0, Object.Items[0]);
		}

		[TestMethod]
		[DataRow("A:={'N':1};A.N:=2;A.N", "2")]
		[DataRow("A:={'N':1};A.M:=2;A.M", "2")]
		[DataRow("A:={'N':1};A.('M'):=2;A.M", "2")]
		[DataRow("A:={'N':1};A['M']:=2;A.M", "2")]
		[DataRow("A:={'N':{'M':1}};A.N.M:=2;A.N.M", "2")]
		[DataRow("A:=[1,2];A[1]:=3;A[1]", "3")]
		[DataRow("A:=['a','b'];A[1]:='c';A[1]", "c")]
		[DataRow("A:=[[1,2],[3,4]];A[0,1]:=5;A[0,1]", "5")]
		[DataRow("A:=[[1,2],[3,4]];A[,1]:=[5,6];A[1,1]", "6")]
		[DataRow("G:=plot2dline([1,2],[3,4]);G.Title:='Title';G.LabelX:='X';G.Title+G.LabelX", "TitleX")]
		[DataRow("Variables['B']:=2;B", "2")]
		public async Task Test_33_ChangingOwnValues_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync([]))?.ToString());
		}

		/// <summary>
		/// Constants can provide objects of the application, such as the global variables, or the current request.
		/// </summary>
		[TestMethod]
		[DataRow("ApplicationObject.Name", "Name")]
		[DataRow("[ApplicationObject,1][0].Name", "Name")]
		[DataRow("F:=x->x.Name;F(ApplicationObject)", "Name")]
		public async Task Test_34_Constants_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync([]))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null; // Permits everything it is asked about.

			await AssertNotPermitted(Exp, []);
		}

		[TestMethod]
		[DataRow("floor(100*pi)", "314")]
		[DataRow("Re(i*i)", "-1")]
		[DataRow("Now>=Today", "True")]
		[DataRow("5 in Z", "True")]
		[DataRow("Variables['A']:=1;A", "1")]
		[DataRow("Count(Variables)>=0", "True")]
		public async Task Test_35_Constants_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync([]))?.ToString());
		}

		/// <summary>
		/// Global variables are shared by the application, and by script executed for others.
		/// </summary>
		[TestMethod]
		[DataRow("Shared", "Secret")]
		[DataRow("Shared+'!'", "Secret!")]
		[DataRow("Shared:=Shared;Shared", "Secret")]
		[DataRow("Twice(4)", "8")]
		public async Task Test_36_GlobalVariables_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync(GlobalVariables()))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null; // Permits everything it is asked about.

			Exception ex = await Assert.ThrowsAsync<Exception>(() => Exp.EvaluateAsync(GlobalVariables()));
			Assert.IsInstanceOfType<ScriptException>(ex.GetBaseException());
		}

		private static Variables GlobalVariables()
		{
			return new Variables()
			{
				["Global"] = new Variables()
				{
					["Shared"] = "Secret",
					["Twice"] = new Expression("x->2*x").Root
				}
			};
		}

		/// <summary>
		/// Assemblies, modules, methods and events are also available as objects. Their members lead to the files the application
		/// consists of, and to its types.
		/// </summary>
		[TestMethod]
		[DataRow("Variables.OnPreview.Name", "OnPreview")]
		[DataRow("Variables.OnPreview.Module.Assembly.Location.Length>0", "True")]
		[DataRow("E:=Variables.OnPreview;E.('Name')", "OnPreview")]
		[DataRow("[Variables.OnPreview].Name[0]", "OnPreview")]
		[DataRow("{'E':Variables.OnPreview}.E.Name", "OnPreview")]
		[DataRow("Properties(Variables.OnPreview).Rows>0", "True")]
		[DataRow("Fields(Variables.OnPreview);1", "1")]
		[DataRow("Variables.OnPreview.GetAddMethod().Name", "add_OnPreview")]
		[DataRow("try (1).Foo catch Exception.TargetSite.Module.Assembly.Location.Length>0", "True")]
		[DataRow("R.Assembly.Location.Length>0", "True")]
		[DataRow("R.Module.Name.Length>0", "True")]
		[DataRow("R.Method.Name", "Twice")]
		[DataRow("R.Parameter.Name", "Value")]
		[DataRow("R.Attribute.NamedArguments;1", "1")]
		public async Task Test_37_Reflection_Prohibited(string Script, string ExpectedWithoutCheck)
		{
			Expression Exp = new(Script);

			Assert.AreEqual(ExpectedWithoutCheck, (await Exp.EvaluateAsync(Reflection()))?.ToString());

			Exp.NestedScriptCheck = (Nested) => null;	// Permits everything it is asked about.

			await AssertNotPermitted(Exp, Reflection());
		}

		private static Variables Reflection()
		{
			MethodInfo Method = typeof(ObjectWithStaticMembers).GetMethod(nameof(ObjectWithStaticMembers.Twice));

			return new Variables()
			{
				["R"] = new Dictionary<string, object>()
				{
					["Assembly"] = Method.Module.Assembly,
					["Module"] = Method.Module,
					["Method"] = Method,
					["Parameter"] = Method.GetParameters()[0],
					["Attribute"] = Method.Module.Assembly.GetCustomAttributesData()[0]
				}
			};
		}

		/// <summary>
		/// Types are also described by such objects. Script refers to types by their names, and to their constants.
		/// </summary>
		[TestMethod]
		[DataRow("System.DayOfWeek.Friday", "Friday")]
		[DataRow("T:=System.DateTime;T.MinValue.Year", "1")]
		[DataRow("[System.DateTime,System.String][0].MinValue.Year", "1")]
		[DataRow("{'T':System.DateTime}.T.MinValue.Year", "1")]
		[DataRow("5 is System.String", "False")]
		[DataRow("Exists(Variables.OnPreview)", "True")]
		public async Task Test_38_Types_Permitted(string Script, string Expected)
		{
			Expression Exp = new(Script)
			{
				NestedScriptCheck = (Nested) => null
			};

			Assert.AreEqual(Expected, (await Exp.EvaluateAsync([]))?.ToString());
		}

		/// <summary>
		/// Constant providing an object of the application.
		/// </summary>
		public class ApplicationObject : IConstant
		{
			private static readonly ObjectWithStaticMembers instance = new();

			public string ConstantName => nameof(ApplicationObject);
			public string[] Aliases => null;
			public IElement GetValueElement(Variables Variables) => new ObjectValue(instance);
		}

		/// <summary>
		/// Object of a type with static members.
		/// </summary>
		public class ObjectWithStaticMembers
		{
			public const int Constant = 5;
			public static string PasswordField = "Secret";

			public static string Password { get; set; } = "Secret";
			public static event EventHandler PasswordChanged;

			public string Name { get; set; } = "Name";
			public List<double> Items { get; } = [1, 2];

			public static void RaisePasswordChanged() => PasswordChanged?.Invoke(null, EventArgs.Empty);

			public int Twice(int Value) => 2 * Value;
		}

		/// <summary>
		/// Value of a type with static members.
		/// </summary>
		public readonly struct ValueWithStaticMembers(int Value)
		{
			public static readonly ValueWithStaticMembers Zero = new(0);

			public static ValueWithStaticMembers Default { get; set; } = new(7);

			public int Value { get; } = Value;
		}

		private static Variables ScriptInObjects()
		{
			Expression Function = new("a->a+1");

			return new Variables()
			{
				["O"] = new ObjectWithScript(Function, new Expression("(a,b)->a-b")),
				["P"] = new ObjectWithScriptFirst(Function)
			};
		}

		/// <summary>
		/// Object providing script in different ways.
		/// </summary>
		public class ObjectWithScript(Expression Function, Expression SortFunction)
		{
			public ILambdaExpression Field = (ILambdaExpression)Function.Root;

			public Expression Script => Function;
			public ScriptNode Root => Function.Root;
			public ScriptNode Sorter => SortFunction.Root;
			public Task<ILambdaExpression> Async => Task.FromResult((ILambdaExpression)Function.Root);
			public ScriptNode[] Array => [Function.Root];
			public IElement Vector => new ObjectVector((IElement)Function.Root);
			public IElement Matrix => new ObjectMatrix(1, 1, [(IElement)Function.Root]);
			public Dictionary<string, object> Names => new() { ["A"] = Function.Root, ["B"] = "C" };
			public Dictionary<string, IElement> Elements => new() { ["A"] = (IElement)Function.Root };
			public Dictionary<string, object> Named => new() { ["A"] = Function.Root };
			public List<ILambdaExpression> List => [(ILambdaExpression)Function.Root];
			public List<object> Objects => [Function.Root];
			public HashSet<object> Set => [Function.Root];
			public object[] Nested => [new object[] { new List<object>() { Function.Root } }];
			public string Text => "Hello";
			public string[] Texts => ["A", "B"];
			public ScriptNode this[int Index] => Index == 0 ? Function.Root : null;
			public ScriptNode GetRoot() => Function.Root;
		}

		/// <summary>
		/// Object providing script as its first property, and its first field.
		/// </summary>
		public class ObjectWithScriptFirst(Expression Function)
		{
			public ILambdaExpression Field = (ILambdaExpression)Function.Root;

			public ScriptNode Root => Function.Root;
		}

		private static ScriptNode FindCall(Expression Expression)
		{
			ScriptNode Result = null;

			Expression.ForAll((ScriptNode Node, out ScriptNode NewNode, object _) =>
			{
				NewNode = null;

				if (Node is Sin || Node is NamedMethodCall)
					Result = Node;

				return Result is null;
			}, null, SearchMethod.TreeOrder);

			return Result;
		}

		private static ScriptNode FindAssignment(Expression Expression, string VariableName)
		{
			ScriptNode Result = null;

			Expression.ForAll((ScriptNode Node, out ScriptNode NewNode, object _) =>
			{
				NewNode = null;

				if (Node is Assignment Assignment && Assignment.VariableName == VariableName)
					Result = Node;

				return Result is null;
			}, null, SearchMethod.TreeOrder);

			return Result;
		}
	}
}