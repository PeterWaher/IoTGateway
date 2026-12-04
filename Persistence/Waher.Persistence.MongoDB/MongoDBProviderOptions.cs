using System;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Configuration for reference lookups and encrypted members.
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
