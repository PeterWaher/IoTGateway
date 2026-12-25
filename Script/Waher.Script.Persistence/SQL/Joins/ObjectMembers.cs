using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Waher.Persistence;
using Waher.Persistence.Attributes;
using Waher.Persistence.Serialization;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;
using Waher.Script.Operators.Vectors;
using Waher.Script.Persistence.SQL.Sources;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Reads values from the objects of data sources, given the names of columns.
	/// </summary>
	internal static class ObjectMembers
	{
		private static readonly Dictionary<Type, TypeMembers> types = new Dictionary<Type, TypeMembers>();

		/// <summary>
		/// If the columns of an object are defined by the object itself, and not by its type.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <returns>If the object defines its own columns.</returns>
		public static bool DefinesColumns(object Object)
		{
			return
				Object is GenericObject ||
				Object is IDictionary<string, object> ||
				Object is IDictionary<string, IElement> ||
				Object is JoinedObject;
		}

		/// <summary>
		/// If the columns of objects of a type are defined by the objects themselves, and not by the type.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <returns>If the objects define their own columns.</returns>
		public static bool DefinesColumns(Type Type)
		{
			return
				Type == typeof(GenericObject) ||
				typeof(IDictionary<string, object>).IsAssignableFrom(Type) ||
				typeof(IDictionary<string, IElement>).IsAssignableFrom(Type) ||
				Type == typeof(JoinedObject);
		}

		/// <summary>
		/// Tries to get the value of a column: A field in a generic object, an entry in a dictionary, or a public
		/// property or field.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <param name="Name">Name of column.</param>
		/// <param name="Value">Value of column, if found.</param>
		/// <returns>If the object has the column.</returns>
		public static bool TryGetColumn(object Object, string Name, out object Value)
		{
			if (Object is null)
			{
				Value = null;
				return false;
			}
			else if (Object is GenericObject GenericObject)
			{
				if (GenericObject.TryGetFieldValue(Name, out Value))
					return true;
				else if (Name == nameof(GenericObject.ObjectId) && GenericObject.ObjectId != Guid.Empty)
				{
					Value = GenericObject.ObjectId;
					return true;
				}
				else
					return false;
			}
			else if (Object is IDictionary<string, object> Dictionary)
				return Dictionary.TryGetValue(Name, out Value);
			else if (Object is IDictionary<string, IElement> Elements)
			{
				bool Result = Elements.TryGetValue(Name, out IElement Element);
				Value = Element;
				return Result;
			}
			else if (Object is JoinedObject JoinedObject)
				return JoinedObject.TryGetColumn(Name, out Value);
			else
				return GetMembers(Object.GetType()).TryGetMember(Object, Name, out Value);
		}

		/// <summary>
		/// Tries to get a named value from an object: The value of a column, or, if there is no such column, a value the
		/// object returns when it is indexed with the name.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <param name="Name">Name of value.</param>
		/// <param name="Value">Value, if found.</param>
		/// <returns>If a value was found.</returns>
		public static bool TryGetValue(object Object, string Name, out object Value)
		{
			if (TryGetColumn(Object, Name, out Value))
				return true;
			else if (Object is null || Object is IDictionary<string, object> || Object is IDictionary<string, IElement>)
				return false;
			else if (Object is JoinedObject JoinedObject)
				return JoinedObject.TryGetValue(Name, out Value);

			TypeMembers Members = GetMembers(Object.GetType());

			return
				(Object is GenericObject && Members.TryGetMember(Object, Name, out Value)) ||
				Members.TryGetIndexed(Object, Name, out Value);
		}

		/// <summary>
		/// If a type has a column with a given name.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Name">Name of column.</param>
		/// <returns>If the type has the column.</returns>
		public static bool HasColumn(Type Type, string Name)
		{
			return GetMembers(Type).HasMember(Name);
		}

		/// <summary>
		/// If a column of a type is stored in the database, when objects of the type are.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Name">Name of column.</param>
		/// <returns>If the column is stored in the database.</returns>
		public static bool IsStored(Type Type, string Name)
		{
			return GetMembers(Type).IsStored(Name);
		}

		/// <summary>
		/// If a column of a type contains the object ID.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Name">Name of column.</param>
		/// <returns>If the column contains the object ID.</returns>
		public static bool IsObjectId(Type Type, string Name)
		{
			return GetMembers(Type).IsObjectId(Name);
		}

		/// <summary>
		/// Gets the type of the enumeration values in a column of a type.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="Name">Name of column.</param>
		/// <returns>Type of enumeration, or null if the column does not contain enumeration values.</returns>
		public static Type GetEnumeration(Type Type, string Name)
		{
			return GetMembers(Type).GetEnumeration(Name);
		}

		private static TypeMembers GetMembers(Type Type)
		{
			lock (types)
			{
				if (!types.TryGetValue(Type, out TypeMembers Members))
				{
					Members = new TypeMembers(Type);
					types[Type] = Members;
				}

				return Members;
			}
		}

		private class TypeMembers
		{
			private readonly Dictionary<string, MemberInfo> members = new Dictionary<string, MemberInfo>();
			private readonly PropertyInfo index = null;
			private readonly Type indexType = null;

			public TypeMembers(Type Type)
			{
				foreach (PropertyInfo Property in Type.GetRuntimeProperties())
				{
					if (Property.CanRead && Property.GetMethod.IsPublic && Property.GetIndexParameters().Length == 0 &&
						!this.members.ContainsKey(Property.Name))
					{
						this.members[Property.Name] = Property;
					}
				}

				foreach (FieldInfo Field in Type.GetRuntimeFields())
				{
					if (Field.IsPublic && !this.members.ContainsKey(Field.Name))
						this.members[Field.Name] = Field;
				}

				if (VectorIndex.TryGetIndexProperty(Type, true, false, out PropertyInfo Index, out ParameterInfo[] Parameters))
				{
					this.index = Index;
					this.indexType = Parameters[0].ParameterType;
				}
			}

			public bool HasMember(string Name)
			{
				return this.members.ContainsKey(Name);
			}

			public bool IsStored(string Name)
			{
				if (!this.members.TryGetValue(Name, out MemberInfo Member) ||
					Member.IsDefined(typeof(IgnoreMemberAttribute), true) ||
					Member.IsDefined(typeof(EncryptedAttribute), true))
				{
					return false;
				}
				else if (Member is PropertyInfo Property)
					return Property.CanWrite && Property.SetMethod.IsPublic && !Property.GetMethod.IsStatic;
				else
					return Member is FieldInfo Field && !Field.IsStatic && !Field.IsInitOnly;
			}

			public bool IsObjectId(string Name)
			{
				return this.members.TryGetValue(Name, out MemberInfo Member) &&
					Member.IsDefined(typeof(ObjectIdAttribute), true);
			}

			public Type GetEnumeration(string Name)
			{
				if (!this.members.TryGetValue(Name, out MemberInfo Member))
					return null;

				Type Type = Member is PropertyInfo Property ? Property.PropertyType : ((FieldInfo)Member).FieldType;
				Type = Nullable.GetUnderlyingType(Type) ?? Type;

				return Type.IsEnum ? Type : null;
			}

			public bool TryGetMember(object Object, string Name, out object Value)
			{
				if (!this.members.TryGetValue(Name, out MemberInfo Member))
				{
					Value = null;
					return false;
				}

				if (Member is FieldInfo Field)
					Value = Field.GetValue(Object);
				else
				{
					try
					{
						Value = ((PropertyInfo)Member).GetValue(Object);
					}
					catch (TargetInvocationException ex)
					{
						ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
						throw;
					}
				}

				Value = ScriptNode.UnnestPossibleTaskSync(Value);   // TODO: Async
				return true;
			}

			public bool TryGetIndexed(object Object, string Name, out object Value)
			{
				Value = null;

				if (this.index is null)
					return false;

				object Index;

				if (this.indexType.IsAssignableFrom(typeof(string)))
					Index = Name;
				else if (this.indexType == typeof(CaseInsensitiveString))
					Index = new CaseInsensitiveString(Name);
				else if (!Expression.TryConvert(Name, this.indexType, false, out Index))
					return false;

				try
				{
					Value = this.index.GetValue(Object, new object[] { Index });
				}
				catch (TargetInvocationException ex)
				{
					if (ex.InnerException is KeyNotFoundException)
						return false;

					ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
				}

				Value = ScriptNode.UnnestPossibleTaskSync(Value);   // TODO: Async
				return !(Value is null);
			}
		}
	}
}
