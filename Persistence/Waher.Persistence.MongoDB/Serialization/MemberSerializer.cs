using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Waher.Persistence.MongoDB.Serialization
{
	/// <summary>
	/// Adapts a persisted member to the BSON driver serialization interface.
	/// </summary>
	internal class MemberSerializer<T> : SerializerBase<T>
	{
		private readonly MongoDBProvider provider;
		private readonly bool objectId;

		public MemberSerializer(MongoDBProvider Provider, bool ObjectId)
		{
			this.provider = Provider;
			this.objectId = ObjectId;
		}

		/// <inheritdoc/>
		public override T Deserialize(BsonDeserializationContext Context, BsonDeserializationArgs Args)
		{
			if (this.objectId)
				return (T)ObjectSerializer.IdValue(typeof(T), Context.Reader.ReadObjectId(), this.provider);
			else
				return (T)this.provider.GetObjectSerializer(typeof(T)).Deserialize(Context.Reader, Context.Reader.GetCurrentBsonType(), true);
		}

		/// <inheritdoc/>
		public override void Serialize(BsonSerializationContext Context, BsonSerializationArgs Args, T Value)
		{
			if (Value is null)
				Context.Writer.WriteNull();
			else if (this.objectId)
				Context.Writer.WriteObjectId(GeneratedObjectSerializerBase.ToObjectId(Value));
			else
				this.provider.GetObjectSerializer(typeof(T)).Serialize(Context.Writer, true, true, Value);
		}
	}
}
