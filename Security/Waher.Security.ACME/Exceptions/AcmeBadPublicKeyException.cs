using System;
using System.Collections.Generic;
using System.Text;
using Waher.Content;
using Waher.Content.Xml;

namespace Waher.Security.ACME
{
	/// <summary>
	/// The JWS was signed by a public key the server does not support
	/// </summary>
	public class AcmeBadPublicKeyException : AcmeException
	{
		internal AcmeBadPublicKeyException(string Type, string Detail, int? Status, AcmeException[] Subproblems)
			: base(Type, Detail, Status, Subproblems)
		{
		}
	}
}
