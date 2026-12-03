using System;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;

namespace Waher.Persistence.MongoDB.Serialization
{
	/// <summary>
	/// Delegates native BSON types and regular expressions to the driver.
	/// </summary>
	internal class NativeValueSerializer : GeneratedObjectSerializerBase
	{
		private readonly IBsonSerializer serializer;
		private readonly Type type;

		public NativeValueSerializer(Type Type)
		{
			this.type = Type;
			this.serializer = BsonSerializer.LookupSerializer(Type);
		}

		public override Type ValueType => this.type;
		public override bool IsNullable => !this.type.IsValueType;

		public override object Deserialize(IBsonReader Reader, BsonType? DataType, bool Embedded)
		{
			return this.serializer.Deserialize(BsonDeserializationContext.CreateRoot(Reader), new BsonDeserializationArgs { NominalType = this.type });
		}

		public override void Serialize(IBsonWriter Writer, bool WriteTypeCode, bool Embedded, object Value)
		{
			this.serializer.Serialize(BsonSerializationContext.CreateRoot(Writer), new BsonSerializationArgs { NominalType = this.type }, Value);
		}
		public override bool TryGetFieldValue(string FieldName, object Object, out object Value)
		{
			Value = null;
			return false;
		}

		public override bool TryGetFieldType(string FieldName, object Object, out Type FieldType)
		{
			FieldType = null;
			return false;
		}
	}
}
