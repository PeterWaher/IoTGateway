using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.CommonProtocolSpecification;
using Waher.Security.PKCS.Certificates.DirectoryOSIProtocols;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\OSIProtocolSpecification.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.OSIProtocolSpecification
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet presentation_context_identifierInSet = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet mode_valueInSet = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet calling_presentation_selectorSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet called_presentation_selectorSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet presentation_context_definition_listSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet called_AE_qualifierSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet calling_AE_qualifierSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet user_informationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mode_valueInSet2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet responding_presentation_selectorSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet presentation_context_definition_result_listSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet resultInSet = new Asn1.Construct.SingleValue<Result>(Result.acceptance);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet acse_service_userInSet = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet acse_service_providerInSet = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet resultInSet2 = new Asn1.Construct.SingleValue<Associate_result>(Associate_result.accepted);
		public static readonly Asn1.Construct.ISet resultInSet3 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet responding_AE_qualifierSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet user_informationSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet presentation_context_definition_result_listSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet resultInSet4 = new Asn1.Construct.Interval<Associate_result>(Associate_result.rejected_permanent, Associate_result.rejected_transient);
		public static readonly Asn1.Construct.ISet user_informationSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize6 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet presentation_context_identifier_listSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fully_encoded_dataSize7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class OsiBind : Asn1.Construct
	{
		public partial class mode_selectorSet : Asn1.Construct
		{
			public System.Numerics.BigInteger mode_value;

			public static mode_selectorSet Create(Asn1F.AsnReader Reader)
			{
				mode_selectorSet _Result = new mode_selectorSet();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader0)
			{
				this.Read(Reader0, null);
			}

			public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
			{
				Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
				this.mode_value = ReadIntegerImplicit(Reader, 0);
				if (!(Asn1.Construct.CheckInSet(this.mode_value, _DefinedValues.mode_valueInSet)))
					throw new Asn1F.AsnContentException("mode_value out of bounds.");

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 128:
						return 0;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out mode_selectorSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new mode_selectorSet();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				this.Write(Writer, null);
			}

			public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
			{
				Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
				if (!(Asn1.Construct.CheckInSet(this.mode_value, _DefinedValues.mode_valueInSet)))
					throw new Asn1F.AsnContentException("mode_value out of bounds.");
				WriteIntegerImplicit(Writer, 0, this.mode_value);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is mode_selectorSet _Typed)) return false;
				if (this.GetType() == typeof(mode_selectorSet) && Object.GetType() != typeof(mode_selectorSet)) return Object.Equals(this);
				if (!AreEqual(this.mode_value, _Typed.mode_value)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.mode_value);
				return _Result;
			}
		}

		public partial class normal_mode_parametersSeq : Asn1.Construct
		{
			[System.Flags]
			public enum protocol_versionEnum
			{
				version_1 = 1
			}

			public partial class user_dataChoice : Asn1.Construct
			{
				public partial class fully_encoded_dataSeq : Asn1.Construct
				{
					public partial class presentation_data_valuesChoice : Asn1.Construct
					{
						public enum _Options
						{
							single_ASN1_type
						}

						public _Options _choice;
						public object single_ASN1_type;

						public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
						{
							presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return _Result;
						}

						public override void Read(Asn1F.AsnReader Reader)
						{
							Asn1F.Asn1Tag Tag = Reader.PeekTag();

							switch (ToInt32(Tag))
							{
								case 160: // CONTEXT SPECIFIC [0], constructed
									this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
									this._choice = _Options.single_ASN1_type;
									break;

								default:
									throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
							}
						}

						public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
						{
							if (!Reader.HasData)
							{
								_Result = null;
								return false;
							}

							switch (ToInt32(Reader.PeekTag()))
							{
								case 160:
									break;

								default:
									_Result = null;
									return false;
							}

							_Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return true;
						}

						public override void Write(Asn1F.AsnWriter Writer)
						{
							switch (this._choice)
							{
								case _Options.single_ASN1_type:
									if (!(this.single_ASN1_type is null))
										WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
									break;

								default:
									throw new Asn1F.AsnContentException("No option selected.");
							}
						}

						public override bool Equals(object Object)
						{
							if (!(Object is presentation_data_valuesChoice _Typed)) return false;
							if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
							if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
							return true;
						}

						public override int GetHashCode()
						{
							int _Result = 0;
							_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
							return _Result;
						}
					}

					public Asn1.ObjectId transfer_syntax_name;
					public System.Numerics.BigInteger presentation_context_identifier;
					public presentation_data_valuesChoice presentation_data_values;

					public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
					{
						fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
						TryReadObjectId(Reader, this.transfer_syntax_name, out this.transfer_syntax_name);
						this.presentation_context_identifier = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
							throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
						this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new fully_encoded_dataSeq();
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
							if (!(this.transfer_syntax_name is null))
								WriteObjectId(Writer, this.transfer_syntax_name);
							if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
								throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
							WriteInteger(Writer, this.presentation_context_identifier);
							this.presentation_data_values.Write(Writer);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is fully_encoded_dataSeq _Typed)) return false;
						if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
						if (!AreEqual(this.transfer_syntax_name, _Typed.transfer_syntax_name)) return false;
						if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
						if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
						return _Result;
					}
				}

				public enum _Options
				{
					fully_encoded_data
				}

				public _Options _choice;
				public fully_encoded_dataSeq[] fully_encoded_data;

				public static user_dataChoice Create(Asn1F.AsnReader Reader)
				{
					user_dataChoice _Result = new user_dataChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 97: // APPLICATION [1], constructed
							this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							this._choice = _Options.fully_encoded_data;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out user_dataChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 97:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new user_dataChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.fully_encoded_data:
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							if (!(this.fully_encoded_data is null))
								WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is user_dataChoice _Typed)) return false;
					if (this.GetType() == typeof(user_dataChoice) && Object.GetType() != typeof(user_dataChoice)) return Object.Equals(this);
					if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
					return _Result;
				}
			}

			public protocol_versionEnum? protocol_version = OsiBind.normal_mode_parametersSeq.protocol_versionEnum.version_1;
			public byte[] calling_presentation_selector;
			public byte[] called_presentation_selector;
			public Context_listSeq[] presentation_context_definition_list;
			public user_dataChoice user_data;

			public static normal_mode_parametersSeq Create(Asn1F.AsnReader Reader)
			{
				normal_mode_parametersSeq _Result = new normal_mode_parametersSeq();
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
				TryReadEnumerationImplicit<protocol_versionEnum>(Reader, 0, this.protocol_version, out this.protocol_version);
				TryReadOctetStringImplicit(Reader, 1, this.calling_presentation_selector, out this.calling_presentation_selector);
				if (!(this.calling_presentation_selector is null))
				{
					if (!(Asn1.Construct.CheckSize(this.calling_presentation_selector, _DefinedValues.calling_presentation_selectorSize)))
						throw new Asn1F.AsnContentException("calling_presentation_selector out of bounds.");
				}
				TryReadOctetStringImplicit(Reader, 2, this.called_presentation_selector, out this.called_presentation_selector);
				if (!(this.called_presentation_selector is null))
				{
					if (!(Asn1.Construct.CheckSize(this.called_presentation_selector, _DefinedValues.called_presentation_selectorSize)))
						throw new Asn1F.AsnContentException("called_presentation_selector out of bounds.");
				}
				this.presentation_context_definition_list = ReadArrayImplicit<Context_listSeq>(Reader, 4, (Asn1F.AsnReader _Reader1, out Context_listSeq _Item1) => Context_listSeq.TryCreate(_Reader1, out _Item1));
				if (!(Asn1.Construct.CheckSize(this.presentation_context_definition_list, _DefinedValues.presentation_context_definition_listSize)))
					throw new Asn1F.AsnContentException("presentation_context_definition_list out of bounds.");
				this.user_data = user_dataChoice.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out normal_mode_parametersSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new normal_mode_parametersSeq();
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
					if (this.protocol_version.HasValue && !this.protocol_version.Value.Equals(OsiBind.normal_mode_parametersSeq.protocol_versionEnum.version_1))
						WriteBitStringImplicit(Writer, 0, this.protocol_version.Value);
					if (!(this.calling_presentation_selector is null))
					{
						if (!(Asn1.Construct.CheckSize(this.calling_presentation_selector, _DefinedValues.calling_presentation_selectorSize)))
							throw new Asn1F.AsnContentException("calling_presentation_selector out of bounds.");
					}
					if (!(this.calling_presentation_selector is null))
						WriteOctetStringImplicit(Writer, 1, this.calling_presentation_selector);
					if (!(this.called_presentation_selector is null))
					{
						if (!(Asn1.Construct.CheckSize(this.called_presentation_selector, _DefinedValues.called_presentation_selectorSize)))
							throw new Asn1F.AsnContentException("called_presentation_selector out of bounds.");
					}
					if (!(this.called_presentation_selector is null))
						WriteOctetStringImplicit(Writer, 2, this.called_presentation_selector);
					if (!(Asn1.Construct.CheckSize(this.presentation_context_definition_list, _DefinedValues.presentation_context_definition_listSize)))
						throw new Asn1F.AsnContentException("presentation_context_definition_list out of bounds.");
					WriteArrayImplicit(Writer, 4, this.presentation_context_definition_list, (Asn1F.AsnWriter _Writer1, Context_listSeq _Item1) => _Item1.Write(_Writer1));
					this.user_data.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is normal_mode_parametersSeq _Typed)) return false;
				if (this.GetType() == typeof(normal_mode_parametersSeq) && Object.GetType() != typeof(normal_mode_parametersSeq)) return Object.Equals(this);
				if (!AreEqual(this.protocol_version, _Typed.protocol_version)) return false;
				if (!AreEqual(this.calling_presentation_selector, _Typed.calling_presentation_selector)) return false;
				if (!AreEqual(this.called_presentation_selector, _Typed.called_presentation_selector)) return false;
				if (!AreEqual(this.presentation_context_definition_list, _Typed.presentation_context_definition_list)) return false;
				if (!AreEqual(this.user_data, _Typed.user_data)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.protocol_version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.calling_presentation_selector);
				_Result ^= _Result << 5 ^ CalcHashCode(this.called_presentation_selector);
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_definition_list);
				_Result ^= _Result << 5 ^ CalcHashCode(this.user_data);
				return _Result;
			}
		}

		public mode_selectorSet mode_selector;
		public normal_mode_parametersSeq normal_mode_parameters;

		public static OsiBind Create(Asn1F.AsnReader Reader)
		{
			OsiBind _Result = new OsiBind();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			this.mode_selector = ReadConstructImplicit<mode_selectorSet>(Reader, 0);
			this.normal_mode_parameters = ReadConstructImplicit<normal_mode_parametersSeq>(Reader, 2);

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 162:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiBind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new OsiBind();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			WriteConstructImplicit(Writer, 0, this.mode_selector);
			WriteConstructImplicit(Writer, 2, this.normal_mode_parameters);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiBind _Typed)) return false;
			if (this.GetType() == typeof(OsiBind) && Object.GetType() != typeof(OsiBind)) return Object.Equals(this);
			if (!AreEqual(this.mode_selector, _Typed.mode_selector)) return false;
			if (!AreEqual(this.normal_mode_parameters, _Typed.normal_mode_parameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mode_selector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.normal_mode_parameters);
			return _Result;
		}
	}

	public partial class Context_listSeq : Asn1.Construct
	{
		public System.Numerics.BigInteger presentation_context_identifier;
		public Asn1.ObjectId abstract_syntax_name;
		public Asn1.ObjectId[] transfer_syntax_name_list;

		public static Context_listSeq Create(Asn1F.AsnReader Reader)
		{
			Context_listSeq _Result = new Context_listSeq();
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
			this.presentation_context_identifier = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
				throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
			this.abstract_syntax_name = ReadObjectId(Reader);
			this.transfer_syntax_name_list = ReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Context_listSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Context_listSeq();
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
				if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
					throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
				WriteInteger(Writer, this.presentation_context_identifier);
				WriteObjectId(Writer, this.abstract_syntax_name);
				WriteArray(Writer, this.transfer_syntax_name_list, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Context_listSeq _Typed)) return false;
			if (this.GetType() == typeof(Context_listSeq) && Object.GetType() != typeof(Context_listSeq)) return Object.Equals(this);
			if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
			if (!AreEqual(this.abstract_syntax_name, _Typed.abstract_syntax_name)) return false;
			if (!AreEqual(this.transfer_syntax_name_list, _Typed.transfer_syntax_name_list)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.abstract_syntax_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name_list);
			return _Result;
		}
	}

	public partial class AARQ_apdu : Asn1.Construct
	{
		[System.Flags]
		public enum protocol_versionEnum
		{
			version1 = 1
		}

		public protocol_versionEnum? protocol_version = AARQ_apdu.protocol_versionEnum.version1;
		public Asn1.ObjectId application_context_name;
		public Name called_AP_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] called_AE_qualifier;
		public System.Numerics.BigInteger? called_AP_invocation_identifier;
		public System.Numerics.BigInteger? called_AE_invocation_identifier;
		public Name calling_AP_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] calling_AE_qualifier;
		public System.Numerics.BigInteger? calling_AP_invocation_identifier;
		public System.Numerics.BigInteger? calling_AE_invocation_identifier;
		public string implementation_information;
		public EXTERNAL[] user_information;

		public static AARQ_apdu Create(Asn1F.AsnReader Reader)
		{
			AARQ_apdu _Result = new AARQ_apdu();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadEnumerationImplicit<protocol_versionEnum>(Reader, 0, this.protocol_version, out this.protocol_version);
			this.application_context_name = ReadObjectIdExplicit(Reader, 1);
			TryReadConstructExplicit<Name>(Reader, 2, this.called_AP_title, out this.called_AP_title);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.called_AE_qualifier, out this.called_AE_qualifier);
			if (!(this.called_AE_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.called_AE_qualifier, _DefinedValues.called_AE_qualifierSize)))
					throw new Asn1F.AsnContentException("called_AE_qualifier out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 4, this.called_AP_invocation_identifier, out this.called_AP_invocation_identifier);
			TryReadIntegerExplicit(Reader, 5, this.called_AE_invocation_identifier, out this.called_AE_invocation_identifier);
			TryReadConstructExplicit<Name>(Reader, 6, this.calling_AP_title, out this.calling_AP_title);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 7, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.calling_AE_qualifier, out this.calling_AE_qualifier);
			if (!(this.calling_AE_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.calling_AE_qualifier, _DefinedValues.calling_AE_qualifierSize)))
					throw new Asn1F.AsnContentException("calling_AE_qualifier out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 8, this.calling_AP_invocation_identifier, out this.calling_AP_invocation_identifier);
			TryReadIntegerExplicit(Reader, 9, this.calling_AE_invocation_identifier, out this.calling_AE_invocation_identifier);
			TryReadStringImplicit(Reader, 29, Asn1F.UniversalTagNumber.GraphicString, this.implementation_information, out this.implementation_information);
			this.user_information = ReadArrayImplicit<EXTERNAL>(Reader, 30, (Asn1F.AsnReader _Reader1, out EXTERNAL _Item1) => EXTERNAL.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.user_information, _DefinedValues.user_informationSize)))
				throw new Asn1F.AsnContentException("user_information out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AARQ_apdu _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new AARQ_apdu();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (this.protocol_version.HasValue && !this.protocol_version.Value.Equals(AARQ_apdu.protocol_versionEnum.version1))
					WriteBitStringImplicit(Writer, 0, this.protocol_version.Value);
				WriteObjectIdExplicit(Writer, 1, this.application_context_name);
				if (!(this.called_AP_title is null))
					WriteConstructExplicit(Writer, 2, this.called_AP_title);
				if (!(this.called_AE_qualifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.called_AE_qualifier, _DefinedValues.called_AE_qualifierSize)))
						throw new Asn1F.AsnContentException("called_AE_qualifier out of bounds.");
				}
				if (!(this.called_AE_qualifier is null))
					WriteSetOfExplicit(Writer, 3, this.called_AE_qualifier, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (this.called_AP_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 4, this.called_AP_invocation_identifier.Value);
				if (this.called_AE_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 5, this.called_AE_invocation_identifier.Value);
				if (!(this.calling_AP_title is null))
					WriteConstructExplicit(Writer, 6, this.calling_AP_title);
				if (!(this.calling_AE_qualifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.calling_AE_qualifier, _DefinedValues.calling_AE_qualifierSize)))
						throw new Asn1F.AsnContentException("calling_AE_qualifier out of bounds.");
				}
				if (!(this.calling_AE_qualifier is null))
					WriteSetOfExplicit(Writer, 7, this.calling_AE_qualifier, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (this.calling_AP_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 8, this.calling_AP_invocation_identifier.Value);
				if (this.calling_AE_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 9, this.calling_AE_invocation_identifier.Value);
				if (!(this.implementation_information is null))
					WriteStringImplicit(Writer, 29, this.implementation_information, Asn1F.UniversalTagNumber.GraphicString);
				if (!(Asn1.Construct.CheckSize(this.user_information, _DefinedValues.user_informationSize)))
					throw new Asn1F.AsnContentException("user_information out of bounds.");
				WriteArrayImplicit(Writer, 30, this.user_information, (Asn1F.AsnWriter _Writer1, EXTERNAL _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AARQ_apdu _Typed)) return false;
			if (this.GetType() == typeof(AARQ_apdu) && Object.GetType() != typeof(AARQ_apdu)) return Object.Equals(this);
			if (!AreEqual(this.protocol_version, _Typed.protocol_version)) return false;
			if (!AreEqual(this.application_context_name, _Typed.application_context_name)) return false;
			if (!AreEqual(this.called_AP_title, _Typed.called_AP_title)) return false;
			if (!AreEqual(this.called_AE_qualifier, _Typed.called_AE_qualifier)) return false;
			if (!AreEqual(this.called_AP_invocation_identifier, _Typed.called_AP_invocation_identifier)) return false;
			if (!AreEqual(this.called_AE_invocation_identifier, _Typed.called_AE_invocation_identifier)) return false;
			if (!AreEqual(this.calling_AP_title, _Typed.calling_AP_title)) return false;
			if (!AreEqual(this.calling_AE_qualifier, _Typed.calling_AE_qualifier)) return false;
			if (!AreEqual(this.calling_AP_invocation_identifier, _Typed.calling_AP_invocation_identifier)) return false;
			if (!AreEqual(this.calling_AE_invocation_identifier, _Typed.calling_AE_invocation_identifier)) return false;
			if (!AreEqual(this.implementation_information, _Typed.implementation_information)) return false;
			if (!AreEqual(this.user_information, _Typed.user_information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocol_version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.application_context_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.called_AP_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.called_AE_qualifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.called_AP_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.called_AE_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.calling_AP_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.calling_AE_qualifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.calling_AP_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.calling_AE_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.implementation_information);
			_Result ^= _Result << 5 ^ CalcHashCode(this.user_information);
			return _Result;
		}
	}

	public partial class OsiBindResult : Asn1.Construct
	{
		public partial class mode_selectorSet : Asn1.Construct
		{
			public System.Numerics.BigInteger mode_value;

			public static mode_selectorSet Create(Asn1F.AsnReader Reader)
			{
				mode_selectorSet _Result = new mode_selectorSet();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader0)
			{
				this.Read(Reader0, null);
			}

			public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
			{
				Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
				this.mode_value = ReadIntegerImplicit(Reader, 0);
				if (!(Asn1.Construct.CheckInSet(this.mode_value, _DefinedValues.mode_valueInSet2)))
					throw new Asn1F.AsnContentException("mode_value out of bounds.");

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 128:
						return 0;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out mode_selectorSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new mode_selectorSet();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				this.Write(Writer, null);
			}

			public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
			{
				Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
				if (!(Asn1.Construct.CheckInSet(this.mode_value, _DefinedValues.mode_valueInSet2)))
					throw new Asn1F.AsnContentException("mode_value out of bounds.");
				WriteIntegerImplicit(Writer, 0, this.mode_value);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is mode_selectorSet _Typed)) return false;
				if (this.GetType() == typeof(mode_selectorSet) && Object.GetType() != typeof(mode_selectorSet)) return Object.Equals(this);
				if (!AreEqual(this.mode_value, _Typed.mode_value)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.mode_value);
				return _Result;
			}
		}

		public partial class normal_mode_parametersSeq : Asn1.Construct
		{
			[System.Flags]
			public enum protocol_versionEnum
			{
				version_1 = 1
			}

			public partial class presentation_context_definition_result_listSeq : Asn1.Construct
			{
				public Result result;
				public Asn1.ObjectId transfer_syntax_name;

				public static presentation_context_definition_result_listSeq Create(Asn1F.AsnReader Reader)
				{
					presentation_context_definition_result_listSeq _Result = new presentation_context_definition_result_listSeq();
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
					this.result = ReadEnumerationImplicit<Result>(Reader, 0);
					if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet)))
						throw new Asn1F.AsnContentException("result out of bounds.");
					this.transfer_syntax_name = ReadObjectIdImplicit(Reader, 1);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_context_definition_result_listSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new presentation_context_definition_result_listSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet)))
							throw new Asn1F.AsnContentException("result out of bounds.");
						WriteIntegerImplicit(Writer, 0, (long)this.result);
						WriteObjectIdImplicit(Writer, 1, this.transfer_syntax_name);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is presentation_context_definition_result_listSeq _Typed)) return false;
					if (this.GetType() == typeof(presentation_context_definition_result_listSeq) && Object.GetType() != typeof(presentation_context_definition_result_listSeq)) return Object.Equals(this);
					if (!AreEqual(this.result, _Typed.result)) return false;
					if (!AreEqual(this.transfer_syntax_name, _Typed.transfer_syntax_name)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name);
					return _Result;
				}
			}

			public partial class user_dataChoice : Asn1.Construct
			{
				public partial class fully_encoded_dataSeq : Asn1.Construct
				{
					public partial class presentation_data_valuesChoice : Asn1.Construct
					{
						public enum _Options
						{
							single_ASN1_type
						}

						public _Options _choice;
						public object single_ASN1_type;

						public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
						{
							presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return _Result;
						}

						public override void Read(Asn1F.AsnReader Reader)
						{
							Asn1F.Asn1Tag Tag = Reader.PeekTag();

							switch (ToInt32(Tag))
							{
								case 160: // CONTEXT SPECIFIC [0], constructed
									this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
									this._choice = _Options.single_ASN1_type;
									break;

								default:
									throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
							}
						}

						public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
						{
							if (!Reader.HasData)
							{
								_Result = null;
								return false;
							}

							switch (ToInt32(Reader.PeekTag()))
							{
								case 160:
									break;

								default:
									_Result = null;
									return false;
							}

							_Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return true;
						}

						public override void Write(Asn1F.AsnWriter Writer)
						{
							switch (this._choice)
							{
								case _Options.single_ASN1_type:
									if (!(this.single_ASN1_type is null))
										WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
									break;

								default:
									throw new Asn1F.AsnContentException("No option selected.");
							}
						}

						public override bool Equals(object Object)
						{
							if (!(Object is presentation_data_valuesChoice _Typed)) return false;
							if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
							if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
							return true;
						}

						public override int GetHashCode()
						{
							int _Result = 0;
							_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
							return _Result;
						}
					}

					public Asn1.ObjectId transfer_syntax_name;
					public System.Numerics.BigInteger presentation_context_identifier;
					public presentation_data_valuesChoice presentation_data_values;

					public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
					{
						fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
						TryReadObjectId(Reader, this.transfer_syntax_name, out this.transfer_syntax_name);
						this.presentation_context_identifier = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
							throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
						this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new fully_encoded_dataSeq();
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
							if (!(this.transfer_syntax_name is null))
								WriteObjectId(Writer, this.transfer_syntax_name);
							if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
								throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
							WriteInteger(Writer, this.presentation_context_identifier);
							this.presentation_data_values.Write(Writer);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is fully_encoded_dataSeq _Typed)) return false;
						if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
						if (!AreEqual(this.transfer_syntax_name, _Typed.transfer_syntax_name)) return false;
						if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
						if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
						return _Result;
					}
				}

				public enum _Options
				{
					fully_encoded_data
				}

				public _Options _choice;
				public fully_encoded_dataSeq[] fully_encoded_data;

				public static user_dataChoice Create(Asn1F.AsnReader Reader)
				{
					user_dataChoice _Result = new user_dataChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 97: // APPLICATION [1], constructed
							this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize2)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							this._choice = _Options.fully_encoded_data;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out user_dataChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 97:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new user_dataChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.fully_encoded_data:
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize2)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							if (!(this.fully_encoded_data is null))
								WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is user_dataChoice _Typed)) return false;
					if (this.GetType() == typeof(user_dataChoice) && Object.GetType() != typeof(user_dataChoice)) return Object.Equals(this);
					if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
					return _Result;
				}
			}

			public protocol_versionEnum? protocol_version = OsiBindResult.normal_mode_parametersSeq.protocol_versionEnum.version_1;
			public byte[] responding_presentation_selector;
			public presentation_context_definition_result_listSeq[] presentation_context_definition_result_list;
			public user_dataChoice user_data;

			public static normal_mode_parametersSeq Create(Asn1F.AsnReader Reader)
			{
				normal_mode_parametersSeq _Result = new normal_mode_parametersSeq();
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
				TryReadEnumerationImplicit<protocol_versionEnum>(Reader, 0, this.protocol_version, out this.protocol_version);
				TryReadOctetStringImplicit(Reader, 3, this.responding_presentation_selector, out this.responding_presentation_selector);
				if (!(this.responding_presentation_selector is null))
				{
					if (!(Asn1.Construct.CheckSize(this.responding_presentation_selector, _DefinedValues.responding_presentation_selectorSize)))
						throw new Asn1F.AsnContentException("responding_presentation_selector out of bounds.");
				}
				this.presentation_context_definition_result_list = ReadArrayImplicit<presentation_context_definition_result_listSeq>(Reader, 5, (Asn1F.AsnReader _Reader1, out presentation_context_definition_result_listSeq _Item1) => presentation_context_definition_result_listSeq.TryCreate(_Reader1, out _Item1));
				if (!(Asn1.Construct.CheckSize(this.presentation_context_definition_result_list, _DefinedValues.presentation_context_definition_result_listSize)))
					throw new Asn1F.AsnContentException("presentation_context_definition_result_list out of bounds.");
				this.user_data = user_dataChoice.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out normal_mode_parametersSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new normal_mode_parametersSeq();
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
					if (this.protocol_version.HasValue && !this.protocol_version.Value.Equals(OsiBindResult.normal_mode_parametersSeq.protocol_versionEnum.version_1))
						WriteBitStringImplicit(Writer, 0, this.protocol_version.Value);
					if (!(this.responding_presentation_selector is null))
					{
						if (!(Asn1.Construct.CheckSize(this.responding_presentation_selector, _DefinedValues.responding_presentation_selectorSize)))
							throw new Asn1F.AsnContentException("responding_presentation_selector out of bounds.");
					}
					if (!(this.responding_presentation_selector is null))
						WriteOctetStringImplicit(Writer, 3, this.responding_presentation_selector);
					if (!(Asn1.Construct.CheckSize(this.presentation_context_definition_result_list, _DefinedValues.presentation_context_definition_result_listSize)))
						throw new Asn1F.AsnContentException("presentation_context_definition_result_list out of bounds.");
					WriteArrayImplicit(Writer, 5, this.presentation_context_definition_result_list, (Asn1F.AsnWriter _Writer1, presentation_context_definition_result_listSeq _Item1) => _Item1.Write(_Writer1));
					this.user_data.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is normal_mode_parametersSeq _Typed)) return false;
				if (this.GetType() == typeof(normal_mode_parametersSeq) && Object.GetType() != typeof(normal_mode_parametersSeq)) return Object.Equals(this);
				if (!AreEqual(this.protocol_version, _Typed.protocol_version)) return false;
				if (!AreEqual(this.responding_presentation_selector, _Typed.responding_presentation_selector)) return false;
				if (!AreEqual(this.presentation_context_definition_result_list, _Typed.presentation_context_definition_result_list)) return false;
				if (!AreEqual(this.user_data, _Typed.user_data)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.protocol_version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.responding_presentation_selector);
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_definition_result_list);
				_Result ^= _Result << 5 ^ CalcHashCode(this.user_data);
				return _Result;
			}
		}

		public mode_selectorSet mode_selector;
		public normal_mode_parametersSeq normal_mode_parameters;

		public static OsiBindResult Create(Asn1F.AsnReader Reader)
		{
			OsiBindResult _Result = new OsiBindResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			this.mode_selector = ReadConstructImplicit<mode_selectorSet>(Reader, 0);
			this.normal_mode_parameters = ReadConstructImplicit<normal_mode_parametersSeq>(Reader, 2);

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 162:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiBindResult _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new OsiBindResult();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			WriteConstructImplicit(Writer, 0, this.mode_selector);
			WriteConstructImplicit(Writer, 2, this.normal_mode_parameters);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiBindResult _Typed)) return false;
			if (this.GetType() == typeof(OsiBindResult) && Object.GetType() != typeof(OsiBindResult)) return Object.Equals(this);
			if (!AreEqual(this.mode_selector, _Typed.mode_selector)) return false;
			if (!AreEqual(this.normal_mode_parameters, _Typed.normal_mode_parameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mode_selector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.normal_mode_parameters);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Result : long
	{
		acceptance = 0,
		user_rejection = 1,
		provider_rejection = 2
	}

	public partial class AARE_apdu : Asn1.Construct
	{
		[System.Flags]
		public enum protocol_versionEnum
		{
			version1 = 1
		}

		public protocol_versionEnum? protocol_version = AARE_apdu.protocol_versionEnum.version1;
		public Asn1.ObjectId application_context_name;
		public Associate_result result;
		public Associate_source_diagnostic result_source_diagnostic;
		public Name responding_AP_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] responding_AE_qualifier;
		public System.Numerics.BigInteger? responding_AP_invocation_identifier;
		public System.Numerics.BigInteger? responding_AE_invocation_identifier;
		public string implementation_information;
		public EXTERNAL[] user_information;

		public static AARE_apdu Create(Asn1F.AsnReader Reader)
		{
			AARE_apdu _Result = new AARE_apdu();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadEnumerationImplicit<protocol_versionEnum>(Reader, 0, this.protocol_version, out this.protocol_version);
			this.application_context_name = ReadObjectIdExplicit(Reader, 1);
			this.result = ReadEnumerationExplicit<Associate_result>(Reader, 2);
			if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet2)))
				throw new Asn1F.AsnContentException("result out of bounds.");
			if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet3)))
				throw new Asn1F.AsnContentException("result out of bounds.");
			this.result_source_diagnostic = ReadConstructExplicit<Associate_source_diagnostic>(Reader, 3);
			TryReadConstructExplicit<Name>(Reader, 4, this.responding_AP_title, out this.responding_AP_title);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 5, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.responding_AE_qualifier, out this.responding_AE_qualifier);
			if (!(this.responding_AE_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.responding_AE_qualifier, _DefinedValues.responding_AE_qualifierSize)))
					throw new Asn1F.AsnContentException("responding_AE_qualifier out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 6, this.responding_AP_invocation_identifier, out this.responding_AP_invocation_identifier);
			TryReadIntegerExplicit(Reader, 7, this.responding_AE_invocation_identifier, out this.responding_AE_invocation_identifier);
			TryReadStringImplicit(Reader, 29, Asn1F.UniversalTagNumber.GraphicString, this.implementation_information, out this.implementation_information);
			this.user_information = ReadArrayImplicit<EXTERNAL>(Reader, 30, (Asn1F.AsnReader _Reader1, out EXTERNAL _Item1) => EXTERNAL.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.user_information, _DefinedValues.user_informationSize2)))
				throw new Asn1F.AsnContentException("user_information out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AARE_apdu _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1)))
			{
				_Result = null;
				return false;
			}

			_Result = new AARE_apdu();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (this.protocol_version.HasValue && !this.protocol_version.Value.Equals(AARE_apdu.protocol_versionEnum.version1))
					WriteBitStringImplicit(Writer, 0, this.protocol_version.Value);
				WriteObjectIdExplicit(Writer, 1, this.application_context_name);
				if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet2)))
					throw new Asn1F.AsnContentException("result out of bounds.");
				if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet3)))
					throw new Asn1F.AsnContentException("result out of bounds.");
				WriteIntegerExplicit(Writer, 2, (long)this.result);
				WriteConstructExplicit(Writer, 3, this.result_source_diagnostic);
				if (!(this.responding_AP_title is null))
					WriteConstructExplicit(Writer, 4, this.responding_AP_title);
				if (!(this.responding_AE_qualifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.responding_AE_qualifier, _DefinedValues.responding_AE_qualifierSize)))
						throw new Asn1F.AsnContentException("responding_AE_qualifier out of bounds.");
				}
				if (!(this.responding_AE_qualifier is null))
					WriteSetOfExplicit(Writer, 5, this.responding_AE_qualifier, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (this.responding_AP_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 6, this.responding_AP_invocation_identifier.Value);
				if (this.responding_AE_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 7, this.responding_AE_invocation_identifier.Value);
				if (!(this.implementation_information is null))
					WriteStringImplicit(Writer, 29, this.implementation_information, Asn1F.UniversalTagNumber.GraphicString);
				if (!(Asn1.Construct.CheckSize(this.user_information, _DefinedValues.user_informationSize2)))
					throw new Asn1F.AsnContentException("user_information out of bounds.");
				WriteArrayImplicit(Writer, 30, this.user_information, (Asn1F.AsnWriter _Writer1, EXTERNAL _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AARE_apdu _Typed)) return false;
			if (this.GetType() == typeof(AARE_apdu) && Object.GetType() != typeof(AARE_apdu)) return Object.Equals(this);
			if (!AreEqual(this.protocol_version, _Typed.protocol_version)) return false;
			if (!AreEqual(this.application_context_name, _Typed.application_context_name)) return false;
			if (!AreEqual(this.result, _Typed.result)) return false;
			if (!AreEqual(this.result_source_diagnostic, _Typed.result_source_diagnostic)) return false;
			if (!AreEqual(this.responding_AP_title, _Typed.responding_AP_title)) return false;
			if (!AreEqual(this.responding_AE_qualifier, _Typed.responding_AE_qualifier)) return false;
			if (!AreEqual(this.responding_AP_invocation_identifier, _Typed.responding_AP_invocation_identifier)) return false;
			if (!AreEqual(this.responding_AE_invocation_identifier, _Typed.responding_AE_invocation_identifier)) return false;
			if (!AreEqual(this.implementation_information, _Typed.implementation_information)) return false;
			if (!AreEqual(this.user_information, _Typed.user_information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocol_version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.application_context_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.result);
			_Result ^= _Result << 5 ^ CalcHashCode(this.result_source_diagnostic);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AP_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AE_qualifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AP_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AE_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.implementation_information);
			_Result ^= _Result << 5 ^ CalcHashCode(this.user_information);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Associate_result : long
	{
		accepted = 0,
		rejected_permanent = 1,
		rejected_transient = 2
	}

	public partial class Associate_source_diagnostic : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum acse_service_userEnum : long
		{
			@null = 0,
			no_reason_given = 1,
			application_context_name_not_supported = 2,
			calling_AP_title_not_recognized = 3,
			calling_AP_invocation_identifier_not_recognized = 4,
			calling_AE_qualifier_not_recognized = 5,
			calling_AE_invocation_identifier_not_recognized = 6,
			called_AP_title_not_recognized = 7,
			called_AP_invocation_identifier_not_recognized = 8,
			called_AE_qualifier_not_recognized = 9,
			called_AE_invocation_identifier_not_recognized = 10
		}

		[Asn1.Extensible]
		public enum acse_service_providerEnum : long
		{
			@null = 0,
			no_reason_given = 1,
			no_common_acse_version = 2
		}

		public enum _Options
		{
			acse_service_user,
			acse_service_provider
		}

		public _Options _choice;
		public acse_service_userEnum? acse_service_user;
		public acse_service_providerEnum? acse_service_provider;

		public static Associate_source_diagnostic Create(Asn1F.AsnReader Reader)
		{
			Associate_source_diagnostic _Result = new Associate_source_diagnostic();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 161: // CONTEXT SPECIFIC [1], constructed
					this.acse_service_user = ReadEnumerationExplicit<acse_service_userEnum>(Reader, 1);
					if (!(Asn1.Construct.CheckInSet(this.acse_service_user, _DefinedValues.acse_service_userInSet)))
						throw new Asn1F.AsnContentException("acse_service_user out of bounds.");
					this._choice = _Options.acse_service_user;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.acse_service_provider = ReadEnumerationExplicit<acse_service_providerEnum>(Reader, 2);
					if (!(Asn1.Construct.CheckInSet(this.acse_service_provider, _DefinedValues.acse_service_providerInSet)))
						throw new Asn1F.AsnContentException("acse_service_provider out of bounds.");
					this._choice = _Options.acse_service_provider;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Associate_source_diagnostic _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Associate_source_diagnostic();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.acse_service_user:
					if (!(Asn1.Construct.CheckInSet(this.acse_service_user, _DefinedValues.acse_service_userInSet)))
						throw new Asn1F.AsnContentException("acse_service_user out of bounds.");
					if (this.acse_service_user.HasValue)
						WriteIntegerExplicit(Writer, 1, (long)this.acse_service_user.Value);
					break;

				case _Options.acse_service_provider:
					if (!(Asn1.Construct.CheckInSet(this.acse_service_provider, _DefinedValues.acse_service_providerInSet)))
						throw new Asn1F.AsnContentException("acse_service_provider out of bounds.");
					if (this.acse_service_provider.HasValue)
						WriteIntegerExplicit(Writer, 2, (long)this.acse_service_provider.Value);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Associate_source_diagnostic _Typed)) return false;
			if (this.GetType() == typeof(Associate_source_diagnostic) && Object.GetType() != typeof(Associate_source_diagnostic)) return Object.Equals(this);
			if (!AreEqual(this.acse_service_user, _Typed.acse_service_user)) return false;
			if (!AreEqual(this.acse_service_provider, _Typed.acse_service_provider)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.acse_service_user);
			_Result ^= _Result << 5 ^ CalcHashCode(this.acse_service_provider);
			return _Result;
		}
	}

	public partial class OsiBindError : Asn1.Construct
	{
		public partial class normal_mode_parametersSeq : Asn1.Construct
		{
			[System.Flags]
			public enum protocol_versionEnum
			{
				version_1 = 1
			}

			public partial class user_dataChoice : Asn1.Construct
			{
				public partial class fully_encoded_dataSeq : Asn1.Construct
				{
					public partial class presentation_data_valuesChoice : Asn1.Construct
					{
						public enum _Options
						{
							single_ASN1_type
						}

						public _Options _choice;
						public object single_ASN1_type;

						public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
						{
							presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return _Result;
						}

						public override void Read(Asn1F.AsnReader Reader)
						{
							Asn1F.Asn1Tag Tag = Reader.PeekTag();

							switch (ToInt32(Tag))
							{
								case 160: // CONTEXT SPECIFIC [0], constructed
									this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
									this._choice = _Options.single_ASN1_type;
									break;

								default:
									throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
							}
						}

						public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
						{
							if (!Reader.HasData)
							{
								_Result = null;
								return false;
							}

							switch (ToInt32(Reader.PeekTag()))
							{
								case 160:
									break;

								default:
									_Result = null;
									return false;
							}

							_Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return true;
						}

						public override void Write(Asn1F.AsnWriter Writer)
						{
							switch (this._choice)
							{
								case _Options.single_ASN1_type:
									if (!(this.single_ASN1_type is null))
										WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
									break;

								default:
									throw new Asn1F.AsnContentException("No option selected.");
							}
						}

						public override bool Equals(object Object)
						{
							if (!(Object is presentation_data_valuesChoice _Typed)) return false;
							if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
							if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
							return true;
						}

						public override int GetHashCode()
						{
							int _Result = 0;
							_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
							return _Result;
						}
					}

					public Asn1.ObjectId transfer_syntax_name;
					public System.Numerics.BigInteger presentation_context_identifier;
					public presentation_data_valuesChoice presentation_data_values;

					public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
					{
						fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
						TryReadObjectId(Reader, this.transfer_syntax_name, out this.transfer_syntax_name);
						this.presentation_context_identifier = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
							throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
						this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new fully_encoded_dataSeq();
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
							if (!(this.transfer_syntax_name is null))
								WriteObjectId(Writer, this.transfer_syntax_name);
							if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
								throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
							WriteInteger(Writer, this.presentation_context_identifier);
							this.presentation_data_values.Write(Writer);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is fully_encoded_dataSeq _Typed)) return false;
						if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
						if (!AreEqual(this.transfer_syntax_name, _Typed.transfer_syntax_name)) return false;
						if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
						if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
						return _Result;
					}
				}

				public enum _Options
				{
					fully_encoded_data
				}

				public _Options _choice;
				public fully_encoded_dataSeq[] fully_encoded_data;

				public static user_dataChoice Create(Asn1F.AsnReader Reader)
				{
					user_dataChoice _Result = new user_dataChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 97: // APPLICATION [1], constructed
							this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize3)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							this._choice = _Options.fully_encoded_data;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out user_dataChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 97:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new user_dataChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.fully_encoded_data:
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize3)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							if (!(this.fully_encoded_data is null))
								WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is user_dataChoice _Typed)) return false;
					if (this.GetType() == typeof(user_dataChoice) && Object.GetType() != typeof(user_dataChoice)) return Object.Equals(this);
					if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
					return _Result;
				}
			}

			public protocol_versionEnum? protocol_version = OsiBindError.normal_mode_parametersSeq.protocol_versionEnum.version_1;
			public byte[] responding_presentation_selector;
			public Result_listSeq[] presentation_context_definition_result_list;
			public Provider_reason? provider_reason;
			public user_dataChoice user_data;

			public static normal_mode_parametersSeq Create(Asn1F.AsnReader Reader)
			{
				normal_mode_parametersSeq _Result = new normal_mode_parametersSeq();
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
				TryReadEnumerationImplicit<protocol_versionEnum>(Reader, 0, this.protocol_version, out this.protocol_version);
				TryReadOctetStringImplicit(Reader, 3, this.responding_presentation_selector, out this.responding_presentation_selector);
				if (!(this.responding_presentation_selector is null))
				{
					if (!(Asn1.Construct.CheckSize(this.responding_presentation_selector, _DefinedValues.responding_presentation_selectorSize)))
						throw new Asn1F.AsnContentException("responding_presentation_selector out of bounds.");
				}
				TryReadArrayImplicit<Result_listSeq>(Reader, 5, (Asn1F.AsnReader _Reader1, out Result_listSeq _Item1) => Result_listSeq.TryCreate(_Reader1, out _Item1), this.presentation_context_definition_result_list, out this.presentation_context_definition_result_list);
				if (!(this.presentation_context_definition_result_list is null))
				{
					if (!(Asn1.Construct.CheckSize(this.presentation_context_definition_result_list, _DefinedValues.presentation_context_definition_result_listSize2)))
						throw new Asn1F.AsnContentException("presentation_context_definition_result_list out of bounds.");
				}
				TryReadEnumerationImplicit<Provider_reason>(Reader, 10, this.provider_reason, out this.provider_reason);
				user_dataChoice.TryCreate(Reader, out this.user_data);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out normal_mode_parametersSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new normal_mode_parametersSeq();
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
					if (this.protocol_version.HasValue && !this.protocol_version.Value.Equals(OsiBindError.normal_mode_parametersSeq.protocol_versionEnum.version_1))
						WriteBitStringImplicit(Writer, 0, this.protocol_version.Value);
					if (!(this.responding_presentation_selector is null))
					{
						if (!(Asn1.Construct.CheckSize(this.responding_presentation_selector, _DefinedValues.responding_presentation_selectorSize)))
							throw new Asn1F.AsnContentException("responding_presentation_selector out of bounds.");
					}
					if (!(this.responding_presentation_selector is null))
						WriteOctetStringImplicit(Writer, 3, this.responding_presentation_selector);
					if (!(this.presentation_context_definition_result_list is null))
					{
						if (!(Asn1.Construct.CheckSize(this.presentation_context_definition_result_list, _DefinedValues.presentation_context_definition_result_listSize2)))
							throw new Asn1F.AsnContentException("presentation_context_definition_result_list out of bounds.");
					}
					if (!(this.presentation_context_definition_result_list is null))
						WriteArrayImplicit(Writer, 5, this.presentation_context_definition_result_list, (Asn1F.AsnWriter _Writer1, Result_listSeq _Item1) => _Item1.Write(_Writer1));
					if (this.provider_reason.HasValue)
						WriteIntegerImplicit(Writer, 10, (long)this.provider_reason.Value);
					if (!(this.user_data is null))
						this.user_data.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is normal_mode_parametersSeq _Typed)) return false;
				if (this.GetType() == typeof(normal_mode_parametersSeq) && Object.GetType() != typeof(normal_mode_parametersSeq)) return Object.Equals(this);
				if (!AreEqual(this.protocol_version, _Typed.protocol_version)) return false;
				if (!AreEqual(this.responding_presentation_selector, _Typed.responding_presentation_selector)) return false;
				if (!AreEqual(this.presentation_context_definition_result_list, _Typed.presentation_context_definition_result_list)) return false;
				if (!AreEqual(this.provider_reason, _Typed.provider_reason)) return false;
				if (!AreEqual(this.user_data, _Typed.user_data)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.protocol_version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.responding_presentation_selector);
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_definition_result_list);
				_Result ^= _Result << 5 ^ CalcHashCode(this.provider_reason);
				_Result ^= _Result << 5 ^ CalcHashCode(this.user_data);
				return _Result;
			}
		}

		public enum _Options
		{
			normal_mode_parameters
		}

		public _Options _choice;
		public normal_mode_parametersSeq normal_mode_parameters;

		public static OsiBindError Create(Asn1F.AsnReader Reader)
		{
			OsiBindError _Result = new OsiBindError();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.normal_mode_parameters = normal_mode_parametersSeq.Create(Reader);
					this._choice = _Options.normal_mode_parameters;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiBindError _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OsiBindError();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.normal_mode_parameters:
					if (!(this.normal_mode_parameters is null))
						this.normal_mode_parameters.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiBindError _Typed)) return false;
			if (this.GetType() == typeof(OsiBindError) && Object.GetType() != typeof(OsiBindError)) return Object.Equals(this);
			if (!AreEqual(this.normal_mode_parameters, _Typed.normal_mode_parameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.normal_mode_parameters);
			return _Result;
		}
	}

	public partial class Result_listSeq : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum provider_reasonEnum : long
		{
			reason_not_specified = 0,
			abstract_syntax_not_supported = 1,
			proposed_transfer_syntaxes_not_supported = 2
		}

		public Result result;
		public Asn1.ObjectId transfer_syntax_name;
		public provider_reasonEnum? provider_reason;

		public static Result_listSeq Create(Asn1F.AsnReader Reader)
		{
			Result_listSeq _Result = new Result_listSeq();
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
			this.result = ReadEnumerationImplicit<Result>(Reader, 0);
			TryReadObjectIdImplicit(Reader, 1, this.transfer_syntax_name, out this.transfer_syntax_name);
			TryReadEnumerationImplicit<provider_reasonEnum>(Reader, 2, this.provider_reason, out this.provider_reason);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Result_listSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Result_listSeq();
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
				WriteIntegerImplicit(Writer, 0, (long)this.result);
				if (!(this.transfer_syntax_name is null))
					WriteObjectIdImplicit(Writer, 1, this.transfer_syntax_name);
				if (this.provider_reason.HasValue)
					WriteIntegerImplicit(Writer, 2, (long)this.provider_reason.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Result_listSeq _Typed)) return false;
			if (this.GetType() == typeof(Result_listSeq) && Object.GetType() != typeof(Result_listSeq)) return Object.Equals(this);
			if (!AreEqual(this.result, _Typed.result)) return false;
			if (!AreEqual(this.transfer_syntax_name, _Typed.transfer_syntax_name)) return false;
			if (!AreEqual(this.provider_reason, _Typed.provider_reason)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.result);
			_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.provider_reason);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Provider_reason : long
	{
		reason_not_specified = 0,
		temporary_congestion = 1,
		local_limit_exceeded = 2,
		called_presentation_address_unknown = 3,
		protocol_version_not_supported = 4,
		default_context_not_supported = 5,
		user_data_not_readable = 6,
		no_PSAP_available = 7
	}

	public partial class AAREerr_apdu : Asn1.Construct
	{
		[System.Flags]
		public enum protocol_versionEnum
		{
			version1 = 1
		}

		public protocol_versionEnum? protocol_version = AAREerr_apdu.protocol_versionEnum.version1;
		public Asn1.ObjectId application_context_name;
		public Associate_result result;
		public Associate_source_diagnostic result_source_diagnostic;
		public Name responding_AP_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] responding_AE_qualifier;
		public System.Numerics.BigInteger? responding_AP_invocation_identifier;
		public System.Numerics.BigInteger? responding_AE_invocation_identifier;
		public string implementation_information;
		public EXTERNAL[] user_information;

		public static AAREerr_apdu Create(Asn1F.AsnReader Reader)
		{
			AAREerr_apdu _Result = new AAREerr_apdu();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadEnumerationImplicit<protocol_versionEnum>(Reader, 0, this.protocol_version, out this.protocol_version);
			this.application_context_name = ReadObjectIdExplicit(Reader, 1);
			this.result = ReadEnumerationExplicit<Associate_result>(Reader, 2);
			if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet4)))
				throw new Asn1F.AsnContentException("result out of bounds.");
			if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet3)))
				throw new Asn1F.AsnContentException("result out of bounds.");
			this.result_source_diagnostic = ReadConstructExplicit<Associate_source_diagnostic>(Reader, 3);
			TryReadConstructExplicit<Name>(Reader, 4, this.responding_AP_title, out this.responding_AP_title);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 5, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.responding_AE_qualifier, out this.responding_AE_qualifier);
			if (!(this.responding_AE_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.responding_AE_qualifier, _DefinedValues.responding_AE_qualifierSize)))
					throw new Asn1F.AsnContentException("responding_AE_qualifier out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 6, this.responding_AP_invocation_identifier, out this.responding_AP_invocation_identifier);
			TryReadIntegerExplicit(Reader, 7, this.responding_AE_invocation_identifier, out this.responding_AE_invocation_identifier);
			TryReadStringImplicit(Reader, 29, Asn1F.UniversalTagNumber.GraphicString, this.implementation_information, out this.implementation_information);
			TryReadArrayImplicit<EXTERNAL>(Reader, 30, (Asn1F.AsnReader _Reader1, out EXTERNAL _Item1) => EXTERNAL.TryCreate(_Reader1, out _Item1), this.user_information, out this.user_information);
			if (!(this.user_information is null))
			{
				if (!(Asn1.Construct.CheckSize(this.user_information, _DefinedValues.user_informationSize3)))
					throw new Asn1F.AsnContentException("user_information out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AAREerr_apdu _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1)))
			{
				_Result = null;
				return false;
			}

			_Result = new AAREerr_apdu();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (this.protocol_version.HasValue && !this.protocol_version.Value.Equals(AAREerr_apdu.protocol_versionEnum.version1))
					WriteBitStringImplicit(Writer, 0, this.protocol_version.Value);
				WriteObjectIdExplicit(Writer, 1, this.application_context_name);
				if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet4)))
					throw new Asn1F.AsnContentException("result out of bounds.");
				if (!(Asn1.Construct.CheckInSet(this.result, _DefinedValues.resultInSet3)))
					throw new Asn1F.AsnContentException("result out of bounds.");
				WriteIntegerExplicit(Writer, 2, (long)this.result);
				WriteConstructExplicit(Writer, 3, this.result_source_diagnostic);
				if (!(this.responding_AP_title is null))
					WriteConstructExplicit(Writer, 4, this.responding_AP_title);
				if (!(this.responding_AE_qualifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.responding_AE_qualifier, _DefinedValues.responding_AE_qualifierSize)))
						throw new Asn1F.AsnContentException("responding_AE_qualifier out of bounds.");
				}
				if (!(this.responding_AE_qualifier is null))
					WriteSetOfExplicit(Writer, 5, this.responding_AE_qualifier, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (this.responding_AP_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 6, this.responding_AP_invocation_identifier.Value);
				if (this.responding_AE_invocation_identifier.HasValue)
					WriteIntegerExplicit(Writer, 7, this.responding_AE_invocation_identifier.Value);
				if (!(this.implementation_information is null))
					WriteStringImplicit(Writer, 29, this.implementation_information, Asn1F.UniversalTagNumber.GraphicString);
				if (!(this.user_information is null))
				{
					if (!(Asn1.Construct.CheckSize(this.user_information, _DefinedValues.user_informationSize3)))
						throw new Asn1F.AsnContentException("user_information out of bounds.");
				}
				if (!(this.user_information is null))
					WriteArrayImplicit(Writer, 30, this.user_information, (Asn1F.AsnWriter _Writer1, EXTERNAL _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AAREerr_apdu _Typed)) return false;
			if (this.GetType() == typeof(AAREerr_apdu) && Object.GetType() != typeof(AAREerr_apdu)) return Object.Equals(this);
			if (!AreEqual(this.protocol_version, _Typed.protocol_version)) return false;
			if (!AreEqual(this.application_context_name, _Typed.application_context_name)) return false;
			if (!AreEqual(this.result, _Typed.result)) return false;
			if (!AreEqual(this.result_source_diagnostic, _Typed.result_source_diagnostic)) return false;
			if (!AreEqual(this.responding_AP_title, _Typed.responding_AP_title)) return false;
			if (!AreEqual(this.responding_AE_qualifier, _Typed.responding_AE_qualifier)) return false;
			if (!AreEqual(this.responding_AP_invocation_identifier, _Typed.responding_AP_invocation_identifier)) return false;
			if (!AreEqual(this.responding_AE_invocation_identifier, _Typed.responding_AE_invocation_identifier)) return false;
			if (!AreEqual(this.implementation_information, _Typed.implementation_information)) return false;
			if (!AreEqual(this.user_information, _Typed.user_information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocol_version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.application_context_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.result);
			_Result ^= _Result << 5 ^ CalcHashCode(this.result_source_diagnostic);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AP_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AE_qualifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AP_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responding_AE_invocation_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.implementation_information);
			_Result ^= _Result << 5 ^ CalcHashCode(this.user_information);
			return _Result;
		}
	}

	public partial class OsiUnbind : Asn1.Construct
	{
		public partial class fully_encoded_dataSeq : Asn1.Construct
		{
			public partial class presentation_data_valuesChoice : Asn1.Construct
			{
				public enum _Options
				{
					single_ASN1_type
				}

				public _Options _choice;
				public object single_ASN1_type;

				public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
				{
					presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 160: // CONTEXT SPECIFIC [0], constructed
							this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
							this._choice = _Options.single_ASN1_type;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 160:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new presentation_data_valuesChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.single_ASN1_type:
							if (!(this.single_ASN1_type is null))
								WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is presentation_data_valuesChoice _Typed)) return false;
					if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
					if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
					return _Result;
				}
			}

			public System.Numerics.BigInteger presentation_context_identifier;
			public presentation_data_valuesChoice presentation_data_values;

			public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
			{
				fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
				this.presentation_context_identifier = ReadInteger(Reader);
				if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
					throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
				this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new fully_encoded_dataSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
						throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
					WriteInteger(Writer, this.presentation_context_identifier);
					this.presentation_data_values.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is fully_encoded_dataSeq _Typed)) return false;
				if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
				if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
				if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
				return _Result;
			}
		}

		public enum _Options
		{
			fully_encoded_data
		}

		public _Options _choice;
		public fully_encoded_dataSeq[] fully_encoded_data;

		public static OsiUnbind Create(Asn1F.AsnReader Reader)
		{
			OsiUnbind _Result = new OsiUnbind();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 97: // APPLICATION [1], constructed
					this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize4)))
						throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
					this._choice = _Options.fully_encoded_data;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiUnbind _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 97:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OsiUnbind();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.fully_encoded_data:
					if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize4)))
						throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
					if (!(this.fully_encoded_data is null))
						WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiUnbind _Typed)) return false;
			if (this.GetType() == typeof(OsiUnbind) && Object.GetType() != typeof(OsiUnbind)) return Object.Equals(this);
			if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
			return _Result;
		}
	}

	public partial class TheOsiUnbind : Asn1.Construct
	{
		public Release_request_reason? reason;

		public static TheOsiUnbind Create(Asn1F.AsnReader Reader)
		{
			TheOsiUnbind _Result = new TheOsiUnbind();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 2, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadEnumerationImplicit<Release_request_reason>(Reader, 0, this.reason, out this.reason);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TheOsiUnbind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 2)))
			{
				_Result = null;
				return false;
			}

			_Result = new TheOsiUnbind();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 2, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (this.reason.HasValue)
					WriteIntegerImplicit(Writer, 0, (long)this.reason.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TheOsiUnbind _Typed)) return false;
			if (this.GetType() == typeof(TheOsiUnbind) && Object.GetType() != typeof(TheOsiUnbind)) return Object.Equals(this);
			if (!AreEqual(this.reason, _Typed.reason)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.reason);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Release_request_reason : long
	{
		normal = 0
	}

	public partial class OsiUnbindResult : Asn1.Construct
	{
		public partial class fully_encoded_dataSeq : Asn1.Construct
		{
			public partial class presentation_data_valuesChoice : Asn1.Construct
			{
				public enum _Options
				{
					single_ASN1_type
				}

				public _Options _choice;
				public object single_ASN1_type;

				public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
				{
					presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 160: // CONTEXT SPECIFIC [0], constructed
							this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
							this._choice = _Options.single_ASN1_type;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 160:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new presentation_data_valuesChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.single_ASN1_type:
							if (!(this.single_ASN1_type is null))
								WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is presentation_data_valuesChoice _Typed)) return false;
					if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
					if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
					return _Result;
				}
			}

			public System.Numerics.BigInteger presentation_context_identifier;
			public presentation_data_valuesChoice presentation_data_values;

			public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
			{
				fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
				this.presentation_context_identifier = ReadInteger(Reader);
				if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
					throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
				this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new fully_encoded_dataSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
						throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
					WriteInteger(Writer, this.presentation_context_identifier);
					this.presentation_data_values.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is fully_encoded_dataSeq _Typed)) return false;
				if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
				if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
				if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
				return _Result;
			}
		}

		public enum _Options
		{
			fully_encoded_data
		}

		public _Options _choice;
		public fully_encoded_dataSeq[] fully_encoded_data;

		public static OsiUnbindResult Create(Asn1F.AsnReader Reader)
		{
			OsiUnbindResult _Result = new OsiUnbindResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 97: // APPLICATION [1], constructed
					this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize5)))
						throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
					this._choice = _Options.fully_encoded_data;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiUnbindResult _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 97:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OsiUnbindResult();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.fully_encoded_data:
					if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize5)))
						throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
					if (!(this.fully_encoded_data is null))
						WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiUnbindResult _Typed)) return false;
			if (this.GetType() == typeof(OsiUnbindResult) && Object.GetType() != typeof(OsiUnbindResult)) return Object.Equals(this);
			if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
			return _Result;
		}
	}

	public partial class TheOsiUnbindRes : Asn1.Construct
	{
		public Release_response_reason? reason;

		public static TheOsiUnbindRes Create(Asn1F.AsnReader Reader)
		{
			TheOsiUnbindRes _Result = new TheOsiUnbindRes();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 3, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadEnumerationImplicit<Release_response_reason>(Reader, 0, this.reason, out this.reason);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TheOsiUnbindRes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 3)))
			{
				_Result = null;
				return false;
			}

			_Result = new TheOsiUnbindRes();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 3, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (this.reason.HasValue)
					WriteIntegerImplicit(Writer, 0, (long)this.reason.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TheOsiUnbindRes _Typed)) return false;
			if (this.GetType() == typeof(TheOsiUnbindRes) && Object.GetType() != typeof(TheOsiUnbindRes)) return Object.Equals(this);
			if (!AreEqual(this.reason, _Typed.reason)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.reason);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Release_response_reason : long
	{
		normal = 0
	}

	public partial class OsiOperation : Asn1.Construct
	{
		public partial class fully_encoded_dataSeq : Asn1.Construct
		{
			public partial class presentation_data_valuesChoice : Asn1.Construct
			{
				public enum _Options
				{
					single_ASN1_type
				}

				public _Options _choice;
				public object single_ASN1_type;

				public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
				{
					presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 160: // CONTEXT SPECIFIC [0], constructed
							this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
							this._choice = _Options.single_ASN1_type;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 160:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new presentation_data_valuesChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.single_ASN1_type:
							if (!(this.single_ASN1_type is null))
								WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is presentation_data_valuesChoice _Typed)) return false;
					if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
					if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
					return _Result;
				}
			}

			public System.Numerics.BigInteger presentation_context_identifier;
			public presentation_data_valuesChoice presentation_data_values;

			public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
			{
				fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
				this.presentation_context_identifier = ReadInteger(Reader);
				if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
					throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
				this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new fully_encoded_dataSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
						throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
					WriteInteger(Writer, this.presentation_context_identifier);
					this.presentation_data_values.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is fully_encoded_dataSeq _Typed)) return false;
				if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
				if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
				if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
				return _Result;
			}
		}

		public enum _Options
		{
			fully_encoded_data
		}

		public _Options _choice;
		public fully_encoded_dataSeq[] fully_encoded_data;

		public static OsiOperation Create(Asn1F.AsnReader Reader)
		{
			OsiOperation _Result = new OsiOperation();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 97: // APPLICATION [1], constructed
					this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize6)))
						throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
					this._choice = _Options.fully_encoded_data;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiOperation _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 97:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OsiOperation();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.fully_encoded_data:
					if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize6)))
						throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
					if (!(this.fully_encoded_data is null))
						WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiOperation _Typed)) return false;
			if (this.GetType() == typeof(OsiOperation) && Object.GetType() != typeof(OsiOperation)) return Object.Equals(this);
			if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
			return _Result;
		}
	}

	public partial class OsiDirectoryOperation : Asn1.Construct
	{
		public enum _Options
		{
			request,
			result,
			error,
			reject
		}

		public _Options _choice;
		public OsiReq request;
		public OsiRes result;
		public OsiErr error;
		public OsiRej reject;

		public static OsiDirectoryOperation Create(Asn1F.AsnReader Reader)
		{
			OsiDirectoryOperation _Result = new OsiDirectoryOperation();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 161: // CONTEXT SPECIFIC [1], constructed
					this.request = OsiReq.Create(Reader);
					this._choice = _Options.request;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.result = OsiRes.Create(Reader);
					this._choice = _Options.result;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.error = OsiErr.Create(Reader);
					this._choice = _Options.error;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.reject = OsiRej.Create(Reader);
					this._choice = _Options.reject;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiDirectoryOperation _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 161:
				case 162:
				case 163:
				case 164:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OsiDirectoryOperation();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.request:
					if (!(this.request is null))
						this.request.Write(Writer);
					break;

				case _Options.result:
					if (!(this.result is null))
						this.result.Write(Writer);
					break;

				case _Options.error:
					if (!(this.error is null))
						this.error.Write(Writer);
					break;

				case _Options.reject:
					if (!(this.reject is null))
						this.reject.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiDirectoryOperation _Typed)) return false;
			if (this.GetType() == typeof(OsiDirectoryOperation) && Object.GetType() != typeof(OsiDirectoryOperation)) return Object.Equals(this);
			if (!AreEqual(this.request, _Typed.request)) return false;
			if (!AreEqual(this.result, _Typed.result)) return false;
			if (!AreEqual(this.error, _Typed.error)) return false;
			if (!AreEqual(this.reject, _Typed.reject)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.request);
			_Result ^= _Result << 5 ^ CalcHashCode(this.result);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error);
			_Result ^= _Result << 5 ^ CalcHashCode(this.reject);
			return _Result;
		}
	}

	public partial class OsiReq : Asn1.Construct
	{
		public InvokeId invokeId;
		public Waher.Security.PKCS.Certificates.CommonProtocolSpecification.Code opcode;
		public object argument;

		public static OsiReq Create(Asn1F.AsnReader Reader)
		{
			OsiReq _Result = new OsiReq();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 1, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.invokeId = InvokeId.Create(Reader);
			this.opcode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification.Code.Create(Reader);
			this.argument = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiReq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 1)))
			{
				_Result = null;
				return false;
			}

			_Result = new OsiReq();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 1, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.invokeId.Write(Writer);
				this.opcode.Write(Writer);
				WriteAny(Writer, this.argument);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiReq _Typed)) return false;
			if (this.GetType() == typeof(OsiReq) && Object.GetType() != typeof(OsiReq)) return Object.Equals(this);
			if (!AreEqual(this.invokeId, _Typed.invokeId)) return false;
			if (!AreEqual(this.opcode, _Typed.opcode)) return false;
			if (!AreEqual(this.argument, _Typed.argument)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.invokeId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.opcode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
			return _Result;
		}
	}

	public partial class OsiRes : Asn1.Construct
	{
		public partial class resultSeq : Asn1.Construct
		{
			public Waher.Security.PKCS.Certificates.CommonProtocolSpecification.Code opcode;
			public object result;

			public static resultSeq Create(Asn1F.AsnReader Reader)
			{
				resultSeq _Result = new resultSeq();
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
				this.opcode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification.Code.Create(Reader);
				this.result = ReadAny(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out resultSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new resultSeq();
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
					this.opcode.Write(Writer);
					WriteAny(Writer, this.result);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is resultSeq _Typed)) return false;
				if (this.GetType() == typeof(resultSeq) && Object.GetType() != typeof(resultSeq)) return Object.Equals(this);
				if (!AreEqual(this.opcode, _Typed.opcode)) return false;
				if (!AreEqual(this.result, _Typed.result)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.opcode);
				_Result ^= _Result << 5 ^ CalcHashCode(this.result);
				return _Result;
			}
		}

		public InvokeId invokeId;
		public resultSeq result;

		public static OsiRes Create(Asn1F.AsnReader Reader)
		{
			OsiRes _Result = new OsiRes();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 2, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.invokeId = InvokeId.Create(Reader);
			this.result = resultSeq.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiRes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 2)))
			{
				_Result = null;
				return false;
			}

			_Result = new OsiRes();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 2, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.invokeId.Write(Writer);
				this.result.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiRes _Typed)) return false;
			if (this.GetType() == typeof(OsiRes) && Object.GetType() != typeof(OsiRes)) return Object.Equals(this);
			if (!AreEqual(this.invokeId, _Typed.invokeId)) return false;
			if (!AreEqual(this.result, _Typed.result)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.invokeId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.result);
			return _Result;
		}
	}

	public partial class OsiErr : Asn1.Construct
	{
		public InvokeId invokeID;
		public Waher.Security.PKCS.Certificates.CommonProtocolSpecification.Code errcode;
		public object error;

		public static OsiErr Create(Asn1F.AsnReader Reader)
		{
			OsiErr _Result = new OsiErr();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 3, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.invokeID = InvokeId.Create(Reader);
			this.errcode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification.Code.Create(Reader);
			this.error = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiErr _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 3)))
			{
				_Result = null;
				return false;
			}

			_Result = new OsiErr();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 3, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.invokeID.Write(Writer);
				this.errcode.Write(Writer);
				WriteAny(Writer, this.error);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiErr _Typed)) return false;
			if (this.GetType() == typeof(OsiErr) && Object.GetType() != typeof(OsiErr)) return Object.Equals(this);
			if (!AreEqual(this.invokeID, _Typed.invokeID)) return false;
			if (!AreEqual(this.errcode, _Typed.errcode)) return false;
			if (!AreEqual(this.error, _Typed.error)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.invokeID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.errcode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error);
			return _Result;
		}
	}

	public partial class OsiRej : Asn1.Construct
	{
		public partial class problemChoice : Asn1.Construct
		{
			public enum _Options
			{
				general,
				invoke,
				returnResult,
				returnError
			}

			public _Options _choice;
			public GeneralProblem? general;
			public InvokeProblem? invoke;
			public ReturnResultProblem? returnResult;
			public ReturnErrorProblem? returnError;

			public static problemChoice Create(Asn1F.AsnReader Reader)
			{
				problemChoice _Result = new problemChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 128: // CONTEXT SPECIFIC [0]
						this.general = ReadEnumerationImplicit<GeneralProblem>(Reader, 0);
						this._choice = _Options.general;
						break;

					case 129: // CONTEXT SPECIFIC [1]
						this.invoke = ReadEnumerationImplicit<InvokeProblem>(Reader, 1);
						this._choice = _Options.invoke;
						break;

					case 130: // CONTEXT SPECIFIC [2]
						this.returnResult = ReadEnumerationImplicit<ReturnResultProblem>(Reader, 2);
						this._choice = _Options.returnResult;
						break;

					case 131: // CONTEXT SPECIFIC [3]
						this.returnError = ReadEnumerationImplicit<ReturnErrorProblem>(Reader, 3);
						this._choice = _Options.returnError;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out problemChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 128:
					case 129:
					case 130:
					case 131:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new problemChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.general:
						if (this.general.HasValue)
							WriteIntegerImplicit(Writer, 0, (long)this.general.Value);
						break;

					case _Options.invoke:
						if (this.invoke.HasValue)
							WriteIntegerImplicit(Writer, 1, (long)this.invoke.Value);
						break;

					case _Options.returnResult:
						if (this.returnResult.HasValue)
							WriteIntegerImplicit(Writer, 2, (long)this.returnResult.Value);
						break;

					case _Options.returnError:
						if (this.returnError.HasValue)
							WriteIntegerImplicit(Writer, 3, (long)this.returnError.Value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is problemChoice _Typed)) return false;
				if (this.GetType() == typeof(problemChoice) && Object.GetType() != typeof(problemChoice)) return Object.Equals(this);
				if (!AreEqual(this.general, _Typed.general)) return false;
				if (!AreEqual(this.invoke, _Typed.invoke)) return false;
				if (!AreEqual(this.returnResult, _Typed.returnResult)) return false;
				if (!AreEqual(this.returnError, _Typed.returnError)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.general);
				_Result ^= _Result << 5 ^ CalcHashCode(this.invoke);
				_Result ^= _Result << 5 ^ CalcHashCode(this.returnResult);
				_Result ^= _Result << 5 ^ CalcHashCode(this.returnError);
				return _Result;
			}
		}

		public InvokeId invokeId;
		public problemChoice problem;

		public static OsiRej Create(Asn1F.AsnReader Reader)
		{
			OsiRej _Result = new OsiRej();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 4, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.invokeId = InvokeId.Create(Reader);
			this.problem = problemChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OsiRej _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 4)))
			{
				_Result = null;
				return false;
			}

			_Result = new OsiRej();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 4, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.invokeId.Write(Writer);
				this.problem.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OsiRej _Typed)) return false;
			if (this.GetType() == typeof(OsiRej) && Object.GetType() != typeof(OsiRej)) return Object.Equals(this);
			if (!AreEqual(this.invokeId, _Typed.invokeId)) return false;
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.invokeId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.problem);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum GeneralProblem : long
	{
		unrecognizedPDU = 0,
		mistypedPDU = 1,
		badlyStructuredPDU = 2
	}

	[Asn1.Extensible]
	public enum InvokeProblem : long
	{
		duplicateInvocation = 0,
		unrecognizedOperation = 1,
		mistypedArgument = 2,
		resourceLimitation = 3,
		releaseInProgress = 4
	}

	[Asn1.Extensible]
	public enum ReturnResultProblem : long
	{
		unrecognizedInvocation = 0,
		resultResponseUnexpected = 1,
		mistypedResult = 2
	}

	[Asn1.Extensible]
	public enum ReturnErrorProblem : long
	{
		unrecognizedInvocation = 0,
		errorResponseUnexpected = 1,
		unrecognizedError = 2,
		unexpectedError = 3,
		mistypedParameter = 4
	}

	public partial class PresentationAbort : Asn1.Construct
	{
		public enum _Options
		{
			aru_ppdu,
			arp_ppdu
		}

		public _Options _choice;
		public ARU_PPDU aru_ppdu;
		public ARP_PPDU arp_ppdu;

		public static PresentationAbort Create(Asn1F.AsnReader Reader)
		{
			PresentationAbort _Result = new PresentationAbort();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.aru_ppdu = ARU_PPDU.Create(Reader);
					this._choice = _Options.aru_ppdu;
					break;

				case 48: // SequenceOf, constructed
					this.arp_ppdu = ARP_PPDU.Create(Reader);
					this._choice = _Options.arp_ppdu;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PresentationAbort _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PresentationAbort();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.aru_ppdu:
					if (!(this.aru_ppdu is null))
						this.aru_ppdu.Write(Writer);
					break;

				case _Options.arp_ppdu:
					if (!(this.arp_ppdu is null))
						this.arp_ppdu.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PresentationAbort _Typed)) return false;
			if (this.GetType() == typeof(PresentationAbort) && Object.GetType() != typeof(PresentationAbort)) return Object.Equals(this);
			if (!AreEqual(this.aru_ppdu, _Typed.aru_ppdu)) return false;
			if (!AreEqual(this.arp_ppdu, _Typed.arp_ppdu)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.aru_ppdu);
			_Result ^= _Result << 5 ^ CalcHashCode(this.arp_ppdu);
			return _Result;
		}
	}

	public partial class ARU_PPDU : Asn1.Construct
	{
		public partial class normal_mode_parametersSeq : Asn1.Construct
		{
			public partial class user_dataChoice : Asn1.Construct
			{
				public partial class fully_encoded_dataSeq : Asn1.Construct
				{
					public partial class presentation_data_valuesChoice : Asn1.Construct
					{
						public enum _Options
						{
							single_ASN1_type
						}

						public _Options _choice;
						public object single_ASN1_type;

						public static presentation_data_valuesChoice Create(Asn1F.AsnReader Reader)
						{
							presentation_data_valuesChoice _Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return _Result;
						}

						public override void Read(Asn1F.AsnReader Reader)
						{
							Asn1F.Asn1Tag Tag = Reader.PeekTag();

							switch (ToInt32(Tag))
							{
								case 160: // CONTEXT SPECIFIC [0], constructed
									this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
									this._choice = _Options.single_ASN1_type;
									break;

								default:
									throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
							}
						}

						public static bool TryCreate(Asn1F.AsnReader Reader, out presentation_data_valuesChoice _Result)
						{
							if (!Reader.HasData)
							{
								_Result = null;
								return false;
							}

							switch (ToInt32(Reader.PeekTag()))
							{
								case 160:
									break;

								default:
									_Result = null;
									return false;
							}

							_Result = new presentation_data_valuesChoice();
							_Result.Read(Reader);
							return true;
						}

						public override void Write(Asn1F.AsnWriter Writer)
						{
							switch (this._choice)
							{
								case _Options.single_ASN1_type:
									if (!(this.single_ASN1_type is null))
										WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
									break;

								default:
									throw new Asn1F.AsnContentException("No option selected.");
							}
						}

						public override bool Equals(object Object)
						{
							if (!(Object is presentation_data_valuesChoice _Typed)) return false;
							if (this.GetType() == typeof(presentation_data_valuesChoice) && Object.GetType() != typeof(presentation_data_valuesChoice)) return Object.Equals(this);
							if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
							return true;
						}

						public override int GetHashCode()
						{
							int _Result = 0;
							_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
							return _Result;
						}
					}

					public System.Numerics.BigInteger presentation_context_identifier;
					public presentation_data_valuesChoice presentation_data_values;

					public static fully_encoded_dataSeq Create(Asn1F.AsnReader Reader)
					{
						fully_encoded_dataSeq _Result = new fully_encoded_dataSeq();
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
						this.presentation_context_identifier = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
							throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
						this.presentation_data_values = presentation_data_valuesChoice.Create(Reader);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out fully_encoded_dataSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new fully_encoded_dataSeq();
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
							if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
								throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
							WriteInteger(Writer, this.presentation_context_identifier);
							this.presentation_data_values.Write(Writer);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is fully_encoded_dataSeq _Typed)) return false;
						if (this.GetType() == typeof(fully_encoded_dataSeq) && Object.GetType() != typeof(fully_encoded_dataSeq)) return Object.Equals(this);
						if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
						if (!AreEqual(this.presentation_data_values, _Typed.presentation_data_values)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
						_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_data_values);
						return _Result;
					}
				}

				public enum _Options
				{
					fully_encoded_data
				}

				public _Options _choice;
				public fully_encoded_dataSeq[] fully_encoded_data;

				public static user_dataChoice Create(Asn1F.AsnReader Reader)
				{
					user_dataChoice _Result = new user_dataChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 97: // APPLICATION [1], constructed
							this.fully_encoded_data = ReadArrayImplicit<fully_encoded_dataSeq>(Reader, ApplicationTag(1), (Asn1F.AsnReader _Reader1, out fully_encoded_dataSeq _Item1) => fully_encoded_dataSeq.TryCreate(_Reader1, out _Item1));
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize7)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							this._choice = _Options.fully_encoded_data;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out user_dataChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 97:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new user_dataChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.fully_encoded_data:
							if (!(Asn1.Construct.CheckSize(this.fully_encoded_data, _DefinedValues.fully_encoded_dataSize7)))
								throw new Asn1F.AsnContentException("fully_encoded_data out of bounds.");
							if (!(this.fully_encoded_data is null))
								WriteArrayImplicit(Writer, ApplicationTag(1), this.fully_encoded_data, (Asn1F.AsnWriter _Writer1, fully_encoded_dataSeq _Item1) => _Item1.Write(_Writer1));
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is user_dataChoice _Typed)) return false;
					if (this.GetType() == typeof(user_dataChoice) && Object.GetType() != typeof(user_dataChoice)) return Object.Equals(this);
					if (!AreEqual(this.fully_encoded_data, _Typed.fully_encoded_data)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.fully_encoded_data);
					return _Result;
				}
			}

			public Presentation_context_identifier_listSeq[] presentation_context_identifier_list;
			public user_dataChoice user_data;

			public static normal_mode_parametersSeq Create(Asn1F.AsnReader Reader)
			{
				normal_mode_parametersSeq _Result = new normal_mode_parametersSeq();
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
				this.presentation_context_identifier_list = ReadArrayImplicit<Presentation_context_identifier_listSeq>(Reader, 0, (Asn1F.AsnReader _Reader1, out Presentation_context_identifier_listSeq _Item1) => Presentation_context_identifier_listSeq.TryCreate(_Reader1, out _Item1));
				if (!(Asn1.Construct.CheckSize(this.presentation_context_identifier_list, _DefinedValues.presentation_context_identifier_listSize)))
					throw new Asn1F.AsnContentException("presentation_context_identifier_list out of bounds.");
				this.user_data = user_dataChoice.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out normal_mode_parametersSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new normal_mode_parametersSeq();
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
					if (!(Asn1.Construct.CheckSize(this.presentation_context_identifier_list, _DefinedValues.presentation_context_identifier_listSize)))
						throw new Asn1F.AsnContentException("presentation_context_identifier_list out of bounds.");
					WriteArrayImplicit(Writer, 0, this.presentation_context_identifier_list, (Asn1F.AsnWriter _Writer1, Presentation_context_identifier_listSeq _Item1) => _Item1.Write(_Writer1));
					this.user_data.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is normal_mode_parametersSeq _Typed)) return false;
				if (this.GetType() == typeof(normal_mode_parametersSeq) && Object.GetType() != typeof(normal_mode_parametersSeq)) return Object.Equals(this);
				if (!AreEqual(this.presentation_context_identifier_list, _Typed.presentation_context_identifier_list)) return false;
				if (!AreEqual(this.user_data, _Typed.user_data)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier_list);
				_Result ^= _Result << 5 ^ CalcHashCode(this.user_data);
				return _Result;
			}
		}

		public enum _Options
		{
			normal_mode_parameters
		}

		public _Options _choice;
		public normal_mode_parametersSeq normal_mode_parameters;

		public static ARU_PPDU Create(Asn1F.AsnReader Reader)
		{
			ARU_PPDU _Result = new ARU_PPDU();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.normal_mode_parameters = ReadConstructImplicit<normal_mode_parametersSeq>(Reader, 0);
					this._choice = _Options.normal_mode_parameters;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ARU_PPDU _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ARU_PPDU();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.normal_mode_parameters:
					if (!(this.normal_mode_parameters is null))
						WriteConstructImplicit(Writer, 0, this.normal_mode_parameters);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ARU_PPDU _Typed)) return false;
			if (this.GetType() == typeof(ARU_PPDU) && Object.GetType() != typeof(ARU_PPDU)) return Object.Equals(this);
			if (!AreEqual(this.normal_mode_parameters, _Typed.normal_mode_parameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.normal_mode_parameters);
			return _Result;
		}
	}

	public partial class Presentation_context_identifier_listSeq : Asn1.Construct
	{
		public System.Numerics.BigInteger presentation_context_identifier;
		public Asn1.ObjectId transfer_syntax_name;

		public static Presentation_context_identifier_listSeq Create(Asn1F.AsnReader Reader)
		{
			Presentation_context_identifier_listSeq _Result = new Presentation_context_identifier_listSeq();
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
			this.presentation_context_identifier = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
				throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
			this.transfer_syntax_name = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Presentation_context_identifier_listSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Presentation_context_identifier_listSeq();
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
				if (!(Asn1.Construct.CheckInSet(this.presentation_context_identifier, _DefinedValues.presentation_context_identifierInSet)))
					throw new Asn1F.AsnContentException("presentation_context_identifier out of bounds.");
				WriteInteger(Writer, this.presentation_context_identifier);
				WriteObjectId(Writer, this.transfer_syntax_name);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Presentation_context_identifier_listSeq _Typed)) return false;
			if (this.GetType() == typeof(Presentation_context_identifier_listSeq) && Object.GetType() != typeof(Presentation_context_identifier_listSeq)) return Object.Equals(this);
			if (!AreEqual(this.presentation_context_identifier, _Typed.presentation_context_identifier)) return false;
			if (!AreEqual(this.transfer_syntax_name, _Typed.transfer_syntax_name)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.presentation_context_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.transfer_syntax_name);
			return _Result;
		}
	}

	public partial class ABRT_apdu : Asn1.Construct
	{
		public ABRT_source abort_source;

		public static ABRT_apdu Create(Asn1F.AsnReader Reader)
		{
			ABRT_apdu _Result = new ABRT_apdu();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 4, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.abort_source = ReadEnumerationImplicit<ABRT_source>(Reader, 0);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ABRT_apdu _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 4)))
			{
				_Result = null;
				return false;
			}

			_Result = new ABRT_apdu();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 4, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteIntegerImplicit(Writer, 0, (long)this.abort_source);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ABRT_apdu _Typed)) return false;
			if (this.GetType() == typeof(ABRT_apdu) && Object.GetType() != typeof(ABRT_apdu)) return Object.Equals(this);
			if (!AreEqual(this.abort_source, _Typed.abort_source)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.abort_source);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ABRT_source : long
	{
		acse_service_user = 0,
		acse_service_provider = 1
	}

	public partial class ARP_PPDU : Asn1.Construct
	{
		public Abort_reason? provider_reason;
		public Event_identifier? event_identifier;

		public static ARP_PPDU Create(Asn1F.AsnReader Reader)
		{
			ARP_PPDU _Result = new ARP_PPDU();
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
			TryReadEnumerationImplicit<Abort_reason>(Reader, 0, this.provider_reason, out this.provider_reason);
			TryReadEnumerationImplicit<Event_identifier>(Reader, 1, this.event_identifier, out this.event_identifier);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ARP_PPDU _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ARP_PPDU();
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
				if (this.provider_reason.HasValue)
					WriteIntegerImplicit(Writer, 0, (long)this.provider_reason.Value);
				if (this.event_identifier.HasValue)
					WriteIntegerImplicit(Writer, 1, (long)this.event_identifier.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ARP_PPDU _Typed)) return false;
			if (this.GetType() == typeof(ARP_PPDU) && Object.GetType() != typeof(ARP_PPDU)) return Object.Equals(this);
			if (!AreEqual(this.provider_reason, _Typed.provider_reason)) return false;
			if (!AreEqual(this.event_identifier, _Typed.event_identifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.provider_reason);
			_Result ^= _Result << 5 ^ CalcHashCode(this.event_identifier);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Abort_reason : long
	{
		reason_not_specified = 0,
		unrecognized_ppdu = 1,
		unexpected_ppdu = 2,
		unexpected_session_service_primitive = 3,
		unrecognized_ppdu_parameter = 4,
		unexpected_ppdu_parameter = 5,
		invalid_ppdu_parameter_value = 6
	}

	[Asn1.Extensible]
	public enum Event_identifier : long
	{
		cp_PPDU = 0,
		cpa_PPDU = 1,
		cpr_PPDU = 2,
		aru_PPDU = 3,
		arp_PPDU = 4,
		td_PPDU = 7,
		s_release_indication = 14,
		s_release_confirm = 15
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
