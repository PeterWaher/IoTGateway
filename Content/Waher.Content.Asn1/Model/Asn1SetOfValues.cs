using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Restrictions;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Abstract base class for sets of values
	/// </summary>
	public abstract class Asn1SetOfValues : Asn1Node
	{
		private Dictionary<Asn1Document, Dictionary<string, string>> setNamesPerDocument = null;

		/// <summary>
		/// Abstract base class for sets of values
		/// </summary>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1SetOfValues(Asn1Document Document)
			: base(Document)
		{
		}

		/// <summary>
		/// Name of set.
		/// </summary>
		/// <param name="VariableName">Name of variable being checked.</param>
		public string GetSetName(string VariableName)
		{
			return this.GetSetName(VariableName, CSharpExportState.Current);
		}

		/// <summary>
		/// Name of set.
		/// </summary>
		/// <param name="VariableName">Name of variable being checked.</param>
		/// <param name="State">C# export state, if available.</param>
		public string GetSetName(string VariableName, CSharpExportState State)
		{
			// Sets are defined as static variables of the defined values class, when
			// restrictions are exported, and referenced from checks of member variables.
			// The same name must be used in both cases, regardless of the order in which
			// they are exported.
			//
			// Sets are exported as part of the document being exported, which may differ
			// from the document defining the set (for instance, when the set constrains
			// a type defined in another document, referenced from the document being
			// exported). Names must therefore be unique within the document being
			// exported.

			string Prefix;

			if (VariableName.StartsWith("this."))
			{
				VariableName = VariableName.Substring(5);
				Prefix = Asn1FieldValueDefinition.DefinedValues + ".";
			}
			else
				Prefix = string.Empty;

			Asn1Document Document = State?.Document ?? this.Document;

			if (this.setNamesPerDocument is null)
				this.setNamesPerDocument = new Dictionary<Asn1Document, Dictionary<string, string>>();

			if (!this.setNamesPerDocument.TryGetValue(Document, out Dictionary<string, string> SetNames))
			{
				SetNames = new Dictionary<string, string>();
				this.setNamesPerDocument[Document] = SetNames;
			}

			if (SetNames.TryGetValue(VariableName, out string Name))
				return Prefix + Name;

			Asn1Node Loop = this.Parent;
			Name = null;

			while (!(Loop is null) && Name is null)
			{
				if (Loop is Asn1Restriction Restriction)
				{
					Name = Restriction.GetType().Name;
					if (Name.StartsWith("Asn1"))
						Name = Name.Substring(4);
				}

				Loop = Loop.Parent;
			}

			if (string.IsNullOrEmpty(Name))
				Name = "Restriction";

			Name = VariableName + Name;

			int i = 1;
			string Suffix = string.Empty;

			while (Document.namedNodes.ContainsKey(Name + Suffix))
			{
				i++;
				Suffix = i.ToString();
			}

			Name += Suffix;

			if (Document.namedNodes.ContainsKey(Name))
				throw Document.SyntaxError("Identifier already defined: " + Name);

			Document.namedNodes[Name] = this;
			SetNames[VariableName] = Name;

			return Prefix + Name;
		}

		/// <summary>
		/// Exports the set definition to C#.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		public abstract Task ExportSetDefinitionCSharp(StringBuilder Output,
			CSharpExportState State, int Indent);

		/// <summary>
		/// Tries to get the enumerated type (ENUMERATED, or INTEGER with named numbers)
		/// constrained by the set, if the set contains values of such a type.
		/// </summary>
		/// <param name="Type">Constrained type, if found.</param>
		/// <returns>If the set contains values of an enumerated type.</returns>
		internal bool TryGetEnumerationType(out Asn1Type Type)
		{
			Asn1Node Loop = this.Parent;

			while (Loop is Asn1SetOfValues)
				Loop = Loop.Parent;

			if (Loop is Asn1InSet)
			{
				while (Loop is Asn1Restriction)
					Loop = Loop.Parent;

				if (Loop is Asn1Type Constrained &&
					Asn1Value.GetDefinition(Constrained) is Asn1Enumeration Enumeration &&
					!Enumeration.Flags)
				{
					Type = Constrained;
					return true;
				}
			}

			Type = null;
			return false;
		}

		/// <summary>
		/// Tries to get the constructed type (SEQUENCE, SET or CHOICE) constrained by the
		/// set, if the set contains values of such a type.
		/// </summary>
		/// <param name="Type">Constrained type, if found.</param>
		/// <returns>If the set contains values of a constructed type.</returns>
		internal bool TryGetConstructedType(out Asn1Type Type)
		{
			Asn1Node Loop = this.Parent;

			while (Loop is Asn1SetOfValues || Loop is Asn1Restriction)
				Loop = Loop.Parent;

			if (Loop is Asn1Type Constrained)
			{
				Asn1Node Definition = Asn1Value.GetDefinition(Constrained);

				if (Definition is Asn1List || Definition is Asn1Choice)
				{
					Type = Constrained;
					return true;
				}
			}

			Type = null;
			return false;
		}
	}
}
