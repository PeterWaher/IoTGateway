using System.Collections.Generic;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[ObsoleteMethod(nameof(ObsoleteProperties))]
	public class ObsoleteMethod : Simple
	{
		[IgnoreMember]
		public Dictionary<string, object> ObsoleteValues;

		public ObsoleteMethod()
		{
		}

		public void ObsoleteProperties(Dictionary<string, object> Properties)
		{
			this.ObsoleteValues = Properties;
		}
	}
}
