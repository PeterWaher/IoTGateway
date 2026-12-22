using System;
using Waher.Persistence.Attributes;
using Waher.Runtime.Inventory;

namespace Waher.Runtime.Settings.HostSettingObjects
{
	/// <summary>
	/// Enumeration host setting object.
	/// </summary>
	public class EnumHostSetting : HostSetting
	{
		private Enum value = null;
		private Type enumType = null;
		private string enumTypeName = string.Empty;
		private string enumValue = string.Empty;

		/// <summary>
		/// Enumeration host setting object.
		/// </summary>
		public EnumHostSetting()
		{
		}

		/// <summary>
		/// Enumeration host setting object.
		/// </summary>
		/// <param name="Host">Host name.</param>
		/// <param name="Key">Key name.</param>
		/// <param name="Value">Value.</param>
		public EnumHostSetting(string Host, string Key, Enum Value)
			: base(Host, Key)
		{
			this.Value = Value;
		}

		/// <summary>
		/// Value.
		/// </summary>
		[IgnoreMember]
		public Enum Value
		{
			get
			{
				if (this.value is null)
					this.value = (Enum)Enum.Parse(this.enumType, this.enumValue);

				return this.value;
			}

			set
			{
				this.enumType = value.GetType();
				this.enumTypeName = this.enumType.FullName;
				this.enumValue = value.ToString();
				this.value = null;
			}
		}

		/// <summary>
		/// Enumeration type name
		/// </summary>
		[DefaultValueStringEmpty]
		public string EnumTypeName
		{
			get => this.enumTypeName;
			set
			{
				if (string.IsNullOrEmpty(value))
					this.enumType = null;
				else
				{
					this.enumType = Types.GetType(value);
					if (this.enumType is null)
						throw new InvalidOperationException("Enumeration type not recognized by " + typeof(Types).Namespace + ": " + value);
				}

				this.enumTypeName = value;
				this.value = null;
			}
		}

		/// <summary>
		/// Enumeration value
		/// </summary>
		[DefaultValueStringEmpty]
		public string EnumValue
		{
			get => this.enumValue;
			set
			{
				this.enumValue = value;
				this.value = null;
			}
		}

		/// <summary>
		/// Gets the value of the setting, as an object.
		/// </summary>
		/// <returns>Value object.</returns>
		public override object GetValueObject()
		{
			return this.Value;
		}
	}
}
