using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Types;
using Waher.Content.Asn1.Model.Values;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents an ASN.1 module.
	/// </summary>
	public class Asn1Module : Asn1Node
	{
		private readonly Asn1Import[] imports;
		private readonly string[] exports;
		private readonly Asn1Node[] items;

		/// <summary>
		/// Represents an ASN.1 module.
		/// </summary>
		/// <param name="Imports">Optional Import instructions.</param>
		/// <param name="Exports">Optional Export instructions.</param>
		/// <param name="Items">Items in module.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Module(Asn1Import[] Imports, string[] Exports, Asn1Node[] Items,
			Asn1Document Document)
			: base(Document)
		{
			this.imports = Imports;
			this.exports = Exports;
			this.items = Items;
		
			this.SetAsChild(this.imports);
			this.SetAsChild(this.items);
		}

		/// <summary>
		/// Optional Import instructions.
		/// </summary>
		public Asn1Import[] Imports => this.imports;

		/// <summary>
		/// Optional Export instructions.
		/// </summary>
		public string[] Exports => this.exports;

		/// <summary>
		/// Items in module.
		/// </summary>
		public Asn1Node[] Items => this.items;

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override async Task ExportCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, CSharpExportPass Pass)
		{
			// Static fields are initialized in the order they are defined, while ASN.1
			// definitions can reference definitions made later in the module. Values are
			// therefore exported after the definitions they reference.

			Asn1Node[] Items = Pass == CSharpExportPass.Variables ? this.GetDependencyOrder() : this.items;

			foreach (Asn1Node Item in Items)
				await Item.ExportCSharp(Output, State, Indent, Pass);

			if (Pass != CSharpExportPass.Preprocess)
				State.ClosePending(Output);
		}

		/// <summary>
		/// Gets the items of the module, ordered so that items are placed after the items
		/// they reference. Otherwise, the original order is maintained.
		/// </summary>
		/// <returns>Ordered items.</returns>
		private Asn1Node[] GetDependencyOrder()
		{
			Dictionary<string, int> IndexByName = new Dictionary<string, int>();
			ChunkedList<Asn1Node> Result = new ChunkedList<Asn1Node>();
			int i, c = this.items.Length;
			int[] Status = new int[c];   // 0=Not visited, 1=Being visited, 2=Visited

			for (i = 0; i < c; i++)
			{
				if (this.items[i] is INamedNode NamedNode && !string.IsNullOrEmpty(NamedNode.Name))
					IndexByName[NamedNode.Name] = i;
			}

			// Values are placed first (after any items they reference), as constraints
			// of types and fields of information objects can reference them, also in
			// ways not detected when traversing the syntax tree.

			for (i = 0; i < c; i++)
			{
				if (this.items[i] is Asn1FieldValueDefinition)
					this.AddInDependencyOrder(i, IndexByName, Status, Result);
			}

			for (i = 0; i < c; i++)
				this.AddInDependencyOrder(i, IndexByName, Status, Result);

			return Result.ToArray();
		}

		private void AddInDependencyOrder(int Index, Dictionary<string, int> IndexByName,
			int[] Status, ChunkedList<Asn1Node> Result)
		{
			if (Status[Index] != 0)
				return;     // Visited, or circular reference.

			Status[Index] = 1;

			Asn1Node Item = this.items[Index];
			Predicate<Asn1Node> Callback = null;

			Callback = Node =>
			{
				if (Node is Asn1NamedValue)
					return true;   // Defines a name.
				else if (Node is Asn1ValueReference ValueReference)
					this.AddReferenceInDependencyOrder(Index, ValueReference.Identifier, IndexByName, Status, Result);
				else if (Node is Asn1TypeReference TypeReference)
					this.AddReferenceInDependencyOrder(Index, TypeReference.Identifier, IndexByName, Status, Result);
				else if (Node is Asn1ClassInstanceReference InstanceReference)
					this.AddReferenceInDependencyOrder(Index, InstanceReference.Name, IndexByName, Status, Result);
				else if (Node is Types.Asn1PropertyTypeReference PropertyTypeReference)
				{
					// Class field types (CLASS.&field) depend on the class definition, and
					// on any constraining object set.

					this.AddReferenceInDependencyOrder(Index, PropertyTypeReference.ClassName, IndexByName, Status, Result);
					this.AddReferenceInDependencyOrder(Index, PropertyTypeReference.ClassSet, IndexByName, Status, Result);
				}
				else if (Node is Asn1ClassDefinition ClassDefinition)
				{
					// Field definitions of classes are not child nodes of the class
					// definition, but can reference values, such as bounds of constraints.

					foreach (Asn1TypeDeclaration TypeDeclaration in ClassDefinition.TypeDeclarations ?? new Asn1TypeDeclaration[0])
						TypeDeclaration.Declaration?.ForEach(Callback);

					foreach (Asn1PropertyDefinition Property in ClassDefinition.Properties ?? new Asn1PropertyDefinition[0])
						Property.Type?.ForEach(Callback);
				}
				else if (Node is Asn1ClassInstance Instance && !Instance.Template)
				{
					// Field settings of information objects are not child nodes of the
					// information object, but can reference types and values.

					Dictionary<string, Asn1Node> Properties = Instance.Properties;

					if (!(Properties is null))
					{
						foreach (Asn1Node Property in Properties.Values)
						{
							if (Property != Node)
								Property?.ForEach(Callback);
						}
					}
				}

				return true;
			};

			Item.ForEach(Callback);

			Status[Index] = 2;
			Result.Add(Item);
		}

		private void AddReferenceInDependencyOrder(int Index, string Reference,
			Dictionary<string, int> IndexByName, int[] Status, ChunkedList<Asn1Node> Result)
		{
			if (!(Reference is null) &&
				IndexByName.TryGetValue(Reference, out int i) &&
				i != Index)
			{
				this.AddInDependencyOrder(i, IndexByName, Status, Result);
			}
		}


	}
}
