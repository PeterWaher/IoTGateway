using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Networking.XMPP.Contracts;
using Waher.Script;
using Waher.Script.Exceptions;
using Waher.Script.Model;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Something in the application, that script in a contract must not be able to reach.
	/// </summary>
	public static class ExternalScriptTarget
	{
		public static int Calls = 0;

		public static bool Call()
		{
			Calls++;
			return true;
		}

		public static int Compare(object A, object B)
		{
			Calls++;
			return 0;
		}
	}

	/// <summary>
	/// Smart contracts are received from others, and can contain script. Such script can calculate values, but must not be able to reach
	/// anything else in the application.
	/// </summary>
	[TestClass]
	public class ExternalScriptTests
	{
		private const string TargetName = "Waher.Networking.XMPP.Test." + nameof(ExternalScriptTarget);

		private static Variables GetVariables()
		{
			return new Variables()
			{
				{ "Text", "Hello" },
				{ "Amount", 100m },
				{ "Installments", 3m },
				{ "Now", new DateTime(2026, 12, 25, 10, 20, 30) },
				{ "Today", new DateTime(2026, 12, 25) },
				{ "Reference", new Dictionary<string, object>() { { "Value", 5.0 } } }
			};
		}

		[TestMethod]
		[DataRow("Amount>0 and Amount<=1000", true)]
		[DataRow("Text like \"H.*\"", true)]
		[DataRow("!empty(Text)", true)]
		[DataRow("Text.Length=5", true)]
		[DataRow("Now.Date=Today", true)]
		[DataRow("Reference.Value=5", true)]
		[DataRow("Duration('PT5M')>Duration('PT0S')", true)]
		[DataRow("Today+TimeSpan(1,0,0,0)>Today", true)]
		[DataRow("if Amount>50 then \"High\" else \"Low\"", "High")]
		[DataRow("Total:=0;N:=1;while N<=Installments do (Total+=N;N++);Total", 6.0)]
		[DataRow("Total:=1;foreach x in 1..Installments do Total*=2;Total", 8.0)]
		[DataRow("Max:=max(1,2);Max+sum([1,2])", 5.0)]
		[DataRow("try Error(\"Not valid\") catch Exception.Message", "Not valid")]
		[DataRow("Base64Encode(Utf8Encode(\"Hello\"))", "SGVsbG8=")]
		public async Task Test_01_Permitted(string Script, object Expected)
		{
			Expression Exp = new(Script);

			Assert.IsTrue(ExternalScript.IsPermitted(Exp, out ScriptNode Prohibited));
			Assert.IsNull(Prohibited);

			object Result = await ExternalScript.EvaluateAsync(Exp, GetVariables());

			Assert.AreEqual(Expected, Result);
		}

		[TestMethod]
		[DataRow("Text.ToString()")]
		[DataRow("Text.GetType().Assembly")]
		[DataRow("System.Environment.Exit(1)")]
		[DataRow("Create(System.Text.StringBuilder)")]
		[DataRow("Eval(\"1+1\")")]
		[DataRow("Parse(\"1+1\")")]
		[DataRow("Print(Text)")]
		[DataRow("LogInformation(Text)")]
		[DataRow("LoadFile(\"File.txt\")")]
		[DataRow("Get(\"https://example.org/\")")]
		[DataRow("Methods(Text)")]
		[DataRow("f(x):=x+1;f(1)")]
		[DataRow("(x->x+1)(1)")]
		[DataRow("Text.(\"Length\")")]
		[DataRow("Reference.Value:=6")]
		[DataRow("[Amount,if Amount>50 then Eval(\"1+1\") else 0]")]
		[DataRow("try Error(\"Not valid\") catch Exception.TargetSite")]
		[DataRow("try Error(\"Not valid\") catch (E:=Exception;E.TargetSite)")]
		public async Task Test_02_NotPermitted(string Script)
		{
			Expression Exp = new(Script);

			Assert.IsFalse(ExternalScript.IsPermitted(Exp, out ScriptNode Prohibited));
			Assert.IsNotNull(Prohibited);

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => ExternalScript.EvaluateAsync(Exp, GetVariables()));
		}

		[TestMethod]
		[DataRow("System.Environment.MachineName")]
		[DataRow("S:=System;S.Environment.MachineName")]
		[DataRow(TargetName + ".Calls")]
		[DataRow("Sort([3,1,2]," + TargetName + ".Compare)")]
		[DataRow("F:=LoadFile;F.NrArguments")]
		[DataRow("Variables.OnPreview.Module.Assembly.Location")]
		public async Task Test_03_NamesInApplication(string Script)
		{
			Variables Variables = GetVariables();
			int NrBefore = Count(Variables);
			Expression Exp = new(Script);

			ExternalScriptTarget.Calls = 0;

			Assert.IsTrue(ExternalScript.IsPermitted(Exp, out _));

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => ExternalScript.EvaluateAsync(Exp, Variables));

			Assert.AreEqual(0, ExternalScriptTarget.Calls);
			Assert.IsFalse(Variables.ContainsVariable("System"));
			Assert.IsFalse(Variables.ContainsVariable("Waher"));
			Assert.IsFalse(Variables.ContainsVariable("LoadFile"));
			Assert.IsTrue(Count(Variables) <= NrBefore + 1);        // S or F
		}

		[TestMethod]
		public async Task Test_04_NamesUsedAsVariables()
		{
			Variables Variables = GetVariables();

			Assert.AreEqual(8.0, await ExternalScript.EvaluateAsync(new Expression("Min:=5;System:=3;Min+System"), Variables));
			Assert.AreEqual(5.0, Variables["Min"]);
			Assert.AreEqual(3.0, Variables["System"]);
		}

		[TestMethod]
		[DataRow("stringParameter", TargetName + ".Call()", true)]
		[DataRow("stringParameter", "Eval(\"" + TargetName + ".Call()\")", true)]
		[DataRow("stringParameter", "Exists(" + nameof(ExternalScriptTarget) + ")", false)]
		[DataRow("stringParameter", "!Exists(" + nameof(ExternalScriptTarget) + ")", true)]
		[DataRow("calcParameter", TargetName + ".Call()", false)]
		[DataRow("calcParameter", "Eval(\"" + TargetName + ".Call()\")", false)]
		public async Task Test_05_Contract(string Type, string Script, bool ExpectedValid)
		{
			ExternalScriptTarget.Calls = 0;

			ParsedContract Parsed = await Contract.Parse(LoadContract(Type, Script), null, true);

			Assert.IsNotNull(Parsed);
			Assert.AreEqual(0, ExternalScriptTarget.Calls);
			Assert.AreEqual(ExpectedValid, Parsed.ParametersValid);

			Parsed = await Contract.Parse(LoadContract(Type, "1+1=2"), null, true);

			Assert.IsNotNull(Parsed);
			Assert.IsTrue(Parsed.ParametersValid);
		}

		[TestMethod]
		public async Task Test_06_LongScript()
		{
			string Script = LongScript(Expression.MaxNestingDepth);

			Assert.AreEqual((double)Expression.MaxNestingDepth, await ExternalScript.EvaluateAsync(new Expression(Script), GetVariables()));

			foreach (int NrTerms in new int[] { Expression.MaxNestingDepth + 1, 20000 })     // Traversing 20000 terms exhausts the stack.
			{
				Script = LongScript(NrTerms);
				Expression Exp = new(Script);

				Assert.IsFalse(ExternalScript.IsPermitted(Exp, out ScriptNode Prohibited));
				Assert.IsNotNull(Prohibited);

				await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => ExternalScript.EvaluateAsync(Exp, GetVariables()));

				Assert.IsNotNull(await Contract.Parse(LoadContract("stringParameter", Script), null, true));
				Assert.IsNotNull(await Contract.Parse(LoadContract("calcParameter", Script), null, true));
			}
		}

		[TestMethod]
		[DataRow("Sort([3,1,2],Attachment.Root)")]
		[DataRow("[Attachment,Attachment].Root")]
		[DataRow("Attachment.Script")]
		[DataRow("Attachment.Tag")]
		[DataRow("Object.Script")]
		[DataRow("Sort([3,1,2],Object.Function)")]
		[DataRow("Object.Names['A']")]
		public async Task Test_07_ScriptInValues(string Script)
		{
			Variables Variables = GetVariables();
			Expression Exp = new(Script);
			Expression Attachment = new("(a,b)->" + TargetName + ".Compare(a,b)");

			Variables["Attachment"] = Attachment;
			Variables["Object"] = new ObjectWithScript(Attachment);

			ExternalScriptTarget.Calls = 0;

			Assert.IsTrue(ExternalScript.IsPermitted(Exp, out _));

			Exception ex = await Assert.ThrowsAsync<Exception>(() => ExternalScript.EvaluateAsync(Exp, Variables));

			Assert.IsInstanceOfType<UnauthorizedAccessException>(ex.GetBaseException());
			Assert.AreEqual(0, ExternalScriptTarget.Calls);
		}

		[TestMethod]
		[DataRow("Text", "Hello")]
		[DataRow("Now.ToString(\"yyyy-MM-dd\")", "2026-12-25")]
		[DataRow("Now.AddDays(7).ToString(\"yyyy-MM-dd\")", "2027-01-01")]
		[DataRow("Text.Substring(0,1).ToLower()+Text.Substring(1)", "hello")]
		[DataRow("Amount>50 ? \"High\" : \"Low\"", "High")]
		public async Task Test_08_Layout_Permitted(string Script, object Expected)
		{
			Variables Variables = GetVariables();
			Expression Exp = new(Script);

			await ExternalScript.CheckLayoutScript(Exp, Variables);

			Assert.AreEqual(Expected, await Exp.EvaluateAsync(Variables));
		}

		[TestMethod]
		[DataRow("Text.GetType()")]
		[DataRow("Text.GetType().ToString()")]
		[DataRow("Text.ToString().GetType()")]
		[DataRow("LoadFile(\"File.txt\").ToString()")]
		[DataRow("Eval(\"1+1\").ToString()")]
		[DataRow("[LoadFile(\"File.txt\")].ToString()")]
		[DataRow(TargetName + ".Call()")]
		[DataRow(TargetName + ".Call().ToString()")]
		public async Task Test_09_Layout_NotPermitted(string Script)
		{
			Variables Variables = GetVariables();
			int NrBefore = Count(Variables);

			ExternalScriptTarget.Calls = 0;

			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => ExternalScript.CheckLayoutScript(new Expression(Script), Variables));

			Assert.AreEqual(0, ExternalScriptTarget.Calls);
			Assert.AreEqual(NrBefore, Count(Variables));
		}

		[TestMethod]
		public async Task Test_10_Layout_NamesInApplication()
		{
			Variables Variables = GetVariables();
			int NrBefore = Count(Variables);
			Expression Exp = new(TargetName + ".Calls");

			await ExternalScript.CheckLayoutScript(Exp, Variables);
			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Exp.EvaluateAsync(Variables));

			await ExternalScript.CheckLayoutScript(Exp, Variables);     // Checked every time the layout is drawn.
			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Exp.EvaluateAsync(Variables));

			Assert.AreEqual(NrBefore, Count(Variables));
		}

		[TestMethod]
		[DataRow("X:=[\"a\"];foreach i in 1..99 do X:=[X,\"a\"];X", true)]
		[DataRow("X:=[\"a\"];foreach i in 1..100 do X:=[X,\"a\"];X", false)]
		[DataRow("M:=[[\"a\",\"b\"],[\"c\",\"d\"]];M[0,0]:=M;M", false)]
		public async Task Test_11_NestedValues(string Script, bool ExpectedValid)
		{
			Expression Exp = new(Script);

			Assert.IsTrue(ExternalScript.IsPermitted(Exp, out _));

			if (ExpectedValid)
				Assert.IsNotNull(await ExternalScript.EvaluateAsync(Exp, GetVariables()));
			else
				await Assert.ThrowsExactlyAsync<ScriptException>(() => ExternalScript.EvaluateAsync(Exp, GetVariables()));

			ParsedContract Parsed = await Contract.Parse(LoadContract("calcParameter", Script), null, true);

			Assert.IsNotNull(Parsed);
			Assert.AreEqual(ExpectedValid, Parsed.ParametersValid);
		}

		/// <summary>
		/// Names that are not variables can be names of types, namespaces, functions or constants. They mean the same as in other script.
		/// </summary>
		[TestMethod]
		[DataRow("Exists(Amount)", true)]
		[DataRow("Exists(NotDefined)", false)]
		[DataRow("Exists(" + nameof(ExternalScriptTarget) + ")", false)]
		[DataRow("!Exists(" + nameof(ExternalScriptTarget) + ")", true)]
		[DataRow("if Exists(" + nameof(ExternalScriptTarget) + ") then 1 else 2", 2.0)]
		[DataRow(nameof(ExternalScriptTarget) + ":=5;Exists(" + nameof(ExternalScriptTarget) + ")", true)]
		[DataRow("Exists(" + TargetName + ")", true)]
		[DataRow("Exists(System)", true)]
		[DataRow("Exists(Str)", true)]
		[DataRow("Exists(pi)", true)]
		[DataRow("Text is System.String", true)]
		[DataRow("Amount is System.String", false)]
		[DataRow("System.DayOfWeek.Friday", DayOfWeek.Friday)]
		public async Task Test_12_MeaningOfNames(string Script, object Expected)
		{
			Assert.AreEqual(Expected, await new Expression(Script).EvaluateAsync(GetVariables()));
			Assert.AreEqual(Expected, await ExternalScript.EvaluateAsync(new Expression(Script), GetVariables()));

			Variables Variables = GetVariables();
			Expression Exp = new(Script);

			await ExternalScript.CheckLayoutScript(Exp, Variables);

			Assert.AreEqual(Expected, await Exp.EvaluateAsync(Variables));
		}

		/// <summary>
		/// Object giving access to script.
		/// </summary>
		public class ObjectWithScript(Expression Definition)
		{
			public Expression Script => Definition;
			public ScriptNode Function => Definition.Root;
			public Dictionary<string, object> Names => new() { ["A"] = Definition.Root };
		}

		private static string LongScript(int NrTerms)
		{
			StringBuilder Script = new("1");

			while (--NrTerms > 0)
				Script.Append("+1");

			return Script.ToString();
		}

		private static int Count(Variables Variables)
		{
			int Result = 0;

			foreach (Variable _ in Variables)
				Result++;

			return Result;
		}

		private static XmlElement LoadContract(string ParameterType, string Script)
		{
			StringBuilder Xml = new();

			Xml.Append("<contract xmlns='");
			Xml.Append(ContractsClient.NamespaceSmartContractsCurrent);
			Xml.Append("' id='1' visibility='Public' duration='P1Y' archiveReq='P1Y' archiveOpt='P1Y' canActAsTemplate='true'>");
			Xml.Append("<Nop xmlns='urn:example'/><parts><open/></parts><parameters><");
			Xml.Append(ParameterType);
			Xml.Append(" name='P'");

			if (ParameterType != "calcParameter")
				Xml.Append(" value='x'");

			Xml.Append(" exp='");
			Xml.Append(XML.Encode(Script));
			Xml.Append("'><description xml:lang='en'><paragraph><text>P</text></paragraph></description></");
			Xml.Append(ParameterType);
			Xml.Append("></parameters><humanReadableText xml:lang='en'><paragraph><text>x</text></paragraph></humanReadableText></contract>");

			return XML.ParseXml(Xml.ToString(), true).DocumentElement;
		}
	}
}
