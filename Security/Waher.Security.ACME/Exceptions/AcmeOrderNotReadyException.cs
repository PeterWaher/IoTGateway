using System;
using System.Collections.Generic;
using System.Text;
using Waher.Content;
using Waher.Content.Xml;

namespace Waher.Security.ACME
{
	/// <summary>
	/// The request attempted to finalize an order that is not ready to be finalized
	/// </summary>
	public class AcmeOrderNotReadyException : AcmeException
	{
		internal AcmeOrderNotReadyException(string Type, string Detail, int? Status, AcmeException[] Subproblems)
			: base(Type, Detail, Status, Subproblems)
		{
		}
	}
}
