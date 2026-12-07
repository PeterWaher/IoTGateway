using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;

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
				object Value = ReadValue(this.provider, typeof(TValue), Reader, Reader.CurrentBsonType);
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
				WriteValue(this.provider, typeof(TValue), Writer, Item.Value);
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
