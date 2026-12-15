using Waher.Security.PKCS.PseudoRandomFunctions;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Pseudo-random function defined outside of the library, identified by an Object
	/// Identifier in the arc for examples (2.999). Computes HMAC using
	/// <see cref="ExampleHashAlgorithm"/>, i.e. HMAC-SHA256. Used to test that other libraries
	/// can add support for more pseudo-random functions.
	/// </summary>
	public class ExamplePseudoRandomFunction : Hmac
	{
		public const string ExampleOid = "2.999.4";

		public ExamplePseudoRandomFunction()
			: base(new ExampleHashAlgorithm())
		{
		}

		public override string AlgorithmOID => ExampleOid;
	}
}
