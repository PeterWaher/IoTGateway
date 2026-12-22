using System;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Configuration for reference lookups, Object IDs and encrypted members.
	/// </summary>
	public class MongoDBProviderOptions
	{
		private readonly byte[] encryptionKey;

		/// <summary>
		/// Maximum number of cached references. Zero disables caching.
		/// </summary>
		public int ReferenceCacheCapacity { get; init; } = 10000;

		/// <summary>
		/// Maximum lifetime of a cached reference.
		/// </summary>
		public TimeSpan ReferenceCacheLifetime { get; init; } = TimeSpan.FromSeconds(10);

		/// <summary>
		/// Maximum idle time of a cached reference.
		/// </summary>
		public TimeSpan ReferenceCacheIdleTime { get; init; } = TimeSpan.FromSeconds(5);

		/// <summary>
		/// How Object IDs are represented in members of type <see cref="string"/> and <see cref="byte"/> array. By default (false),
		/// they are MongoDB Object IDs, with 24 hexadecimal digits or 12 bytes. If true, they are GUIDs, with 36 characters or 16
		/// bytes, created by appending zeroes to the MongoDB Object IDs. Use this option if the application expects Object IDs to be
		/// GUIDs. Members of type <see cref="Guid"/> are not affected. IDs can be passed to the provider in any of these forms,
		/// regardless of the option.
		/// </summary>
		public bool GuidObjectIds { get; init; }

		/// <summary>
		/// Application-managed 32-byte AES key for members marked with <see cref="Waher.Persistence.Attributes.EncryptedAttribute"/>.
		/// Supply the same key when reopening a database containing encrypted members.
		/// </summary>
		public byte[] EncryptionKey
		{
			get => (byte[])this.encryptionKey?.Clone();
			init => this.encryptionKey = (byte[])value?.Clone();
		}
	}
}
