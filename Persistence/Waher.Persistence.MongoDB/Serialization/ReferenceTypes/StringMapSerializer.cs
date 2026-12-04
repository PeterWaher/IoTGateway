using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Waher.Persistence.MongoDB.Serialization.ReferenceTypes
{
	/// <summary>
	/// Serializes a dictionary with string keys as a BSON document.
	/// </summary>
	internal class StringMapSerializer<TMap, TValue> : GeneratedObjectSerializerBase
		where TMap : IDictionary<string, TValue>, new()
	{
		private readonly MongoDBProvider provider;

		public StringMapSerializer(MongoDBProvider Provider)
		{
			this.provider = Provider;
		}

		/// <inheritdoc/>
		public override Type ValueType => typeof(TMap);

		/// <inheritdoc/>
		public override bool IsNullable => true;

		/// <inheritdoc/>
		public override object Deserialize(IBsonReader Reader, BsonType? DataType, bool Embedded)
		{
			if ((DataType ?? Reader.GetCurrentBsonType()) == BsonType.Null)
			{
				Reader.ReadNull();
				return null;
			}
			TMap Map = new();
			Reader.ReadStartDocument();
			while (Reader.ReadBsonType() != BsonType.EndOfDocument)
			{
				string Key = Reader.ReadName();
				object Value = typeof(TValue) == typeof(object) ?
					this.provider.ReadDynamic(BsonValueSerializer.Instance.Deserialize(BsonDeserializationContext.CreateRoot(Reader))) :
					this.provider.GetObjectSerializer(typeof(TValue)).Deserialize(Reader, Reader.CurrentBsonType, true);
				Map.Add(Key, (TValue)Value);
			}
			Reader.ReadEndDocument();
			return Map;
		}

		/// <inheritdoc/>
		public override void Serialize(IBsonWriter Writer, bool WriteTypeCode, bool Embedded, object Value)
		{
			if (Value is null)
			{
				Writer.WriteNull();
				return;
			}
			Writer.WriteStartDocument();
			foreach (KeyValuePair<string, TValue> Item in (TMap)Value)
			{
				Writer.WriteName(Item.Key);
				if (Item.Value is null)
					Writer.WriteNull();
				else if (typeof(TValue) == typeof(object))
					BsonValueSerializer.Instance.Serialize(BsonSerializationContext.CreateRoot(Writer), this.provider.WriteDynamic(Item.Value));
				else
					this.provider.GetObjectSerializer(Item.Value.GetType()).Serialize(Writer, true, true, Item.Value);
			}
			Writer.WriteEndDocument();
		}

		/// <inheritdoc/>
		public override bool TryGetFieldValue(string FieldName, object Object, out object Value)
		{
			Value = null;
			return false;
		}

		/// <inheritdoc/>
		public override bool TryGetFieldType(string FieldName, object Object, out Type FieldType)
		{
			FieldType = null;
			return false;
		}
	}
}
