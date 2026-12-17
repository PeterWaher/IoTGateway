using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.OperationalBindingManagement;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.DistributedOperations;
using Waher.Security.PKCS.Certificates.CommonProtocolSpecification;
using Waher.Security.PKCS.Certificates.OSIProtocolSpecification;
using Waher.Security.PKCS.Certificates.DirectoryShadowAbstractService;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\DirectoryOSIProtocols.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.DirectoryOSIProtocols
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_as_directoryAccessAS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_as, 1);
		public static readonly Asn1.ObjectId id_as_directorySystemAS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_as, 2);
		public static readonly Asn1.ObjectId id_as_directoryShadowAS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_as, 3);
		public static readonly Asn1.ObjectId id_as_directoryOperationalBindingManagementAS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_as, 4);
		public static readonly Asn1.ObjectId id_acseAS = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 2 /* association_control */, 1 /* abstract_syntax */, 0 /* apdus */, 1 /* version */);
		public static readonly Asn1.ObjectId id_ac_directoryAccessAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 1);
		public static readonly Asn1.ObjectId id_ac_directorySystemAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 2);
		public static readonly Asn1.ObjectId id_ac_directoryOperationalBindingManagementAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 3);
		public static readonly Asn1.ObjectId id_ac_shadowConsumerInitiatedAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 4);
		public static readonly Asn1.ObjectId id_ac_shadowSupplierInitiatedAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 5);
		public static readonly Asn1.ObjectId id_ac_shadowSupplierInitiatedAsynchronousAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 8);
		public static readonly Asn1.ObjectId id_ac_shadowConsumerInitiatedAsynchronousAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ac, 9);
	}

	public partial class APPLICATION_CONTEXT : Asn1.Construct
	{
		public OPERATION bind_operation;
		public OPERATION[] Operations;
		public Asn1.ObjectId applicationContextName;

		public APPLICATION_CONTEXT()
		{
		}

		public static APPLICATION_CONTEXT Create(Asn1F.AsnReader Reader)
		{
			APPLICATION_CONTEXT _Result = new APPLICATION_CONTEXT();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.bind_operation = OPERATION.Create(Reader);
			this.Operations = ReadSequenceOf<OPERATION>(Reader, (Asn1F.AsnReader _Reader1, out OPERATION _Item1) => OPERATION.TryCreate(_Reader1, out _Item1));
			this.applicationContextName = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out APPLICATION_CONTEXT _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new APPLICATION_CONTEXT();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.bind_operation.Write(Writer);
				WriteArray(Writer, this.Operations, (Asn1F.AsnWriter _Writer1, OPERATION _Item1) => _Item1.Write(_Writer1));
				WriteObjectId(Writer, this.applicationContextName);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is APPLICATION_CONTEXT _Typed)) return false;
			if (this.GetType() == typeof(APPLICATION_CONTEXT) && Object.GetType() != typeof(APPLICATION_CONTEXT)) return Object.Equals(this);
			if (!AreEqual(this.bind_operation, _Typed.bind_operation)) return false;
			if (!AreEqual(this.Operations, _Typed.Operations)) return false;
			if (!AreEqual(this.applicationContextName, _Typed.applicationContextName)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bind_operation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Operations);
			_Result ^= _Result << 5 ^ CalcHashCode(this.applicationContextName);
			return _Result;
		}
	}

	public partial class directoryAccessAC : APPLICATION_CONTEXT
	{
		public directoryAccessAC()
		{
			this.bind_operation = new directoryBind();
			this.Operations = new OPERATION[] { new read(), new compare(), new abandon(), new list(), new search(), new addEntry(), new removeEntry(), new modifyEntry(), new modifyDN(), new administerPassword(), new changePassword() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_directoryAccessAC;
		}

		public new static directoryAccessAC Create(Asn1F.AsnReader Reader)
		{
			directoryAccessAC _Result = new directoryAccessAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directoryAccessAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directoryAccessAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class directorySystemAC : APPLICATION_CONTEXT
	{
		public directorySystemAC()
		{
			this.bind_operation = new dSABind();
			this.Operations = new OPERATION[] { new chainedRead(), new chainedCompare(), new chainedAbandon(), new chainedList(), new chainedSearch(), new chainedAddEntry(), new chainedRemoveEntry(), new chainedModifyEntry(), new chainedModifyDN(), new chainedAdministerPassword(), new chainedChangePassword(), new chainedLdapTransport(), new chainedLinkedLDAP() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_directorySystemAC;
		}

		public new static directorySystemAC Create(Asn1F.AsnReader Reader)
		{
			directorySystemAC _Result = new directorySystemAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directorySystemAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directorySystemAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shadowSupplierInitiatedAC : APPLICATION_CONTEXT
	{
		public shadowSupplierInitiatedAC()
		{
			this.bind_operation = new dSAShadowBind();
			this.Operations = new OPERATION[] { new updateShadow(), new coordinateShadowUpdate() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_shadowSupplierInitiatedAC;
		}

		public new static shadowSupplierInitiatedAC Create(Asn1F.AsnReader Reader)
		{
			shadowSupplierInitiatedAC _Result = new shadowSupplierInitiatedAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shadowSupplierInitiatedAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shadowSupplierInitiatedAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shadowConsumerInitiatedAC : APPLICATION_CONTEXT
	{
		public shadowConsumerInitiatedAC()
		{
			this.bind_operation = new dSAShadowBind();
			this.Operations = new OPERATION[] { new requestShadowUpdate(), new updateShadow() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_shadowConsumerInitiatedAC;
		}

		public new static shadowConsumerInitiatedAC Create(Asn1F.AsnReader Reader)
		{
			shadowConsumerInitiatedAC _Result = new shadowConsumerInitiatedAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shadowConsumerInitiatedAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shadowConsumerInitiatedAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shadowSupplierInitiatedAsynchronousAC : APPLICATION_CONTEXT
	{
		public shadowSupplierInitiatedAsynchronousAC()
		{
			this.bind_operation = new dSAShadowBind();
			this.Operations = new OPERATION[] { new updateShadow(), new coordinateShadowUpdate() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_shadowSupplierInitiatedAsynchronousAC;
		}

		public new static shadowSupplierInitiatedAsynchronousAC Create(Asn1F.AsnReader Reader)
		{
			shadowSupplierInitiatedAsynchronousAC _Result = new shadowSupplierInitiatedAsynchronousAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shadowSupplierInitiatedAsynchronousAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shadowSupplierInitiatedAsynchronousAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shadowConsumerInitiatedAsynchronousAC : APPLICATION_CONTEXT
	{
		public shadowConsumerInitiatedAsynchronousAC()
		{
			this.bind_operation = new dSAShadowBind();
			this.Operations = new OPERATION[] { new requestShadowUpdate(), new updateShadow() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_shadowConsumerInitiatedAsynchronousAC;
		}

		public new static shadowConsumerInitiatedAsynchronousAC Create(Asn1F.AsnReader Reader)
		{
			shadowConsumerInitiatedAsynchronousAC _Result = new shadowConsumerInitiatedAsynchronousAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shadowConsumerInitiatedAsynchronousAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shadowConsumerInitiatedAsynchronousAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class directoryOperationalBindingManagementAC : APPLICATION_CONTEXT
	{
		public directoryOperationalBindingManagementAC()
		{
			this.bind_operation = new dSAOperationalBindingManagementBind();
			this.Operations = new OPERATION[] { new establishOperationalBinding(), new modifyOperationalBinding(), new terminateOperationalBinding() };
			this.applicationContextName = Waher.Security.PKCS.Certificates.DirectoryOSIProtocols._DefinedValues.id_ac_directoryOperationalBindingManagementAC;
		}

		public new static directoryOperationalBindingManagementAC Create(Asn1F.AsnReader Reader)
		{
			directoryOperationalBindingManagementAC _Result = new directoryOperationalBindingManagementAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directoryOperationalBindingManagementAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directoryOperationalBindingManagementAC();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
