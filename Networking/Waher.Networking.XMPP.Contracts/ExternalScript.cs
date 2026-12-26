using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Abstraction.Sets;
using Waher.Script.Exceptions;
using Waher.Script.Functions.Strings;
using Waher.Script.Model;
using Waher.Script.Operators.Membership;

namespace Waher.Networking.XMPP.Contracts
{
	/// <summary>
	/// Evaluates script received from others, such as script in smart contracts. As anyone can create such script, only script that
	/// calculates values is permitted. Script that can reach files, databases, the network, .NET types or other functions of the
	/// application is not evaluated.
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
		/// Checks if script received from others is permitted.
		/// </summary>
		/// <param name="Script">Parsed script.</param>
		/// <param name="Prohibited">First script node that is not permitted, or null if the script is permitted.</param>
		/// <returns>If the script is permitted.</returns>
		public static bool IsPermitted(Expression Script, out ScriptNode Prohibited)
		{
			return IsPermitted(Script, null, out Prohibited);
		}

		private static bool IsPermitted(Expression Script, Dictionary<string, ScriptNode> References, out ScriptNode Prohibited)
		{
			ScriptNode FirstProhibited = null;

			bool Result = Script.ForAll((ScriptNode Node, out ScriptNode NewNode, object State) =>
			{
				NewNode = null;

				if (!IsPermitted(Node))
				{
					FirstProhibited = Node;
					return false;
				}

				if (!(References is null) && Node is VariableReference Reference)
					References[Reference.VariableName] = Node;

				return true;

			}, null, SearchMethod.TreeOrder);

			Prohibited = FirstProhibited;
			return Result;
		}

		private static bool IsPermitted(ScriptNode Node)
		{
			if (Node is Evaluate || Node is Parse)
				return false;    // Text is parsed as script when evaluated, and cannot be checked here.

			// Note: Exceptions give access to .NET types, via their properties. Only their messages are available to the script.

			if (Node is VariableReference Reference && Reference.VariableName == "Exception")
				return Node.Parent is NamedMember Member && Member.Name == nameof(Exception.Message);

			Type T = Node.GetType();

			if (T.Assembly == typeof(Expression).Assembly)
				return permittedNamespaces.Contains(T.Namespace) || permittedNodes.Contains(T.FullName);
			else
				return Node is Function Function && permittedFunctions.Contains(Function.FunctionName);
		}

		/// <summary>
		/// Evaluates script received from others.
		/// </summary>
		/// <param name="Script">Parsed script.</param>
		/// <param name="Variables">Variables available to the script.</param>
		/// <returns>Result of evaluation.</returns>
		/// <exception cref="UnauthorizedAccessException">If the script is not permitted.</exception>
		public static async Task<object> EvaluateAsync(Expression Script, Variables Variables)
		{
			Dictionary<string, ScriptNode> References = new Dictionary<string, ScriptNode>();
			List<string> Hidden = new List<string>();

			if (!IsPermitted(Script, References, out ScriptNode Prohibited))
				throw new UnauthorizedAccessException("Script not permitted: " + Prohibited?.SubExpression);

			try
			{
				// Note: Names that are not variables can refer to functions, namespaces, types and objects of the application. Such
				//       names are defined as variables with a value without meaning, before the script is evaluated.

				foreach (KeyValuePair<string, ScriptNode> P in References)
				{
					if (!Variables.ContainsVariable(P.Key) &&
						!IsValue(VariableReference.TryGetConstant(P.Key, Variables, P.Value)))
					{
						Variables[P.Key] = new HiddenName(P.Key);
						Hidden.Add(P.Key);
					}
				}

				return await Script.EvaluateAsync(Variables);
			}
			finally
			{
				if (Variables.Active)
				{
					foreach (string Name in Hidden)
					{
						if (Variables.TryGetVariable(Name, out Variable v) && v.ValueObject is HiddenName)
							Variables.Remove(Name);
					}
				}
			}
		}

		private static bool IsValue(IElement Constant)
		{
			if (Constant is null || Constant is ISet)
				return true;

			object Value = Constant.AssociatedObjectValue;

			return Value is null || Value is string || Value is ValueType;
		}

		/// <summary>
		/// Value of a name that refers to something in the application, which script received from others must not reach. It is an
		/// object, and not null, so that operations on it fail, as they do on what the name refers to.
		/// </summary>
		private class HiddenName : IComparable
		{
			private readonly string name;

			public HiddenName(string Name)
			{
				this.name = Name;
			}

			public int CompareTo(object obj)
			{
				throw new ScriptException("Values not comparable.");
			}

			public override string ToString()
			{
				return this.name;
			}
		}
	}
}
