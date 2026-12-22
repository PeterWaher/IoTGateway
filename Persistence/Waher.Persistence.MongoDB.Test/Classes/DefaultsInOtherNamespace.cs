using System;
using Waher.Persistence;
using Waher.Persistence.Attributes;

namespace Waher.Test.MongoDB.Classes	// Outside of the Waher.Persistence namespace, whose types are visible to classes in it.
{
	public class DefaultsInOtherNamespace
	{
		[ObjectId]
		public Guid ObjectId;
		[DefaultValueStringEmpty]
		public CaseInsensitiveString Empty = CaseInsensitiveString.Empty;
		[DefaultValue("Default \"Text\"")]
		public CaseInsensitiveString Text = "Default \"Text\"";
	}
}
