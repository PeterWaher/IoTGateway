using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Waher.Persistence.MongoDB.Serialization
{
	internal class MemberSerializer<T> : SerializerBase<T>
	{
		private readonly MongoDBProvider provider;
		private readonly bool objectId;

		public MemberSerializer(MongoDBProvider Provider, bool ObjectId)
		{
			this.provider = Provider;
			this.objectId = ObjectId;
		}

		public override T Deserialize(BsonDeserializationContext Context, BsonDeserializationArgs Args)
		{
			if (this.objectId)
				return (T)ObjectSerializer.IdValue(typeof(T), Context.Reader.ReadObjectId());
			else
				return (T)this.provider.GetObjectSerializer(typeof(T)).Deserialize(Context.Reader, Context.Reader.GetCurrentBsonType(), true);
		}

		public override void Serialize(BsonSerializationContext Context, BsonSerializationArgs Args, T Value)
		{
			if (Value is null)
				Context.Writer.WriteNull();
			else if (this.objectId)
				Context.Writer.WriteObjectId(ObjectSerializer.ToObjectId(Value));
			else
				this.provider.GetObjectSerializer(typeof(T)).Serialize(Context.Writer, true, true, Value);
		}
	}
}
