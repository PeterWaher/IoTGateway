using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Types
{
	/// <summary>
	/// GeneralizedTime
	/// </summary>
	public class Asn1GeneralizedTime : Asn1Type
	{
		/// <summary>
		/// GeneralizedTime
		/// </summary>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1GeneralizedTime(Asn1Document Document)
			: base(Document)
		{
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (this.Optional ?? false)
					return "System.DateTimeOffset?";
				else
					return "System.DateTimeOffset";
			}
		}

		/// <summary>
		/// If the type is passed by reference.
		/// </summary>
		public override bool ByReference => false;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.GeneralizedTime),
			new Asn1Tag(UniversalTagNumber.GeneralizedTime, true)
		};

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override Task ExportCSharp(StringBuilder Output, CSharpExportState State, int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
			{
				Output.Append("System.DateTimeOffset");
				if (this.Optional ?? false)
					Output.Append('?');
			}
		
			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			Output.Append("ReadGeneralizedTime");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('(');
			Output.Append(State.Reader);

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			Output.Append(')');

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports optional read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="DefaultName">Name of default value.</param>
		/// <param name="ItemName">Name of item variable.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportTryReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, string DefaultName, 
			string ItemName, int Index, Asn1Tags? Tags)
		{
			Output.Append("TryReadGeneralizedTime");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('(');
			Output.Append(State.Reader);

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			if (string.IsNullOrEmpty(ItemName))
				Output.Append(", default, out var _Item) ? _Item : null");
			else
			{
				Output.Append(", ");
				Output.Append(DefaultName ?? "default");
				Output.Append(", out ");
				Output.Append(ItemName);
				Output.Append(')');
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports write logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportWriteCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			Output.Append("WriteGeneralizedTime");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('(');
			Output.Append(State.Writer);

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			Output.Append(", ");
			Output.Append(MemberOf);

			Output.Append(')');

			return Task.CompletedTask;
		}

	}
}
