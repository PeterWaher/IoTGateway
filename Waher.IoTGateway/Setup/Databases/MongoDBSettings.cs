using Waher.Content;
using Waher.Persistence;
using Waher.Persistence.Attributes;

namespace Waher.IoTGateway.Setup.Databases
{
	/// <summary>
	/// MongoDB Settings.
	/// </summary>
	public class MongoDBSettings : DatabaseSettings, IHostReference, IEncryptedProperties
	{
		private string host = string.Empty;
		private string database = "IoTGateway";
		private string defaultCollection = "Default";
		private string userName = string.Empty;
		private string password = string.Empty;
		private int? port = null;
		private bool useTls = false;

		/// <summary>
		/// MongoDB Settings.
		/// </summary>
		public MongoDBSettings()
		{
		}

		/// <summary>
		/// Name of database host, or empty if running on local machine.
		/// </summary>
		[DefaultValueStringEmpty]
		public string Host
		{
			get => this.host;
			set => this.host = value;
		}

		/// <summary>
		/// Port number, or null if standard MongoDB service port.
		/// </summary>
		[DefaultValueNull]
		public int? Port
		{
			get => this.port;
			set => this.port = value;
		}

		/// <summary>
		/// If the connection to MongoDB should use TLS. Save both values so an
		/// explicit choice takes precedence over the default in Gateway.config.
		/// </summary>
		[DefaultValue(false)]
		public bool UseTls
		{
			get => this.useTls;
			set => this.useTls = value;
		}

		/// <summary>
		/// Database name
		/// </summary>
		[DefaultValue("IoTGateway")]
		public string Database
		{
			get => this.database;
			set => this.database = value;
		}

		/// <summary>
		/// Default collection
		/// </summary>
		[DefaultValue("Default")]
		public string DefaultCollection
		{
			get => this.defaultCollection;
			set => this.defaultCollection = value;
		}

		/// <summary>
		/// User Name
		/// </summary>
		[DefaultValueStringEmpty]
		public string UserName
		{
			get => this.userName;
			set => this.userName = value;
		}

		/// <summary>
		/// User Name
		/// </summary>
		[Encrypted(32)]
		public string Password
		{
			get => this.password;
			set => this.password = value;
		}

		/// <summary>
		/// Array of properties that are encrypted.
		/// </summary>
		public string[] EncryptedProperties => new string[] { nameof(this.Password) };
	}
}
