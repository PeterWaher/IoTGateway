using System.Collections.Generic;
using System.Text;
using System.Threading;
using Waher.Content.Asn1.Model;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// C# export state
	/// </summary>
	public class CSharpExportState
	{
		/// <summary>
		/// C# export settings.
		/// </summary>
		public CSharpExportSettings Settings;

		/// <summary>
		/// Document being exported, if known.
		/// </summary>
		public Asn1Document Document = null;

		/// <summary>
		/// C# names of members of the classes being generated. Such members hide types
		/// with the same names, when referenced in expressions.
		/// </summary>
		internal Dictionary<string, bool> MemberNames = null;

		/// <summary>
		/// Adds names of members of a class being generated.
		/// </summary>
		/// <param name="Names">C# member names.</param>
		/// <returns>Previous set of member names, to restore when the class has been
		/// generated.</returns>
		internal Dictionary<string, bool> AddMemberNames(IEnumerable<string> Names)
		{
			Dictionary<string, bool> Prev = this.MemberNames;
			Dictionary<string, bool> Result = Prev is null ?
				new Dictionary<string, bool>() : new Dictionary<string, bool>(Prev);

			foreach (string Name in Names)
				Result[Name] = true;

			this.MemberNames = Result;

			return Prev;
		}

		private static readonly AsyncLocal<CSharpExportState> current = new AsyncLocal<CSharpExportState>();

		/// <summary>
		/// Export state of the document being exported in the current execution context,
		/// if any.
		/// </summary>
		internal static CSharpExportState Current
		{
			get => current.Value;
			set => current.Value = value;
		}

		internal int ExportingValuesIndent = 0;
		internal bool ExportingValues = false;

		/// <summary>
		/// If values of open types are read and written as encoded values (byte arrays),
		/// for instance when the values are identified by Object Identifiers, and decoded
		/// separately.
		/// </summary>
		internal bool EncodedOpenTypes = false;

		/// <summary>
		/// Name of the variable holding the ASN.1 reader, in the code being generated.
		/// </summary>
		internal string Reader = "Reader";

		/// <summary>
		/// Name of the variable holding the ASN.1 writer, in the code being generated.
		/// </summary>
		internal string Writer = "Writer";

		private int lambdaDepth = 0;

		/// <summary>
		/// Starts the generation of a lambda expression. Parameters of nested lambda
		/// expressions get names of their own, as C# versions before 8.0 do not allow them
		/// to hide variables in enclosing scopes. <see cref="Reader"/> and
		/// <see cref="Writer"/> name the reader and writer parameters of the lambda
		/// expression, until <see cref="EndLambda"/> is called.
		/// </summary>
		/// <returns>Name of the item parameter of the lambda expression.</returns>
		internal string BeginLambda()
		{
			string Suffix = (++this.lambdaDepth).ToString();

			this.Reader = "_Reader" + Suffix;
			this.Writer = "_Writer" + Suffix;

			return "_Item" + Suffix;
		}

		/// <summary>
		/// Ends the generation of a lambda expression, started by <see cref="BeginLambda"/>.
		/// </summary>
		internal void EndLambda()
		{
			if (--this.lambdaDepth == 0)
			{
				this.Reader = "Reader";
				this.Writer = "Writer";
			}
			else
			{
				string Suffix = this.lambdaDepth.ToString();

				this.Reader = "_Reader" + Suffix;
				this.Writer = "_Writer" + Suffix;
			}
		}

		private readonly Dictionary<string, Asn1Node> variables = new Dictionary<string, Asn1Node>();

		/// <summary>
		/// C# export state
		/// </summary>
		/// <param name="Settings">Export settings.</param>
		public CSharpExportState(CSharpExportSettings Settings)
		{
			this.Settings = Settings;
		}

		/// <summary>
		/// Registers a variable that is exported. Variables defined by nodes that are
		/// referenced from multiple places are only exported once.
		/// </summary>
		/// <param name="Name">Name of variable.</param>
		/// <param name="Node">Node defining the variable.</param>
		/// <returns>If the variable has not been exported before.</returns>
		internal bool RegisterVariable(string Name, Asn1Node Node)
		{
			if (this.variables.TryGetValue(Name, out Asn1Node Prev) && Prev == Node)
				return false;

			this.variables[Name] = Node;
			return true;
		}

		/// <summary>
		/// Close pending actions
		/// </summary>
		/// <param name="Output">C# Output</param>
		public void ClosePending(StringBuilder Output)
		{
			this.ClosePendingValues(Output);
		}

		/// <summary>
		/// Close pending value actions
		/// </summary>
		/// <param name="Output">C# Output</param>
		public void ClosePendingValues(StringBuilder Output)
		{
			if (this.ExportingValues)
			{
				this.ExportingValues = false;

				JSON.Indent(Output, this.ExportingValuesIndent - 1);
				Output.AppendLine("}");
				Output.AppendLine();
			}
		}
	}
}
