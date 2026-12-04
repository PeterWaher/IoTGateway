using System;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using SkiaSharp;

namespace Waher.Persistence.MongoDB.Serialization.ReferenceTypes
{
	/// <summary>
	/// Stores Skia images and bitmaps as lossless PNG binary fields.
	/// </summary>
	internal class ImageSerializer : GeneratedObjectSerializerBase
	{
		private readonly Type type;

		public ImageSerializer(Type Type)
		{
			this.type = Type;
		}

		/// <inheritdoc/>
		public override Type ValueType => this.type;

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
			byte[] Bytes = Reader.ReadBytes();
			return this.type == typeof(SKBitmap) ? SKBitmap.Decode(Bytes) : SKImage.FromEncodedData(Bytes);
		}

		/// <inheritdoc/>
		public override void Serialize(IBsonWriter Writer, bool WriteTypeCode, bool Embedded, object Value)
		{
			if (Value is null)
			{
				Writer.WriteNull();
				return;
			}
			using SKImage Owned = Value is SKBitmap Bitmap ? SKImage.FromBitmap(Bitmap) : null;
			using SKData Encoded = (Owned ?? (SKImage)Value).Encode(SKEncodedImageFormat.Png, 100);
			Writer.WriteBytes(Encoded.ToArray());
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
