using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Waher.Persistence.Attributes;
using Waher.Persistence.Serialization;
using Waher.Runtime.Inventory;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Waher.Persistence.MongoDB.Serialization
{
	/// <summary>
	/// Provides a generic object serializer.
	/// </summary>
	public class GenericObjectSerializer : ObjectSerializer
	{
		private readonly bool returnTypedObjects;

		/// <summary>
		/// Provides a generic object serializer.
		/// </summary>
		/// <param name="Provider">Database provider.</param>
		public GenericObjectSerializer(MongoDBProvider Provider)
			: this(Provider, false)
		{
		}

		/// <summary>
		/// Provides a generic object serializer.
		/// </summary>
		/// <param name="Provider">Database provider.</param>
		/// <param name="ReturnTypedObjects">If typed objects are to be returned.</param>
		public GenericObjectSerializer(MongoDBProvider Provider, bool ReturnTypedObjects)
			: base(ReturnTypedObjects ? typeof(object) : typeof(GenericObject), Provider, true)
		{
			this.returnTypedObjects = ReturnTypedObjects;
		}

		/// <summary>
		/// Deserializes an object from a binary source.
		/// </summary>
		/// <param name="Reader">Binary deserializer.</param>
		/// <param name="DataType">Optional datatype. If not provided, will be read from the binary source.</param>
		/// <param name="Embedded">If the object is embedded into another.</param>
		/// <returns>Deserialized object.</returns>
		public override object Deserialize(IBsonReader Reader, BsonType? DataType, bool Embedded)
		{
			BsonReaderBookmark Bookmark = Reader.GetBookmark();
			BsonType? DataTypeBak = DataType;

			if (!DataType.HasValue)
				DataType = Reader.ReadBsonType();

			switch (DataType.Value)
			{
				case BsonType.Document:
					break;

				case BsonType.Boolean:
					return Reader.ReadBoolean();

				case BsonType.Int32:
					return Reader.ReadInt32();

				case BsonType.Int64:
					return Reader.ReadInt64();

				case BsonType.Decimal128:
					return (decimal)Reader.ReadDecimal128();

				case BsonType.Double:
					return Reader.ReadDouble();

				case BsonType.DateTime:
					return ObjectSerializer.UnixEpoch.AddMilliseconds(Reader.ReadDateTime());

				case BsonType.String:
					return Reader.ReadString();

				case BsonType.Symbol:
					return Reader.ReadSymbol();

				case BsonType.Array:
					return GeneratedObjectSerializerBase.ReadArray(null, this.Provider, Reader, DataType.Value);

				case BsonType.ObjectId:
					return Reader.ReadObjectId();

				case BsonType.Binary:
					BsonBinaryData Data = Reader.ReadBinaryData();
					return Data.SubType == BsonBinarySubType.Binary ? (object)Data.Bytes : Data;

				case BsonType.Null:
					Reader.ReadNull();
					return null;

				default:
					return BsonValueSerializer.Instance.Deserialize(BsonDeserializationContext.CreateRoot(Reader));
			}

			LinkedList<KeyValuePair<string, object>> Properties = new LinkedList<KeyValuePair<string, object>>();
			LinkedList<KeyValuePair<string, object>> LowerCase = null;
			string TypeName = string.Empty;
			Guid ObjectId = Guid.Empty;
			string CollectionName = string.Empty;
			string FieldName;
			BsonType ValueType;
			object Value;

			Reader.ReadStartDocument();

			while (Reader.State == BsonReaderState.Type)
			{
				ValueType = Reader.ReadBsonType();
				if (ValueType == BsonType.EndOfDocument)
					break;

				FieldName = Reader.ReadName();

				switch (ValueType)
				{
					case BsonType.Array:
						Value = GeneratedObjectSerializerBase.ReadArray(null, this.Provider, Reader, ValueType);
						break;

					case BsonType.Binary:
						BsonBinaryData Binary = Reader.ReadBinaryData();
						Value = Binary.SubType == BsonBinarySubType.Binary ? (object)Binary.Bytes : Binary;
						break;

					case BsonType.Boolean:
						Value = Reader.ReadBoolean();
						break;

					case BsonType.DateTime:
						Value = ObjectSerializer.UnixEpoch.AddMilliseconds(Reader.ReadDateTime());
						break;

					case BsonType.Decimal128:
						Value = (decimal)Reader.ReadDecimal128();
						break;

					case BsonType.Document:
						Value = this.Deserialize(Reader, ValueType, true);
						break;

					case BsonType.Double:
						Value = Reader.ReadDouble();
						break;

					case BsonType.Int32:
						Value = Reader.ReadInt32();
						break;

					case BsonType.Int64:
						Value = Reader.ReadInt64();
						break;

					case BsonType.JavaScript:
						Value = new BsonJavaScript(Reader.ReadJavaScript());
						break;

					case BsonType.JavaScriptWithScope:
						Value = BsonValueSerializer.Instance.Deserialize(BsonDeserializationContext.CreateRoot(Reader));
						break;

					case BsonType.Null:
						Value = null;
						Reader.ReadNull();
						break;

					case BsonType.ObjectId:
						Value = Reader.ReadObjectId();
						break;

					case BsonType.String:
						Value = Reader.ReadString();
						break;

					case BsonType.Symbol:
						Value = Reader.ReadSymbol();
						break;

					default:
						Value = BsonValueSerializer.Instance.Deserialize(BsonDeserializationContext.CreateRoot(Reader));
						break;
				}

				switch (FieldName)
				{
					case "_id":
						if (Value is Guid Guid)
							ObjectId = Guid;
						else if (Value is string s)
							ObjectId = global::MongoDB.Bson.ObjectId.TryParse(s, out ObjectId Id) ? GeneratedObjectSerializerBase.ObjectIdToGuid(Id) : new Guid(s);
						else if (Value is byte[] A)
							ObjectId = A.Length == 12 ? GeneratedObjectSerializerBase.ObjectIdToGuid(new ObjectId(A)) : new Guid(A);
						else if (Value is ObjectId ObjId)
							ObjectId = GeneratedObjectSerializerBase.ObjectIdToGuid(ObjId);
						else
							throw new Exception("Unrecognized Object ID type: " + Value.GetType().FullName);
						break;

					case "_type":
						TypeName = Value?.ToString();

						if (this.returnTypedObjects && !string.IsNullOrEmpty(TypeName))
						{
							Type DesiredType = GeneratedObjectSerializerBase.ResolveType(TypeName)
								?? typeof(GenericObject);

							if (DesiredType != typeof(GenericObject))
							{
								IObjectSerializer Serializer2 = this.provider.GetObjectSerializer(DesiredType);
								Reader.ReturnToBookmark(Bookmark);
								return Serializer2.Deserialize(Reader, DataTypeBak, Embedded);
							}
						}
						break;

					case "_collection":
						CollectionName = Value?.ToString();
						break;

					default:
						if (FieldName.EndsWith("_L"))
						{
							string s = FieldName.Substring(0, FieldName.Length - 2);
							if (LowerCase is null)
								LowerCase = new LinkedList<KeyValuePair<string, object>>();
							LowerCase.AddLast(new KeyValuePair<string, object>(s, Value));
						}
						else
							Properties.AddLast(new KeyValuePair<string, object>(FieldName, Value));
						break;
				}
			}

			if (!(LowerCase is null))
			{
				foreach (KeyValuePair<string, object> P in LowerCase)
				{
					bool Ignore = false;

					for (LinkedListNode<KeyValuePair<string, object>> Node = Properties.First; Node is not null; Node = Node.Next)
					{
						KeyValuePair<string, object> P2 = Node.Value;
						if (P2.Key == P.Key && P2.Value is string Text && P.Value is string Lower && ((CaseInsensitiveString)Text).LowerCase == Lower)
						{
							Node.Value = new KeyValuePair<string, object>(P.Key, (CaseInsensitiveString)Text);
							Ignore = true;
							break;
						}
					}

					if (!Ignore)
						Properties.AddLast(new KeyValuePair<string, object>(P.Key + "_L", P.Value));
				}
			}

			Reader.ReadEndDocument();

			return new GenericObject(CollectionName, TypeName, ObjectId, Properties);
		}

		/// <summary>
		/// Serializes an object to a binary destination.
		/// </summary>
		/// <param name="Writer">Binary destination.</param>
		/// <param name="WriteTypeCode">If a type code is to be output.</param>
		/// <param name="Embedded">If the object is embedded into another.</param>
		/// <param name="Value">The actual object to serialize.</param>
		public override void Serialize(IBsonWriter Writer, bool WriteTypeCode, bool Embedded, object Value)
		{
			if (Value is null)
			{
				if (!WriteTypeCode)
					throw new NullReferenceException("Value cannot be null.");

				Writer.WriteNull();
			}
			else if (Value.GetType() == typeof(object))
			{
				Writer.WriteStartDocument();
				Writer.WriteEndDocument();
			}
			else if (Value is GenericObject TypedValue)
			{
				IObjectSerializer Serializer;
				ObjectSerializer ClassSerializer = null;
				BsonValue Id = BsonNull.Value;
				string FieldName;
				object Obj;

				Writer.WriteStartDocument();

				if (TypedValue.ObjectId != Guid.Empty)
				{
					ObjectId ObjectId = GeneratedObjectSerializerBase.GuidToObjectId(TypedValue.ObjectId);

					Writer.WriteName("_id");
					Writer.WriteObjectId(ObjectId);

					Id = ObjectId;
				}

				if (!string.IsNullOrEmpty(TypedValue.TypeName))
				{
					Writer.WriteName("_type");
					Writer.WriteString(TypedValue.TypeName);
				}

				if (Embedded && !string.IsNullOrEmpty(TypedValue.CollectionName))
				{
					Writer.WriteName("_collection");
					Writer.WriteString(TypedValue.CollectionName);
				}

				foreach (KeyValuePair<string, object> Field in TypedValue)
				{
					FieldName = Field.Key;
					Obj = Field.Value;

					if (Obj is byte[] Bin)
					{
						ClassSerializer ??= this.GetEncryptedClassSerializer(TypedValue);

						if (ClassSerializer?.IsEncryptedField(FieldName) ?? false)
						{
							FieldName = ClassSerializer.ToShortName(FieldName);
							Obj = this.provider.ImportEncryptedField(Bin, ClassSerializer.ValueType, FieldName,
								ClassSerializer.HasObjectIdField ? Id : BsonNull.Value);
						}
					}

					Writer.WriteName(FieldName);

					if (Obj is null)
						Writer.WriteNull();
					else
					{
						if (Obj is object[] Array)
							this.WriteArray(Writer, Array);
						else if (Obj is GenericObject)
							this.Serialize(Writer, true, true, Obj);
						else if (Obj is CaseInsensitiveString cis)
						{
							Writer.WriteString(cis.Value);
							Writer.WriteName(Field.Key + "_L");
							Writer.WriteString(cis.LowerCase);
						}
						else
						{
							Serializer = this.Provider.GetObjectSerializer(Obj.GetType());
							Serializer.Serialize(Writer, true, true, Obj);
						}
					}
				}

				Writer.WriteEndDocument();
			}
			else
			{
				IObjectSerializer Serializer = this.Provider.GetObjectSerializer(Value.GetType());
				Serializer.Serialize(Writer, WriteTypeCode, Embedded, Value);
			}
		}

		/// <summary>
		/// Gets the serializer of the class a generic object represents, if the class contains encrypted members.
		/// </summary>
		/// <param name="Object">Generic object.</param>
		/// <returns>Serializer, or null if the class is not known, or if it does not contain encrypted members.</returns>
		private ObjectSerializer GetEncryptedClassSerializer(GenericObject Object)
		{
			Type T = null;

			if (!string.IsNullOrEmpty(Object.TypeName))
				T = GeneratedObjectSerializerBase.ResolveType(Object.TypeName);
			else if (!string.IsNullOrEmpty(Object.CollectionName))
			{
				// The type name is not stored in the object. The class is found using the name of the collection.
				foreach (Type T2 in Types.GetTypesImplementingInterface(typeof(IEncryptedProperties)))
				{
					if (T2.GetCustomAttribute<CollectionNameAttribute>(true)?.Name == Object.CollectionName &&
						T2.GetCustomAttribute<TypeNameAttribute>(true)?.TypeNameSerialization == TypeNameSerialization.None)
					{
						T = T2;
						break;
					}
				}
			}

			if (T is null)
				return null;

			foreach (MemberInfo Member in T.GetMembers(BindingFlags.Public | BindingFlags.Instance))
			{
				if (Member.IsDefined(typeof(EncryptedAttribute), true))
					return this.provider.GetObjectSerializer(T) as ObjectSerializer;
			}

			return null;
		}

		private void WriteArray(IBsonWriter Writer, object[] Values)
		{
			Writer.WriteStartArray();
			foreach (object Item in Values)
			{
				if (Item is object[] Nested)
					this.WriteArray(Writer, Nested);
				else if (Item is null)
					Writer.WriteNull();
				else
					this.Provider.GetObjectSerializer(Item.GetType()).Serialize(Writer, true, true, Item);
			}
			Writer.WriteEndArray();
		}

		/// <summary>
		/// Gets the value of a field or property of an object, given its name.
		/// </summary>
		/// <param name="FieldName">Name of field or property.</param>
		/// <param name="Object">Object.</param>
		/// <param name="Value">Corresponding field or property value, if found, or null otherwise.</param>
		/// <returns>If the corresponding field or property was found.</returns>
		public override bool TryGetFieldValue(string FieldName, object Object, out object Value)
		{
			if (Object is GenericObject Obj)
				return Obj.TryGetFieldValue(FieldName, out Value);

			Value = null;
			return false;
		}

		/// <summary>
		/// Gets the type of a field or property of an object, given its name.
		/// </summary>
		/// <param name="FieldName">Name of field or property.</param>
		/// <param name="Object">Object.</param>
		/// <param name="FieldType">Corresponding field or property type, if found, or null otherwise.</param>
		/// <returns>If the corresponding field or property was found.</returns>
		public override bool TryGetFieldType(string FieldName, object Object, out Type FieldType)
		{
			if (Object is GenericObject Obj &&
				Obj.TryGetFieldValue(FieldName, out object Value))
			{
				FieldType = Value?.GetType() ?? typeof(object);
				return true;
			}
			else
			{
				FieldType = null;
				return false;
			}
		}

		/// <summary>
		/// Mamber name of the field or property holding the Object ID, if any. If there are no such member, this property returns null.
		/// </summary>
		public override string ObjectIdMemberName => "ObjectId";

		/// <summary>
		/// If the class has an Object ID field.
		/// </summary>
		public override bool HasObjectIdField => true;

		/// <summary>
		/// If the class has an Object ID.
		/// </summary>
		/// <param name="Value">Object reference.</param>
		public override bool HasObjectId(object Value)
		{
			if (Value is GenericObject Obj)
				return !Obj.ObjectId.Equals(Guid.Empty);
			else
				return false;
		}

		/// <summary>
		/// Gets the Object ID for a given object.
		/// </summary>
		/// <param name="Value">Object reference.</param>
		/// <param name="InsertIfNotFound">Insert object into database with new Object ID, if no Object ID is set.</param>
		/// <returns>Object ID for <paramref name="Value"/>.</returns>
		/// <exception cref="NotSupportedException">Thrown, if the corresponding class does not have an Object ID property, 
		/// or if the corresponding property type is not supported.</exception>
		public override async Task<ObjectId> GetObjectId(object Value, bool InsertIfNotFound)
		{
			if (Value is GenericObject Obj)
			{
				if (!Obj.ObjectId.Equals(Guid.Empty))
					return GeneratedObjectSerializerBase.GuidToObjectId(Obj.ObjectId);

				if (!InsertIfNotFound)
					throw new Exception("Object has no Object ID defined.");

				ObjectId Id = ObjectId.GenerateNewId();
				this.SetObjectId(Obj, Id);
				try
				{
					await this.provider.GetCollection(Obj.CollectionName).InsertOneAsync(Obj.ToBsonDocument(typeof(GenericObject), this)).ConfigureAwait(false);
					return Id;
				}
				catch
				{
					this.ClearObjectId(Obj);
					throw;
				}
			}
			else
				throw new NotSupportedException("Objects of type " + Value.GetType().FullName + " not supported.");
		}

		internal override void SetObjectId(object Value, ObjectId Id)
		{
			((GenericObject)Value).ObjectId = GeneratedObjectSerializerBase.ObjectIdToGuid(Id);
		}

		internal override void ClearObjectId(object Value)
		{
			((GenericObject)Value).ObjectId = Guid.Empty;
		}

		/// <summary>
		/// Checks if a given field value corresponds to the default value for the corresponding field.
		/// </summary>
		/// <param name="FieldName">Name of field.</param>
		/// <param name="Value">Field value.</param>
		/// <returns>If the field value corresponds to the default value of the corresponding field.</returns>
		public override bool IsDefaultValue(string FieldName, object Value)
		{
			return false;
		}

		/// <summary>
		/// Name of collection objects of this type is to be stored in, if available. If not available, this property returns null.
		/// </summary>
		/// <param name="Object">Object in the current context. If null, the default collection name is requested.</param>
		public override string CollectionName(object Object)
		{
			if (!(Object is null) && Object is GenericObject Obj)
				return Obj.CollectionName;
			else
				return base.CollectionName(Object);
		}

	}
}
