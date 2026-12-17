using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Exceptions;
using Waher.Content.Asn1.Model;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Predefined;
using Waher.Content.Asn1.Model.Restrictions;
using Waher.Content.Asn1.Model.Types;
using Waher.Content.Asn1.Model.Values;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Keeps track of types identified by Object Identifiers, when generating C# code:
	/// Types used in type fields of information objects, whose classes have a UNIQUE
	/// OBJECT IDENTIFIER field, and fields of SEQUENCE and SET types whose values are
	/// identified by such Object Identifiers.
	///
	/// For each type field of such classes (or aliases of such classes), an interface
	/// implementing <see cref="IIdentifiableType"/> and a corresponding partial abstract
	/// base class deriving from <see cref="IdentifiableType"/> are generated. Classes
	/// generated for types identified by Object Identifiers derive from these, and can be
	/// found using the inventory of types maintained by
	/// <see cref="Waher.Runtime.Inventory.Types"/>.
	///
	/// Classes generated for SEQUENCE, SET and CHOICE types identified by Object
	/// Identifiers derive from these base classes directly. For other types (such as
	/// SEQUENCE OF, SET OF, string, BIT STRING, OCTET STRING, INTEGER and NULL types),
	/// value classes are generated, containing the value in a field named Value. Value
	/// classes of named types are named after the types, with the suffix Value. Value
	/// classes of types defined in the information objects themselves are nested in the
	/// classes generated for the information objects, and are named after the type
	/// fields, with the suffix Value.
	///
	/// Code is not generated for types defined in documents used as references (see
	/// <see cref="Asn1ReferenceFolder"/>). The classes generated for them previously only
	/// support the Object Identifiers of information objects defined in documents used
	/// as references. If information objects defined in documents for which code is
	/// generated identify such types by other Object Identifiers, classes deriving from
	/// the referenced classes are generated, supporting these Object Identifiers. They are
	/// named after the types, with the suffix Identified. (Partial classes cannot span
	/// assemblies.) Value classes for such types are generated in full, in the namespaces
	/// of the modules defining the information objects.
	/// </summary>
	internal class CSharpIdentifiableTypes
	{
		private readonly Dictionary<Asn1Document, bool> documents = new Dictionary<Asn1Document, bool>();
		private readonly Dictionary<Asn1Node, Dictionary<string, IdentifiableInterface>> interfaces =
			new Dictionary<Asn1Node, Dictionary<string, IdentifiableInterface>>();
		private readonly Dictionary<string, Dictionary<string, IdentifiableInterface>> predefinedInterfaces =
			new Dictionary<string, Dictionary<string, IdentifiableInterface>>();
		private readonly Dictionary<Asn1Node, ChunkedList<Identification>> identifications =
			new Dictionary<Asn1Node, ChunkedList<Identification>>();
		private readonly Dictionary<Tuple<Asn1ClassInstance, Asn1Document, string>, bool> objectsProcessed =
			new Dictionary<Tuple<Asn1ClassInstance, Asn1Document, string>, bool>();
		private readonly Dictionary<Asn1FieldDefinition, IdentifiedContent> contents =
			new Dictionary<Asn1FieldDefinition, IdentifiedContent>();
		private readonly Dictionary<Asn1Node, bool> valueTypes = new Dictionary<Asn1Node, bool>();

		/// <summary>
		/// Keeps track of types identified by Object Identifiers, when generating C# code.
		/// </summary>
		public CSharpIdentifiableTypes()
		{
		}

		/// <summary>
		/// Documents included, directly or indirectly, when generating code.
		/// </summary>
		public Asn1Document[] Documents
		{
			get
			{
				Asn1Document[] Result = new Asn1Document[this.documents.Count];
				this.documents.Keys.CopyTo(Result, 0);
				return Result;
			}
		}

		#region Analysis

		/// <summary>
		/// Includes the information objects defined in a document, and in the documents it
		/// imports, directly or indirectly. Types are identified by information objects
		/// defined in any of the documents for which code is generated.
		/// </summary>
		/// <param name="Document">ASN.1 document.</param>
		public async Task Include(Asn1Document Document)
		{
			ChunkedList<Asn1Document> Added = new ChunkedList<Asn1Document>();

			await this.AddDocument(Document, Added);

			foreach (Asn1Document Doc in Added)
				this.ProcessDocument(Doc);
		}

		private async Task AddDocument(Asn1Document Document, ChunkedList<Asn1Document> Added)
		{
			if (Document is null || this.documents.ContainsKey(Document))
				return;

			this.documents[Document] = true;
			Added.Add(Document);

			Asn1Import[] Imports = Document.Root?.Body?.Imports;
			if (Imports is null)
				return;

			foreach (Asn1Import Import in Imports)
			{
				if (string.IsNullOrEmpty(Import.Module))
					continue;

				Asn1Document Imported;

				try
				{
					Imported = await Import.LoadDocument();
				}
				catch (FileNotFoundException)
				{
					continue;   // Reported when generating code for the document.
				}

				await this.AddDocument(Imported, Added);
			}
		}

		private void ProcessDocument(Asn1Document Document)
		{
			// Information objects defined by reference are resolved when processed, which
			// may parse definitions. A copy of the named nodes is therefore used.

			Asn1Node[] Nodes = new Asn1Node[Document.namedNodes.Count];
			Document.namedNodes.Values.CopyTo(Nodes, 0);

			foreach (Asn1Node Node in Nodes)
			{
				if (Node.Document != Document)
					continue;   // Imported

				if (Node is Asn1ClassInstance Instance)
					this.AddObject(Instance, Instance.ClassReference, Document, 0);
				else if (Node is Asn1ClassSet Set && !Set.Template)
					this.AddObjects(Set.Classes, Set.ClassReference ?? Set.ClassName, Document, 0);
			}
		}

		/// <summary>
		/// Adds the information objects of an information object set.
		/// </summary>
		/// <param name="Elements">Elements of information object set.</param>
		/// <param name="ClassReference">Reference to the class (or class alias) of the
		/// information object set.</param>
		/// <param name="ReferenceDocument">Document in which the class reference is made.</param>
		/// <param name="Depth">Recursion depth.</param>
		private void AddObjects(Asn1ClassInstanceElement[] Elements, string ClassReference,
			Asn1Document ReferenceDocument, int Depth)
		{
			if (Elements is null || Depth > 16)
				return;

			foreach (Asn1ClassInstanceElement Element in Asn1ClassInstanceExclusion.GetObjects(Elements))
			{
				if (Element is Asn1ClassInstance Instance)
					this.AddObject(Instance, ClassReference, ReferenceDocument, Depth);
				else if (Element is Asn1ClassInstanceReference Reference &&
					Reference.Document.TryGetNamedNode(Reference.Name, out Asn1ClassInstance Instance2))
				{
					this.AddObject(Instance2, ClassReference, ReferenceDocument, Depth);
				}
			}
		}

		/// <summary>
		/// Adds an information object. Types set in type fields of the object are
		/// identified by the UNIQUE OBJECT IDENTIFIER field of the object.
		/// </summary>
		/// <param name="Instance">Information object.</param>
		/// <param name="ClassReference">Reference to the class (or class alias) of the
		/// information object.</param>
		/// <param name="ReferenceDocument">Document in which the class reference is made.</param>
		/// <param name="Depth">Recursion depth.</param>
		private void AddObject(Asn1ClassInstance Instance, string ClassReference,
			Asn1Document ReferenceDocument, int Depth)
		{
			if (Instance is null || Instance.Template || Depth > 16)
				return;

			Asn1ClassDefinition Class;
			Dictionary<string, Asn1Node> Properties;

			try
			{
				Class = Instance.Class;
				Properties = Instance.Properties;
			}
			catch (Asn1Exception)
			{
				return;     // Reported when generating code for the information object.
			}

			if (Class?.Properties is null || Properties is null)
				return;

			if (string.IsNullOrEmpty(ClassReference))
			{
				ClassReference = Class.Name;
				ReferenceDocument = Class.Document;
			}

			Tuple<Asn1ClassInstance, Asn1Document, string> Key =
				new Tuple<Asn1ClassInstance, Asn1Document, string>(Instance, ReferenceDocument, ClassReference);

			if (this.objectsProcessed.ContainsKey(Key))
				return;

			this.objectsProcessed[Key] = true;

			foreach (Asn1PropertyDefinition Property in Class.Properties)
			{
				if (IsTypeField(Property))
				{
					if (!this.TryGetInterface(ReferenceDocument, ClassReference, Property.Name,
						out IdentifiableInterface Interface) ||
						Interface.Class.Name != Class.Name ||
						!Properties.TryGetValue(Property.Name, out Asn1Node Setting) ||
						!(Setting is Model.Classes.Asn1PropertyTypeReference TypeSetting) ||
						!Properties.TryGetValue(Interface.UniqueField, out Asn1Node IdNode) ||
						!(IdNode is Asn1PropertyValue Id) ||
						!TryGetObjectId(Id.Value, 0, out string Oid))
					{
						continue;
					}

					Asn1Type Construct = ResolveConstruct(TypeSetting.Type, 0);

					if (!(Construct is null))
						this.AddIdentification(Construct, Interface, Oid, Instance.Name, Instance.Document);
					else if (TryGetValueType(TypeSetting.Type, out Asn1Node ValueType))
					{
						this.valueTypes[ValueType] = true;
						this.AddIdentification(ValueType, Interface, Oid, Instance.Name, Instance.Document);
					}
				}
				else if (Properties.TryGetValue(Property.Name, out Asn1Node Setting) &&
					Setting is Asn1PropertyValue Value &&
					TryGetClassReference(Property, out string FieldClassReference))
				{
					// Information objects defined in object fields and object set
					// fields.

					if (Value.Value is Asn1ClassInstanceValue InstanceValue)
					{
						this.AddObject(InstanceValue.Instance, FieldClassReference,
							Property.Document, Depth + 1);
					}
					else if (Value.Value is Asn1ClassSetValue SetValue)
					{
						this.AddObjects(SetValue.Elements, FieldClassReference,
							Property.Document, Depth + 1);
					}
				}
			}
		}

		private static bool TryGetClassReference(Asn1PropertyDefinition Property,
			out string ClassReference)
		{
			Asn1Type Type = Property.Type;

			if (Type is Asn1SequenceOf SequenceOf)
				Type = SequenceOf.ElementType;

			if (Type is Asn1TypeReference Reference &&
				Reference.Document.TryGetClass(Reference.Identifier, out _))
			{
				ClassReference = Reference.Identifier;
				return true;
			}
			else
			{
				ClassReference = null;
				return false;
			}
		}

		private void AddIdentification(Asn1Node Construct, IdentifiableInterface Interface,
			string Oid, string ObjectName, Asn1Document ObjectDocument)
		{
			if (!this.identifications.TryGetValue(Construct, out ChunkedList<Identification> List))
			{
				List = new ChunkedList<Identification>();
				this.identifications[Construct] = List;
			}

			foreach (Identification Identification in List)
			{
				if (Identification.Interface == Interface && Identification.Oid == Oid)
				{
					Identification.AddObject(ObjectName, ObjectDocument);
					return;
				}
			}

			List.Add(new Identification(Interface, Oid, ObjectName, ObjectDocument));
		}

		/// <summary>
		/// Gets the document in which the class (or value class) of a type identified by
		/// Object Identifiers is generated.
		/// </summary>
		/// <param name="Node">SEQUENCE, SET or CHOICE type, or node identifying the type
		/// of a value class.</param>
		/// <returns>Document in which the class is generated.</returns>
		private static Asn1Document GetGeneratingDocument(Asn1Node Node)
		{
			// Types instantiated from parameterized types are parsed in the documents
			// defining the parameterized types, but are generated where they are
			// instantiated. Types defined in information objects are generated in the
			// classes of the information objects.

			if (Node is Asn1TypeDefinition TypeDef)
				return TypeDef.Document;
			else if (Node.Parent is Asn1TypeDefinition Parent)
				return Parent.Document;
			else if (Node.TryGetAncestor(out Asn1ClassInstance Instance))
				return Instance.Document;
			else
				return Node.Document;
		}

		/// <summary>
		/// Checks if the class (or value class) of a type identified by Object Identifiers
		/// is defined in a document used as a reference. Such classes are not generated.
		/// Code generated for the document previously is referenced instead.
		/// </summary>
		/// <param name="Node">SEQUENCE, SET or CHOICE type, or node identifying the type
		/// of a value class.</param>
		/// <returns>If the class is defined in a document used as a reference.</returns>
		private static bool IsReferenced(Asn1Node Node)
		{
			return GetGeneratingDocument(Node)?.IsReference ?? false;
		}

		/// <summary>
		/// Checks if a class property is a type field.
		/// </summary>
		/// <param name="Property">Property definition.</param>
		/// <returns>If the property is a type field.</returns>
		internal static bool IsTypeField(Asn1PropertyDefinition Property)
		{
			return !string.IsNullOrEmpty(Property?.Name) &&
				char.IsUpper(Property.Name[0]) &&
				Property.Type is Asn1Any;
		}

		/// <summary>
		/// Tries to get the name of the UNIQUE OBJECT IDENTIFIER field of a class.
		/// </summary>
		/// <param name="Class">Class definition.</param>
		/// <param name="FieldName">Name of field, if found.</param>
		/// <returns>If such a field was found.</returns>
		private static bool TryGetUniqueObjectIdField(Asn1ClassDefinition Class, out string FieldName)
		{
			foreach (Asn1PropertyDefinition Property in Class.Properties)
			{
				if (!string.IsNullOrEmpty(Property.Name) &&
					!char.IsUpper(Property.Name[0]) &&
					(Property.Type?.Unique ?? false) &&
					IsObjectIdentifierType(Property.Type, 0))
				{
					FieldName = Property.Name;
					return true;
				}
			}

			FieldName = null;
			return false;
		}

		/// <summary>
		/// Checks if a type is an OBJECT IDENTIFIER type.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Depth">Recursion depth.</param>
		/// <returns>If the type is an OBJECT IDENTIFIER type.</returns>
		private static bool IsObjectIdentifierType(Asn1Type Type, int Depth)
		{
			if (Depth > 16)
				return false;

			if (Type is Asn1ObjectIdentifier ObjectIdentifier)
				return !ObjectIdentifier.Relative;
			else if (Type is Model.Types.Asn1PropertyTypeReference PropertyTypeReference)
			{
				return PropertyTypeReference.TryGetFieldType(out Asn1Type FieldType) &&
					IsObjectIdentifierType(FieldType, Depth + 1);
			}
			else if (Type is Asn1TypeReference Reference)
			{
				return Reference.Document.namedNodes.TryGetValue(Reference.Identifier, out Asn1Node Node) &&
					Node is Asn1TypeDefinition TypeDef &&
					IsObjectIdentifierType(TypeDef.Definition, Depth + 1);
			}
			else
				return false;
		}

		/// <summary>
		/// Tries to get the constant value of an Object Identifier value.
		/// </summary>
		/// <param name="Value">Object Identifier value.</param>
		/// <param name="Depth">Recursion depth.</param>
		/// <param name="Oid">Object Identifier, in dotted notation, if successful.</param>
		/// <returns>If the value could be evaluated.</returns>
		private static bool TryGetObjectId(Asn1Value Value, int Depth, out string Oid)
		{
			Oid = null;

			if (Depth > 16)
				return false;

			if (Value is Asn1Oid ObjectId)
			{
				ChunkedList<BigInteger> Arcs = new ChunkedList<BigInteger>();

				if (!ObjectId.TryGetArcs(Arcs, 0) || Arcs.Count == 0)
					return false;

				StringBuilder sb = new StringBuilder();
				bool First = true;

				foreach (BigInteger Arc in Arcs)
				{
					if (Arc.Sign < 0 || Arc > uint.MaxValue)
						return false;   // Cannot be represented by Asn1.ObjectId.

					if (First)
						First = false;
					else
						sb.Append('.');

					sb.Append(Arc.ToString());
				}

				Oid = sb.ToString();
				return true;
			}
			else if (Value is Asn1ValueReference Reference &&
				!(Reference is Asn1NamedValue) &&
				!(Reference is Asn1RestrictedValueReference) &&
				Reference.Document.TryGetNamedNode(Reference.Identifier, out Asn1FieldValueDefinition Definition))
			{
				return TryGetObjectId(Definition.Value, Depth + 1, out Oid);
			}
			else
				return false;
		}

		/// <summary>
		/// Resolves the SEQUENCE, SET or CHOICE type for which a class is generated, given
		/// a type set in a type field of an information object.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Depth">Recursion depth.</param>
		/// <returns>Type for which a class is generated, or null, if no such class is
		/// generated.</returns>
		internal static Asn1Type ResolveConstruct(Asn1Type Type, int Depth)
		{
			if (Depth > 16)
				return null;

			if (Type is Asn1Sequence || Type is Asn1Set || Type is Asn1Choice)
				return Type;
			else if (Type is Asn1TypeReference Reference &&
				Reference.Document.namedNodes.TryGetValue(Reference.Identifier, out Asn1Node Node) &&
				Node is Asn1TypeDefinition TypeDef &&
				!TypeDef.Template)
			{
				// Classes generated for SEQUENCE, SET and CHOICE types encode the tags of
				// the type definitions defining them. Tags applied to references to such
				// types are not.

				if (TypeDef.Definition is Asn1Sequence ||
					TypeDef.Definition is Asn1Set ||
					TypeDef.Definition is Asn1Choice)
				{
					return TypeDef.Definition;
				}
				else if (!TypeDef.Tag.HasValue)
					return ResolveConstruct(TypeDef.Definition, Depth + 1);
			}

			return null;
		}

		/// <summary>
		/// Tries to get the node identifying a type, that is not a SEQUENCE, SET or CHOICE
		/// type, set in a type field of an information object. A value class is generated
		/// for the type, if it is identified by Object Identifiers.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="ValueType">Type definition, if the type is a reference to a named
		/// type, or the type itself, if the type is defined in the information object.</param>
		/// <returns>If a value class can be generated for the type.</returns>
		private static bool TryGetValueType(Asn1Type Type, out Asn1Node ValueType)
		{
			ValueType = null;

			if (!IsValueType(Type, 0))
				return false;

			if (Type is Asn1TypeReference Reference)
			{
				if (!Reference.Document.namedNodes.TryGetValue(Reference.Identifier, out ValueType))
					return false;
			}
			else
				ValueType = Type;

			return true;
		}

		/// <summary>
		/// Checks if values of a type can be read and written by a value class. Open types,
		/// and types defined by references to fields of information object classes, are
		/// not supported.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Depth">Recursion depth.</param>
		/// <returns>If a value class can be generated for the type.</returns>
		private static bool IsValueType(Asn1Type Type, int Depth)
		{
			if (Type is null || Depth > 16)
				return false;
			else if (Type is Asn1Any || Type is Model.Types.Asn1PropertyTypeReference)
				return false;
			else if (Type is Asn1TypeReference Reference)
			{
				return Reference.Document.namedNodes.TryGetValue(Reference.Identifier, out Asn1Node Node) &&
					Node is Asn1TypeDefinition TypeDef &&
					!TypeDef.Template &&
					!TypeDef.TryGetType(out Asn1ClassDefinition _) &&
					IsValueType(TypeDef.Definition, Depth + 1);
			}
			else if (Type is Asn1SequenceOf SequenceOf)
				return IsValueType(SequenceOf.ElementType, Depth + 1);
			else if (Type is Asn1SetOf SetOf)
				return IsValueType(SetOf.Type, Depth + 1);
			else
				return true;
		}

		#endregion

		#region Interfaces

		/// <summary>
		/// Tries to get the interface of types identified in a type field of the
		/// information objects of a class, or class alias.
		/// </summary>
		/// <param name="Document">Document in which the class is referenced.</param>
		/// <param name="ClassReference">Reference to class, or class alias.</param>
		/// <param name="FieldName">Name of type field.</param>
		/// <param name="Interface">Interface, if found.</param>
		/// <returns>If the class has a UNIQUE OBJECT IDENTIFIER field, and the field is a
		/// type field.</returns>
		internal bool TryGetInterface(Asn1Document Document, string ClassReference,
			string FieldName, out IdentifiableInterface Interface)
		{
			Interface = null;

			if (Document is null ||
				string.IsNullOrEmpty(ClassReference) ||
				string.IsNullOrEmpty(FieldName) ||
				!Document.namedNodes.TryGetValue(ClassReference, out Asn1Node Node))
			{
				return false;
			}

			return this.TryGetInterface(Node, FieldName, 0, out Interface);
		}

		private bool TryGetInterface(Asn1Node Definition, string FieldName, int Depth,
			out IdentifiableInterface Interface)
		{
			Dictionary<string, IdentifiableInterface> ByField;

			Interface = null;

			if (Depth > 16)
				return false;

			if (Definition is TypeIdentifier || Definition is AbstractSyntax)
			{
				// Predefined classes are defined in each document, and are generated
				// once, in the base namespace.

				string Name = ((Asn1ClassDefinition)Definition).Name;

				if (!this.predefinedInterfaces.TryGetValue(Name, out ByField))
				{
					ByField = new Dictionary<string, IdentifiableInterface>();
					this.predefinedInterfaces[Name] = ByField;
				}
			}
			else if (Definition is Asn1ClassDefinition || Definition is Asn1TypeDefinition)
			{
				if (!this.interfaces.TryGetValue(Definition, out ByField))
				{
					ByField = new Dictionary<string, IdentifiableInterface>();
					this.interfaces[Definition] = ByField;
				}
			}
			else
				return false;

			if (!ByField.TryGetValue(FieldName, out Interface))
			{
				Interface = this.CreateInterface(Definition, FieldName, Depth);
				ByField[FieldName] = Interface;
			}

			return !(Interface is null);
		}

		private IdentifiableInterface CreateInterface(Asn1Node Definition, string FieldName,
			int Depth)
		{
			if (Definition is Asn1ClassDefinition Class)
			{
				if (Class.Template ||
					!Class.TryGetProperty(FieldName, out Asn1PropertyDefinition Property) ||
					!IsTypeField(Property) ||
					!TryGetUniqueObjectIdField(Class, out string UniqueField))
				{
					return null;
				}

				bool Predefined = Class is TypeIdentifier || Class is AbstractSyntax;

				return new IdentifiableInterface(Class.Name, FieldName, UniqueField, Class,
					Predefined ? null : Class.Document, null);
			}
			else if (Definition is Asn1TypeDefinition TypeDef &&
				!TypeDef.Template &&
				!TypeDef.Tag.HasValue &&
				TypeDef.Definition is Asn1TypeReference Reference &&
				Reference.Document.namedNodes.TryGetValue(Reference.Identifier, out Asn1Node Aliased) &&
				this.TryGetInterface(Aliased, FieldName, Depth + 1, out IdentifiableInterface Base))
			{
				// Class alias: Defines a class of identifiable types of its own, that is
				// also a class of identifiable types of the aliased class.

				return new IdentifiableInterface(TypeDef.Name, FieldName, Base.UniqueField,
					Base.Class, TypeDef.Document, Base);
			}
			else
				return null;
		}

		/// <summary>
		/// Exports interfaces and abstract base classes of types identified in the type
		/// fields of information objects of a class or class alias.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Definition">Class definition, or type definition defining a class
		/// alias.</param>
		internal void ExportInterfaces(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1Node Definition)
		{
			Asn1ClassDefinition Class;

			if (Definition is Asn1ClassDefinition ClassDefinition)
				Class = ClassDefinition;
			else if (!(Definition is Asn1TypeDefinition TypeDef) ||
				!TypeDef.TryGetType(out Class))
			{
				return;
			}

			if (Class.Properties is null)
				return;

			foreach (Asn1PropertyDefinition Property in Class.Properties)
			{
				if (!IsTypeField(Property) ||
					!this.TryGetInterface(Definition, Property.Name, 0, out IdentifiableInterface Interface))
				{
					continue;
				}

				JSON.Indent(Output, Indent);
				Output.Append("public interface ");
				Output.Append(Interface.InterfaceName);
				Output.Append(" : ");

				if (Interface.Base is null)
					Output.AppendLine("Asn1.IIdentifiableType");
				else
					Output.AppendLine(Interface.Base.GetInterfaceReference(State));

				JSON.Indent(Output, Indent);
				Output.AppendLine("{");
				JSON.Indent(Output, Indent);
				Output.AppendLine("}");
				Output.AppendLine();

				JSON.Indent(Output, Indent);
				Output.Append("public abstract partial class ");
				Output.Append(Interface.BaseClassName);
				Output.Append(" : ");

				if (Interface.Base is null)
					Output.Append("Asn1.IdentifiableType");
				else
					Output.Append(Interface.Base.GetBaseClassReference(State));

				Output.Append(", ");
				Output.AppendLine(Interface.InterfaceName);

				JSON.Indent(Output, Indent);
				Output.AppendLine("{");
				JSON.Indent(Output, Indent);
				Output.AppendLine("}");
				Output.AppendLine();
			}
		}

		#endregion

		#region Identifiable classes

		/// <summary>
		/// Checks if a class generated for a type implements the interface of a class
		/// of identifiable types.
		/// </summary>
		/// <param name="Construct">SEQUENCE, SET or CHOICE type, or node identifying the
		/// type of a value class.</param>
		/// <param name="Interface">Interface, or null, if any identifiable type is
		/// accepted.</param>
		/// <returns>If the class generated for the type implements the interface.</returns>
		internal bool Implements(Asn1Node Construct, IdentifiableInterface Interface)
		{
			if (Construct is null ||
				!this.identifications.TryGetValue(Construct, out ChunkedList<Identification> List))
			{
				return false;
			}

			// Classes generated previously, for types defined in documents used as
			// references, only implement the interfaces of identifications made in
			// documents used as references.

			bool Referenced = IsReferenced(Construct);

			foreach (Identification Identification in List)
			{
				if (Referenced && !Identification.DefinedInReference)
					continue;

				if (Interface is null || Identification.Interface.IsOrDerivesFrom(Interface))
					return true;
			}

			return false;
		}

		/// <summary>
		/// Gets the base class and interfaces of the class generated for a SEQUENCE, SET
		/// or CHOICE type, or of a value class.
		/// </summary>
		/// <param name="Construct">SEQUENCE, SET or CHOICE type, or node identifying the
		/// type of a value class.</param>
		/// <param name="State">C# export state.</param>
		/// <returns>C# base class and interfaces.</returns>
		internal string GetBaseTypes(Asn1Node Construct, CSharpExportState State)
		{
			if (!this.identifications.TryGetValue(Construct, out ChunkedList<Identification> List))
				return "Asn1.Construct";
			else
				return GetBaseTypes(List, null, State);
		}

		/// <summary>
		/// Gets the base class and interfaces of a class of identifiable types.
		/// </summary>
		/// <param name="List">Identifications of the type.</param>
		/// <param name="BaseClass">C# reference to the base class, or null, if the class
		/// derives from the partial abstract base class of the first interface.</param>
		/// <param name="State">C# export state.</param>
		/// <returns>C# base class and interfaces.</returns>
		private static string GetBaseTypes(ChunkedList<Identification> List, string BaseClass,
			CSharpExportState State)
		{
			ChunkedList<IdentifiableInterface> Implemented = new ChunkedList<IdentifiableInterface>();
			StringBuilder sb = new StringBuilder();

			if (!(BaseClass is null))
				sb.Append(BaseClass);

			foreach (Identification Identification in List)
			{
				IdentifiableInterface Interface = Identification.Interface;

				if (sb.Length == 0)
					sb.Append(Interface.GetBaseClassReference(State));
				else
				{
					bool Found = false;

					foreach (IdentifiableInterface Prev in Implemented)
					{
						if (Prev.IsOrDerivesFrom(Interface))
						{
							Found = true;
							break;
						}
					}

					if (Found)
						continue;

					sb.Append(", ");
					sb.Append(Interface.GetInterfaceReference(State));
				}

				Implemented.Add(Interface);
			}

			return sb.ToString();
		}

		/// <summary>
		/// Exports members of identifiable types, to the class generated for a SEQUENCE,
		/// SET or CHOICE type identified by Object Identifiers, or to a value class.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Construct">SEQUENCE, SET or CHOICE type, or node identifying the
		/// type of a value class.</param>
		internal void ExportMembers(StringBuilder Output, CSharpExportState State, int Indent,
			Asn1Node Construct)
		{
			if (this.identifications.TryGetValue(Construct, out ChunkedList<Identification> List))
				ExportMembers(Output, Indent, List, null);
		}

		/// <summary>
		/// Exports members of identifiable types.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="List">Identifications of the type.</param>
		/// <param name="ClassName">C# name of the class, if the members are implemented
		/// explicitly, in a class deriving from a class generated previously for a type
		/// defined in a document used as a reference, or null, if the members override the
		/// members of the partial abstract base classes.</param>
		private static void ExportMembers(StringBuilder Output, int Indent,
			ChunkedList<Identification> List, string ClassName)
		{
			Dictionary<string, ChunkedList<string>> NamesByOid = new Dictionary<string, ChunkedList<string>>();
			ChunkedList<string> Oids = new ChunkedList<string>();

			foreach (Identification Identification in List)
			{
				if (!NamesByOid.TryGetValue(Identification.Oid, out ChunkedList<string> Names))
				{
					Names = new ChunkedList<string>();
					NamesByOid[Identification.Oid] = Names;
					Oids.Add(Identification.Oid);
				}

				foreach (string Name in Identification.ObjectNames)
				{
					if (!Names.Contains(Name))
						Names.Add(Name);
				}
			}

			// public Grade Supports(ObjectId)
			//
			// Classes deriving from classes generated previously, implement the interfaces
			// explicitly, as the classes they derive from may not be identifiable types.
			// Types are found and created using the interfaces.

			Output.AppendLine();
			JSON.Indent(Output, Indent);

			if (ClassName is null)
				Output.AppendLine("public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)");
			else
				Output.AppendLine("Waher.Runtime.Inventory.Grade Waher.Runtime.Inventory.IProcessingSupport<Asn1.ObjectId>.Supports(Asn1.ObjectId Oid)");

			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("switch (Oid?.Oid)");
			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("{");

			foreach (string Oid in Oids)
			{
				JSON.Indent(Output, Indent + 2);
				Output.Append("case \"");
				Output.Append(Oid);
				Output.Append("\":");

				ChunkedList<string> Names = NamesByOid[Oid];

				if (Names.Count > 0)
				{
					Output.Append("   // ");
					Output.Append(string.Join(", ", Names.ToArray()));
				}

				Output.AppendLine();
			}

			JSON.Indent(Output, Indent + 3);
			Output.AppendLine("return Waher.Runtime.Inventory.Grade.Ok;");
			Output.AppendLine();

			JSON.Indent(Output, Indent + 2);
			Output.AppendLine("default:");
			JSON.Indent(Output, Indent + 3);
			Output.AppendLine("return Waher.Runtime.Inventory.Grade.NotAtAll;");

			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("}");
			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			// public IIdentifiableType CreateInstance(Reader)

			Output.AppendLine();
			JSON.Indent(Output, Indent);

			if (ClassName is null)
			{
				Output.AppendLine("public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)");
				JSON.Indent(Output, Indent);
				Output.AppendLine("{");
				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("return Create(Reader);");
			}
			else
			{
				// The static Create method of the class derived from creates instances
				// of the class derived from.

				Output.AppendLine("Asn1.IIdentifiableType Asn1.IIdentifiableType.CreateInstance(Asn1F.AsnReader Reader)");
				JSON.Indent(Output, Indent);
				Output.AppendLine("{");
				JSON.Indent(Output, Indent + 1);
				Output.Append(ClassName);
				Output.Append(" _Result = new ");
				Output.Append(ClassName);
				Output.AppendLine("();");
				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("_Result.Read(Reader);");
				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("return _Result;");
			}

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");
		}

		#endregion

		#region Value classes

		/// <summary>
		/// Exports a value class for values of a named type, if the type is not a
		/// SEQUENCE, SET or CHOICE type, and is identified by Object Identifiers. The class
		/// is named after the type, with the suffix Value.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="TypeDef">Type definition.</param>
		internal Task ExportValueClass(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1TypeDefinition TypeDef)
		{
			if (TypeDef.Document != State.Document ||
				!this.valueTypes.ContainsKey(TypeDef) ||
				!this.identifications.TryGetValue(TypeDef, out ChunkedList<Identification> List))
			{
				return Task.CompletedTask;
			}

			return ExportValueClass(Output, State, Indent, List,
				new Asn1TypeReference(TypeDef.Name, TypeDef.Document),
				GetValueClassName(TypeDef.Name));
		}

		/// <summary>
		/// Exports a value class for values of a type defined in a type field setting of
		/// an information object, if the type is not a SEQUENCE, SET or CHOICE type, and is
		/// identified by Object Identifiers. The class is nested in the class generated
		/// for the information object, and is named after the type field, with the
		/// suffix Value.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Setting">Type field setting.</param>
		internal Task ExportValueClass(StringBuilder Output, CSharpExportState State,
			int Indent, Model.Classes.Asn1PropertyTypeReference Setting)
		{
			if (Setting.Type is null ||
				!this.valueTypes.ContainsKey(Setting.Type) ||
				!this.identifications.TryGetValue(Setting.Type, out ChunkedList<Identification> List))
			{
				return Task.CompletedTask;
			}

			return ExportValueClass(Output, State, Indent, List, Setting.Type,
				GetValueClassName(Setting.Name));
		}

		/// <summary>
		/// Gets the C# name of a value class.
		/// </summary>
		/// <param name="Name">Name of type, or type field.</param>
		/// <returns>C# name of value class.</returns>
		private static string GetValueClassName(string Name)
		{
			return Asn1Node.ToCSharp(Name) + "Value";
		}

		/// <summary>
		/// Exports a value class.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="List">Identifications of the type of the value class.</param>
		/// <param name="Type">Type of values.</param>
		/// <param name="ClassName">C# name of value class.</param>
		private static async Task ExportValueClass(StringBuilder Output, CSharpExportState State,
			int Indent, ChunkedList<Identification> List, Asn1Type Type, string ClassName)
		{
			State.ClosePending(Output);

			// Class definition

			JSON.Indent(Output, Indent);
			Output.Append("public partial class ");
			Output.Append(ClassName);
			Output.Append(" : ");
			Output.AppendLine(GetBaseTypes(List, null, State));

			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			Indent++;

			JSON.Indent(Output, Indent);
			Output.Append("public ");
			Output.Append(await Asn1Value.GetCSharpTypeName(Type, State, Indent));
			Output.AppendLine(" Value;");

			// public static T Create(Reader)

			Output.AppendLine();
			JSON.Indent(Output, Indent);
			Output.Append("public static ");
			Output.Append(ClassName);
			Output.AppendLine(" Create(Asn1F.AsnReader Reader)");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			JSON.Indent(Output, Indent + 1);
			Output.Append(ClassName);
			Output.Append(" _Result = new ");
			Output.Append(ClassName);
			Output.AppendLine("();");

			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("_Result.Read(Reader);");

			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("return _Result;");

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			// public void Read(Reader)
			//
			// Values are read using the tags of their types. (Implicit tagging of values
			// of value classes is not supported.)

			Output.AppendLine();
			JSON.Indent(Output, Indent);
			Output.AppendLine("public override void Read(Asn1F.AsnReader Reader)");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			JSON.Indent(Output, Indent + 1);
			Output.Append("this.Value = ");
			await Type.ExportReadCSharp(Output, State, Indent + 2, string.Empty, 0, null);
			Output.AppendLine(";");

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			// public void Write(Writer)

			Output.AppendLine();
			JSON.Indent(Output, Indent);
			Output.AppendLine("public override void Write(Asn1F.AsnWriter Writer)");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			JSON.Indent(Output, Indent + 1);
			await Type.ExportWriteCSharp(Output, State, Indent + 1, "this.Value", 0, null);
			Output.AppendLine(";");

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			// public bool Equals(object)
			//
			// Values of NULL types carry no information, and are equal. (Decoded NULL
			// values are represented by DBNull.Value. Values created by code may be null.)

			bool Null = Asn1Value.GetDefinition(Type) is Asn1Null;

			Output.AppendLine();
			JSON.Indent(Output, Indent);
			Output.AppendLine("public override bool Equals(object Object)");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			if (Null)
			{
				JSON.Indent(Output, Indent + 1);
				Output.Append("return Object is ");
				Output.Append(ClassName);
				Output.AppendLine(";");
			}
			else
			{
				JSON.Indent(Output, Indent + 1);
				Output.Append("if (!(Object is ");
				Output.Append(ClassName);
				Output.AppendLine(" _Typed)) return false;");

				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("if (!AreEqual(this.Value, _Typed.Value)) return false;");

				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("return true;");
			}

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			// public int GetHashCode()

			Output.AppendLine();
			JSON.Indent(Output, Indent);
			Output.AppendLine("public override int GetHashCode()");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("int _Result = 0;");

			if (!Null)
			{
				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("_Result ^= _Result << 5 ^ CalcHashCode(this.Value);");
			}

			JSON.Indent(Output, Indent + 1);
			Output.AppendLine("return _Result;");

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			// Types identified by Object Identifiers (IIdentifiableType)

			ExportMembers(Output, Indent, List, null);

			Indent--;

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");
			Output.AppendLine();
		}

		#endregion

		#region Referenced types

		/// <summary>
		/// Exports classes for types defined in documents used as references, identified
		/// by Object Identifiers of information objects defined in the document being
		/// exported. Code is not generated for documents used as references. The classes
		/// generated for them previously, only support the Object Identifiers of
		/// information objects defined in documents used as references.
		///
		/// For SEQUENCE, SET and CHOICE types, classes deriving from the referenced
		/// classes are generated, named after the types, with the suffix Identified. (Partial
		/// classes cannot span assemblies.) For other types, value classes are generated,
		/// named after the types, with the suffix Value.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		internal async Task ExportReferencedTypes(StringBuilder Output, CSharpExportState State,
			int Indent)
		{
			if (State.Document is null || State.Document.IsReference)
				return;

			SortedDictionary<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>> Constructs =
				new SortedDictionary<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>>(StringComparer.Ordinal);
			SortedDictionary<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>> ValueTypes =
				new SortedDictionary<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>>(StringComparer.Ordinal);

			foreach (KeyValuePair<Asn1Node, ChunkedList<Identification>> P in this.identifications)
			{
				if (!IsReferenced(P.Key))
					continue;

				// Identifications made in documents used as references, are supported by
				// the classes generated previously.

				ChunkedList<Identification> Local = null;

				foreach (Identification Identification in P.Value)
				{
					if (Identification.IsDefinedIn(State.Document) &&
						!Identification.DefinedInReference)
					{
						if (Local is null)
							Local = new ChunkedList<Identification>();

						Local.Add(Identification);
					}
				}

				if (Local is null)
					continue;

				if (P.Key is Asn1TypeDefinition TypeDef)
				{
					if (this.valueTypes.ContainsKey(TypeDef))
						AddUnique(ValueTypes, Constructs, GetValueClassName(TypeDef.Name), TypeDef, Local);
				}
				else if (P.Key.Parent is Asn1TypeDefinition ConstructDef)
				{
					AddUnique(Constructs, ValueTypes, Asn1Node.ToCSharp(ConstructDef.Name) + "Identified",
						ConstructDef, Local);
				}

				// Types defined in information objects in documents used as references, are
				// only accessible through the information objects, and are not extended.
			}

			foreach (KeyValuePair<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>> P in Constructs)
				ExportIdentifiedClass(Output, State, Indent, P.Value.Key, P.Value.Value, P.Key);

			foreach (KeyValuePair<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>> P in ValueTypes)
			{
				Asn1TypeDefinition TypeDef = P.Value.Key;

				await ExportValueClass(Output, State, Indent, P.Value.Value,
					new Asn1TypeReference(TypeDef.Name, TypeDef.Document), P.Key);
			}
		}

		private static void AddUnique(
			SortedDictionary<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>> Classes,
			SortedDictionary<string, KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>> OtherClasses,
			string ClassName, Asn1TypeDefinition TypeDef, ChunkedList<Identification> List)
		{
			// Types with the same name may be defined in different modules used as
			// references.

			string Name = ClassName;
			int i = 1;

			while (Classes.ContainsKey(Name) || OtherClasses.ContainsKey(Name))
				Name = ClassName + (++i).ToString();

			Classes[Name] = new KeyValuePair<Asn1TypeDefinition, ChunkedList<Identification>>(TypeDef, List);
		}

		/// <summary>
		/// Exports a class deriving from a class generated previously, for a SEQUENCE, SET or
		/// CHOICE type defined in a document used as a reference, supporting Object
		/// Identifiers of information objects defined in the document being exported.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="TypeDef">Type definition, in a document used as a reference.</param>
		/// <param name="List">Identifications made in the document being exported.</param>
		/// <param name="ClassName">C# name of the class.</param>
		private static void ExportIdentifiedClass(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1TypeDefinition TypeDef, ChunkedList<Identification> List,
			string ClassName)
		{
			State.ClosePending(Output);

			string BaseClass = Asn1Node.ToCSharp(TypeDef.Document.GetFullyQualifiedName(
				State.Settings, TypeDef.Name));

			JSON.Indent(Output, Indent);
			Output.Append("public partial class ");
			Output.Append(ClassName);
			Output.Append(" : ");
			Output.AppendLine(GetBaseTypes(List, BaseClass, State));

			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			ExportMembers(Output, Indent + 1, List, ClassName);

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");
			Output.AppendLine();
		}

		#endregion

		#region Identified content

		/// <summary>
		/// Tries to get information about the content of a field of a SEQUENCE or SET
		/// type, if the content is identified by an Object Identifier in another field
		/// of the type: Open types constrained by component relation constraints
		/// (X.682, §10), sets or sequences of such values, OCTET STRING and BIT STRING
		/// values containing such values (X.682, §11), and ANY DEFINED BY values.
		/// </summary>
		/// <param name="Field">Field definition.</param>
		/// <param name="Content">Information about the content, if identified by an
		/// Object Identifier.</param>
		/// <returns>If the content of the field is identified by an Object Identifier.</returns>
		internal bool TryGetIdentifiedContent(Asn1FieldDefinition Field, out IdentifiedContent Content)
		{
			if (!this.contents.TryGetValue(Field, out Content))
			{
				Content = this.GetIdentifiedContent(Field);
				this.contents[Field] = Content;
			}

			return !(Content is null);
		}

		private IdentifiedContent GetIdentifiedContent(Asn1FieldDefinition Field)
		{
			if (!(Field.Parent is Asn1Sequence) && !(Field.Parent is Asn1Set))
				return null;

			Asn1Type Type = Field.Type;
			if (Type is null || !(Type.Default is null))
				return null;

			IdentifiedContentKind Kind;
			Asn1Type Element;

			if (Type is Asn1SequenceOf SequenceOf)
			{
				Element = SequenceOf.ElementType;
				Kind = IdentifiedContentKind.OpenTypes;
			}
			else if (Type is Asn1SetOf SetOf)
			{
				Element = SetOf.Type;
				Kind = IdentifiedContentKind.OpenTypes;
			}
			else
			{
				Element = Type;
				Kind = IdentifiedContentKind.OpenType;
			}

			IdentifiableInterface Interface = null;
			string LookupKey;
			string Rules = null;

			if (Element is Model.Types.Asn1PropertyTypeReference Reference)
			{
				if (string.IsNullOrEmpty(Reference.LookupKey) ||
					!Reference.TryGetFieldType(out Asn1Type FieldType) ||
					!(FieldType is Asn1Any) ||
					!this.TryGetInterface(Reference.Document, Reference.ClassName,
					Reference.Identifier, out Interface))
				{
					return null;
				}

				LookupKey = Reference.LookupKey;
			}
			else if (Element is Asn1Any Any)
			{
				if (string.IsNullOrEmpty(Any.DefinedBy))
					return null;

				LookupKey = Any.DefinedBy;   // ANY DEFINED BY: Any identifiable type.
			}
			else if (Kind == IdentifiedContentKind.OpenType &&
				(Type is Asn1OctetString || Type is Asn1BitString) &&
				TryGetContaining(Type.Restriction, 0, out Asn1Containing Containing) &&
				Containing.Value is Asn1TypeValue TypeValue &&
				TypeValue.Type is Model.Types.Asn1PropertyTypeReference Reference2 &&
				!string.IsNullOrEmpty(Reference2.LookupKey) &&
				Reference2.TryGetFieldType(out Asn1Type FieldType2) &&
				FieldType2 is Asn1Any &&
				this.TryGetInterface(Reference2.Document, Reference2.ClassName,
				Reference2.Identifier, out Interface))
			{
				Kind = Type is Asn1OctetString ? IdentifiedContentKind.OctetString :
					IdentifiedContentKind.BitString;
				LookupKey = Reference2.LookupKey;
				Rules = GetEncodingRules(Containing.EncodedBy);
			}
			else
				return null;

			if (!TryGetKeyPath((Asn1List)Field.Parent, Field, LookupKey, out string KeyPath))
				return null;

			return new IdentifiedContent(Field, Kind, KeyPath, Interface, Rules);
		}

		private static bool TryGetContaining(Asn1Restriction Restriction, int Depth,
			out Asn1Containing Containing)
		{
			Containing = null;

			if (Depth > 16)
				return false;

			if (Restriction is Asn1Containing Containing2)
			{
				Containing = Containing2;
				return true;
			}
			else if (Restriction is Asn1BinaryRestrictionOperator Operator)
			{
				return TryGetContaining(Operator.Left, Depth + 1, out Containing) ||
					TryGetContaining(Operator.Right, Depth + 1, out Containing);
			}
			else if (Restriction is Asn1ExtensibleRestriction Extensible)
				return TryGetContaining(Extensible.Root, Depth + 1, out Containing);
			else
				return false;
		}

		/// <summary>
		/// Gets the encoding rules used to encode contained values (X.682, §11).
		/// </summary>
		/// <param name="EncodedBy">Object Identifier of encoding rules, if defined.</param>
		/// <returns>C# expression for the encoding rules, or null, if the encoding rules
		/// of the containing value are used.</returns>
		private static string GetEncodingRules(Asn1Value EncodedBy)
		{
			if (EncodedBy is null || !TryGetObjectId(EncodedBy, 0, out string Oid))
				return null;

			switch (Oid)
			{
				case "2.1.1":   // basic-encoding (X.690)
					return "Asn1F.AsnEncodingRules.BER";

				case "2.1.2.0":   // canonical-encoding (X.690)
					return "Asn1F.AsnEncodingRules.CER";

				case "2.1.2.1":   // distinguished-encoding (X.690)
					return "Asn1F.AsnEncodingRules.DER";

				default:
					return null;
			}
		}

		/// <summary>
		/// Gets a C# expression for the value of the component identifying the content of
		/// a field (X.682, §10.7: AtNotation). The component is referenced relative to the
		/// type defining the field.
		/// </summary>
		/// <param name="List">SEQUENCE or SET type defining the field.</param>
		/// <param name="Field">Field.</param>
		/// <param name="LookupKey">Reference to component.</param>
		/// <param name="KeyPath">C# expression, relative to an instance of the class
		/// generated for the type.</param>
		/// <returns>If a component of OBJECT IDENTIFIER type was found.</returns>
		private static bool TryGetKeyPath(Asn1List List, Asn1FieldDefinition Field,
			string LookupKey, out string KeyPath)
		{
			string[] Parts = LookupKey.Split('.');
			StringBuilder sb = new StringBuilder();
			int i, c = Parts.Length;

			KeyPath = null;

			for (i = 0; i < c; i++)
			{
				Asn1FieldDefinition Key = null;

				foreach (Asn1Node Node in List.Nodes)
				{
					if (Node is Asn1FieldDefinition FieldDefinition &&
						FieldDefinition.Name == Parts[i])
					{
						Key = FieldDefinition;
						break;
					}
				}

				if (Key is null || Key == Field)
					return false;

				sb.Append(i == 0 ? "." : "?.");
				sb.Append(Asn1Node.ToCSharp(Key.Name));

				if (i < c - 1)
				{
					Asn1Node Definition = Asn1Value.GetDefinition(Key.Type);

					if (Definition is Asn1Sequence || Definition is Asn1Set)
						List = (Asn1List)Definition;
					else
						return false;
				}
				else if (!IsObjectIdentifierType(Key.Type, 0))
					return false;
			}

			KeyPath = sb.ToString();
			return true;
		}

		/// <summary>
		/// Exports code decoding values identified by Object Identifiers, at the end of
		/// the Read method of the class generated for a SEQUENCE or SET type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="List">SEQUENCE or SET type.</param>
		internal void ExportDecodeCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1List List)
		{
			bool First = true;

			foreach (Asn1Node Node in List.Nodes)
			{
				if (!(Node is Asn1FieldDefinition Field) ||
					!this.TryGetIdentifiedContent(Field, out IdentifiedContent Content))
				{
					continue;
				}

				if (First)
				{
					First = false;
					Output.AppendLine();
				}

				JSON.Indent(Output, Indent);
				Output.Append("this.");
				Output.Append(Content.TypedName);
				Output.Append(" = ");
				Output.Append(Content.GetDecodeExpression(State, "this", "Reader.RuleSet"));
				Output.AppendLine(";");
			}
		}

		/// <summary>
		/// Exports a component value of a SEQUENCE or SET value, for a field whose content
		/// is identified by an Object Identifier. Values of types implementing the
		/// interface of the field are assigned to the field. Other values are encoded, and
		/// assigned to the parallel field for encoded values.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Content">Information about the content of the field.</param>
		/// <param name="Value">Component value.</param>
		internal async Task ExportValueCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, IdentifiedContent Content, Asn1Value Value)
		{
			switch (Content.Kind)
			{
				case IdentifiedContentKind.OpenType:
					if (this.IsDecodedValue(Value, Content))
					{
						Asn1OpenTypeValue OpenTypeValue = (Asn1OpenTypeValue)Value;

						Output.Append(Content.TypedName);
						Output.Append(" = ");
						await OpenTypeValue.Value.ExportValueCSharp(Output, State, Indent,
							OpenTypeValue.Type);
					}
					else
					{
						Output.Append(Content.RawName);
						Output.Append(" = Asn1.Construct.EncodeAny(");
						await Value.ExportValueCSharp(Output, State, Indent, Content.Field.Type);
						Output.Append(')');
					}
					break;

				case IdentifiedContentKind.OpenTypes:
					if (Value is Asn1Array Array)
					{
						bool First = true;

						Output.Append(Content.TypedName);
						Output.Append(" = new ");
						Output.Append(Content.GetInterfaceReference(State));
						Output.Append("[] {");

						foreach (Asn1Value Item in Array.Values)
						{
							if (First)
								First = false;
							else
								Output.Append(',');

							Output.Append(' ');

							if (this.IsDecodedValue(Item, Content))
							{
								Asn1OpenTypeValue OpenTypeValue = (Asn1OpenTypeValue)Item;
								await OpenTypeValue.Value.ExportValueCSharp(Output, State, Indent,
									OpenTypeValue.Type);
							}
							else
								Output.Append("null");
						}

						Output.Append(" }, ");
						Output.Append(Content.RawName);
						Output.Append(" = new byte[][] {");

						First = true;

						foreach (Asn1Value Item in Array.Values)
						{
							if (First)
								First = false;
							else
								Output.Append(',');

							Output.Append(' ');

							if (this.IsDecodedValue(Item, Content))
								Output.Append("null");
							else
							{
								Output.Append("Asn1.Construct.EncodeAny(");
								await Item.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
								Output.Append(')');
							}
						}

						Output.Append(" }");
					}
					else
					{
						Output.Append(Content.RawName);
						Output.Append(" = null");
					}
					break;

				default:
					Output.Append(Content.RawName);
					Output.Append(" = ");
					await Value.ExportValueCSharp(Output, State, Indent, Content.Field.Type);
					break;
			}
		}

		private bool IsDecodedValue(Asn1Value Value, IdentifiedContent Content)
		{
			return Value is Asn1OpenTypeValue OpenTypeValue &&
				this.Implements(ResolveConstruct(OpenTypeValue.Type, 0), Content.Interface);
		}

		#endregion
	}

	/// <summary>
	/// Interface generated for types identified by Object Identifiers in a type field of
	/// the information objects of an information object class, or class alias. Each
	/// interface has a corresponding partial abstract base class.
	/// </summary>
	internal class IdentifiableInterface
	{
		/// <summary>
		/// Interface generated for types identified by Object Identifiers in a type field
		/// of the information objects of an information object class, or class alias.
		/// </summary>
		/// <param name="ClassReference">Name of class, or class alias.</param>
		/// <param name="FieldName">Name of type field.</param>
		/// <param name="UniqueField">Name of UNIQUE OBJECT IDENTIFIER field.</param>
		/// <param name="Class">Class definition.</param>
		/// <param name="Document">Document defining the class, or class alias, or null for
		/// predefined classes (generated in the base namespace).</param>
		/// <param name="Base">Interface of the aliased class, for class aliases.</param>
		public IdentifiableInterface(string ClassReference, string FieldName,
			string UniqueField, Asn1ClassDefinition Class, Asn1Document Document,
			IdentifiableInterface Base)
		{
			this.ClassReference = ClassReference;
			this.FieldName = FieldName;
			this.UniqueField = UniqueField;
			this.Class = Class;
			this.Document = Document;
			this.Base = Base;
		}

		/// <summary>
		/// Name of class, or class alias.
		/// </summary>
		public string ClassReference { get; }

		/// <summary>
		/// Name of type field.
		/// </summary>
		public string FieldName { get; }

		/// <summary>
		/// Name of UNIQUE OBJECT IDENTIFIER field.
		/// </summary>
		public string UniqueField { get; }

		/// <summary>
		/// Class definition.
		/// </summary>
		public Asn1ClassDefinition Class { get; }

		/// <summary>
		/// Document defining the class, or class alias, or null for predefined classes.
		/// </summary>
		public Asn1Document Document { get; }

		/// <summary>
		/// Interface of the aliased class, for class aliases.
		/// </summary>
		public IdentifiableInterface Base { get; }

		/// <summary>
		/// C# name of the partial abstract base class.
		/// </summary>
		public string BaseClassName => this.ClassReference.Replace('-', '_') + "_" +
			this.FieldName.Replace('-', '_');

		/// <summary>
		/// C# name of the interface.
		/// </summary>
		public string InterfaceName => "I" + this.BaseClassName;

		/// <summary>
		/// Gets a reference to the interface, from code being generated.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <returns>C# reference.</returns>
		public string GetInterfaceReference(CSharpExportState State)
		{
			return this.Qualify(State, this.InterfaceName);
		}

		/// <summary>
		/// Gets a reference to the partial abstract base class, from code being generated.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <returns>C# reference.</returns>
		public string GetBaseClassReference(CSharpExportState State)
		{
			return this.Qualify(State, this.BaseClassName);
		}

		private string Qualify(CSharpExportState State, string Name)
		{
			if (State is null)
				return Name;
			else if (this.Document is null)
			{
				// Predefined classes are generated in the base namespace, enclosing the
				// namespaces of the modules, unless they are available in the namespace
				// of a reference.

				string Namespace = State.Settings.GetPredefinedNamespace(this.ClassReference);

				if (Namespace == State.Settings.BaseNamespace)
					return Name;
				else
					return Namespace + "." + Name;
			}
			else if (this.Document.Root is null || this.Document == State.Document)
				return Name;
			else
			{
				// Classes defined in documents used as references are generated in the
				// namespaces of the references.

				return State.Settings.Namespace(this.Document, this.Document.Root.Identifier) +
					"." + Name;
			}
		}

		/// <summary>
		/// Checks if the interface is, or derives from, another interface.
		/// </summary>
		/// <param name="Interface">Interface.</param>
		/// <returns>If the interface is, or derives from, the interface.</returns>
		public bool IsOrDerivesFrom(IdentifiableInterface Interface)
		{
			IdentifiableInterface Loop = this;

			while (!(Loop is null))
			{
				if (Loop == Interface)
					return true;

				Loop = Loop.Base;
			}

			return false;
		}
	}

	/// <summary>
	/// Identification of a type, by an information object.
	/// </summary>
	internal class Identification
	{
		private readonly ChunkedList<string> objectNames = new ChunkedList<string>();
		private readonly ChunkedList<Asn1Document> objectDocuments = new ChunkedList<Asn1Document>();

		/// <summary>
		/// Identification of a type, by an information object.
		/// </summary>
		/// <param name="Interface">Interface of the class of identifiable types.</param>
		/// <param name="Oid">Object Identifier, in dotted notation.</param>
		/// <param name="ObjectName">Name of information object.</param>
		/// <param name="ObjectDocument">Document defining the information object.</param>
		public Identification(IdentifiableInterface Interface, string Oid, string ObjectName,
			Asn1Document ObjectDocument)
		{
			this.Interface = Interface;
			this.Oid = Oid;
			this.AddObject(ObjectName, ObjectDocument);
		}

		/// <summary>
		/// Interface of the class of identifiable types.
		/// </summary>
		public IdentifiableInterface Interface { get; }

		/// <summary>
		/// Object Identifier, in dotted notation.
		/// </summary>
		public string Oid { get; }

		/// <summary>
		/// Names of information objects identifying the type. (Information objects
		/// defined inline in information object sets are not named.)
		/// </summary>
		public string[] ObjectNames => this.objectNames.ToArray();

		/// <summary>
		/// Adds an information object identifying the type.
		/// </summary>
		/// <param name="ObjectName">Name of information object.</param>
		/// <param name="ObjectDocument">Document defining the information object.</param>
		public void AddObject(string ObjectName, Asn1Document ObjectDocument)
		{
			if (!(ObjectDocument is null) && !this.objectDocuments.Contains(ObjectDocument))
				this.objectDocuments.Add(ObjectDocument);

			if (!string.IsNullOrEmpty(ObjectName) &&
				!ObjectName.StartsWith("unnamed") &&
				!this.objectNames.Contains(ObjectName))
			{
				this.objectNames.Add(ObjectName);
			}
		}

		/// <summary>
		/// Checks if an information object identifying the type is defined in a document.
		/// </summary>
		/// <param name="Document">Document.</param>
		/// <returns>If an information object identifying the type is defined in the
		/// document.</returns>
		public bool IsDefinedIn(Asn1Document Document)
		{
			return this.objectDocuments.Contains(Document);
		}

		/// <summary>
		/// If an information object identifying the type is defined in a document used as
		/// a reference. Classes generated previously for documents used as references
		/// support the identification.
		/// </summary>
		public bool DefinedInReference
		{
			get
			{
				foreach (Asn1Document Document in this.objectDocuments)
				{
					if (Document.IsReference)
						return true;
				}

				return false;
			}
		}
	}

	/// <summary>
	/// Kind of content identified by an Object Identifier.
	/// </summary>
	internal enum IdentifiedContentKind
	{
		/// <summary>
		/// Value of an open type.
		/// </summary>
		OpenType,

		/// <summary>
		/// Values of an open type, in a SEQUENCE OF or SET OF type.
		/// </summary>
		OpenTypes,

		/// <summary>
		/// Value contained in an OCTET STRING.
		/// </summary>
		OctetString,

		/// <summary>
		/// Value contained in a BIT STRING.
		/// </summary>
		BitString
	}

	/// <summary>
	/// Information about the content of a field of a SEQUENCE or SET type, identified by
	/// an Object Identifier in another field of the type. Two C# fields are generated:
	/// One for the decoded value (of an identifiable type), and one for the encoding of
	/// the value, using the same name, prefixed by "_raw".
	/// </summary>
	internal class IdentifiedContent
	{
		/// <summary>
		/// Information about the content of a field of a SEQUENCE or SET type, identified
		/// by an Object Identifier in another field of the type.
		/// </summary>
		/// <param name="Field">Field definition.</param>
		/// <param name="Kind">Kind of content.</param>
		/// <param name="KeyPath">C# expression of the Object Identifier, relative to an
		/// instance of the class generated for the SEQUENCE or SET type.</param>
		/// <param name="Interface">Interface of the class of identifiable types, or null
		/// if any identifiable type is accepted.</param>
		/// <param name="Rules">C# expression of encoding rules used to encode contained
		/// values, or null, if the encoding rules of the containing value are used.</param>
		public IdentifiedContent(Asn1FieldDefinition Field, IdentifiedContentKind Kind,
			string KeyPath, IdentifiableInterface Interface, string Rules)
		{
			string Name = Asn1Node.ToCSharp(Field.Name);

			this.Field = Field;
			this.Kind = Kind;
			this.KeyPath = KeyPath;
			this.Interface = Interface;
			this.Rules = Rules;
			this.TypedName = Name;
			this.RawName = "_raw" + (Name.StartsWith("@") ? Name.Substring(1) : Name);
		}

		/// <summary>
		/// Field definition.
		/// </summary>
		public Asn1FieldDefinition Field { get; }

		/// <summary>
		/// Kind of content.
		/// </summary>
		public IdentifiedContentKind Kind { get; }

		/// <summary>
		/// C# expression of the Object Identifier, relative to an instance of the class
		/// generated for the SEQUENCE or SET type.
		/// </summary>
		public string KeyPath { get; }

		/// <summary>
		/// Interface of the class of identifiable types, or null if any identifiable type
		/// is accepted.
		/// </summary>
		public IdentifiableInterface Interface { get; }

		/// <summary>
		/// C# expression of encoding rules used to encode contained values, or null, if
		/// the encoding rules of the containing value are used.
		/// </summary>
		public string Rules { get; }

		/// <summary>
		/// C# name of field holding decoded values.
		/// </summary>
		public string TypedName { get; }

		/// <summary>
		/// C# name of field holding encoded values.
		/// </summary>
		public string RawName { get; }

		/// <summary>
		/// If the content consists of values of open types.
		/// </summary>
		public bool EncodedOpenTypes =>
			this.Kind == IdentifiedContentKind.OpenType ||
			this.Kind == IdentifiedContentKind.OpenTypes;

		/// <summary>
		/// C# type of field holding encoded values.
		/// </summary>
		public string RawType => this.Kind == IdentifiedContentKind.OpenTypes ? "byte[][]" : "byte[]";

		/// <summary>
		/// Gets a C# reference to the interface of the class of identifiable types.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <returns>C# reference.</returns>
		public string GetInterfaceReference(CSharpExportState State)
		{
			return this.Interface?.GetInterfaceReference(State) ?? "Asn1.IIdentifiableType";
		}

		/// <summary>
		/// Gets the C# type of field holding decoded values.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <returns>C# type.</returns>
		public string GetTypedType(CSharpExportState State)
		{
			string s = this.GetInterfaceReference(State);

			if (this.Kind == IdentifiedContentKind.OpenTypes)
				s += "[]";

			return s;
		}

		/// <summary>
		/// Gets a C# expression decoding the content.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <param name="MemberOf">C# reference to the object holding the content.</param>
		/// <param name="Rules">C# expression for the encoding rules of the containing
		/// value.</param>
		/// <returns>C# expression.</returns>
		public string GetDecodeExpression(CSharpExportState State, string MemberOf, string Rules)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.Kind == IdentifiedContentKind.OpenTypes ? "DecodeIdentifiables<" : "DecodeIdentifiable<");
			sb.Append(this.GetInterfaceReference(State));
			sb.Append(">(");
			sb.Append(MemberOf);
			sb.Append(this.KeyPath);
			sb.Append(", ");
			sb.Append(MemberOf);
			sb.Append('.');
			sb.Append(this.RawName);
			sb.Append(", ");
			sb.Append(this.Rules ?? Rules);
			sb.Append(')');

			return sb.ToString();
		}

		/// <summary>
		/// Gets a C# expression encoding the content.
		/// </summary>
		/// <param name="MemberOf">C# reference to the object holding the content.</param>
		/// <param name="Rules">C# expression for the encoding rules of the containing
		/// value.</param>
		/// <returns>C# expression.</returns>
		public string GetEncodeExpression(string MemberOf, string Rules)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.Kind == IdentifiedContentKind.OpenTypes ? "EncodeIdentifiables(" : "EncodeIdentifiable(");
			sb.Append(MemberOf);
			sb.Append('.');
			sb.Append(this.TypedName);
			sb.Append(", ");
			sb.Append(MemberOf);
			sb.Append('.');
			sb.Append(this.RawName);
			sb.Append(", ");
			sb.Append(this.Rules ?? Rules);
			sb.Append(')');

			return sb.ToString();
		}

		/// <summary>
		/// Gets a C# expression comparing the content of two objects.
		/// </summary>
		/// <param name="MemberOf1">C# reference to object 1.</param>
		/// <param name="MemberOf2">C# reference to object 2.</param>
		/// <returns>C# expression.</returns>
		public string GetEqualsExpression(string MemberOf1, string MemberOf2)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.Kind == IdentifiedContentKind.OpenTypes ? "AreEqualIdentifiables(" : "AreEqualIdentifiable(");
			sb.Append(MemberOf1);
			sb.Append('.');
			sb.Append(this.TypedName);
			sb.Append(", ");
			sb.Append(MemberOf1);
			sb.Append('.');
			sb.Append(this.RawName);
			sb.Append(", ");
			sb.Append(MemberOf2);
			sb.Append('.');
			sb.Append(this.TypedName);
			sb.Append(", ");
			sb.Append(MemberOf2);
			sb.Append('.');
			sb.Append(this.RawName);
			sb.Append(')');

			return sb.ToString();
		}
	}
}
