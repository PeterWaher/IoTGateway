using System;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Abstract base class for values.
	/// </summary>
	public abstract class Asn1Value : Asn1Node
	{
		private bool powerOfTwo = false;

		/// <summary>
		/// Abstract base class for values.
		/// </summary>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Value(Asn1Document Document)
			: base(Document)
		{
		}

		/// <summary>
		/// C# encoded value.
		/// </summary>
		public async Task<string> GetCSharpValue()
		{
			StringBuilder sb = new StringBuilder();
			await this.ExportCSharp(sb, emptyState, 0, CSharpExportPass.Explicit);
			return sb.ToString();
		}

		private static readonly CSharpExportSettings emptySettings = new CSharpExportSettings(string.Empty);
		private static readonly CSharpExportState emptyState = new CSharpExportState(emptySettings);

		/// <summary>
		/// If the value represents 2^original value.
		/// </summary>
		public bool PowerOfTwo
		{
			get => this.powerOfTwo;
			protected set => this.powerOfTwo = value;
		}

		/// <summary>
		/// Makes the value 2^value, for use with <see cref="FlagsAttribute"/>
		/// enumerations.
		/// </summary>
		public virtual void TwosPower()
		{
			throw new NotImplementedException("Invalid power of two.");
		}

		/// <summary>
		/// Exports the value to C#, as a value of a given type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value.</param>
		public virtual Task ExportValueCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1Type Type)
		{
			return this.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
		}

		/// <summary>
		/// Gets the definition of a type, following type references and type definitions.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <returns>Definition of type.</returns>
		protected static Asn1Node GetDefinition(Asn1Node Type)
		{
			if (Type is Asn1TypeDefinition TypeDefinition)
				return GetDefinition(TypeDefinition.Definition);
			else if (Type is Asn1TypeReference TypeReference &&
				TypeReference.Document.TryGetNamedNode(TypeReference.Identifier, out Asn1Node Node))
			{
				return GetDefinition(Node);
			}
			else
				return Type;
		}

	}
}
