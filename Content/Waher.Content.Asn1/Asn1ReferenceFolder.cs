using System;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Folder containing ASN.1 definition files used as references, when generating code.
	///
	/// Modules defined in a reference folder can be imported, as from an import folder, but
	/// no code is generated for them. Instead, code generated from them previously (for
	/// instance in another library) is referenced: Generated code refers to definitions made
	/// in a referenced module, using the namespace of the code generated for the module,
	/// <see cref="Namespace"/>.<c>MODULE</c>, where <c>MODULE</c> is the C# name of the
	/// module identifier. Modules imported by referenced modules are also used as references.
	///
	/// This makes it possible to extend an object model generated from ASN.1 definitions in
	/// one library, with definitions made in other libraries, without generating duplicate
	/// classes for the modules they have in common.
	/// </summary>
	public class Asn1ReferenceFolder
	{
		/// <summary>
		/// Folder containing ASN.1 definition files used as references, when generating code.
		/// </summary>
		/// <param name="Folder">Path to folder containing ASN.1 definition files, named after
		/// the modules they define.</param>
		/// <param name="Namespace">Base namespace of the code generated for the modules defined
		/// in the folder.</param>
		public Asn1ReferenceFolder(string Folder, string Namespace)
		{
			if (string.IsNullOrEmpty(Folder))
				throw new ArgumentException("Folder cannot be empty.", nameof(Folder));

			if (string.IsNullOrEmpty(Namespace))
				throw new ArgumentException("Namespace cannot be empty.", nameof(Namespace));

			this.Folder = Folder;
			this.Namespace = Namespace;
		}

		/// <summary>
		/// Path to folder containing ASN.1 definition files, named after the modules they
		/// define.
		/// </summary>
		public string Folder { get; }

		/// <summary>
		/// Base namespace of the code generated for the modules defined in the folder.
		/// </summary>
		public string Namespace { get; }

		/// <inheritdoc/>
		public override string ToString() => this.Folder + " (" + this.Namespace + ")";
	}
}
