using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Script;
using Waher.Script.Exceptions;
using Waher.Script.Functions.Strings;
using Waher.Script.Model;
using Waher.Script.Operators.Membership;

namespace Waher.Networking.XMPP.Contracts
{
	/// <summary>
	/// Evaluates script received from others, such as script in smart contracts, and in layouts embedded in tokens. As anyone can
	/// create such script, only script that calculates values is permitted. Script that can reach files, databases, the network or
	/// other functions of the application is not evaluated. Script can refer to .NET types, but only use their constants.
	/// </summary>
	public static class ExternalScript
	{
		/// <summary>
		/// Namespaces of script nodes that are permitted.
		/// </summary>
		private static readonly HashSet<string> permittedNamespaces = new HashSet<string>()
		{
			"Waher.Script.Functions.Analytic",
			"Waher.Script.Functions.ComplexNumbers",
			"Waher.Script.Functions.DateAndTime",
			"Waher.Script.Functions.Matrices",
			"Waher.Script.Functions.Matries",
			"Waher.Script.Functions.Scalar",
			"Waher.Script.Functions.Strings",
			"Waher.Script.Functions.Transforms",
			"Waher.Script.Functions.Vectors",
			"Waher.Script.Operators.Arithmetics",
			"Waher.Script.Operators.Assignments.Post",
			"Waher.Script.Operators.Assignments.Pre",
			"Waher.Script.Operators.Assignments.WithSelf",
			"Waher.Script.Operators.Binary",
			"Waher.Script.Operators.Comparisons",
			"Waher.Script.Operators.Conditional",
			"Waher.Script.Operators.Dual",
			"Waher.Script.Operators.Logical",
			"Waher.Script.Operators.Matrices",
			"Waher.Script.Operators.Sets",
			"Waher.Script.Operators.Vectors"
		};

		/// <summary>
		/// Script nodes that are permitted, from namespaces that contain nodes that are not.
		/// </summary>
		private static readonly HashSet<string> permittedNodes = new HashSet<string>()
		{
			"Waher.Script.Functions.Runtime.Break",
			"Waher.Script.Functions.Runtime.Continue",
			"Waher.Script.Functions.Runtime.Error",
			"Waher.Script.Functions.Runtime.Exists",
			"Waher.Script.Functions.Runtime.Optional",
			"Waher.Script.Functions.Runtime.Required",
			"Waher.Script.Functions.Runtime.Return",
			"Waher.Script.Model.ConstantElement",
			"Waher.Script.Model.VariableReference",
			"Waher.Script.Operators.CreateMeasurement",
			"Waher.Script.Operators.ElementList",
			"Waher.Script.Operators.ObjectExNihilo",
			"Waher.Script.Operators.PatternMatch",
			"Waher.Script.Operators.Sequence",
			"Waher.Script.Operators.SetUnit",
			"Waher.Script.Operators.Assignments.Assignment",
			"Waher.Script.Operators.Assignments.MatrixColumnAssignment",
			"Waher.Script.Operators.Assignments.MatrixIndexAssignment",
			"Waher.Script.Operators.Assignments.MatrixRowAssignment",
			"Waher.Script.Operators.Assignments.VectorIndexAssignment",
			"Waher.Script.Operators.Membership.As",
			"Waher.Script.Operators.Membership.In",
			"Waher.Script.Operators.Membership.Inherits",
			"Waher.Script.Operators.Membership.Is",
			"Waher.Script.Operators.Membership.IsNot",
			"Waher.Script.Operators.Membership.Matches",
			"Waher.Script.Operators.Membership.NamedMember",
			"Waher.Script.Operators.Membership.NotIn"
		};

		/// <summary>
		/// Functions that are permitted, even though they are defined in other libraries. The functions related to countries are defined
		/// by the applications.
		/// </summary>
		private static readonly HashSet<string> permittedFunctions = new HashSet<string>()
		{
			"Base32Decode",
			"Base32Encode",
			"Base64Decode",
			"Base64Encode",
			"Base64UrlDecode",
			"Base64UrlEncode",
			"CountryCode",
			"CountryCodes",
			"CountryEntries",
			"CountryName",
			"CountryNames",
			"Duration",
			"HtmlAttributeEncode",
			"HtmlValueEncode",
			"JsonDecode",
			"JsonEncode",
			"UrlDecode",
			"UrlEncode",
			"Utf8Decode",
			"Utf8Encode",
			"XmlDecode",
			"XmlEncode"
		};

		/// <summary>
		/// Functions that are also permitted in layouts.
		/// </summary>
		private static readonly HashSet<string> permittedLayoutFunctions = new HashSet<string>()
		{
			"Alpha",
			"Blend",
			"Color",
			"GrayScale",
			"HSL",
			"HSLA",
			"HSV",
			"HSVA",
			"QrEncode",
			"RGB",
			"RGBA"
		};

