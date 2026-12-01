using System;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Marks a generated type as extensible, i.e. values not known by the type may be
	/// defined in later versions of the specification defining the type.
	/// </summary>
	[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Class, AllowMultiple = false,
		Inherited = false)]
	public class ExtensibleAttribute : Attribute
	{
		/// <summary>
		/// Marks a generated type as extensible, i.e. values not known by the type may be
		/// defined in later versions of the specification defining the type.
		/// </summary>
		public ExtensibleAttribute()
		{
		}
	}
}
