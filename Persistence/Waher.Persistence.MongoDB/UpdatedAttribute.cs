using System;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Sets a DateTime or DateTimeOffset member to UTC at insertion and update.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class UpdatedAttribute : Attribute
	{
	}
}
