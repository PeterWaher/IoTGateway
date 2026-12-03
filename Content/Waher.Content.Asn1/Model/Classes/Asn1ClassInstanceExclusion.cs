using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Information object set elements, from which a set of information objects are
	/// excluded (X.680, §50.4: EXCEPT).
	/// </summary>
	public class Asn1ClassInstanceExclusion : Asn1ClassInstanceElement
	{
		private readonly Asn1ClassInstanceElement[] included;
		private readonly Asn1ClassInstanceElement[] excluded;

		/// <summary>
		/// Information object set elements, from which a set of information objects are
		/// excluded (X.680, §50.4: EXCEPT).
		/// </summary>
		/// <param name="Included">Elements included.</param>
		/// <param name="Excluded">Elements excluded.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassInstanceExclusion(Asn1ClassInstanceElement[] Included,
			Asn1ClassInstanceElement[] Excluded, Asn1Document Document)
			: base(Document)
		{
			this.included = Included;
			this.excluded = Excluded;
		}

		/// <summary>
		/// Elements included.
		/// </summary>
		public Asn1ClassInstanceElement[] Included => this.included;

		/// <summary>
		/// Elements excluded.
		/// </summary>
		public Asn1ClassInstanceElement[] Excluded => this.excluded;

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			Append(sb, this.included);
			sb.Append(" EXCEPT ");
			Append(sb, this.excluded);

			return sb.ToString();
		}

		private static void Append(StringBuilder sb, Asn1ClassInstanceElement[] Elements)
		{
			bool First = true;

			foreach (Asn1ClassInstanceElement Element in Elements)
			{
				if (First)
					First = false;
				else
					sb.Append(" | ");

				sb.Append(Element.ToString());
			}
		}

		/// <summary>
		/// Gets information objects defined inline in a set of information object set
		/// elements.
		/// </summary>
		/// <param name="Elements">Information object set elements.</param>
		/// <returns>Information objects defined inline.</returns>
		public static IEnumerable<Asn1ClassInstance> GetInstances(Asn1ClassInstanceElement[] Elements)
		{
			foreach (Asn1ClassInstanceElement Element in Elements)
			{
				if (Element is Asn1ClassInstance Instance)
					yield return Instance;
				else if (Element is Asn1ClassInstanceExclusion Exclusion)
				{
					foreach (Asn1ClassInstance Instance2 in GetInstances(Exclusion.included))
						yield return Instance2;
				}
			}
		}

		/// <summary>
		/// Gets the information objects in a set of information object set elements.
		/// References to information object sets are replaced by the elements of the
		/// sets referenced, and exclusions are evaluated.
		/// </summary>
		/// <param name="Elements">Information object set elements.</param>
		/// <returns>Information objects, either defined inline, or referenced.</returns>
		public static Asn1ClassInstanceElement[] GetObjects(Asn1ClassInstanceElement[] Elements)
		{
			ChunkedList<Asn1ClassInstanceElement> Result = new ChunkedList<Asn1ClassInstanceElement>();
			GetObjects(Elements, Result, 0);
			return Result.ToArray();
		}

		private static void GetObjects(Asn1ClassInstanceElement[] Elements,
			ChunkedList<Asn1ClassInstanceElement> Result, int Depth)
		{
			foreach (Asn1ClassInstanceElement Element in Elements)
			{
				if (Element is Asn1ClassInstanceReference Reference &&
					Depth < 16 &&
					Reference.Document.TryGetNamedNode(Reference.Name, out Asn1ClassSet Set))
				{
					GetObjects(Set.Classes, Result, Depth + 1);
				}
				else if (Element is Asn1ClassInstanceExclusion Exclusion)
				{
					ChunkedList<Asn1ClassInstanceElement> Included = new ChunkedList<Asn1ClassInstanceElement>();
					ChunkedList<Asn1ClassInstanceElement> Excluded = new ChunkedList<Asn1ClassInstanceElement>();
					Dictionary<object, bool> ExcludedObjects = new Dictionary<object, bool>();

					GetObjects(Exclusion.included, Included, Depth + 1);
					GetObjects(Exclusion.excluded, Excluded, Depth + 1);

					foreach (Asn1ClassInstanceElement Excluded2 in Excluded)
						ExcludedObjects[GetIdentity(Excluded2)] = true;

					foreach (Asn1ClassInstanceElement Included2 in Included)
					{
						if (!ExcludedObjects.ContainsKey(GetIdentity(Included2)))
							Result.Add(Included2);
					}
				}
				else
					Result.Add(Element);
			}
		}

		/// <summary>
		/// Gets an object identifying the information object an element refers to.
		/// Information objects are identified by the values of the fields of their
		/// class that are marked UNIQUE, if available, as the same information object
		/// may be defined in different places (for instance, inline in different
		/// information object sets).
		/// </summary>
		/// <param name="Element">Information object set element.</param>
		/// <returns>Key or information object, or name of information object, if not found.</returns>
		private static object GetIdentity(Asn1ClassInstanceElement Element)
		{
			if (Element is Asn1ClassInstanceReference Reference)
			{
				if (Reference.Document.TryGetNamedNode(Reference.Name, out Asn1ClassInstance Instance))
					Element = Instance;
				else
					return Reference.Name;
			}

			if (Element is Asn1ClassInstance Instance2 && Instance2.TryGetUniqueKey(out string Key))
				return Key;
			else
				return Element;
		}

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
			foreach (Asn1ClassInstance Instance in GetInstances(this.included))
				await Instance.ExportCSharp(Output, State, Indent, Pass);
		}
	}
}
