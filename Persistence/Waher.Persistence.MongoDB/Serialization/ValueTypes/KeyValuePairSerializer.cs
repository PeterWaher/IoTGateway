using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;

namespace Waher.Persistence.MongoDB.Serialization.ValueTypes
{
	/// <summary>Serializes the two members of an immutable key/value pair.</summary>
	internal class KeyValuePairSerializer<TKey, TValue> : ValueTypeSerializer
	{
		private readonly MongoDBProvider provider;

		public KeyValuePairSerializer(MongoDBProvider Provider)
		{
			this.provider = Provider;
		}

		/// <inheritdoc/>
		public override Type ValueType => typeof(KeyValuePair<TKey, TValue>);

		/// <inheritdoc/>
		public override object Deserialize(IBsonReader Reader, BsonType? DataType, bool Embedded)
		{
			TKey Key = default;
			TValue Value = default;
			Reader.ReadStartDocument();
			while (Reader.ReadBsonType() != BsonType.EndOfDocument)
			{
				switch (Reader.ReadName())
				{
					case "Key":
						Key = (TKey)GeneratedObjectSerializerBase.ReadValue(this.provider, typeof(TKey), Reader, Reader.CurrentBsonType);
						break;

					case "Value":
						Value = (TValue)GeneratedObjectSerializerBase.ReadValue(this.provider, typeof(TValue), Reader, Reader.CurrentBsonType);
						break;

					default:
						Reader.SkipValue();
						break;
				}
			}
			Reader.ReadEndDocument();
			return new KeyValuePair<TKey, TValue>(Key, Value);
		}

		/// <inheritdoc/>
		public override void Serialize(IBsonWriter Writer, bool WriteTypeCode, bool Embedded, object Value)
		{
			KeyValuePair<TKey, TValue> Pair = (KeyValuePair<TKey, TValue>)Value;
			Writer.WriteStartDocument();
			Writer.WriteName("Key");
			GeneratedObjectSerializerBase.WriteValue(this.provider, typeof(TKey), Writer, Pair.Key);
			Writer.WriteName("Value");
			GeneratedObjectSerializerBase.WriteValue(this.provider, typeof(TValue), Writer, Pair.Value);
			Writer.WriteEndDocument();
		}
	}
}