		/// <summary>
		/// Methods that are permitted in layouts, where they are used to present strings, dates and times. No other methods are
		/// permitted, and no methods at all in contracts.
		/// </summary>
		private static readonly HashSet<string> permittedLayoutMethods = new HashSet<string>()
		{
			"AddDays",
			"AddHours",
			"AddMinutes",
			"AddMonths",
			"AddSeconds",
			"AddYears",
			"Contains",
			"EndsWith",
			"IndexOf",
			"PadLeft",
			"PadRight",
			"Replace",
			"Split",
			"StartsWith",
			"Substring",
			"ToLocalTime",
			"ToLongDateString",
			"ToLongTimeString",
			"ToLower",
			"ToShortDateString",
			"ToShortTimeString",
			"ToString",
			"ToUniversalTime",
			"ToUpper",
			"Trim",
			"TrimEnd",
			"TrimStart"
		};

		/// <summary>
		/// Checks if script received from others is permitted.
		/// </summary>
		/// <param name="Script">Parsed script.</param>
		/// <param name="Prohibited">First script node that is not permitted, or null if the script is permitted.</param>
		/// <returns>If the script is permitted.</returns>
		public static bool IsPermitted(Expression Script, out ScriptNode Prohibited)
		{
			return IsPermitted(Script, false, out Prohibited);
		}

		private static bool IsPermitted(Expression Script, bool InLayout, out ScriptNode Prohibited)
		{
			if (Script.Depth > Expression.MaxNestingDepth)
			{
				Prohibited = Script.Root;    // Traversing or evaluating the script could end the process.
				return false;
			}

			ScriptNode FirstProhibited = null;

			bool Check(ScriptNode Node, out ScriptNode NewNode, object State)
			{
				NewNode = null;

				if (!IsPermitted(Node, InLayout))
				{
					FirstProhibited = Node;
					return false;
				}

				// Note: The object whose method is called is not included when the nodes of an expression are traversed.

				return !(Node is NamedMethodCall Call) ||
					(Check(Call.Operand, out ScriptNode _, State) &&
					Call.Operand.ForAllChildNodes(Check, State, SearchMethod.TreeOrder));
			}

			bool Result = Script.ForAll(Check, null, SearchMethod.TreeOrder);

			Prohibited = FirstProhibited;
			return Result;
		}

		private static bool IsPermitted(ScriptNode Node, bool InLayout)
		{
			if (Node is Evaluate || Node is Parse)
				return false;    // Text is parsed as script when evaluated, and cannot be checked here.

			if (Node is NamedMethodCall Call)
				return InLayout && permittedLayoutMethods.Contains(Call.Name);

			// Note: Exceptions give access to .NET types, via their properties. Only their messages are available to the script.

			if (Node is VariableReference Reference && Reference.VariableName == "Exception")
				return Node.Parent is NamedMember Member && Member.Name == nameof(Exception.Message);

			Type T = Node.GetType();

			if (T.Assembly == typeof(Expression).Assembly)
				return permittedNamespaces.Contains(T.Namespace) || permittedNodes.Contains(T.FullName);
			else
			{
				return Node is Function Function &&
					(permittedFunctions.Contains(Function.FunctionName) ||
					(InLayout && permittedLayoutFunctions.Contains(Function.FunctionName)));
			}
		}

		// Note: Values can contain script, for instance an attachment of a contract, and names that are not variables can refer to
		//       types, functions and objects of the application. By having a check, script received from others can only use constants
		//       and permitted functions, and can neither access script in objects, nor change the check.

		private static ScriptNode CheckNested(Expression Script)
		{
			return IsPermitted(Script, false, out ScriptNode Prohibited) ? null : Prohibited;
		}

		private static ScriptNode CheckNestedInLayout(Expression Script)
		{
			return IsPermitted(Script, true, out ScriptNode Prohibited) ? null : Prohibited;
		}

		/// <summary>
		/// Evaluates script received from others.
		/// </summary>
		/// <param name="Script">Parsed script.</param>
		/// <param name="Variables">Variables available to the script.</param>
		/// <returns>Result of evaluation.</returns>
		/// <exception cref="UnauthorizedAccessException">If the script is not permitted.</exception>
		/// <exception cref="ScriptException">If values in the result are nested too deeply.</exception>
		public static async Task<object> EvaluateAsync(Expression Script, Variables Variables)
		{
			Check(Script, false);

			object Result = await Script.EvaluateAsync(Variables);
			Expression.CheckNesting(Result);    // Values can contain other values, including themselves.

			return Result;
		}

		/// <summary>
		/// Checks script in a layout received from others, before it is evaluated.
		/// </summary>
		/// <param name="Script">Parsed script.</param>
		/// <param name="Variables">Variables the script will be evaluated with.</param>
		/// <exception cref="UnauthorizedAccessException">If the script is not permitted.</exception>
		public static Task CheckLayoutScript(Expression Script, Variables Variables)
		{
			Check(Script, true);
			return Task.CompletedTask;
		}

		private static void Check(Expression Script, bool InLayout)
		{
			if (!IsPermitted(Script, InLayout, out ScriptNode Prohibited))
				throw new UnauthorizedAccessException("Script not permitted: " + Prohibited?.SubExpression);

			if (InLayout)
				Script.NestedScriptCheck = CheckNestedInLayout;
			else
				Script.NestedScriptCheck = CheckNested;
		}
	}
}
