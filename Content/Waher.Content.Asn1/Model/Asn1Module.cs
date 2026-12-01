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

			Item.ForEach(Node =>
			{
				string Reference;

				if (Node is Asn1NamedValue)
					Reference = null;   // Defines a name.
				else if (Node is Asn1ValueReference ValueReference)
					Reference = ValueReference.Identifier;
				else if (Node is Asn1TypeReference TypeReference)
					Reference = TypeReference.Identifier;
				else if (Node is Asn1ClassInstanceReference InstanceReference)
					Reference = InstanceReference.Name;
				else
					Reference = null;

				if (!(Reference is null) &&
					IndexByName.TryGetValue(Reference, out int i) &&
					i != Index)
				{
					this.AddInDependencyOrder(i, IndexByName, Status, Result);
				}

				return true;
			});

			Status[Index] = 2;
			Result.Add(Item);
		}


	}
}
