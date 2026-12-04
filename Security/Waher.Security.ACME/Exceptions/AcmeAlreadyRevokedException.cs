using System;
using System.Collections.Generic;
using System.Text;
using Waher.Content;
using Waher.Content.Xml;

namespace Waher.Security.ACME
{
	/// <summary>
	/// The request specified a certificate to be revoked that has already been revoked
	/// </summary>
	public class AcmeAlreadyRevokedException : AcmeException
	{
		internal AcmeAlreadyRevokedException(string Type, string Detail, int? Status, AcmeException[] Subproblems)
			: base(Type, Detail, Status, Subproblems)
		{
		}
	}
}
