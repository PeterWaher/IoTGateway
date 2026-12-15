using System.Formats.Asn1;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// Abstract base class for pseudo-random functions.
	/// </summary>
	public abstract class PseudoRandomFunction : IPseudoRandomFunction
	{
		/// <summary>
		/// Abstract base class for pseudo-random functions.
		/// </summary>
		public PseudoRandomFunction()
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public abstract string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Size of the output of the function, in bytes.
		/// </summary>
		public abstract int OutputSize
		{
			get;
		}

		/// <summary>
		/// If the function should be supported by the operating system.
		/// </summary>
		public abstract bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Computes the function.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Input data.</param>
		/// <returns>Output of the function, of <see cref="OutputSize"/> bytes.</returns>
		public abstract byte[] Compute(byte[] Key, byte[] Data);

		/// <summary>
		/// How well the function supports an Object Identifier. The function supports its
		/// own Object Identity, if the function is supported by the operating system. (See
		/// <see cref="SupportedByOS"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the function supports the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			if (Oid is null || Oid.Oid != this.AlgorithmOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated ASN.1
		/// encoded data, i.e. the function parameters. Function parameters are not decoded
		/// into objects. Values of identifiable types decoded using
		/// <see cref="Construct.DecodeIdentifiable{T}(ObjectId, byte[], AsnEncodingRules)"/>
		/// keep the parameters in encoded form.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>null, as function parameters are not decoded into objects.</returns>
		public virtual IIdentifiableType CreateInstance(AsnReader Reader)
		{
			return null;
		}
	}
}
