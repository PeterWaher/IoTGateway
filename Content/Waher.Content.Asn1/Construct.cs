using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Delegate for reading items in arrays.
	/// </summary>
	/// <typeparam name="T">Type of item to read.</typeparam>
	/// <param name="Reader">ASN.1 reader object.</param>
	/// <param name="Item">Item read, if successful.</param>
	/// <returns>If able to read item.</returns>
	public delegate bool TryReadItem<T>(AsnReader Reader, out T Item);

	/// <summary>
	/// Delegate for reading items in arrays.
	/// </summary>
	/// <typeparam name="T">Type of item to read.</typeparam>
	/// <param name="Reader">ASN.1 reader object.</param>
	/// <param name="Item">Item read, if successful.</param>
	/// <returns>If able to read item.</returns>
	public delegate bool TryReadNullableItem<T>(AsnReader Reader, out T? Item)
		where T : struct;

	/// <summary>
	/// Delegate for writing items in arrays.
	/// </summary>
	/// <typeparam name="T">Type of item to write.</typeparam>
	/// <param name="Writer">ASN.1 writer object.</param>
	/// <param name="Item">Item to write.</param>
	public delegate void WriteItem<T>(AsnWriter Writer, T Item);

	/// <summary>
	/// Abstract base class for ASN.1 constructs
	/// </summary>
	public abstract class Construct
	{
		#region Encoding/Decoding

		/// <summary>
		/// Decodes the object from an ASN.1 encoding.
		/// </summary>
		/// <param name="Reader">ASN.1 reader.</param>
		public abstract void Read(AsnReader Reader);

		/// <summary>
		/// Encodes the object to an ASN.1 encoding.
		/// </summary>
		/// <param name="Writer">ASN.1 writer.</param>
		public abstract void Write(AsnWriter Writer);

		/// <summary>
		/// Decodes the object from an ASN.1 encoding.
		/// </summary>
		/// <param name="Reader">ASN.1 reader.</param>
		/// <param name="Tag">Tag replacing the outermost tag of the encoding (implicit
		/// tagging), or null, if the encoding uses the default tag of the object.</param>
		public virtual void Read(AsnReader Reader, Asn1Tag? Tag)
		{
			if (Tag.HasValue)
			{
				throw new NotSupportedException("Implicit tagging not supported for " +
					this.GetType().FullName + ".");
			}

			this.Read(Reader);
		}

		/// <summary>
		/// Encodes the object to an ASN.1 encoding.
		/// </summary>
		/// <param name="Writer">ASN.1 writer.</param>
		/// <param name="Tag">Tag replacing the outermost tag of the encoding (implicit
		/// tagging), or null, if the encoding uses the default tag of the object.</param>
		public virtual void Write(AsnWriter Writer, Asn1Tag? Tag)
		{
			if (Tag.HasValue)
			{
				throw new NotSupportedException("Implicit tagging not supported for " +
					this.GetType().FullName + ".");
			}

			this.Write(Writer);
		}

		#endregion

		#region Tags

		/// <summary>
		/// Converts an ASN.1 tag to an integer. Tags with tag numbers less than 32 are
		/// converted to the value of their first identifier octet (X.690, §8.1.2).
		/// Other tag numbers are converted to unique values that do not collide with
		/// those of lower tag numbers (for tag numbers less than 2^27).
		/// </summary>
		/// <param name="Tag">ASN.1 Tag</param>
		/// <returns>Integer</returns>
		public static int ToInt32(Asn1Tag Tag)
		{
			int Result;

			if (Tag.TagValue < 32)
			{
				Result = (int)Tag.TagClass;
				Result |= Tag.TagValue;
				if (Tag.IsConstructed)
					Result |= 0x20;
			}
			else
			{
				Result = 0x40000000;
				Result |= (Tag.TagValue & 0x07ffffff) << 3;
				Result |= ((int)Tag.TagClass >> 5);
				if (Tag.IsConstructed)
					Result |= 1;
			}

			return Result;
		}

		private const int TagClassMask = unchecked((int)0xc0000000);
		private const int ApplicationTagIndex = 0x40000000;
		private const int PrivateTagIndex = unchecked((int)0x80000000);
		private const int UniversalTagIndex = unchecked((int)0xc0000000);

		/// <summary>
		/// Gets the tag index of a tag of the APPLICATION class. Tag indices are used
		/// by the methods reading and writing implicitly or explicitly tagged values.
		/// A tag number by itself is the tag index of a CONTEXT SPECIFIC tag.
		/// </summary>
		/// <param name="TagNumber">Tag number.</param>
		/// <returns>Tag index.</returns>
		public static int ApplicationTag(int TagNumber)
		{
			return TagNumber | ApplicationTagIndex;
		}

		/// <summary>
		/// Gets the tag index of a tag of the PRIVATE class. Tag indices are used
		/// by the methods reading and writing implicitly or explicitly tagged values.
		/// A tag number by itself is the tag index of a CONTEXT SPECIFIC tag.
		/// </summary>
		/// <param name="TagNumber">Tag number.</param>
		/// <returns>Tag index.</returns>
		public static int PrivateTag(int TagNumber)
		{
			return TagNumber | PrivateTagIndex;
		}

		/// <summary>
		/// Gets the tag index of a tag of the UNIVERSAL class. Tag indices are used
		/// by the methods reading and writing implicitly or explicitly tagged values.
		/// A tag number by itself is the tag index of a CONTEXT SPECIFIC tag.
		/// </summary>
		/// <param name="TagNumber">Tag number.</param>
		/// <returns>Tag index.</returns>
		public static int UniversalTag(int TagNumber)
		{
			return TagNumber | UniversalTagIndex;
		}

		/// <summary>
		/// Converts a tag index to an ASN.1 tag.
		/// </summary>
		/// <param name="Index">Tag index. A tag number by itself is the tag index of a
		/// CONTEXT SPECIFIC tag. Tag indices of other tag classes are created using
		/// <see cref="ApplicationTag(int)"/>, <see cref="PrivateTag(int)"/> and
		/// <see cref="UniversalTag(int)"/>.</param>
		/// <returns>ASN.1 tag.</returns>
		public static Asn1Tag ToTag(int Index)
		{
			return ToTag(Index, false);
		}

		/// <summary>
		/// Converts a tag index to an ASN.1 tag.
		/// </summary>
		/// <param name="Index">Tag index. A tag number by itself is the tag index of a
		/// CONTEXT SPECIFIC tag. Tag indices of other tag classes are created using
		/// <see cref="ApplicationTag(int)"/>, <see cref="PrivateTag(int)"/> and
		/// <see cref="UniversalTag(int)"/>.</param>
		/// <param name="IsConstructed">If the tag is for a constructed encoding.</param>
		/// <returns>ASN.1 tag.</returns>
		public static Asn1Tag ToTag(int Index, bool IsConstructed)
		{
			TagClass Class;

			switch (Index & TagClassMask)
			{
				case ApplicationTagIndex:
					Class = TagClass.Application;
					break;

				case PrivateTagIndex:
					Class = TagClass.Private;
					break;

				case UniversalTagIndex:
					Class = TagClass.Universal;
					break;

				default:
					Class = TagClass.ContextSpecific;
					break;
			}

			return new Asn1Tag(Class, Index & ~TagClassMask, IsConstructed);
		}

		/// <summary>
		/// Converts an ASN.1 tag to a tag index.
		/// </summary>
		/// <param name="Tag">ASN.1 tag.</param>
		/// <returns>Tag index.</returns>
		public static int ToIndex(Asn1Tag Tag)
		{
			switch (Tag.TagClass)
			{
				case TagClass.Application:
					return ApplicationTag(Tag.TagValue);

				case TagClass.Private:
					return PrivateTag(Tag.TagValue);

				case TagClass.Universal:
					return UniversalTag(Tag.TagValue);

				default:
					return Tag.TagValue;
			}
		}

		#endregion

		#region Data Types

		#region Any

		/// <summary>
		/// Reads any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadAny(AsnReader Reader, object Default, out object Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			return TryReadAny(Reader, Reader.PeekTag(), Default, out Result);
		}

		/// <summary>
		/// Reads any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ExpectedTag">Expected tag.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadAny(AsnReader Reader, Asn1Tag ExpectedTag,
			object Default, out object Result)
		{
			// Values whose encodings cannot be reproduced from the decoded values are
			// returned as EncodedValue objects, keeping their encodings.

			ReadOnlyMemory<byte> Encoded;

			if (ExpectedTag.TagClass == TagClass.Universal)
			{
				switch (ExpectedTag.TagValue)
				{
					case (int)UniversalTagNumber.EndOfContents:
						Result = Default;
						return false;

					case (int)UniversalTagNumber.Boolean:
						Result = Reader.ReadBoolean(ExpectedTag);
						return true;

					case (int)UniversalTagNumber.Integer:
						Result = Reader.ReadInteger(ExpectedTag);
						return true;

					case (int)UniversalTagNumber.Enumerated:
						Encoded = Reader.PeekEncodedValue();
						Result = new EncodedValue(Encoded.ToArray(),
							ToBigInteger(Reader.ReadEnumeratedBytes(ExpectedTag).Span));
						return true;

					case (int)UniversalTagNumber.BitString:
						Encoded = Reader.PeekEncodedValue();
						Result = new EncodedValue(Encoded.ToArray(), ReadBitString(Reader, ExpectedTag));
						return true;

					case (int)UniversalTagNumber.OctetString:
						Result = Reader.ReadOctetString(ExpectedTag);
						return true;

					case (int)UniversalTagNumber.Null:
						Reader.ReadNull(ExpectedTag);
						Result = DBNull.Value;   // null represents absent values.
						return true;

					case (int)UniversalTagNumber.ObjectIdentifier:
						Result = new ObjectId(Reader.ReadObjectIdentifier(ExpectedTag));
						return true;

					case (int)UniversalTagNumber.UTF8String:
						Result = Reader.ReadCharacterString(UniversalTagNumber.UTF8String, ExpectedTag);
						return true;

					case (int)UniversalTagNumber.ObjectDescriptor:  // Obsolete
					case (int)UniversalTagNumber.NumericString:
					case (int)UniversalTagNumber.PrintableString:
					case (int)UniversalTagNumber.TeletexString:     // Same as UniversalTagNumber.T61String:
					case (int)UniversalTagNumber.VideotexString:
					case (int)UniversalTagNumber.IA5String:
					case (int)UniversalTagNumber.GraphicString:
					case (int)UniversalTagNumber.VisibleString:     // Same as UniversalTagNumber.ISO646String:
					case (int)UniversalTagNumber.GeneralString:
					case (int)UniversalTagNumber.UniversalString:
					case (int)UniversalTagNumber.BMPString:
						Encoded = Reader.PeekEncodedValue();
						Result = new EncodedValue(Encoded.ToArray(),
							ReadCharacterString(Reader, (UniversalTagNumber)ExpectedTag.TagValue, ExpectedTag));
						return true;

					case (int)UniversalTagNumber.Real:
					case (int)UniversalTagNumber.Date:
					case (int)UniversalTagNumber.TimeOfDay:
					case (int)UniversalTagNumber.DateTime:
					case (int)UniversalTagNumber.Duration:
						Encoded = Reader.PeekEncodedValue();
						object Decoded;

						try
						{
							switch (ExpectedTag.TagValue)
							{
								case (int)UniversalTagNumber.Real:
									Decoded = ReadReal(Reader, ExpectedTag);
									break;

								case (int)UniversalTagNumber.Date:
									Decoded = ParseDate(ReadTimeString(Reader, UniversalTagNumber.Date, ExpectedTag));
									break;

								case (int)UniversalTagNumber.TimeOfDay:
									Decoded = ParseTimeOfDay(ReadTimeString(Reader, UniversalTagNumber.TimeOfDay, ExpectedTag));
									break;

								case (int)UniversalTagNumber.DateTime:
									Decoded = ParseDateTime(ReadTimeString(Reader, UniversalTagNumber.DateTime, ExpectedTag));
									break;

								default:
									Decoded = ParseDuration(ReadTimeString(Reader, UniversalTagNumber.Duration, ExpectedTag));
									break;
							}
						}
						catch (AsnContentException)
						{
							Decoded = Reader.ReadEncodedValue().ToArray();
						}

						Result = new EncodedValue(Encoded.ToArray(), Decoded);
						return true;

					case (int)UniversalTagNumber.RelativeObjectIdentifier:
					case (int)UniversalTagNumber.Time:
					case (int)UniversalTagNumber.ObjectIdentifierIRI:
					case (int)UniversalTagNumber.RelativeObjectIdentifierIRI:
						byte[] Bin = Reader.ReadEncodedValue().ToArray();
						Result = new EncodedValue(Bin, Bin);
						return true;

					case (int)UniversalTagNumber.Sequence:          // Same as UniversalTagNumber.SequenceOf:
					case (int)UniversalTagNumber.External:          // Same as UniversalTagNumber.InstanceOf:
					case (int)UniversalTagNumber.Set:               // Same as UniversalTagNumber.SetOf:
					case (int)UniversalTagNumber.Embedded:

						ReadOnlyMemory<byte> Section = Reader.ReadEncodedValue();
						AsnReader Inner = new AsnReader(Section, Reader.RuleSet,
							new AsnReaderOptions()
							{
								SkipSetSortOrderVerification = true
							});

						if (ExpectedTag.TagValue == (int)UniversalTagNumber.Sequence)
							Inner = Inner.ReadSequence(ExpectedTag);
						else
							Inner = Inner.ReadSetOf(ExpectedTag);

						ChunkedList<object> Elements = new ChunkedList<object>();

						while (Inner.HasData && TryReadAny(Inner, null, out object Element))
							Elements.Add(Element);

						if (ExpectedTag.TagValue == (int)UniversalTagNumber.Sequence)
							Result = Elements.ToArray();
						else
							Result = new EncodedValue(Section.ToArray(), Elements.ToArray());

						return true;

					case (int)UniversalTagNumber.UtcTime:
						Encoded = Reader.PeekEncodedValue();
						Result = new EncodedValue(Encoded.ToArray(), Reader.ReadUtcTime(ExpectedTag));
						return true;

					case (int)UniversalTagNumber.GeneralizedTime:
						Encoded = Reader.PeekEncodedValue();
						Result = new EncodedValue(Encoded.ToArray(), Reader.ReadGeneralizedTime(ExpectedTag));
						return true;

					default:
						byte[] Bin2 = Reader.ReadEncodedValue().ToArray();
						Result = new EncodedValue(Bin2, Bin2);
						return true;
				}
			}
			else
			{
				ReadOnlyMemory<byte> Section = Reader.ReadEncodedValue();
				object Value;

				if (ExpectedTag.IsConstructed)  // EXPLICIT
				{
					AsnReader Inner = new AsnReader(Section, Reader.RuleSet).ReadSequence(ExpectedTag);

					if (!TryReadAny(Inner, null, out Value))
						Value = null;
				}
				else
					Value = Section.ToArray();

				Result = new EncodedValue(Section.ToArray(), Value);
				return true;
			}
		}

		/// <summary>
		/// Tries to read any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadAnyAutomatic(AsnReader Reader, int Index,
			object Default, out object Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadAnyExplicit(Reader, Index, Default, out Result);
				else
					return TryReadAnyImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadAny(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadAnyImplicit(AsnReader Reader, int Index,
			object Default, out object Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			if (TryReadAny(Reader, ToTag(Index), Default, out Result))
				return true;
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadAnyExplicit(AsnReader Reader, int Index,
			object Default, out object Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadAny(Inner, Default, out Result), Inner);
		}

		private static bool CheckComplete(bool Result, AsnReader Reader)
		{
			if (Result && Reader.HasData)
				throw new AsnContentException("Unexpected inner content found.");

			return Result;
		}

		private static T CheckComplete<T>(T Result, AsnReader Reader)
		{
			if (Reader.HasData)
				throw new AsnContentException("Unexpected inner content found.");

			return Result;
		}

		/// <summary>
		/// Reads any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static object ReadAny(AsnReader Reader)
		{
			if (TryReadAny(Reader, null, out object Result))
				return Result;
			else
				return null;
		}

		/// <summary>
		/// Reads a any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static object ReadAnyAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadAnyExplicit(Reader, Index);
				else
					return ReadAnyImplicit(Reader, Index);
			}
			else
				return ReadAny(Reader);
		}

		/// <summary>
		/// Reads a any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static object ReadAnyImplicit(AsnReader Reader, int Index)
		{
			if (TryReadAny(Reader, ToTag(Index), null,
				out object Item))
			{
				return Item;
			}
			else
				throw new AsnContentException("Unable to read item.");
		}

		/// <summary>
		/// Reads a any value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static object ReadAnyExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadAny(Inner), Inner);
		}

		/// <summary>
		/// Writes any value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteAny(AsnWriter Writer, object Value)
		{
			WriteAny(Writer, null, Value);
		}

		/// <summary>
		/// Writes any value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteAnyImplicit(AsnWriter Writer, int Index, object Value)
		{
			WriteAny(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes any value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteAnyExplicit(AsnWriter Writer, int Index, object Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteAny(Writer, Value);
			}
		}

		/// <summary>
		/// Writes any value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteAny(AsnWriter Writer, Asn1Tag? Tag, object Value)
		{
			if (Value is null)
			{
				WriteNull(Writer, Tag);
				return;
			}
			else if (Value is EncodedValue EncodedValue)
			{
				WriteEncodedValue(Writer, Tag, EncodedValue.Encoding);
				return;
			}
			else
			{
				switch (Convert.GetTypeCode(Value))
				{
					case TypeCode.Empty:
					case TypeCode.DBNull:
						WriteNull(Writer, Tag);
						return;

					case TypeCode.Object:
						break;

					case TypeCode.Boolean:
						WriteBoolean(Writer, Tag, (bool)Value);
						return;

					case TypeCode.Char:
						WriteString(Writer, Tag, new string((char)Value, 1),
							UniversalTagNumber.UTF8String);
						return;

					case TypeCode.SByte:
						WriteInteger(Writer, Tag, (sbyte)Value);
						return;

					case TypeCode.Byte:
						WriteInteger(Writer, Tag, (byte)Value);
						return;

					case TypeCode.Int16:
						WriteInteger(Writer, Tag, (short)Value);
						return;

					case TypeCode.UInt16:
						WriteInteger(Writer, Tag, (ushort)Value);
						return;

					case TypeCode.Int32:
						WriteInteger(Writer, Tag, (int)Value);
						return;

					case TypeCode.UInt32:
						WriteInteger(Writer, Tag, (uint)Value);
						return;

					case TypeCode.Int64:
						WriteInteger(Writer, Tag, (long)Value);
						return;

					case TypeCode.UInt64:
						WriteInteger(Writer, Tag, (ulong)Value);
						return;

					case TypeCode.Single:
						WriteReal(Writer, Tag, (float)Value);
						return;

					case TypeCode.Double:
						WriteReal(Writer, Tag, (double)Value);
						return;

					case TypeCode.Decimal:
						WriteReal(Writer, Tag, (double)(decimal)Value);
						return;

					case TypeCode.DateTime:
						WriteDateTime(Writer, Tag, (DateTime)Value);
						return;

					case TypeCode.String:
						WriteString(Writer, Tag, (string)Value,
							UniversalTagNumber.UTF8String);
						return;
				}
			}

			if (Value is Enum Enum)
			{
				WriteEnumeration(Writer, Tag, Enum);
				return;
			}
			else if (Value is byte[] Bin)
			{
				WriteOctetString(Writer, Tag, Bin);
				return;
			}
			else if (Value is ObjectId ObjectId)
			{
				WriteObjectId(Writer, Tag, ObjectId);
				return;
			}
			else if (Value is BigInteger BigInteger)
			{
				WriteInteger(Writer, Tag, BigInteger);
				return;
			}
			else if (Value is Construct Construct && !Tag.HasValue)
			{
				Construct.Write(Writer);
				return;
			}
			else if (Value is TimeSpan TimeSpan)
			{
				WriteTimeOfDay(Writer, Tag, TimeSpan);
				return;
			}
			else if (Value is DateTimeOffset DateTimeOffset)
			{
				// UTCTime can represent years 1950-2049 (X.509 convention). Other
				// years are written as GeneralizedTime values.

				int Year = DateTimeOffset.UtcDateTime.Year;

				if (Year >= 1950 && Year <= 2049)
					WriteUtcTime(Writer, Tag, DateTimeOffset);
				else
					WriteGeneralizedTime(Writer, Tag, DateTimeOffset);

				return;
			}
			else if (Value is Duration Duration)
			{
				WriteDuration(Writer, Tag, Duration);
				return;
			}
			else if (Value is Array A)
			{
				WriteArray(Writer, Tag, A);
				return;
			}
			else
			{
				throw new ArgumentException("Unsupported value type: " +
					Value.GetType().FullName, nameof(Value));
			}
		}

		/// <summary>
		/// Converts the big-endian two's complement encoding of an integer to an
		/// integer.
		/// </summary>
		/// <param name="Bytes">Encoding.</param>
		/// <returns>Integer.</returns>
		private static BigInteger ToBigInteger(ReadOnlySpan<byte> Bytes)
		{
			byte[] Bin = Bytes.ToArray();
			Array.Reverse(Bin);
			return new BigInteger(Bin);
		}

		/// <summary>
		/// Writes an encoded value, possibly using another tag.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">Tag to use, or null if the tag of the encoded value is used.</param>
		/// <param name="Encoding">Encoded value, including tag and length.</param>
		private static void WriteEncodedValue(AsnWriter Writer, Asn1Tag? Tag, byte[] Encoding)
		{
			Asn1Tag EncodedTag = Asn1Tag.Decode(Encoding, out _);

			if (Tag.HasValue && !Tag.Value.HasSameClassAndValue(EncodedTag))
				Encoding = Retag(Encoding, Tag.Value);

			// The encoding may have been made using other encoding rules. CER requires
			// constructed values to use the indefinite length form, and DER requires
			// the definite length form (X.690, §9.1 and §10.1).

			if (Writer.RuleSet == AsnEncodingRules.CER || Writer.RuleSet == AsnEncodingRules.DER)
			{
				List<byte> Converted = new List<byte>();
				ConvertLengths(Encoding, Writer.RuleSet == AsnEncodingRules.CER, Converted);
				Encoding = Converted.ToArray();
			}

			Writer.WriteEncodedValue(Encoding);
		}

		/// <summary>
		/// Converts the lengths of an encoded value, and of any values it contains, to
		/// the definite length form, or for constructed values, to the indefinite
		/// length form.
		/// </summary>
		/// <param name="Encoding">BER-encoded value.</param>
		/// <param name="Indefinite">If constructed values are to use the indefinite length
		/// form (CER), or the definite length form (DER).</param>
		/// <param name="Output">Converted encoding.</param>
		private static void ConvertLengths(ReadOnlySpan<byte> Encoding, bool Indefinite, List<byte> Output)
		{
			Asn1Tag Tag = Asn1Tag.Decode(Encoding, out int TagLength);
			AsnDecoder.ReadEncodedValue(Encoding, AsnEncodingRules.BER, out int ContentOffset,
				out int ContentLength, out _);

			ReadOnlySpan<byte> Content = Encoding.Slice(ContentOffset, ContentLength);
			int i;

			for (i = 0; i < TagLength; i++)
				Output.Add(Encoding[i]);

			if (!Tag.IsConstructed)
			{
				Output.AddRange(EncodeLength(ContentLength));

				for (i = 0; i < ContentLength; i++)
					Output.Add(Content[i]);
			}
			else
			{
				List<byte> Children = new List<byte>();

				while (Content.Length > 0)
				{
					AsnDecoder.ReadEncodedValue(Content, AsnEncodingRules.BER, out _, out _,
						out int Consumed);

					ConvertLengths(Content.Slice(0, Consumed), Indefinite, Children);
					Content = Content.Slice(Consumed);
				}

				if (Indefinite)
				{
					Output.Add(0x80);
					Output.AddRange(Children);
					Output.Add(0);
					Output.Add(0);
				}
				else
				{
					Output.AddRange(EncodeLength(Children.Count));
					Output.AddRange(Children);
				}
			}
		}

		#endregion

		#region Identifiable Types

		// Values of types identified by Object Identifiers (open types constrained by
		// information object sets, ANY DEFINED BY, and contents of OCTET STRING and BIT
		// STRING values constrained by CONTAINING) are read as encoded values. They are
		// then decoded into identifiable types (see IIdentifiableType) found in the
		// inventory of types, if available. When written, decoded values are encoded
		// again, if available. Otherwise, their original encodings are written.

		/// <summary>
		/// Reads the encoding of a value of an open type.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Encoding of value, including tag and length, or null, if there is no
		/// value to read.</returns>
		public static byte[] ReadEncoded(AsnReader Reader)
		{
			if (TryReadEncoded(Reader, null, out byte[] Result))
				return Result;
			else
				return null;
		}

		/// <summary>
		/// Reads the encoding of an explicitly tagged value of an open type.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Encoding of value, including tag and length, or null, if there is no
		/// value to read.</returns>
		public static byte[] ReadEncodedExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(ToTag(Index, true));

			return CheckComplete(ReadEncoded(Inner), Inner);
		}

		/// <summary>
		/// Tries to read the encoding of a value of an open type.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Encoding of value, including tag and length, if
		/// successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEncoded(AsnReader Reader, byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Result = Reader.ReadEncodedValue().ToArray();
			return true;
		}

		/// <summary>
		/// Tries to read the encoding of an explicitly tagged value of an open type.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Encoding of value, including tag and length, if
		/// successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEncodedExplicit(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(ToTag(Index, true));

			return CheckComplete(TryReadEncoded(Inner, Default, out Result), Inner);
		}

		/// <summary>
		/// Writes the encoding of a value of an open type. The lengths of the encoding
		/// are adapted to the encoding rules of the writer. If no encoding is available,
		/// a NULL value is written.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Encoded">Encoding of value, including tag and length.</param>
		public static void WriteEncoded(AsnWriter Writer, byte[] Encoded)
		{
			if (Encoded is null)
				WriteNull(Writer, null);
			else
				WriteEncodedValue(Writer, null, Encoded);
		}

		/// <summary>
		/// Writes the encoding of an explicitly tagged value of an open type. The lengths
		/// of the encoding are adapted to the encoding rules of the writer. If no encoding
		/// is available, a NULL value is written.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Encoded">Encoding of value, including tag and length.</param>
		public static void WriteEncodedExplicit(AsnWriter Writer, int Index, byte[] Encoded)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteEncoded(Writer, Encoded);
			}
		}

		/// <summary>
		/// Decodes the encoding of a value of a type identified by an Object Identifier.
		/// The type best supporting the Object Identifier is selected, among the types
		/// implementing <typeparamref name="T"/>, in the inventory of types maintained by
		/// <see cref="Waher.Runtime.Inventory.Types"/>. Types are not required to be
		/// defined by the ASN.1 definitions used to generate the code decoding the value.
		/// </summary>
		/// <typeparam name="T">Interface of the class of identifiable types expected.</typeparam>
		/// <param name="Oid">Object Identifier identifying the type of the value.</param>
		/// <param name="Encoded">Encoding of value, including tag and length.</param>
		/// <param name="Rules">Encoding rules used to encode the value.</param>
		/// <returns>Decoded value, or null, if no type supporting the Object Identifier
		/// was found, or if the encoding could not be decoded by the type found.</returns>
		public static T DecodeIdentifiable<T>(ObjectId Oid, byte[] Encoded, AsnEncodingRules Rules)
			where T : class, IIdentifiableType
		{
			if (Oid is null || Encoded is null)
				return null;

			try
			{
				AsnReader Reader = new AsnReader(Encoded, Rules,
					new AsnReaderOptions()
					{
						SkipSetSortOrderVerification = true
					});

				T Result = IdentifiableType.Create<T>(Oid, Reader);

				if (Reader.HasData)
					return null;

				return Result;
			}
			catch (Exception ex) when (IsDecodingError(ex))
			{
				return null;   // Encoding available through the parallel raw field.
			}
		}

		private static bool IsDecodingError(Exception ex)
		{
			return ex is AsnContentException ||
				ex is ArgumentException ||
				ex is FormatException ||
				ex is OverflowException;
		}

		/// <summary>
		/// Decodes the encodings of a set of values of types identified by the same Object
		/// Identifier. (See <see cref="DecodeIdentifiable{T}"/>.)
		/// </summary>
		/// <typeparam name="T">Interface of the class of identifiable types expected.</typeparam>
		/// <param name="Oid">Object Identifier identifying the type of the values.</param>
		/// <param name="Encoded">Encodings of values, including tags and lengths.</param>
		/// <param name="Rules">Encoding rules used to encode the values.</param>
		/// <returns>Decoded values, or null if no encodings are available. Values that
		/// cannot be decoded are represented by null.</returns>
		public static T[] DecodeIdentifiables<T>(ObjectId Oid, byte[][] Encoded, AsnEncodingRules Rules)
			where T : class, IIdentifiableType
		{
			if (Encoded is null)
				return null;

			int i, c = Encoded.Length;
			T[] Result = new T[c];

			for (i = 0; i < c; i++)
				Result[i] = DecodeIdentifiable<T>(Oid, Encoded[i], Rules);

			return Result;
		}

		/// <summary>
		/// Encodes a value of a type identified by an Object Identifier. If the decoded
		/// value is not available, its original encoding is returned.
		/// </summary>
		/// <param name="Value">Decoded value, if available.</param>
		/// <param name="Encoded">Original encoding of value, including tag and length, if
		/// available.</param>
		/// <param name="Rules">Encoding rules to use when encoding the value.</param>
		/// <returns>Encoding of value, or null, if neither the value nor an encoding of
		/// the value is available.</returns>
		public static byte[] EncodeIdentifiable(IIdentifiableType Value, byte[] Encoded,
			AsnEncodingRules Rules)
		{
			if (Value is null)
				return Encoded;
			else if (Value is Construct Construct)
			{
				AsnWriter Writer = new AsnWriter(Rules);
				Construct.Write(Writer);
				return Writer.Encode();
			}
			else
			{
				throw new ArgumentException("Unable to encode values of type " +
					Value.GetType().FullName + ".", nameof(Value));
			}
		}

		/// <summary>
		/// Encodes a set of values of types identified by Object Identifiers. If decoded
		/// values are not available, original encodings are used.
		/// </summary>
		/// <param name="Values">Decoded values, if available. If available, the number of
		/// decoded values determines the number of values encoded.</param>
		/// <param name="Encoded">Original encodings of values, including tags and lengths,
		/// if available.</param>
		/// <param name="Rules">Encoding rules to use when encoding the values.</param>
		/// <returns>Encodings of values, or null, if neither values nor encodings of
		/// values are available.</returns>
		public static byte[][] EncodeIdentifiables(IIdentifiableType[] Values,
			byte[][] Encoded, AsnEncodingRules Rules)
		{
			if (Values is null)
				return Encoded;

			int i, c = Values.Length;
			byte[][] Result = new byte[c][];

			for (i = 0; i < c; i++)
				Result[i] = EncodeIdentifiable(Values[i], GetItem(Encoded, i), Rules);

			return Result;
		}

		private static T GetItem<T>(T[] Array, int Index)
			where T : class
		{
			return !(Array is null) && Index < Array.Length ? Array[Index] : null;
		}

		/// <summary>
		/// Encodes any value, using the Distinguished Encoding Rules (DER). The ASN.1 type
		/// used to encode the value is chosen from the type of the value, as when values
		/// of open types are written using <see cref="WriteAny(AsnWriter, object)"/>.
		/// </summary>
		/// <param name="Value">Value to encode.</param>
		/// <returns>Encoding of value, including tag and length.</returns>
		public static byte[] EncodeAny(object Value)
		{
			AsnWriter Writer = new AsnWriter(AsnEncodingRules.DER);
			WriteAny(Writer, Value);
			return Writer.Encode();
		}

		/// <summary>
		/// Checks if two values of types identified by Object Identifiers are equal.
		/// Decoded values are compared, if available. Otherwise, encodings of the values
		/// are compared. (If only one of the values has been decoded, it is encoded using
		/// the Distinguished Encoding Rules, and compared to the encoding of the other
		/// value.)
		/// </summary>
		/// <param name="Value1">Decoded value 1, if available.</param>
		/// <param name="Encoded1">Encoding of value 1, if available.</param>
		/// <param name="Value2">Decoded value 2, if available.</param>
		/// <param name="Encoded2">Encoding of value 2, if available.</param>
		/// <returns>If the values are equal.</returns>
		public static bool AreEqualIdentifiable(IIdentifiableType Value1, byte[] Encoded1,
			IIdentifiableType Value2, byte[] Encoded2)
		{
			if (Value1 is null)
			{
				if (Value2 is null)
					return AreEqualEncoded(Encoded1, Encoded2);
				else
					return !(Encoded1 is null) && AreEqualEncoded(Encoded1, TryEncode(Value2));
			}
			else if (Value2 is null)
				return !(Encoded2 is null) && AreEqualEncoded(TryEncode(Value1), Encoded2);
			else
				return AreEqual(Value1, Value2);
		}

		private static byte[] TryEncode(IIdentifiableType Value)
		{
			try
			{
				return EncodeIdentifiable(Value, null, AsnEncodingRules.DER);
			}
			catch (Exception)
			{
				return null;
			}
		}

		/// <summary>
		/// Checks if two sets of values of types identified by Object Identifiers are
		/// equal. (See <see cref="AreEqualIdentifiable(IIdentifiableType, byte[], IIdentifiableType, byte[])"/>.)
		/// </summary>
		/// <param name="Values1">Decoded values 1, if available.</param>
		/// <param name="Encoded1">Encodings of values 1, if available.</param>
		/// <param name="Values2">Decoded values 2, if available.</param>
		/// <param name="Encoded2">Encodings of values 2, if available.</param>
		/// <returns>If the sets of values are equal.</returns>
		public static bool AreEqualIdentifiables(IIdentifiableType[] Values1,
			byte[][] Encoded1, IIdentifiableType[] Values2, byte[][] Encoded2)
		{
			int c = Values1?.Length ?? Encoded1?.Length ?? -1;
			if ((Values2?.Length ?? Encoded2?.Length ?? -1) != c)
				return false;

			int i;

			for (i = 0; i < c; i++)
			{
				if (!AreEqualIdentifiable(GetItem(Values1, i), GetItem(Encoded1, i),
					GetItem(Values2, i), GetItem(Encoded2, i)))
				{
					return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Checks if two encodings represent the same value. Encodings using different
		/// length forms (definite or indefinite, as used by different encoding rules) are
		/// considered equal.
		/// </summary>
		/// <param name="Encoded1">Encoding 1.</param>
		/// <param name="Encoded2">Encoding 2.</param>
		/// <returns>If the encodings represent the same value.</returns>
		public static bool AreEqualEncoded(byte[] Encoded1, byte[] Encoded2)
		{
			if (Encoded1 is null || Encoded2 is null)
				return Encoded1 is null && Encoded2 is null;

			if (AreEqual(Encoded1, Encoded2))
				return true;

			try
			{
				List<byte> Normalized1 = new List<byte>();
				List<byte> Normalized2 = new List<byte>();

				ConvertLengths(Encoded1, false, Normalized1);
				ConvertLengths(Encoded2, false, Normalized2);

				return AreEqual(Normalized1.ToArray(), Normalized2.ToArray());
			}
			catch (AsnContentException)
			{
				return false;
			}
		}

		#endregion

		#region Bit String

		private static readonly ConditionalWeakTable<byte[], UnusedBitsInfo> unusedBits =
			new ConditionalWeakTable<byte[], UnusedBitsInfo>();

		private class UnusedBitsInfo
		{
			public int UnusedBits;
		}

		/// <summary>
		/// Gets the number of unused bits in the last byte of a bit string. Bit strings
		/// are represented by byte arrays. The number of unused bits of bit strings that
		/// have been decoded are remembered, so they can be encoded in the same way.
		/// </summary>
		/// <param name="BitString">Bit string.</param>
		/// <returns>Number of unused bits in the last byte (0-7).</returns>
		public static int GetUnusedBits(byte[] BitString)
		{
			if (!(BitString is null) && unusedBits.TryGetValue(BitString, out UnusedBitsInfo Info))
				return Info.UnusedBits;
			else
				return 0;
		}

		/// <summary>
		/// Sets the number of unused bits in the last byte of a bit string, for bit
		/// strings whose number of bits is not a multiple of 8. Bit strings are
		/// represented by byte arrays. Unused bits must be zero.
		/// </summary>
		/// <param name="BitString">Bit string.</param>
		/// <param name="UnusedBits">Number of unused bits in the last byte (0-7).</param>
		public static void SetUnusedBits(byte[] BitString, int UnusedBits)
		{
			if (BitString is null)
				throw new ArgumentNullException(nameof(BitString));

			if (UnusedBits < 0 || UnusedBits > 7 || (UnusedBits > 0 && BitString.Length == 0))
				throw new ArgumentOutOfRangeException(nameof(UnusedBits));

			lock (unusedBits)
			{
				unusedBits.Remove(BitString);

				if (UnusedBits > 0)
					unusedBits.Add(BitString, new UnusedBitsInfo() { UnusedBits = UnusedBits });
			}
		}

		/// <summary>
		/// Gets the number of bits in a bit string.
		/// </summary>
		/// <param name="BitString">Bit string.</param>
		/// <returns>Number of bits.</returns>
		public static int GetBitLength(byte[] BitString)
		{
			if (BitString is null)
				return 0;
			else
				return BitString.Length * 8 - GetUnusedBits(BitString);
		}

		/// <summary>
		/// Reads a bit string, remembering the number of unused bits.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Tag">Expected tag, or null if universal tag is expected.</param>
		/// <returns>Bit string.</returns>
		private static byte[] ReadBitString(AsnReader Reader, Asn1Tag? Tag)
		{
			byte[] Result = Reader.ReadBitString(out int UnusedBits, Tag);

			if (UnusedBits > 0)
				SetUnusedBits(Result, UnusedBits);

			return Result;
		}

		/// <summary>
		/// Tries to read a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBitString(AsnReader Reader, byte[] Default,
			out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.BitString)
			{
				Result = ReadBitString(Reader, null);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBitStringAutomatic(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadBitStringExplicit(Reader, Index, Default, out Result);
				else
					return TryReadBitStringImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadBitString(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBitStringImplicit(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadBitString(Reader, ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBitStringExplicit(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadBitString(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static byte[] ReadBitString(AsnReader Reader)
		{
			return ReadBitString(Reader, null);
		}

		/// <summary>
		/// Reads a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static byte[] ReadBitStringAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadBitStringExplicit(Reader, Index);
				else
					return ReadBitStringImplicit(Reader, Index);
			}
			else
				return ReadBitString(Reader);
		}

		/// <summary>
		/// Reads a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static byte[] ReadBitStringImplicit(AsnReader Reader, int Index)
		{
			return ReadBitString(Reader, ToTag(Index));
		}

		/// <summary>
		/// Reads a bit string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static byte[] ReadBitStringExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadBitString(Inner), Inner);
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBitString(AsnWriter Writer, byte[] Value)
		{
			WriteBitString(Writer, null, Value);
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBitStringImplicit(AsnWriter Writer, int Index, byte[] Value)
		{
			WriteBitString(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBitStringExplicit(AsnWriter Writer, int Index, byte[] Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteBitString(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteBitString(AsnWriter Writer, Asn1Tag? Tag, byte[] Value)
		{
			if (Value is null)
				throw new ArgumentNullException(nameof(Value));

			Writer.WriteBitString(Value, GetUnusedBits(Value), Tag);
		}

		/// <summary>
		/// Writes a bit string value of a type with a named bit list. Trailing zero bits
		/// are removed, as required by DER and CER (X.690, §11.2.2).
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteNamedBitString(AsnWriter Writer, byte[] Value)
		{
			WriteNamedBitString(Writer, null, Value);
		}

		/// <summary>
		/// Writes a bit string value of a type with a named bit list. Trailing zero bits
		/// are removed, as required by DER and CER (X.690, §11.2.2).
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteNamedBitStringImplicit(AsnWriter Writer, int Index, byte[] Value)
		{
			WriteNamedBitString(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a bit string value of a type with a named bit list. Trailing zero bits
		/// are removed, as required by DER and CER (X.690, §11.2.2).
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteNamedBitStringExplicit(AsnWriter Writer, int Index, byte[] Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteNamedBitString(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a bit string value of a type with a named bit list.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteNamedBitString(AsnWriter Writer, Asn1Tag? Tag, byte[] Value)
		{
			if (Value is null)
				throw new ArgumentNullException(nameof(Value));

			if (Writer.RuleSet == AsnEncodingRules.BER)
				WriteBitString(Writer, Tag, Value);
			else
			{
				int c = Value.Length;
				int UnusedBits = GetUnusedBits(Value);
				byte b;

				while (c > 0 && (b = (byte)(Value[c - 1] & (0xff << UnusedBits))) == 0)
				{
					c--;
					UnusedBits = 0;
				}

				if (c == 0)
					Writer.WriteBitString(Array.Empty<byte>(), 0, Tag);
				else
				{
					byte[] Bin = new byte[c];
					Array.Copy(Value, 0, Bin, 0, c);

					b = (byte)(Bin[c - 1] & (0xff << UnusedBits));
					Bin[c - 1] = b;

					UnusedBits = 0;
					while ((b & 1) == 0)
					{
						b >>= 1;
						UnusedBits++;
					}

					Writer.WriteBitString(Bin, UnusedBits, Tag);
				}
			}
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBitString(AsnWriter Writer, Enum Value)
		{
			WriteBitString(Writer, null, Value);
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBitStringImplicit(AsnWriter Writer, int Index, Enum Value)
		{
			WriteBitString(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBitStringExplicit(AsnWriter Writer, int Index, Enum Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteBitString(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a bit string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteBitString(AsnWriter Writer, Asn1Tag? Tag, Enum Value)
		{
			if (Value is null)
				throw new ArgumentNullException(nameof(Value));

			// Named bit list: Bit n (counting from the first bit) is set, if the value
			// includes the flag 2^n.

			Writer.WriteNamedBitList(Value, Tag);
		}

		#endregion

		#region String

		/// <summary>
		/// Checks if a Tag refers to a string type.
		/// </summary>
		/// <param name="Tag">ASN.1 tag</param>
		/// <returns>If the tag represents a string type.</returns>
		public static bool IsString(Asn1Tag Tag)
		{
			if (Tag.TagClass != TagClass.Universal)
				return false;

			switch (Tag.TagValue)
			{
				case (int)UniversalTagNumber.ObjectDescriptor:  // Obsolete
				case (int)UniversalTagNumber.UTF8String:
				case (int)UniversalTagNumber.NumericString:
				case (int)UniversalTagNumber.PrintableString:
				case (int)UniversalTagNumber.TeletexString:     // Same as UniversalTagNumber.T61String:
				case (int)UniversalTagNumber.VideotexString:
				case (int)UniversalTagNumber.IA5String:
				case (int)UniversalTagNumber.GraphicString:
				case (int)UniversalTagNumber.VisibleString:     // Same as UniversalTagNumber.ISO646String:
				case (int)UniversalTagNumber.GeneralString:
				case (int)UniversalTagNumber.UniversalString:
				case (int)UniversalTagNumber.UnrestrictedCharacterString:
				case (int)UniversalTagNumber.BMPString:
					return true;

				default:
					return false;
			}
		}

		/// <summary>
		/// Tries to read a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadString(AsnReader Reader, UniversalTagNumber TagNumber,
			string Default, out string Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			// Only values of the expected string type are accepted. Accepting values of
			// other types would make optional components consume values belonging to
			// the components that follow (e.g. a PrintableString component consuming
			// the value of a following TeletexString component, or the value of a
			// following OCTET STRING component).

			if (Tag.TagClass == TagClass.Universal && Tag.TagValue == (int)TagNumber)
			{
				Result = ReadCharacterString(Reader, TagNumber, null);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadStringAutomatic(AsnReader Reader, int Index,
			UniversalTagNumber TagNumber, string Default, out string Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
				{
					return TryReadStringExplicit(Reader, Index, TagNumber, Default,
						out Result);
				}
				else
				{
					return TryReadStringImplicit(Reader, Index, TagNumber, Default,
						out Result);
				}
			}
			else
				return TryReadString(Reader, TagNumber, Default, out Result);
		}

		/// <summary>
		/// Tries to read a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadStringImplicit(AsnReader Reader, int Index,
			UniversalTagNumber TagNumber, string Default, out string Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadCharacterString(Reader, TagNumber, ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadStringExplicit(AsnReader Reader, int Index,
			UniversalTagNumber TagNumber, string Default, out string Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			if (!TryReadString(Inner, TagNumber, Default, out Result))
				return false;

			if (Inner.HasData)
			{
				StringBuilder sb = new StringBuilder(Result);

				while (Inner.HasData && TryReadString(Inner, TagNumber, null, out Result))
					sb.Append(Result);

				Result = sb.ToString();
			}

			return CheckComplete(true, Inner);
		}

		/// <summary>
		/// Reads a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <returns>Value</returns>
		public static string ReadString(AsnReader Reader, UniversalTagNumber TagNumber)
		{
			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal)
			{
				if (Tag.TagValue == (int)TagNumber)
					return ReadCharacterString(Reader, TagNumber, null);
				else if (Tag.TagValue == (int)UniversalTagNumber.OctetString)
				{
					// String encoded as an OCTET STRING.

					byte[] Encoded = Reader.PeekEncodedValue().ToArray();
					Encoded[0] = (byte)(0x80 | (Tag.IsConstructed ? 0x20 : 0));

					Asn1Tag TemporaryTag = new Asn1Tag(TagClass.ContextSpecific, 0);
					AsnReader ValueReader = new AsnReader(Encoded, Reader.RuleSet);
					string Result = ReadCharacterString(ValueReader, TagNumber, TemporaryTag);

					ValueReader.ThrowIfNotEmpty();
					Reader.ReadEncodedValue();

					return Result;
				}
			}

			throw new AsnContentException("Expected " + TagNumber.ToString() +
				" tag, but read " + Tag.ToString());
		}

		/// <summary>
		/// Reads a character string value of a given type.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">String type.</param>
		/// <param name="Tag">Tag of encoded value, if not the universal tag of the
		/// string type.</param>
		/// <returns>String value.</returns>
		private static string ReadCharacterString(AsnReader Reader, UniversalTagNumber TagNumber,
			Asn1Tag? Tag)
		{
			switch (TagNumber)
			{
				case UniversalTagNumber.UTF8String:
				case UniversalTagNumber.NumericString:
				case UniversalTagNumber.PrintableString:
				case UniversalTagNumber.TeletexString:   // Also T61String.
				case UniversalTagNumber.IA5String:
				case UniversalTagNumber.VisibleString:   // Also ISO646String.
				case UniversalTagNumber.BMPString:
					return Reader.ReadCharacterString(TagNumber, Tag);

				case UniversalTagNumber.UniversalString:

					// UniversalString: four-octet, big-endian Unicode values.

					byte[] Bin = ReadStringOctets(Reader, TagNumber, Tag);

					try
					{
						return universalString.GetString(Bin);
					}
					catch (Exception ex)
					{
						throw new AsnContentException("Invalid UniversalString contents.", ex);
					}

				case UniversalTagNumber.ObjectDescriptor:
				case UniversalTagNumber.VideotexString:
				case UniversalTagNumber.GraphicString:
				case UniversalTagNumber.GeneralString:

					// ISO 2022-based strings: Octets are mapped to characters one by one
					// (ISO/IEC 8859-1), preserving the encoding. Escape sequences are not
					// interpreted.

					return DecodeOctets(ReadStringOctets(Reader, TagNumber, Tag));

				case UniversalTagNumber.UnrestrictedCharacterString:
					throw new NotSupportedException(
						"CHARACTER STRING requires decoding its identification " +
						"and string-value components.");

				default:
					throw new ArgumentOutOfRangeException(nameof(TagNumber), TagNumber,
						"Unsupported character-string type.");
			}
		}

		/// <summary>
		/// Reads the contents octets of a character string not supported natively by
		/// <see cref="AsnReader"/>.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">String type.</param>
		/// <param name="Tag">Tag of encoded value, if not the universal tag of the
		/// string type.</param>
		/// <returns>Contents octets.</returns>
		private static byte[] ReadStringOctets(AsnReader Reader, UniversalTagNumber TagNumber,
			Asn1Tag? Tag)
		{
			Asn1Tag ExpectedTag = Tag ?? new Asn1Tag(TagNumber);
			Asn1Tag EncodedTag = Reader.PeekTag();

			if (!EncodedTag.HasSameClassAndValue(ExpectedTag))
			{
				throw new AsnContentException("Expected " + ExpectedTag.ToString() +
					", but read " + EncodedTag.ToString());
			}

			if (ExpectedTag.TagClass != TagClass.Universal)
				return Reader.ReadOctetString(ExpectedTag);

			// AsnReader only reads octet strings using the OCTET STRING tag, or tags
			// of other classes. The value is therefore read using a temporary tag.

			Asn1Tag TemporaryTag = new Asn1Tag(TagClass.ContextSpecific, 0);
			byte[] Encoded = Retag(Reader.PeekEncodedValue().Span, TemporaryTag);

			AsnReader ValueReader = new AsnReader(Encoded, Reader.RuleSet);
			byte[] Result = ValueReader.ReadOctetString(TemporaryTag);

			ValueReader.ThrowIfNotEmpty();
			Reader.ReadEncodedValue();

			return Result;
		}

		/// <summary>
		/// Writes a character string value of a given type.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="TagNumber">String type.</param>
		/// <param name="Value">String value.</param>
		/// <param name="Tag">Tag to use, if not the universal tag of the string type.</param>
		private static void WriteCharacterString(AsnWriter Writer, UniversalTagNumber TagNumber,
			string Value, Asn1Tag? Tag)
		{
			switch (TagNumber)
			{
				case UniversalTagNumber.UTF8String:
				case UniversalTagNumber.NumericString:
				case UniversalTagNumber.PrintableString:
				case UniversalTagNumber.TeletexString:   // Also T61String.
				case UniversalTagNumber.IA5String:
				case UniversalTagNumber.VisibleString:   // Also ISO646String.
				case UniversalTagNumber.BMPString:
					Writer.WriteCharacterString(TagNumber, Value, Tag);
					break;

				case UniversalTagNumber.UniversalString:
					byte[] Bin;

					try
					{
						Bin = universalString.GetBytes(Value);
					}
					catch (Exception ex)
					{
						throw new ArgumentException("Invalid UniversalString value.",
							nameof(Value), ex);
					}

					WriteStringOctets(Writer, TagNumber, Bin, Tag);
					break;

				case UniversalTagNumber.ObjectDescriptor:
				case UniversalTagNumber.VideotexString:
				case UniversalTagNumber.GraphicString:
				case UniversalTagNumber.GeneralString:
					WriteStringOctets(Writer, TagNumber, EncodeOctets(Value), Tag);
					break;

				case UniversalTagNumber.UnrestrictedCharacterString:
					throw new NotSupportedException(
						"CHARACTER STRING requires encoding its identification " +
						"and string-value components.");

				default:
					throw new ArgumentOutOfRangeException(nameof(TagNumber), TagNumber,
						"Unsupported character-string type.");
			}
		}

		/// <summary>
		/// Writes the contents octets of a character string not supported natively by
		/// <see cref="AsnWriter"/>.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="TagNumber">String type.</param>
		/// <param name="Value">Contents octets.</param>
		/// <param name="Tag">Tag to use, if not the universal tag of the string type.</param>
		private static void WriteStringOctets(AsnWriter Writer, UniversalTagNumber TagNumber,
			byte[] Value, Asn1Tag? Tag)
		{
			if (Tag.HasValue && Tag.Value.TagClass != TagClass.Universal)
			{
				Writer.WriteOctetString(Value, Tag);
				return;
			}

			// AsnWriter only writes octet strings using the OCTET STRING tag, or tags
			// of other classes. The value is therefore written using a temporary tag,
			// which is then replaced.

			AsnWriter Temp = new AsnWriter(Writer.RuleSet);
			Temp.WriteOctetString(Value, new Asn1Tag(TagClass.ContextSpecific, 0));

			Writer.WriteEncodedValue(Retag(Temp.Encode(), Tag ?? new Asn1Tag(TagNumber)));
		}

		/// <summary>
		/// Maps octets to characters, one by one (ISO/IEC 8859-1).
		/// </summary>
		/// <param name="Bin">Octets.</param>
		/// <returns>String.</returns>
		private static string DecodeOctets(byte[] Bin)
		{
			int i, c = Bin.Length;
			char[] Chars = new char[c];

			for (i = 0; i < c; i++)
				Chars[i] = (char)Bin[i];

			return new string(Chars);
		}

		/// <summary>
		/// Maps characters to octets, one by one (ISO/IEC 8859-1).
		/// </summary>
		/// <param name="s">String.</param>
		/// <returns>Octets.</returns>
		private static byte[] EncodeOctets(string s)
		{
			int i, c = s.Length;
			byte[] Bin = new byte[c];
			char ch;

			for (i = 0; i < c; i++)
			{
				ch = s[i];
				if (ch > 255)
				{
					throw new ArgumentException("Character not representable using " +
						"octets: " + ch, nameof(s));
				}

				Bin[i] = (byte)ch;
			}

			return Bin;
		}

		private static readonly UTF32Encoding universalString = new UTF32Encoding(
			bigEndian: true, byteOrderMark: false, throwOnInvalidCharacters: true);

		/// <summary>
		/// Reads a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static string ReadStringAutomatic(AsnReader Reader, int Index,
			UniversalTagNumber TagNumber)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadStringExplicit(Reader, Index, TagNumber);
				else
					return ReadStringImplicit(Reader, Index, TagNumber);
			}
			else
				return ReadString(Reader, TagNumber);
		}

		/// <summary>
		/// Reads a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <returns>Value</returns>
		public static string ReadStringImplicit(AsnReader Reader, int Index,
			UniversalTagNumber TagNumber)
		{
			return ReadCharacterString(Reader, TagNumber, ToTag(Index));
		}

		/// <summary>
		/// Reads a string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="TagNumber">Expected Tag number.</param>
		/// <returns>Value</returns>
		public static string ReadStringExplicit(AsnReader Reader, int Index,
			UniversalTagNumber TagNumber)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			string s = ReadString(Inner, TagNumber);

			if (Inner.HasData)
			{
				StringBuilder sb = new StringBuilder(s);

				while (Inner.HasData)
				{
					s = ReadString(Inner, TagNumber);
					sb.Append(s);
				}

				s = sb.ToString();
			}

			return CheckComplete(s, Inner);
		}

		/// <summary>
		/// Writes a string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="TagNumber">How to encode string.</param>
		public static void WriteString(AsnWriter Writer, string Value,
			UniversalTagNumber TagNumber)
		{
			WriteString(Writer, new Asn1Tag(TagNumber), Value, TagNumber);
		}

		/// <summary>
		/// Writes a string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="TagNumber">How to encode string.</param>
		public static void WriteStringImplicit(AsnWriter Writer, int Index, string Value,
			UniversalTagNumber TagNumber)
		{
			WriteString(Writer, ToTag(Index), Value,
				TagNumber);
		}

		/// <summary>
		/// Writes a string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="TagNumber">How to encode string.</param>
		public static void WriteStringExplicit(AsnWriter Writer, int Index, string Value,
			UniversalTagNumber TagNumber)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteString(Writer, Value, TagNumber);
			}
		}

		/// <summary>
		/// Writes a string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="TagNumber">How to encode string.</param>
		private static void WriteString(AsnWriter Writer, Asn1Tag? Tag, string Value,
			UniversalTagNumber TagNumber)
		{
			if (Value is null)
				throw new ArgumentNullException(nameof(Value));

			WriteCharacterString(Writer, TagNumber, Value, Tag);
		}

		#endregion

		#region Octet String

		/// <summary>
		/// Tries to read a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadOctetString(AsnReader Reader, byte[] Default,
			out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.OctetString)
			{
				Result = Reader.ReadOctetString();
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadOctetStringAutomatic(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadOctetStringExplicit(Reader, Index, Default, out Result);
				else
					return TryReadOctetStringImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadOctetString(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadOctetStringImplicit(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = Reader.ReadOctetString(ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadOctetStringExplicit(AsnReader Reader, int Index,
			byte[] Default, out byte[] Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadOctetString(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static byte[] ReadOctetString(AsnReader Reader)
		{
			return Reader.ReadOctetString();
		}

		/// <summary>
		/// Reads a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static byte[] ReadOctetStringAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadOctetStringExplicit(Reader, Index);
				else
					return ReadOctetStringImplicit(Reader, Index);
			}
			else
				return ReadOctetString(Reader);
		}

		/// <summary>
		/// Reads a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static byte[] ReadOctetStringImplicit(AsnReader Reader, int Index)
		{
			return Reader.ReadOctetString(ToTag(Index));
		}

		/// <summary>
		/// Reads a octet string.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static byte[] ReadOctetStringExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadOctetString(Inner), Inner);
		}

		/// <summary>
		/// Writes a octet string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteOctetString(AsnWriter Writer, byte[] Value)
		{
			WriteOctetString(Writer, null, Value);
		}

		/// <summary>
		/// Writes a octet string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteOctetStringImplicit(AsnWriter Writer, int Index, byte[] Value)
		{
			WriteOctetString(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a octet string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteOctetStringExplicit(AsnWriter Writer, int Index, byte[] Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteOctetString(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a octet string value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteOctetString(AsnWriter Writer, Asn1Tag? Tag, byte[] Value)
		{
			if (Value is null)
				throw new ArgumentNullException(nameof(Value));

			Writer.WriteOctetString(Value, Tag);
		}

		#endregion

		#region Boolean

		/// <summary>
		/// Tries to read a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBoolean(AsnReader Reader, bool? Default, out bool? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Boolean)
			{
				Result = Reader.ReadBoolean();
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBooleanAutomatic(AsnReader Reader, int Index,
			bool? Default, out bool? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadBooleanExplicit(Reader, Index, Default, out Result);
				else
					return TryReadBooleanImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadBoolean(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBooleanImplicit(AsnReader Reader, int Index,
			bool? Default, out bool? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = Reader.ReadBoolean(ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadBooleanExplicit(AsnReader Reader, int Index,
			bool? Default, out bool? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadBoolean(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static bool ReadBoolean(AsnReader Reader)
		{
			return Reader.ReadBoolean();
		}

		/// <summary>
		/// Reads a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static bool ReadBooleanAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadBooleanExplicit(Reader, Index);
				else
					return ReadBooleanImplicit(Reader, Index);
			}
			else
				return ReadBoolean(Reader);
		}

		/// <summary>
		/// Reads a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static bool ReadBooleanImplicit(AsnReader Reader, int Index)
		{
			return Reader.ReadBoolean(ToTag(Index));
		}

		/// <summary>
		/// Reads a Boolean.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static bool ReadBooleanExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadBoolean(Inner), Inner);
		}

		/// <summary>
		/// Writes a Boolean value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBoolean(AsnWriter Writer, bool Value)
		{
			WriteBoolean(Writer, null, Value);
		}

		/// <summary>
		/// Writes a Boolean value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBooleanImplicit(AsnWriter Writer, int Index, bool Value)
		{
			WriteBoolean(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a Boolean value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteBooleanExplicit(AsnWriter Writer, int Index, bool Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteBoolean(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a Boolean value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteBoolean(AsnWriter Writer, Asn1Tag? Tag, bool Value)
		{
			Writer.WriteBoolean(Value, Tag);
		}

		#endregion

		#region Time types

		/// <summary>
		/// Reads the value notation of a value of the TIME type, or one of the useful
		/// time types (DATE, TIME-OF-DAY, DATE-TIME, DURATION). It is encoded as a
		/// primitive UTF-8 string (X.690, §8.26).
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">Universal tag number of the type.</param>
		/// <param name="Tag">Tag of encoded value, if not the universal tag of the
		/// type.</param>
		/// <returns>Encoded value notation.</returns>
		private static string ReadTimeString(AsnReader Reader, UniversalTagNumber TagNumber,
			Asn1Tag? Tag)
		{
			byte[] Bin = ReadStringOctets(Reader, TagNumber, Tag);

			try
			{
				return strictUtf8.GetString(Bin);
			}
			catch (Exception ex)
			{
				throw new AsnContentException("Invalid " + TagNumber.ToString() + " contents.", ex);
			}
		}

		private static readonly UTF8Encoding strictUtf8 = new UTF8Encoding(false, true);

		/// <summary>
		/// Writes the value notation of a value of the TIME type, or one of the useful
		/// time types (DATE, TIME-OF-DAY, DATE-TIME, DURATION), as a primitive UTF-8
		/// string (X.690, §8.26).
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="TagNumber">Universal tag number of the type.</param>
		/// <param name="Value">Encoded value notation.</param>
		/// <param name="Tag">Tag to use, if not the universal tag of the type.</param>
		private static void WriteTimeString(AsnWriter Writer, UniversalTagNumber TagNumber,
			string Value, Asn1Tag? Tag)
		{
			AsnWriter Temp = new AsnWriter(AsnEncodingRules.BER);   // Primitive encoding
			Temp.WriteOctetString(strictUtf8.GetBytes(Value), new Asn1Tag(TagClass.ContextSpecific, 0));

			Writer.WriteEncodedValue(Retag(Temp.Encode(), Tag ?? new Asn1Tag(TagNumber)));
		}

		/// <summary>
		/// Replaces the tag of an encoded value. The primitive/constructed flag of the
		/// encoding is kept.
		/// </summary>
		/// <param name="Encoding">Encoded value, including tag and length.</param>
		/// <param name="Tag">New tag.</param>
		/// <returns>Encoded value, using the new tag.</returns>
		private static byte[] Retag(ReadOnlySpan<byte> Encoding, Asn1Tag Tag)
		{
			Asn1Tag EncodedTag = Asn1Tag.Decode(Encoding, out int TagLength);
			Asn1Tag NewTag = new Asn1Tag(Tag.TagClass, Tag.TagValue, EncodedTag.IsConstructed);
			int NewTagLength = NewTag.CalculateEncodedSize();
			byte[] Bin = new byte[NewTagLength + Encoding.Length - TagLength];

			NewTag.Encode(Bin);
			Encoding.Slice(TagLength).CopyTo(new Span<byte>(Bin, NewTagLength, Bin.Length - NewTagLength));

			return Bin;
		}

		/// <summary>
		/// Checks if a string only contains decimal digits.
		/// </summary>
		/// <param name="s">String</param>
		/// <returns>If the string only contains decimal digits.</returns>
		private static bool IsDigits(string s)
		{
			foreach (char ch in s)
			{
				if (ch < '0' || ch > '9')
					return false;
			}

			return true;
		}

		/// <summary>
		/// Parses an encoded DATE value: YYYYMMDD, i.e. the value notation without
		/// hyphens (X.680, §38.4.1; X.690, §8.26.2).
		/// </summary>
		/// <param name="s">Encoded value.</param>
		/// <returns>Date.</returns>
		private static DateTime ParseDate(string s)
		{
			if (s.Length == 8 && IsDigits(s))
			{
				try
				{
					return new DateTime(
						int.Parse(s.Substring(0, 4), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(4, 2), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(6, 2), CultureInfo.InvariantCulture));
				}
				catch (ArgumentOutOfRangeException)
				{
					// Invalid date.
				}
			}

			throw new AsnContentException("Invalid DATE value: " + s);
		}

		/// <summary>
		/// Formats a DATE value for encoding: YYYYMMDD (X.690, §8.26.2).
		/// </summary>
		/// <param name="Value">Date.</param>
		/// <returns>Encoded value.</returns>
		private static string FormatDate(DateTime Value)
		{
			if (Value.TimeOfDay != TimeSpan.Zero)
				throw new ArgumentException("DATE values cannot contain a time of day.", nameof(Value));

			return Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Parses an encoded TIME-OF-DAY value: HHMMSS, i.e. the value notation without
		/// colons (X.680, §38.4.2; X.690, §8.26.3).
		/// </summary>
		/// <param name="s">Encoded value.</param>
		/// <returns>Time of day.</returns>
		private static TimeSpan ParseTimeOfDay(string s)
		{
			if (s.Length == 6 && IsDigits(s))
			{
				int Hour = int.Parse(s.Substring(0, 2), CultureInfo.InvariantCulture);
				int Minute = int.Parse(s.Substring(2, 2), CultureInfo.InvariantCulture);
				int Second = int.Parse(s.Substring(4, 2), CultureInfo.InvariantCulture);

				if (Hour < 24 && Minute < 60 && Second < 60)
					return new TimeSpan(Hour, Minute, Second);
			}

			throw new AsnContentException("Invalid TIME-OF-DAY value: " + s);
		}

		/// <summary>
		/// Formats a TIME-OF-DAY value for encoding: HHMMSS (X.690, §8.26.3).
		/// </summary>
		/// <param name="Value">Time of day.</param>
		/// <returns>Encoded value.</returns>
		private static string FormatTimeOfDay(TimeSpan Value)
		{
			if (Value < TimeSpan.Zero || Value.Days > 0 || Value.Ticks % TimeSpan.TicksPerSecond != 0)
			{
				throw new ArgumentException("TIME-OF-DAY values must be a whole number of " +
					"seconds within a day.", nameof(Value));
			}

			return Value.Hours.ToString("D2", CultureInfo.InvariantCulture) +
				Value.Minutes.ToString("D2", CultureInfo.InvariantCulture) +
				Value.Seconds.ToString("D2", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Parses an encoded DATE-TIME value: YYYYMMDDHHMMSS, i.e. the value notation
		/// without hyphens, colons and T (X.680, §38.4.3; X.690, §8.26.4).
		/// </summary>
		/// <param name="s">Encoded value.</param>
		/// <returns>Date and time.</returns>
		private static DateTime ParseDateTime(string s)
		{
			if (s.Length == 14 && IsDigits(s))
			{
				try
				{
					return new DateTime(
						int.Parse(s.Substring(0, 4), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(4, 2), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(6, 2), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(8, 2), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(10, 2), CultureInfo.InvariantCulture),
						int.Parse(s.Substring(12, 2), CultureInfo.InvariantCulture));
				}
				catch (ArgumentOutOfRangeException)
				{
					// Invalid date or time.
				}
			}

			throw new AsnContentException("Invalid DATE-TIME value: " + s);
		}

		/// <summary>
		/// Formats a DATE-TIME value for encoding: YYYYMMDDHHMMSS (X.690, §8.26.4).
		/// </summary>
		/// <param name="Value">Date and time.</param>
		/// <returns>Encoded value.</returns>
		private static string FormatDateTime(DateTime Value)
		{
			if (Value.Ticks % TimeSpan.TicksPerSecond != 0)
			{
				throw new ArgumentException("DATE-TIME values cannot contain fractions of seconds.",
					nameof(Value));
			}

			return Value.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Parses an encoded DURATION value: The ISO 8601 duration, without the leading P
		/// (X.680, §38.4.4; X.690, §8.26.5). Weeks are converted to days. Fractions are
		/// only supported for the number of seconds.
		/// </summary>
		/// <param name="s">Encoded value.</param>
		/// <returns>Duration.</returns>
		private static Duration ParseDuration(string s)
		{
			int Years = 0, Months = 0, Days = 0, Hours = 0, Minutes = 0;
			double Seconds = 0;
			bool TimePart = false;
			bool Empty = true;
			bool TimeEmpty = false;
			int NextComponent = 0;
			int i = 0, j, c = s.Length;
			char ch;

			while (i < c)
			{
				if (s[i] == 'T' && !TimePart)
				{
					TimePart = true;
					TimeEmpty = true;
					i++;
					continue;
				}

				j = i;
				while (j < c && ((ch = s[j]) >= '0' && ch <= '9' || ch == '.' || ch == ','))
					j++;

				if (j == i || j >= c)
					throw new AsnContentException("Invalid DURATION value: " + s);

				string Number = s.Substring(i, j - i).Replace(',', '.');
				bool Fraction = Number.IndexOf('.') >= 0;

				// Components: Y, M, W, D, followed by T and H, M, S, in that order.

				int Component = TimePart ? "HMS".IndexOf(s[j]) : "YMWD".IndexOf(s[j]);
				if (Component < 0)
					throw new AsnContentException("Invalid DURATION value: " + s);

				if (TimePart)
					Component += 4;

				if (Component < NextComponent)
					throw new AsnContentException("Invalid DURATION value: " + s);

				NextComponent = Component + 1;
				i = j + 1;
				Empty = false;
				TimeEmpty = false;

				if (Component == 6)   // Seconds
				{
					if (!double.TryParse(Number, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out Seconds))
						throw new AsnContentException("Invalid DURATION value: " + s);

					continue;
				}

				if (Fraction || !int.TryParse(Number, NumberStyles.None, CultureInfo.InvariantCulture, out int n))
					throw new AsnContentException("Unsupported DURATION value: " + s);

				switch (Component)
				{
					case 0: Years = n; break;
					case 1: Months = n; break;
					case 2: Days += 7 * n; break;
					case 3: Days += n; break;
					case 4: Hours = n; break;
					case 5: Minutes = n; break;
				}
			}

			if (Empty || TimeEmpty)
				throw new AsnContentException("Invalid DURATION value: " + s);

			return new Duration(false, Years, Months, Days, Hours, Minutes, Seconds);
		}

		/// <summary>
		/// Formats a DURATION value for encoding: The ISO 8601 duration, without the
		/// leading P (X.690, §8.26.5). Components with zero values are omitted
		/// (X.690, §11.9). A zero duration is encoded as T0S.
		/// </summary>
		/// <param name="Value">Duration.</param>
		/// <returns>Encoded value.</returns>
		private static string FormatDuration(Duration Value)
		{
			if (Value.Negation || Value.Years < 0 || Value.Months < 0 || Value.Days < 0 ||
				Value.Hours < 0 || Value.Minutes < 0 || Value.Seconds < 0 ||
				double.IsNaN(Value.Seconds) || double.IsInfinity(Value.Seconds))
			{
				throw new ArgumentException("DURATION values cannot be negative.", nameof(Value));
			}

			StringBuilder sb = new StringBuilder();

			if (Value.Years > 0)
			{
				sb.Append(Value.Years.ToString(CultureInfo.InvariantCulture));
				sb.Append('Y');
			}

			if (Value.Months > 0)
			{
				sb.Append(Value.Months.ToString(CultureInfo.InvariantCulture));
				sb.Append('M');
			}

			if (Value.Days > 0)
			{
				sb.Append(Value.Days.ToString(CultureInfo.InvariantCulture));
				sb.Append('D');
			}

			if (Value.Hours > 0 || Value.Minutes > 0 || Value.Seconds > 0 || sb.Length == 0)
			{
				sb.Append('T');

				if (Value.Hours > 0)
				{
					sb.Append(Value.Hours.ToString(CultureInfo.InvariantCulture));
					sb.Append('H');
				}

				if (Value.Minutes > 0)
				{
					sb.Append(Value.Minutes.ToString(CultureInfo.InvariantCulture));
					sb.Append('M');
				}

				if (Value.Seconds > 0 || (Value.Hours == 0 && Value.Minutes == 0))
				{
					sb.Append(((decimal)Value.Seconds).ToString(CultureInfo.InvariantCulture));
					sb.Append('S');
				}
			}

			return sb.ToString();
		}

		#endregion

		#region Date

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDate(AsnReader Reader, DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Date)
			{
				Result = ReadDate(Reader);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateAutomatic(AsnReader Reader, int Index,
			DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadDateExplicit(Reader, Index, Default, out Result);
				else
					return TryReadDateImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadDate(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateImplicit(AsnReader Reader, int Index,
			DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadDateImplicit(Reader, Index);
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateExplicit(AsnReader Reader, int Index,
			DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadDate(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static DateTime ReadDate(AsnReader Reader)
		{
			return ParseDate(ReadTimeString(Reader, UniversalTagNumber.Date, null));
		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadDateExplicit(Reader, Index);
				else
					return ReadDateImplicit(Reader, Index);
			}
			else
				return ReadDate(Reader);
		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateImplicit(AsnReader Reader, int Index)
		{
			return ParseDate(ReadTimeString(Reader, UniversalTagNumber.Date, ToTag(Index)));
		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadDate(Inner), Inner);
		}

		/// <summary>
		/// Writes a date value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDate(AsnWriter Writer, DateTime Value)
		{
			WriteDate(Writer, null, Value);
		}

		/// <summary>
		/// Writes a date value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDateImplicit(AsnWriter Writer, int Index, DateTime Value)
		{
			WriteDate(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a date value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDateExplicit(AsnWriter Writer, int Index, DateTime Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteDate(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a date value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteDate(AsnWriter Writer, Asn1Tag? Tag, DateTime Value)
		{
			WriteTimeString(Writer, UniversalTagNumber.Date, FormatDate(Value), Tag);
		}

		#endregion

		#region Date and Time

		/// <summary>
		/// Tries to read a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateTime(AsnReader Reader, DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.DateTime)
			{
				Result = ReadDateTime(Reader);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateTimeAutomatic(AsnReader Reader, int Index,
			DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadDateTimeExplicit(Reader, Index, Default, out Result);
				else
					return TryReadDateTimeImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadDateTime(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateTimeImplicit(AsnReader Reader, int Index,
			DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadDateTimeImplicit(Reader, Index);
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDateTimeExplicit(AsnReader Reader, int Index,
			DateTime? Default, out DateTime? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadDateTime(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateTime(AsnReader Reader)
		{
			return ParseDateTime(ReadTimeString(Reader, UniversalTagNumber.DateTime, null));
		}

		/// <summary>
		/// Reads a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateTimeAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadDateTimeExplicit(Reader, Index);
				else
					return ReadDateTimeImplicit(Reader, Index);
			}
			else
				return ReadDateTime(Reader);
		}

		/// <summary>
		/// Reads a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateTimeImplicit(AsnReader Reader, int Index)
		{
			return ParseDateTime(ReadTimeString(Reader, UniversalTagNumber.DateTime, ToTag(Index)));
		}

		/// <summary>
		/// Reads a date and time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTime ReadDateTimeExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadDateTime(Inner), Inner);
		}

		/// <summary>
		/// Writes a date and time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDateTime(AsnWriter Writer, DateTime Value)
		{
			WriteDateTime(Writer, null, Value);
		}

		/// <summary>
		/// Writes a date and time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDateTimeImplicit(AsnWriter Writer, int Index, DateTime Value)
		{
			WriteDateTime(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a date and time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDateTimeExplicit(AsnWriter Writer, int Index, DateTime Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteDateTime(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a date and time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteDateTime(AsnWriter Writer, Asn1Tag? Tag, DateTime Value)
		{
			WriteTimeString(Writer, UniversalTagNumber.DateTime, FormatDateTime(Value), Tag);
		}

		#endregion

		#region Duration

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDuration(AsnReader Reader, Duration? Default,
			out Duration? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Duration)
			{
				Result = ReadDuration(Reader);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDurationAutomatic(AsnReader Reader, int Index,
			Duration? Default, out Duration? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadDurationExplicit(Reader, Index, Default, out Result);
				else
					return TryReadDurationImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadDuration(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDurationImplicit(AsnReader Reader, int Index,
			Duration? Default, out Duration? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadDurationImplicit(Reader, Index);
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadDurationExplicit(AsnReader Reader, int Index,
			Duration? Default, out Duration? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadDuration(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static Duration ReadDuration(AsnReader Reader)
		{
			return ParseDuration(ReadTimeString(Reader, UniversalTagNumber.Duration, null));
		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static Duration ReadDurationAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadDurationExplicit(Reader, Index);
				else
					return ReadDurationImplicit(Reader, Index);
			}
			else
				return ReadDuration(Reader);
		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static Duration ReadDurationImplicit(AsnReader Reader, int Index)
		{
			return ParseDuration(ReadTimeString(Reader, UniversalTagNumber.Duration, ToTag(Index)));
		}

		/// <summary>
		/// Reads a date.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static Duration ReadDurationExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadDuration(Inner), Inner);
		}

		/// <summary>
		/// Writes a duration value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDuration(AsnWriter Writer, Duration Value)
		{
			WriteDuration(Writer, null, Value);
		}

		/// <summary>
		/// Writes a duration value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDurationImplicit(AsnWriter Writer, int Index, Duration Value)
		{
			WriteDuration(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a duration value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteDurationExplicit(AsnWriter Writer, int Index, Duration Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteDuration(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a duration value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteDuration(AsnWriter Writer, Asn1Tag? Tag, Duration Value)
		{
			WriteTimeString(Writer, UniversalTagNumber.Duration, FormatDuration(Value), Tag);
		}

		#endregion

		#region Generalized Time

		/// <summary>
		/// Tries to read a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadGeneralizedTime(AsnReader Reader, DateTimeOffset? Default,
			out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.GeneralizedTime)
			{
				Result = Reader.ReadGeneralizedTime();
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadGeneralizedTimeAutomatic(AsnReader Reader, int Index,
			DateTimeOffset? Default, out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadGeneralizedTimeExplicit(Reader, Index, Default, out Result);
				else
					return TryReadGeneralizedTimeImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadGeneralizedTime(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadGeneralizedTimeImplicit(AsnReader Reader, int Index,
			DateTimeOffset? Default, out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = Reader.ReadGeneralizedTime(ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadGeneralizedTimeExplicit(AsnReader Reader, int Index,
			DateTimeOffset? Default, out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadGeneralizedTime(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadGeneralizedTime(AsnReader Reader)
		{
			return Reader.ReadGeneralizedTime();
		}

		/// <summary>
		/// Reads a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadGeneralizedTimeAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadGeneralizedTimeExplicit(Reader, Index);
				else
					return ReadGeneralizedTimeImplicit(Reader, Index);
			}
			else
				return ReadGeneralizedTime(Reader);
		}

		/// <summary>
		/// Reads a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadGeneralizedTimeImplicit(AsnReader Reader, int Index)
		{
			return Reader.ReadGeneralizedTime(ToTag(Index));
		}

		/// <summary>
		/// Reads a generalized time.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadGeneralizedTimeExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadGeneralizedTime(Inner), Inner);
		}

		/// <summary>
		/// Writes a generalized time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteGeneralizedTime(AsnWriter Writer, DateTimeOffset Value)
		{
			WriteGeneralizedTime(Writer, null, Value);
		}

		/// <summary>
		/// Writes a generalized time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteGeneralizedTimeImplicit(AsnWriter Writer, int Index, DateTimeOffset Value)
		{
			WriteGeneralizedTime(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a generalized time value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteGeneralizedTimeExplicit(AsnWriter Writer, int Index, DateTimeOffset Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteGeneralizedTime(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a generalized time value. The value is written in UTC, with the
		/// fractions of seconds that are present in the value (X.690, §11.7).
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteGeneralizedTime(AsnWriter Writer, Asn1Tag? Tag, DateTimeOffset Value)
		{
			Writer.WriteGeneralizedTime(Value, false, Tag);
		}

		#endregion

		#region Integer

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadInteger(AsnReader Reader, BigInteger? Default,
			out BigInteger? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Integer)
			{
				Result = Reader.ReadInteger();
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadIntegerAutomatic(AsnReader Reader, int Index,
			BigInteger? Default, out BigInteger? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadIntegerExplicit(Reader, Index, Default, out Result);
				else
					return TryReadIntegerImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadInteger(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadIntegerImplicit(AsnReader Reader, int Index,
			BigInteger? Default, out BigInteger? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = Reader.ReadInteger(ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadIntegerExplicit(AsnReader Reader, int Index,
			BigInteger? Default, out BigInteger? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadInteger(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static BigInteger ReadInteger(AsnReader Reader)
		{
			return Reader.ReadInteger();
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static BigInteger ReadIntegerAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadIntegerExplicit(Reader, Index);
				else
					return ReadIntegerImplicit(Reader, Index);
			}
			else
				return ReadInteger(Reader);
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static BigInteger ReadIntegerImplicit(AsnReader Reader, int Index)
		{
			return Reader.ReadInteger(ToTag(Index));
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static BigInteger ReadIntegerExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadInteger(Inner), Inner);
		}

		/// <summary>
		/// Writes an integer value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteInteger(AsnWriter Writer, BigInteger Value)
		{
			WriteInteger(Writer, null, Value);
		}

		/// <summary>
		/// Writes an integer value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteIntegerImplicit(AsnWriter Writer, int Index, BigInteger Value)
		{
			WriteInteger(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes an integer value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteIntegerExplicit(AsnWriter Writer, int Index, BigInteger Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteInteger(Writer, Value);
			}
		}

		/// <summary>
		/// Writes an integer value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteInteger(AsnWriter Writer, Asn1Tag? Tag, BigInteger Value)
		{
			Writer.WriteInteger(Value, Tag);
		}

		#endregion

		#region Null

		/// <summary>
		/// Tries to read a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Result">Null result value: <see cref="DBNull.Value"/> if the
		/// value is present, null if absent.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadNull(AsnReader Reader, out object Result)
		{
			Result = null;

			if (!Reader.HasData)
				return false;

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Null)
			{
				Reader.ReadNull();
				Result = DBNull.Value;   // null represents absent values.
				return true;
			}
			else
				return false;
		}

		/// <summary>
		/// Tries to read a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Result">Null result value.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadNullAutomatic(AsnReader Reader, int Index,
			out object Result)
		{
			if (!Reader.HasData)
			{
				Result = null;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadNullExplicit(Reader, Index, out Result);
				else
					return TryReadNullImplicit(Reader, Index, out Result);
			}
			else
				return TryReadNull(Reader, out Result);
		}

		/// <summary>
		/// Tries to read a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Result">Null result value.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadNullImplicit(AsnReader Reader, int Index,
			out object Result)
		{
			Result = null;

			if (!Reader.HasData)
				return false;

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				return false;
			}

			try
			{
				Reader.ReadNull(ToTag(Index));
				Result = DBNull.Value;   // null represents absent values.
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		/// <summary>
		/// Tries to read a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Result">Null result value.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadNullExplicit(AsnReader Reader, int Index,
			out object Result)
		{
			Result = null;

			if (!Reader.HasData)
				return false;

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadNull(Inner, out Result), Inner);

		}

		/// <summary>
		/// Reads a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns><see cref="DBNull.Value"/>, representing the Null value.</returns>
		public static object ReadNull(AsnReader Reader)
		{
			Reader.ReadNull();
			return DBNull.Value;   // null represents absent values.
		}

		/// <summary>
		/// Reads a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static object ReadNullAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadNullExplicit(Reader, Index);
				else
					return ReadNullImplicit(Reader, Index);
			}
			else
				return ReadNull(Reader);
		}

		/// <summary>
		/// Reads a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static object ReadNullImplicit(AsnReader Reader, int Index)
		{
			Reader.ReadNull(ToTag(Index));
			return DBNull.Value;   // null represents absent values.
		}

		/// <summary>
		/// Reads a Null value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static object ReadNullExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadNull(Inner), Inner);
		}

		/// <summary>
		/// Writes a null value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		public static void WriteNull(AsnWriter Writer)
		{
			WriteNull(Writer, null);
		}

		/// <summary>
		/// Writes a null value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		public static void WriteNullImplicit(AsnWriter Writer, int Index)
		{
			WriteNull(Writer, ToTag(Index));
		}

		/// <summary>
		/// Writes a null value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		public static void WriteNullExplicit(AsnWriter Writer, int Index)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteNull(Writer);
			}
		}

		/// <summary>
		/// Writes a null value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		private static void WriteNull(AsnWriter Writer, Asn1Tag? Tag)
		{
			Writer.WriteNull(Tag);
		}

		#endregion

		#region Object Identifier

		/// <summary>
		/// Tries to read an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadObjectId(AsnReader Reader, ObjectId Default,
			out ObjectId Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.ObjectIdentifier)
			{
				Result = new ObjectId(Reader.ReadObjectIdentifier());
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadObjectIdAutomatic(AsnReader Reader, int Index,
			ObjectId Default, out ObjectId Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadObjectIdExplicit(Reader, Index, Default, out Result);
				else
					return TryReadObjectIdImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadObjectId(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadObjectIdImplicit(AsnReader Reader, int Index,
			ObjectId Default, out ObjectId Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = new ObjectId(Reader.ReadObjectIdentifier(
					ToTag(Index)));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadObjectIdExplicit(AsnReader Reader, int Index,
			ObjectId Default, out ObjectId Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadObjectId(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static ObjectId ReadObjectId(AsnReader Reader)
		{
			return new ObjectId(Reader.ReadObjectIdentifier());
		}

		/// <summary>
		/// Reads an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static ObjectId ReadObjectIdAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadObjectIdExplicit(Reader, Index);
				else
					return ReadObjectIdImplicit(Reader, Index);
			}
			else
				return ReadObjectId(Reader);
		}

		/// <summary>
		/// Reads an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static ObjectId ReadObjectIdImplicit(AsnReader Reader, int Index)
		{
			return new ObjectId(Reader.ReadObjectIdentifier(
				ToTag(Index)));
		}

		/// <summary>
		/// Reads an object identifier.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static ObjectId ReadObjectIdExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadObjectId(Inner), Inner);
		}

		/// <summary>
		/// Writes an object identifier value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteObjectId(AsnWriter Writer, ObjectId Value)
		{
			WriteObjectId(Writer, null, Value);
		}

		/// <summary>
		/// Writes an object identifier value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteObjectIdImplicit(AsnWriter Writer, int Index, ObjectId Value)
		{
			WriteObjectId(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes an object identifier value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteObjectIdExplicit(AsnWriter Writer, int Index, ObjectId Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteObjectId(Writer, Value);
			}
		}

		/// <summary>
		/// Writes an object identifier value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteObjectId(AsnWriter Writer, Asn1Tag? Tag, ObjectId Value)
		{
			Writer.WriteObjectIdentifier(Value.Oid, Tag);
		}

		#endregion

		#region Real

		/// <summary>
		/// Tries to read a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadReal(AsnReader Reader, double? Default,
			out double? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Real)
			{
				Result = ReadReal(Reader);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadRealAutomatic(AsnReader Reader, int Index,
			double? Default, out double? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadRealExplicit(Reader, Index, Default, out Result);
				else
					return TryReadRealImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadReal(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadRealImplicit(AsnReader Reader, int Index, double? Default,
			out double? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadRealImplicit(Reader, Index);
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadRealExplicit(AsnReader Reader, int Index,
			double? Default, out double? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadReal(Inner, Default, out Result), Inner);
		}

		/// <summary>
		/// Reads a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static double ReadReal(AsnReader Reader)
		{
			return ReadReal(Reader, null);
		}

		/// <summary>
		/// Reads a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static double ReadRealAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadRealExplicit(Reader, Index);
				else
					return ReadRealImplicit(Reader, Index);
			}
			else
				return ReadReal(Reader);
		}

		/// <summary>
		/// Reads a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static double ReadRealImplicit(AsnReader Reader, int Index)
		{
			return ReadReal(Reader, ToTag(Index));
		}

		/// <summary>
		/// Reads a floating-point value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static double ReadRealExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadReal(Inner), Inner);
		}

		/// <summary>
		/// Writes a floating-point value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteReal(AsnWriter Writer, double Value)
		{
			WriteReal(Writer, null, Value);
		}

		/// <summary>
		/// Writes a floating-point value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteRealImplicit(AsnWriter Writer, int Index, double Value)
		{
			WriteReal(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a floating-point value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteRealExplicit(AsnWriter Writer, int Index, double Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteReal(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a floating-point value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteReal(AsnWriter Writer, Asn1Tag? Tag, double Value)
		{
			byte[] Contents = EncodeReal(Value);
			AsnWriter Temp = new AsnWriter(AsnEncodingRules.BER);

			Temp.WriteOctetString(Contents, new Asn1Tag(TagClass.ContextSpecific, 0));

			Writer.WriteEncodedValue(Retag(Temp.Encode(), Tag ?? new Asn1Tag(UniversalTagNumber.Real)));
		}

		/// <summary>
		/// Reads a real value.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Tag">Tag of encoded value, if not the universal REAL tag.</param>
		/// <returns>Value</returns>
		private static double ReadReal(AsnReader Reader, Asn1Tag? Tag)
		{
			Asn1Tag ExpectedTag = Tag ?? new Asn1Tag(UniversalTagNumber.Real);
			Asn1Tag EncodedTag = Reader.PeekTag();

			if (!EncodedTag.HasSameClassAndValue(ExpectedTag) || EncodedTag.IsConstructed)
			{
				throw new AsnContentException("Expected primitive " + ExpectedTag.ToString() +
					", but read " + EncodedTag.ToString());
			}

			byte[] Encoded = Retag(Reader.PeekEncodedValue().Span, new Asn1Tag(TagClass.ContextSpecific, 0));
			AsnReader ValueReader = new AsnReader(Encoded, Reader.RuleSet);
			byte[] Contents = ValueReader.ReadOctetString(new Asn1Tag(TagClass.ContextSpecific, 0));

			double Result = DecodeReal(Contents);
			Reader.ReadEncodedValue();

			return Result;
		}

		/// <summary>
		/// Decodes the contents octets of a real value (X.690, §8.5).
		/// </summary>
		/// <param name="Contents">Contents octets.</param>
		/// <returns>Real value.</returns>
		private static double DecodeReal(byte[] Contents)
		{
			int c = Contents.Length;

			if (c == 0)
				return 0.0;

			byte b = Contents[0];

			if ((b & 0x80) != 0)
			{
				// Binary encoding (§8.5.7)

				bool Negative = (b & 0x40) != 0;
				int Base;

				switch ((b >> 4) & 3)
				{
					case 0: Base = 1; break;   // log2(2)
					case 1: Base = 3; break;   // log2(8)
					case 2: Base = 4; break;   // log2(16)
					default: throw new AsnContentException("Reserved REAL base.");
				}

				int F = (b >> 2) & 3;
				int ExponentLength;
				int Pos = 1;

				switch (b & 3)
				{
					case 0: ExponentLength = 1; break;
					case 1: ExponentLength = 2; break;
					case 2: ExponentLength = 3; break;
					default:
						if (c < 2)
							throw new AsnContentException("Invalid REAL encoding.");

						ExponentLength = Contents[Pos++];
						break;
				}

				if (ExponentLength == 0 || Pos + ExponentLength > c)
					throw new AsnContentException("Invalid REAL encoding.");

				byte[] Bin = new byte[ExponentLength];
				Array.Copy(Contents, Pos, Bin, 0, ExponentLength);
				Pos += ExponentLength;

				BigInteger Exponent = ToBigInteger(Bin);

				Bin = new byte[c - Pos + 1];   // Unsigned: Extra leading zero octet.
				Array.Copy(Contents, Pos, Bin, 1, c - Pos);
				BigInteger Mantissa = ToBigInteger(Bin);

				if (Mantissa.IsZero)
					return Negative ? -0.0 : 0.0;

				// Value = M * 2^F * B^E = M * 2^(F + log2(B) * E)

				BigInteger Exponent2 = Exponent * Base + F;
				double Result;

				// Keep the 64 most significant bits of the mantissa, to avoid overflow
				// when converting to double. (The result is rounded to 53 bits anyway.)

				int Bits = (int)Math.Ceiling(BigInteger.Log(Mantissa, 2) + 1e-9);
				if (Bits > 64)
				{
					int Shift = Bits - 64;
					Mantissa >>= Shift;
					Exponent2 += Shift;
				}

				if (Exponent2 > 4096)
					Result = double.PositiveInfinity;
				else if (Exponent2 < -4096)
					Result = 0.0;
				else
					Result = ScaleB((double)Mantissa, (int)Exponent2);

				return Negative ? -Result : Result;
			}
			else if ((b & 0x40) != 0)
			{
				// Special real values (§8.5.9)

				if (c != 1)
					throw new AsnContentException("Invalid REAL encoding.");

				switch (b)
				{
					case 0x40: return double.PositiveInfinity;
					case 0x41: return double.NegativeInfinity;
					case 0x42: return double.NaN;
					case 0x43: return -0.0;
					default: throw new AsnContentException("Reserved special REAL value.");
				}
			}
			else
			{
				// Decimal encoding (§8.5.8): ISO 6093 NR1, NR2 or NR3 form.

				switch (b & 0x3f)
				{
					case 1:
					case 2:
					case 3:
						break;

					default:
						throw new AsnContentException("Reserved decimal REAL encoding.");
				}

				string s = Encoding.ASCII.GetString(Contents, 1, c - 1).Trim().Replace(',', '.');

				if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double Result))
					throw new AsnContentException("Invalid decimal REAL value: " + s);

				return Result;
			}
		}

		/// <summary>
		/// Encodes a real value, using binary encoding with base 2, as required by
		/// CER and DER: the mantissa is either zero or odd, and the exponent is encoded
		/// using the minimum number of octets (X.690, §8.5 and §11.3).
		/// </summary>
		/// <param name="Value">Real value.</param>
		/// <returns>Contents octets.</returns>
		private static byte[] EncodeReal(double Value)
		{
			if (double.IsNaN(Value))
				return new byte[] { 0x42 };
			else if (double.IsPositiveInfinity(Value))
				return new byte[] { 0x40 };
			else if (double.IsNegativeInfinity(Value))
				return new byte[] { 0x41 };

			long Bits = BitConverter.DoubleToInt64Bits(Value);
			bool Negative = Bits < 0;
			int BiasedExponent = (int)((Bits >> 52) & 0x7ff);
			long Mantissa = Bits & 0xfffffffffffffL;
			int Exponent;

			if (BiasedExponent == 0)
			{
				if (Mantissa == 0)
					return Negative ? new byte[] { 0x43 } : new byte[0];   // Minus zero, or zero.

				Exponent = -1074;   // Subnormal number
			}
			else
			{
				Mantissa |= 1L << 52;
				Exponent = BiasedExponent - 1075;
			}

			while ((Mantissa & 1) == 0)
			{
				Mantissa >>= 1;
				Exponent++;
			}

			byte[] ExponentBin = new BigInteger(Exponent).ToByteArray();   // Little endian, two's complement, minimal.
			byte[] MantissaBin = new BigInteger(Mantissa).ToByteArray();   // Little endian, may contain a leading zero.
			int MantissaLength = MantissaBin.Length;

			if (MantissaLength > 1 && MantissaBin[MantissaLength - 1] == 0)
				MantissaLength--;

			int ExponentLength = ExponentBin.Length;   // 1 or 2 octets, for double values.
			byte[] Result = new byte[1 + ExponentLength + MantissaLength];
			int i, Pos = 1;

			Result[0] = (byte)(0x80 | (Negative ? 0x40 : 0) | (ExponentLength - 1));

			for (i = ExponentLength - 1; i >= 0; i--)
				Result[Pos++] = ExponentBin[i];

			for (i = MantissaLength - 1; i >= 0; i--)
				Result[Pos++] = MantissaBin[i];

			return Result;
		}

		/// <summary>
		/// Computes x*2^n.
		/// </summary>
		/// <param name="x">Value</param>
		/// <param name="n">Power of 2.</param>
		/// <returns>x*2^n</returns>
		private static double ScaleB(double x, int n)
		{
			while (n > 1000)
			{
				x *= Math.Pow(2, 1000);
				n -= 1000;
			}

			while (n < -1000)
			{
				x *= Math.Pow(2, -1000);
				n += 1000;
			}

			return x * Math.Pow(2, n);
		}

		#endregion

		#region Time of Day

		/// <summary>
		/// Tries to read a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadTimeOfDay(AsnReader Reader, TimeSpan? Default,
			out TimeSpan? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.Date)
			{
				Result = ReadTimeOfDay(Reader);
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadTimeOfDayAutomatic(AsnReader Reader, int Index,
			TimeSpan? Default, out TimeSpan? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadTimeOfDayExplicit(Reader, Index, Default, out Result);
				else
					return TryReadTimeOfDayImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadTimeOfDay(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadTimeOfDayImplicit(AsnReader Reader, int Index,
			TimeSpan? Default, out TimeSpan? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadTimeOfDayImplicit(Reader, Index);
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadTimeOfDayExplicit(AsnReader Reader, int Index,
			TimeSpan? Default, out TimeSpan? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadTimeOfDay(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static TimeSpan ReadTimeOfDay(AsnReader Reader)
		{
			return ParseTimeOfDay(ReadTimeString(Reader, UniversalTagNumber.TimeOfDay, null));
		}

		/// <summary>
		/// Reads a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static TimeSpan ReadTimeOfDayAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadTimeOfDayExplicit(Reader, Index);
				else
					return ReadTimeOfDayImplicit(Reader, Index);
			}
			else
				return ReadTimeOfDay(Reader);
		}

		/// <summary>
		/// Reads a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static TimeSpan ReadTimeOfDayImplicit(AsnReader Reader, int Index)
		{
			return ParseTimeOfDay(ReadTimeString(Reader, UniversalTagNumber.TimeOfDay, ToTag(Index)));
		}

		/// <summary>
		/// Reads a time of day.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static TimeSpan ReadTimeOfDayExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadTimeOfDay(Inner), Inner);
		}

		/// <summary>
		/// Writes a time of day value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteTimeOfDay(AsnWriter Writer, TimeSpan Value)
		{
			WriteTimeOfDay(Writer, null, Value);
		}

		/// <summary>
		/// Writes a time of day value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteTimeOfDayImplicit(AsnWriter Writer, int Index, TimeSpan Value)
		{
			WriteTimeOfDay(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a time of day value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteTimeOfDayExplicit(AsnWriter Writer, int Index, TimeSpan Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteTimeOfDay(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a time of day value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteTimeOfDay(AsnWriter Writer, Asn1Tag? Tag, TimeSpan Value)
		{
			WriteTimeString(Writer, UniversalTagNumber.TimeOfDay, FormatTimeOfDay(Value), Tag);
		}

		#endregion

		#region UtcTime

		/// <summary>
		/// Tries to read a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadUtcTime(AsnReader Reader, DateTimeOffset? Default,
			out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.Universal &&
				Tag.TagValue == (int)UniversalTagNumber.UtcTime)
			{
				Result = Reader.ReadUtcTime();
				return true;
			}
			else
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadUtcTimeAutomatic(AsnReader Reader, int Index,
			DateTimeOffset? Default, out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadUtcTimeExplicit(Reader, Index, Default, out Result);
				else
					return TryReadUtcTimeImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadUtcTime(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadUtcTimeImplicit(AsnReader Reader, int Index,
			DateTimeOffset? Default, out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = Reader.ReadUtcTime(ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadUtcTimeExplicit(AsnReader Reader, int Index,
			DateTimeOffset? Default, out DateTimeOffset? Result)
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadUtcTime(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadUtcTime(AsnReader Reader)
		{
			return Reader.ReadUtcTime();
		}

		/// <summary>
		/// Reads a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadUtcTimeAutomatic(AsnReader Reader, int Index)
		{
			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return ReadUtcTimeExplicit(Reader, Index);
				else
					return ReadUtcTimeImplicit(Reader, Index);
			}
			else
				return ReadUtcTime(Reader);
		}

		/// <summary>
		/// Reads a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadUtcTimeImplicit(AsnReader Reader, int Index)
		{
			return Reader.ReadUtcTime(ToTag(Index));
		}

		/// <summary>
		/// Reads a UTC timestamp.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static DateTimeOffset ReadUtcTimeExplicit(AsnReader Reader, int Index)
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadUtcTime(Inner), Inner);
		}

		/// <summary>
		/// Writes a UTC timestamp value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteUtcTime(AsnWriter Writer, DateTimeOffset Value)
		{
			WriteUtcTime(Writer, null, Value);
		}

		/// <summary>
		/// Writes a UTC timestamp value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteUtcTimeImplicit(AsnWriter Writer, int Index, DateTimeOffset Value)
		{
			WriteUtcTime(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes a UTC timestamp value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteUtcTimeExplicit(AsnWriter Writer, int Index, DateTimeOffset Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteUtcTime(Writer, Value);
			}
		}

		/// <summary>
		/// Writes a UTC timestamp value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteUtcTime(AsnWriter Writer, Asn1Tag? Tag, DateTimeOffset Value)
		{
			Writer.WriteUtcTime(Value, Tag);
		}

		#endregion

		#region Enumeration

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEnumeration<T>(AsnReader Reader, T? Default,
			out T? Result)
			where T : struct, Enum
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass != TagClass.Universal)
			{
				Result = Default;
				return false;
			}

			switch (Tag.TagValue)
			{
				case (int)UniversalTagNumber.Integer:
				case (int)UniversalTagNumber.Enumerated:
				case (int)UniversalTagNumber.BitString:
					Result = AssertValidEnum(ReadEnumeration<T>(Reader, Tag));
					return true;
			}

			Result = Default;
			return false;
		}

		/// <summary>
		/// Tries to read an enumerated value, encoded using a given type: ENUMERATED,
		/// INTEGER (with named numbers) or BIT STRING (with named bits). Only values
		/// encoded using the given type are read, so that values of other types,
		/// belonging to other components, are not consumed.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="TagNumber">Universal tag number of the type used to encode
		/// the enumerated value.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEnumeration<T>(AsnReader Reader, UniversalTagNumber TagNumber,
			T? Default, out T? Result)
			where T : struct, Enum
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass != TagClass.Universal || Tag.TagValue != (int)TagNumber)
			{
				Result = Default;
				return false;
			}

			return TryReadEnumeration(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEnumerationAutomatic<T>(AsnReader Reader, int Index,
			T? Default, out T? Result)
			where T : struct, Enum
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return TryReadEnumerationExplicit(Reader, Index, Default, out Result);
				else
					return TryReadEnumerationImplicit(Reader, Index, Default, out Result);
			}
			else
				return TryReadEnumeration(Reader, Default, out Result);
		}

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEnumerationImplicit<T>(AsnReader Reader, int Index,
			T? Default, out T? Result)
			where T : struct, Enum
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			try
			{
				Result = ReadEnumeration<T>(Reader, ToTag(Index));
				return true;
			}
			catch (Exception)
			{
				Result = Default;
				return false;
			}
		}

		/// <summary>
		/// Tries to read an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadEnumerationExplicit<T>(AsnReader Reader, int Index,
			T? Default, out T? Result)
			where T : struct, Enum
		{
			if (!Reader.HasData)
			{
				Result = Default;
				return false;
			}

			Asn1Tag Tag = Reader.PeekTag();
			if (!Tag.HasSameClassAndValue(ToTag(Index)) ||
				!Tag.IsConstructed)
			{
				Result = Default;
				return false;
			}

			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(TryReadEnumeration(Inner, Default, out Result), Inner);

		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Value</returns>
		public static T ReadEnumeration<T>(AsnReader Reader)
			where T : struct, Enum
		{
			return ReadEnumeration<T>(Reader, null);
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ExpectedTag">Expected tag.</param>
		/// <returns>Value</returns>
		public static T ReadEnumeration<T>(AsnReader Reader, Asn1Tag? ExpectedTag)
			where T : struct, Enum
		{
			Type EnumType = typeof(T);

			if (EnumType.GetCustomAttribute<FlagsAttribute>() is null)
			{
				Asn1Tag Tag = ExpectedTag ?? Reader.PeekTag();

				if (Tag.TagClass == TagClass.Universal &&
					Tag.TagValue == (int)UniversalTagNumber.Integer)
				{
					return AssertValidEnum((T)Enum.ToObject(EnumType,
						(long)Reader.ReadInteger(Tag)));
				}

				return AssertValidEnum((T)Reader.ReadEnumeratedValue(EnumType,
					ExpectedTag));
			}
			else
			{
				// Named bit list: Bit n (counting from the first bit) represents the
				// flag 2^n.

				return (T)Reader.ReadNamedBitListValue(EnumType, ExpectedTag);
			}
		}

		private static T AssertValidEnum<T>(T Value)
		{
			if (!Enum.IsDefined(typeof(T), Value) &&
				typeof(T).GetCustomAttribute<FlagsAttribute>() is null &&   // Flags can be combined.
				typeof(T).GetCustomAttribute<ExtensibleAttribute>() is null)   // Values can be added in later versions.
			{
				throw new AsnContentException("Invalid enumeration of type " +
					typeof(T).FullName + ": " + Value.ToString());
			}

			return Value;
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static T ReadEnumerationAutomatic<T>(AsnReader Reader, int Index)
			where T : struct, Enum
		{
			Asn1Tag Tag = Reader.PeekTag();

			if (Tag.TagClass == TagClass.ContextSpecific)
			{
				if (Tag.IsConstructed)
					return AssertValidEnum(ReadEnumerationExplicit<T>(Reader, Index));
				else
					return AssertValidEnum(ReadEnumerationImplicit<T>(Reader, Index));
			}
			else
				return AssertValidEnum(ReadEnumeration<T>(Reader));
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static T ReadEnumerationImplicit<T>(AsnReader Reader, int Index)
			where T : struct, Enum
		{
			return ReadEnumeration<T>(Reader, ToTag(Index));
		}

		/// <summary>
		/// Reads an integer.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Item index.</param>
		/// <returns>Value</returns>
		public static T ReadEnumerationExplicit<T>(AsnReader Reader, int Index)
			where T : struct, Enum
		{
			AsnReader Inner = Reader.ReadSequence(
				ToTag(Index, true));

			return CheckComplete(ReadEnumeration<T>(Inner), Inner);
		}

		/// <summary>
		/// Writes an enumerated value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteEnumeration(AsnWriter Writer, Enum Value)
		{
			WriteEnumeration(Writer, null, Value);
		}

		/// <summary>
		/// Writes an enumerated value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteEnumerationImplicit(AsnWriter Writer, int Index, Enum Value)
		{
			WriteEnumeration(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes an enumerated value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteEnumerationExplicit(AsnWriter Writer, int Index, Enum Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteEnumeration(Writer, Value);
			}
		}

		/// <summary>
		/// Writes an enumerated value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteEnumeration(AsnWriter Writer, Asn1Tag? Tag, Enum Value)
		{
			Type EnumType = Value.GetType();

			if (EnumType.GetCustomAttribute<FlagsAttribute>() is null)
				Writer.WriteEnumeratedValue(Value, Tag);
			else
				WriteBitString(Writer, Tag, Value);
		}

		#endregion

		#region Constructs

		/// <summary>
		/// Reads an implicitly tagged construct.
		/// </summary>
		/// <typeparam name="T">Type of construct.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <returns>Construct.</returns>
		public static T ReadConstructImplicit<T>(AsnReader Reader, int Index)
			where T : Construct, new()
		{
			T Result = new T();
			Result.Read(Reader, ToTag(Index, true));
			return Result;
		}

		/// <summary>
		/// Reads an explicitly tagged construct.
		/// </summary>
		/// <typeparam name="T">Type of construct.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <returns>Construct.</returns>
		public static T ReadConstructExplicit<T>(AsnReader Reader, int Index)
			where T : Construct, new()
		{
			AsnReader Inner = Reader.ReadSequence(ToTag(Index, true));

			T Result = new T();
			Result.Read(Inner);

			return CheckComplete(Result, Inner);
		}

		/// <summary>
		/// Tries to read an implicitly tagged construct.
		/// </summary>
		/// <typeparam name="T">Type of construct.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the construct
		/// could be read.</returns>
		public static bool TryReadConstructImplicit<T>(AsnReader Reader, int Index,
			T Default, out T Result)
			where T : Construct, new()
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadConstructImplicit<T>(Reader, Index);
			return true;
		}

		/// <summary>
		/// Tries to read an explicitly tagged construct.
		/// </summary>
		/// <typeparam name="T">Type of construct.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the construct
		/// could be read.</returns>
		public static bool TryReadConstructExplicit<T>(AsnReader Reader, int Index,
			T Default, out T Result)
			where T : Construct, new()
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadConstructExplicit<T>(Reader, Index);
			return true;
		}

		/// <summary>
		/// Writes an implicitly tagged construct.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Value">Construct to write.</param>
		public static void WriteConstructImplicit(AsnWriter Writer, int Index, Construct Value)
		{
			Value.Write(Writer, ToTag(Index, true));
		}

		/// <summary>
		/// Writes an explicitly tagged construct.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Value">Construct to write.</param>
		public static void WriteConstructExplicit(AsnWriter Writer, int Index, Construct Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				Value.Write(Writer);
			}
		}

		/// <summary>
		/// Orders the encoded components of a SET value in the order in which they are
		/// defined in the SET type, so that they can be read in sequence. The components
		/// of a SET value can be encoded in any order (X.690, §8.11.3). DER and CER
		/// order them by tag (X.690, §9.3 and §10.3).
		/// </summary>
		/// <param name="Reader">Reader of the contents of the SET value.</param>
		/// <param name="ComponentIndex">Method returning the zero-based index of the
		/// component accepting an encoded value with a given tag, or -1, if no
		/// component accepts the tag. Values with unrecognized tags are placed last,
		/// in the order in which they are encoded.</param>
		/// <returns>Reader of the ordered components.</returns>
		public static AsnReader OrderSetComponents(AsnReader Reader,
			Func<Asn1Tag, int> ComponentIndex)
		{
			ChunkedList<KeyValuePair<int, ReadOnlyMemory<byte>>> Components =
				new ChunkedList<KeyValuePair<int, ReadOnlyMemory<byte>>>();
			bool Ordered = true;
			int Prev = int.MinValue;
			int Length = 0;
			int i;

			while (Reader.HasData)
			{
				i = ComponentIndex(Reader.PeekTag());
				if (i < 0)
					i = int.MaxValue;

				if (i < Prev)
					Ordered = false;

				Prev = i;

				ReadOnlyMemory<byte> Encoded = Reader.ReadEncodedValue();
				Components.Add(new KeyValuePair<int, ReadOnlyMemory<byte>>(i, Encoded));
				Length += Encoded.Length;
			}

			KeyValuePair<int, ReadOnlyMemory<byte>>[] Items = Components.ToArray();

			if (!Ordered)
			{
				int[] Keys = new int[Items.Length];
				int[] Positions = new int[Items.Length];

				for (i = 0; i < Items.Length; i++)
				{
					Keys[i] = Items[i].Key;
					Positions[i] = i;
				}

				Array.Sort(Positions, (x, y) =>
				{
					int j = Keys[x].CompareTo(Keys[y]);
					return j != 0 ? j : x.CompareTo(y);   // Stable
				});

				KeyValuePair<int, ReadOnlyMemory<byte>>[] Sorted =
					new KeyValuePair<int, ReadOnlyMemory<byte>>[Items.Length];

				for (i = 0; i < Items.Length; i++)
					Sorted[i] = Items[Positions[i]];

				Items = Sorted;
			}

			byte[] Bin = new byte[Length];
			int Pos = 0;

			foreach (KeyValuePair<int, ReadOnlyMemory<byte>> Item in Items)
			{
				Item.Value.Span.CopyTo(new Span<byte>(Bin, Pos, Item.Value.Length));
				Pos += Item.Value.Length;
			}

			return new AsnReader(Bin, Reader.RuleSet, new AsnReaderOptions()
			{
				SkipSetSortOrderVerification = true
			});
		}

		/// <summary>
		/// Writes a SET value. Using DER and CER, the components are written in the
		/// order of their tags: Universal class first, followed by the Application,
		/// Context-specific and Private classes, and within each class, in ascending
		/// order of tag numbers (X.680, §8.6; X.690, §9.3 and §10.3). Using BER, the
		/// components are written in the order in which they were written to
		/// <paramref name="Components"/>.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">Tag to use, or null if the SET tag is used.</param>
		/// <param name="Components">Writer containing the encoded components of the
		/// SET value.</param>
		public static void WriteSet(AsnWriter Writer, Asn1Tag? Tag, AsnWriter Components)
		{
			byte[] Encoded = Components.Encode();
			AsnReader Reader = new AsnReader(Encoded, Components.RuleSet);
			ChunkedList<KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>>> Items =
				new ChunkedList<KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>>>();

			while (Reader.HasData)
			{
				Asn1Tag ItemTag = Reader.PeekTag();
				Items.Add(new KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>>(ItemTag,
					Reader.ReadEncodedValue()));
			}

			KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>>[] Values = Items.ToArray();
			int i, c = Values.Length;

			if (Writer.RuleSet != AsnEncodingRules.BER && c > 1)
			{
				int[] Positions = new int[c];

				for (i = 0; i < c; i++)
					Positions[i] = i;

				Array.Sort(Positions, (x, y) =>
				{
					Asn1Tag Tx = Values[x].Key;
					Asn1Tag Ty = Values[y].Key;
					int j = ((int)Tx.TagClass).CompareTo((int)Ty.TagClass);

					if (j == 0)
						j = Tx.TagValue.CompareTo(Ty.TagValue);

					return j != 0 ? j : x.CompareTo(y);   // Stable
				});

				KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>>[] Sorted =
					new KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>>[c];

				for (i = 0; i < c; i++)
					Sorted[i] = Values[Positions[i]];

				Values = Sorted;
			}

			Asn1Tag SetTag = (Tag ?? Asn1Tag.SetOf).AsConstructed();
			int ContentLength = 0;

			foreach (KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>> Value in Values)
				ContentLength += Value.Value.Length;

			bool Indefinite = Writer.RuleSet == AsnEncodingRules.CER;
			int TagLength = SetTag.CalculateEncodedSize();
			byte[] LengthOctets = Indefinite ? new byte[] { 0x80 } : EncodeLength(ContentLength);
			byte[] Bin = new byte[TagLength + LengthOctets.Length + ContentLength +
				(Indefinite ? 2 : 0)];
			int Pos;

			SetTag.Encode(Bin);
			Pos = TagLength;

			Array.Copy(LengthOctets, 0, Bin, Pos, LengthOctets.Length);
			Pos += LengthOctets.Length;

			foreach (KeyValuePair<Asn1Tag, ReadOnlyMemory<byte>> Value in Values)
			{
				Value.Value.Span.CopyTo(new Span<byte>(Bin, Pos, Value.Value.Length));
				Pos += Value.Value.Length;
			}

			Writer.WriteEncodedValue(Bin);   // End-of-contents octets already zero.
		}

		/// <summary>
		/// Encodes a length using the definite form (X.690, §8.1.3).
		/// </summary>
		/// <param name="Length">Length.</param>
		/// <returns>Length octets.</returns>
		private static byte[] EncodeLength(int Length)
		{
			if (Length < 128)
				return new byte[] { (byte)Length };

			int c = 0;
			int i = Length;

			while (i > 0)
			{
				c++;
				i >>= 8;
			}

			byte[] Result = new byte[c + 1];
			Result[0] = (byte)(0x80 | c);

			for (i = c; i > 0; i--)
			{
				Result[i] = (byte)Length;
				Length >>= 8;
			}

			return Result;
		}

		#endregion

		#region Explicitly tagged values

		/// <summary>
		/// Reads an explicitly tagged value.
		/// </summary>
		/// <typeparam name="T">Type of value.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadValue">Method reading the value inside the explicit tag.</param>
		/// <returns>Value</returns>
		public static T ReadExplicit<T>(AsnReader Reader, int Index,
			Func<AsnReader, T> ReadValue)
		{
			AsnReader Inner = Reader.ReadSequence(ToTag(Index, true));
			return CheckComplete(ReadValue(Inner), Inner);
		}

		/// <summary>
		/// Tries to read an explicitly tagged value.
		/// </summary>
		/// <typeparam name="T">Type of value.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadValue">Method reading the value inside the explicit tag.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the value
		/// could be read.</returns>
		public static bool TryReadExplicit<T>(AsnReader Reader, int Index,
			Func<AsnReader, T> ReadValue, T Default, out T Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadExplicit(Reader, Index, ReadValue);
			return true;
		}

		/// <summary>
		/// Writes an explicitly tagged value.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="WriteValue">Method writing the value inside the explicit tag.</param>
		public static void WriteExplicit(AsnWriter Writer, int Index,
			Action<AsnWriter> WriteValue)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteValue(Writer);
			}
		}

		#endregion

		#region Arrays

		/// <summary>
		/// Tries to read an inner vector (Sequence, Set, External, etc.)
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>Inner reader, if successful, null otherwise.</returns>
		public static AsnReader TryReadInnerVector(AsnReader Reader)
		{
			if (!Reader.HasData)
				return null;

			Asn1Tag Tag = Reader.PeekTag();
			if (Tag.TagClass != TagClass.Universal)
				return null;

			ReadOnlyMemory<byte> Section;
			AsnReader Inner;

			switch (Tag.TagValue)
			{
				case (int)UniversalTagNumber.Sequence:
					Section = Reader.ReadEncodedValue();
					Inner = new AsnReader(Section, Reader.RuleSet,
						new AsnReaderOptions()
						{
							SkipSetSortOrderVerification = true
						});
					return Inner.ReadSequence();

				case (int)UniversalTagNumber.Set:
				case (int)UniversalTagNumber.Embedded:
				case (int)UniversalTagNumber.External:
					Section = Reader.ReadEncodedValue();
					Inner = new AsnReader(Section, Reader.RuleSet,
						new AsnReaderOptions()
						{
							SkipSetSortOrderVerification = true
						});
					return Inner.ReadSetOf(Tag);
			}

			return null;
		}

		/// <summary>
		/// Tries to read an array of items.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Item read, if successful.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadArray<T>(AsnReader Reader, TryReadItem<T> ReadItem,
			T[] Default, out T[] Result)
		{
			AsnReader Inner = TryReadInnerVector(Reader);
			if (Inner is null)
			{
				Result = Default;
				return false;
			}

			ChunkedList<T> Items = new ChunkedList<T>();

			while (Inner.HasData && ReadItem(Inner, out T Item))
				Items.Add(Item);

			Result = Items.ToArray();
			return true;
		}

		/// <summary>
		/// Reads an array of items.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Item read, if successful.</param>
		/// <returns>Array of items.</returns>
		public static T[] ReadArray<T>(AsnReader Reader, TryReadItem<T> ReadItem)
		{
			Asn1Tag Tag = Reader.PeekTag();
			ReadOnlyMemory<byte> Section = Reader.ReadEncodedValue();
			AsnReader Inner = new AsnReader(Section, Reader.RuleSet,
				new AsnReaderOptions()
				{
					SkipSetSortOrderVerification = true
				});

			if (Tag.TagValue == (int)UniversalTagNumber.Sequence)
				Inner = Inner.ReadSequence();
			else
				Inner = Inner.ReadSetOf(Tag);

			ChunkedList<T> Items = new ChunkedList<T>();

			while (Inner.HasData && ReadItem(Inner, out T Item))
				Items.Add(Item);

			return Items.ToArray();
		}

		/// <summary>
		/// Tries to read an array of items.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Item read, if successful.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If able to read item.</returns>
		public static bool TryReadArray<T>(AsnReader Reader,
			TryReadNullableItem<T> ReadItem, T[] Default, out T[] Result)
			where T : struct
		{
			AsnReader Inner = TryReadInnerVector(Reader);
			if (Inner is null)
			{
				Result = Default;
				return false;
			}

			ChunkedList<T> Items = new ChunkedList<T>();

			while (Inner.HasData && ReadItem(Inner, out T? Item))
				Items.Add(Item.Value);

			Result = Items.ToArray();
			return true;
		}

		/// <summary>
		/// Reads an array of items.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Item read, if successful.</param>
		/// <returns>Array of items.</returns>
		public static T[] ReadArray<T>(AsnReader Reader,
			TryReadNullableItem<T> ReadItem)
			where T : struct
		{
			Asn1Tag Tag = Reader.PeekTag();
			ReadOnlyMemory<byte> Section = Reader.ReadEncodedValue();
			AsnReader Inner = new AsnReader(Section, Reader.RuleSet,
				new AsnReaderOptions()
				{
					SkipSetSortOrderVerification = true
				});

			if (Tag.TagValue == (int)UniversalTagNumber.Sequence)
				Inner = Inner.ReadSequence();
			else
				Inner = Inner.ReadSetOf(Tag);

			ChunkedList<T> Items = new ChunkedList<T>();

			while (Inner.HasData && ReadItem(Inner, out T? Item))
				Items.Add(Item.Value);

			return Items.ToArray();
		}

		/// <summary>
		/// Writes an array of values.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteArray(AsnWriter Writer, Array Value)
		{
			WriteArray(Writer, null, Value);
		}

		/// <summary>
		/// Writes an array of values.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteArrayImplicit(AsnWriter Writer, int Index, Array Value)
		{
			WriteArray(Writer, ToTag(Index), Value);
		}

		/// <summary>
		/// Writes an array of values.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Value">Value to write.</param>
		public static void WriteArrayExplicit(AsnWriter Writer, int Index, Array Value)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteArray(Writer, Value);
			}
		}

		/// <summary>
		/// Writes an array of values.
		/// </summary>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Tag">How to encode tag.</param>
		/// <param name="Value">Value to write.</param>
		private static void WriteArray(AsnWriter Writer, Asn1Tag? Tag, Array Value)
		{
			using (Writer.PushSequence(Tag))
			{
				foreach (object Item in Value)
					WriteAny(Writer, Item);
			}
		}

		/// <summary>
		/// Reads an implicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadArrayImplicit<T>(AsnReader Reader, int Index,
			TryReadItem<T> ReadItem)
		{
			return ReadArrayItems(Reader.ReadSequence(ToTag(Index, true)), ReadItem);
		}

		/// <summary>
		/// Reads an implicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadArrayImplicit<T>(AsnReader Reader, int Index,
			TryReadNullableItem<T> ReadItem)
			where T : struct
		{
			return ReadArrayItems(Reader.ReadSequence(ToTag(Index, true)), ReadItem);
		}

		/// <summary>
		/// Reads an explicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadArrayExplicit<T>(AsnReader Reader, int Index,
			TryReadItem<T> ReadItem)
		{
			AsnReader Inner = Reader.ReadSequence(ToTag(Index, true));
			T[] Result = ReadArrayItems(ReadInnerVector(Inner), ReadItem);
			return CheckComplete(Result, Inner);
		}

		/// <summary>
		/// Reads an explicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadArrayExplicit<T>(AsnReader Reader, int Index,
			TryReadNullableItem<T> ReadItem)
			where T : struct
		{
			AsnReader Inner = Reader.ReadSequence(ToTag(Index, true));
			T[] Result = ReadArrayItems(ReadInnerVector(Inner), ReadItem);
			return CheckComplete(Result, Inner);
		}

		/// <summary>
		/// Tries to read an implicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the array
		/// could be read.</returns>
		public static bool TryReadArrayImplicit<T>(AsnReader Reader, int Index,
			TryReadItem<T> ReadItem, T[] Default, out T[] Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadArrayImplicit(Reader, Index, ReadItem);
			return true;
		}

		/// <summary>
		/// Tries to read an implicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the array
		/// could be read.</returns>
		public static bool TryReadArrayImplicit<T>(AsnReader Reader, int Index,
			TryReadNullableItem<T> ReadItem, T[] Default, out T[] Result)
			where T : struct
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadArrayImplicit(Reader, Index, ReadItem);
			return true;
		}

		/// <summary>
		/// Tries to read an explicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the array
		/// could be read.</returns>
		public static bool TryReadArrayExplicit<T>(AsnReader Reader, int Index,
			TryReadItem<T> ReadItem, T[] Default, out T[] Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadArrayExplicit(Reader, Index, ReadItem);
			return true;
		}

		/// <summary>
		/// Tries to read an explicitly tagged array.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader has the given tag, and the array
		/// could be read.</returns>
		public static bool TryReadArrayExplicit<T>(AsnReader Reader, int Index,
			TryReadNullableItem<T> ReadItem, T[] Default, out T[] Result)
			where T : struct
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(ToTag(Index)))
			{
				Result = Default;
				return false;
			}

			Result = ReadArrayExplicit(Reader, Index, ReadItem);
			return true;
		}

		/// <summary>
		/// Tries to read an untagged SEQUENCE OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader is a SEQUENCE OF value.</returns>
		public static bool TryReadSequenceOf<T>(AsnReader Reader, TryReadItem<T> ReadItem,
			T[] Default, out T[] Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1Tag.Sequence))
			{
				Result = Default;
				return false;
			}

			Result = ReadSequenceOf(Reader, ReadItem);
			return true;
		}

		/// <summary>
		/// Tries to read an untagged SEQUENCE OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader is a SEQUENCE OF value.</returns>
		public static bool TryReadSequenceOf<T>(AsnReader Reader, TryReadNullableItem<T> ReadItem,
			T[] Default, out T[] Result)
			where T : struct
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1Tag.Sequence))
			{
				Result = Default;
				return false;
			}

			Result = ReadSequenceOf(Reader, ReadItem);
			return true;
		}

		/// <summary>
		/// Reads an untagged SEQUENCE OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadSequenceOf<T>(AsnReader Reader, TryReadItem<T> ReadItem)
		{
			return ReadArrayItems(Reader.ReadSequence(), ReadItem);
		}

		/// <summary>
		/// Reads an untagged SEQUENCE OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadSequenceOf<T>(AsnReader Reader, TryReadNullableItem<T> ReadItem)
			where T : struct
		{
			return ReadArrayItems(Reader.ReadSequence(), ReadItem);
		}

		/// <summary>
		/// Tries to read an untagged SET OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader is a SET OF value.</returns>
		public static bool TryReadSetOf<T>(AsnReader Reader, TryReadItem<T> ReadItem,
			T[] Default, out T[] Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1Tag.SetOf))
			{
				Result = Default;
				return false;
			}

			Result = ReadSetOf(Reader, ReadItem);
			return true;
		}

		/// <summary>
		/// Tries to read an untagged SET OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <param name="Default">Default value.</param>
		/// <param name="Result">Result, if successful.</param>
		/// <returns>If the next item in the reader is a SET OF value.</returns>
		public static bool TryReadSetOf<T>(AsnReader Reader, TryReadNullableItem<T> ReadItem,
			T[] Default, out T[] Result)
			where T : struct
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1Tag.SetOf))
			{
				Result = Default;
				return false;
			}

			Result = ReadSetOf(Reader, ReadItem);
			return true;
		}

		/// <summary>
		/// Reads an untagged SET OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadSetOf<T>(AsnReader Reader, TryReadItem<T> ReadItem)
		{
			return ReadArrayItems(Reader.ReadSetOf(true), ReadItem);
		}

		/// <summary>
		/// Reads an untagged SET OF value.
		/// </summary>
		/// <typeparam name="T">Type of item to read.</typeparam>
		/// <param name="Reader">ASN.1 reader</param>
		/// <param name="ReadItem">Method reading items.</param>
		/// <returns>Array</returns>
		public static T[] ReadSetOf<T>(AsnReader Reader, TryReadNullableItem<T> ReadItem)
			where T : struct
		{
			return ReadArrayItems(Reader.ReadSetOf(true), ReadItem);
		}

		private static AsnReader ReadInnerVector(AsnReader Reader)
		{
			return TryReadInnerVector(Reader) ??
				throw new AsnContentException("SEQUENCE OF or SET OF expected.");
		}

		private static T[] ReadArrayItems<T>(AsnReader Reader, TryReadItem<T> ReadItem)
		{
			ChunkedList<T> Items = new ChunkedList<T>();

			while (Reader.HasData && ReadItem(Reader, out T Item))
				Items.Add(Item);

			return CheckComplete(Items.ToArray(), Reader);
		}

		private static T[] ReadArrayItems<T>(AsnReader Reader, TryReadNullableItem<T> ReadItem)
			where T : struct
		{
			ChunkedList<T> Items = new ChunkedList<T>();

			while (Reader.HasData && ReadItem(Reader, out T? Item))
				Items.Add(Item.Value);

			return CheckComplete(Items.ToArray(), Reader);
		}

		/// <summary>
		/// Writes an array as a SEQUENCE OF.
		/// </summary>
		/// <typeparam name="T">Type of item to write.</typeparam>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="WriteItem">Method writing items.</param>
		public static void WriteArray<T>(AsnWriter Writer, T[] Value, WriteItem<T> WriteItem)
		{
			WriteArray(Writer, null, false, Value, WriteItem);
		}

		/// <summary>
		/// Writes an implicitly tagged array as a SEQUENCE OF.
		/// </summary>
		/// <typeparam name="T">Type of item to write.</typeparam>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="WriteItem">Method writing items.</param>
		public static void WriteArrayImplicit<T>(AsnWriter Writer, int Index, T[] Value,
			WriteItem<T> WriteItem)
		{
			WriteArray(Writer, ToTag(Index, true), false, Value, WriteItem);
		}

		/// <summary>
		/// Writes an explicitly tagged array as a SEQUENCE OF.
		/// </summary>
		/// <typeparam name="T">Type of item to write.</typeparam>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="WriteItem">Method writing items.</param>
		public static void WriteArrayExplicit<T>(AsnWriter Writer, int Index, T[] Value,
			WriteItem<T> WriteItem)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteArray(Writer, null, false, Value, WriteItem);
			}
		}

		/// <summary>
		/// Writes an array as a SET OF.
		/// </summary>
		/// <typeparam name="T">Type of item to write.</typeparam>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="WriteItem">Method writing items.</param>
		public static void WriteSetOf<T>(AsnWriter Writer, T[] Value, WriteItem<T> WriteItem)
		{
			WriteArray(Writer, null, true, Value, WriteItem);
		}

		/// <summary>
		/// Writes an implicitly tagged array as a SET OF.
		/// </summary>
		/// <typeparam name="T">Type of item to write.</typeparam>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="WriteItem">Method writing items.</param>
		public static void WriteSetOfImplicit<T>(AsnWriter Writer, int Index, T[] Value,
			WriteItem<T> WriteItem)
		{
			WriteArray(Writer, ToTag(Index, true), true, Value, WriteItem);
		}

		/// <summary>
		/// Writes an explicitly tagged array as a SET OF.
		/// </summary>
		/// <typeparam name="T">Type of item to write.</typeparam>
		/// <param name="Writer">ASN.1 writer</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Value">Value to write.</param>
		/// <param name="WriteItem">Method writing items.</param>
		public static void WriteSetOfExplicit<T>(AsnWriter Writer, int Index, T[] Value,
			WriteItem<T> WriteItem)
		{
			using (Writer.PushSequence(ToTag(Index, true)))
			{
				WriteArray(Writer, null, true, Value, WriteItem);
			}
		}

		private static void WriteArray<T>(AsnWriter Writer, Asn1Tag? Tag, bool SetOf,
			T[] Value, WriteItem<T> WriteItem)
		{
			if (SetOf)
			{
				using (Writer.PushSetOf(Tag))
				{
					foreach (T Item in Value)
						WriteItem(Writer, Item);
				}
			}
			else
			{
				using (Writer.PushSequence(Tag))
				{
					foreach (T Item in Value)
						WriteItem(Writer, Item);
				}
			}
		}

		#endregion

		#endregion

		#region Sets

		/// <summary>
		/// Abstract interface for sets.
		/// </summary>
		public interface ISet
		{
			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			bool Contains(object Element);
		}

		/// <summary>
		/// Set of all values.
		/// </summary>
		public class AllValues : ISet
		{
			/// <summary>
			/// Set of all values.
			/// </summary>
			public AllValues()
			{
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element) => true;
		}

		/// <summary>
		/// Empty set.
		/// </summary>
		public class NoValues : ISet
		{
			/// <summary>
			/// Empty set.
			/// </summary>
			public NoValues()
			{
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element) => false;
		}

		/// <summary>
		/// Set containing a single value.
		/// </summary>
		public class SingleValue<T> : ISet
		{
			private readonly T value;

			/// <summary>
			/// Set containing a single value.
			/// </summary>
			/// <param name="Value">Value</param>
			public SingleValue(T Value)
			{
				this.value = Value;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(T Element)
			{
				return this.value.Equals(Element);
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				if (!(Element is T Typed))
				{
					if (!(Element is IConvertible))
						return false;   // Values of other types are not equal to the value.

					Typed = (T)Convert.ChangeType(Element, typeof(T));
				}

				return this.Contains(Typed);
			}
		}

		/// <summary>
		/// Set containing an enumerable set of values.
		/// </summary>
		public class EnumerableSetOfValues<T> : ISet
		{
			private readonly HashSet<T> values;

			/// <summary>
			/// Set containing an enumerable set of values.
			/// </summary>
			/// <param name="Values">Enumerable set of values</param>
			public EnumerableSetOfValues(params T[] Values)
				: this((IEnumerable<T>)Values)
			{ 
			}

			/// <summary>
			/// Set containing an enumerable set of values.
			/// </summary>
			/// <param name="Values">Enumerable set of values</param>
			public EnumerableSetOfValues(IEnumerable<T> Values)
			{
				this.values = new HashSet<T>();

				foreach (T Value in Values)
					this.values.Add(Value);
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(T Element)
			{
				return this.values.Contains(Element);
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				if (!(Element is T Typed))
					Typed = (T)Convert.ChangeType(Element, typeof(T));

				return this.Contains(Typed);
			}
		}

		/// <summary>
		/// Set defined by an interval.
		/// </summary>
		public class Interval<T> : ISet
			where T : IComparable
		{
			private readonly T from;
			private readonly T to;

			/// <summary>
			/// Set defined by an interval.
			/// </summary>
			/// <param name="From">Start value of interval.</param>
			/// <param name="To">Stop value of interval.</param>
			public Interval(T From, T To)
			{
				this.from = From;
				this.to = To;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(T Element)
			{
				return
					this.from.CompareTo(Element) <= 0 &&
					this.to.CompareTo(Element) >= 0;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				if (!(Element is T Typed))
					Typed = (T)Convert.ChangeType(Element, typeof(T));

				return this.Contains(Typed);
			}
		}

		/// <summary>
		/// Set defined by an interval that is open upwards.
		/// </summary>
		public class IntervalOpenUp<T> : ISet
			where T : IComparable
		{
			private readonly T from;

			/// <summary>
			/// Set defined by an interval that is open upwards.
			/// </summary>
			/// <param name="From">Start value of interval.</param>
			public IntervalOpenUp(T From)
			{
				this.from = From;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(T Element)
			{
				return this.from.CompareTo(Element) <= 0;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				if (!(Element is T Typed))
					Typed = (T)Convert.ChangeType(Element, typeof(T));

				return this.Contains(Typed);
			}
		}

		/// <summary>
		/// Set defined by an interval that is open downwards.
		/// </summary>
		public class IntervalOpenDown<T> : ISet
			where T : IComparable
		{
			private readonly T to;

			/// <summary>
			/// Set defined by an interval that is open downwards.
			/// </summary>
			/// <param name="To">Stop value of interval.</param>
			public IntervalOpenDown(T To)
			{
				this.to = To;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(T Element)
			{
				return this.to.CompareTo(Element) >= 0;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				if (!(Element is T Typed))
					Typed = (T)Convert.ChangeType(Element, typeof(T));

				return this.Contains(Typed);
			}
		}

		/// <summary>
		/// Intersection of two sets.
		/// </summary>
		public class Intersection : ISet
		{
			private readonly ISet left;
			private readonly ISet right;

			/// <summary>
			/// Intersection of two sets.
			/// </summary>
			/// <param name="Left">Left set.</param>
			/// <param name="Right">Right set.</param>
			public Intersection(ISet Left, ISet Right)
			{
				this.left = Left;
				this.right = Right;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				return
					this.left.Contains(Element) &&
					this.right.Contains(Element);
			}
		}

		/// <summary>
		/// Union of two sets.
		/// </summary>
		public class Union : ISet
		{
			private readonly ISet left;
			private readonly ISet right;

			/// <summary>
			/// Union of two sets.
			/// </summary>
			/// <param name="Left">Left set.</param>
			/// <param name="Right">Right set.</param>
			public Union(ISet Left, ISet Right)
			{
				this.left = Left;
				this.right = Right;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				return
					this.left.Contains(Element) ||
					this.right.Contains(Element);
			}
		}

		/// <summary>
		/// Complement of right set in the left set.
		/// </summary>
		public class Complement : ISet
		{
			private readonly ISet left;
			private readonly ISet right;

			/// <summary>
			/// Complement of right set in the left set.
			/// </summary>
			/// <param name="Left">Left set.</param>
			/// <param name="Right">Right set.</param>
			public Complement(ISet Left, ISet Right)
			{
				this.left = Left;
				this.right = Right;
			}

			/// <summary>
			/// Checks if the set contains an element.
			/// </summary>
			/// <param name="Element">Element to check</param>
			/// <returns>If the set contains the element.</returns>
			public bool Contains(object Element)
			{
				return
					this.left.Contains(Element) &&
					!this.right.Contains(Element);
			}
		}

		#endregion

		#region Restrictions

		#region Size

		/// <summary>
		/// Checks the size of a value.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid values.</param>
		/// <returns>If the size is within accepted bounds.</returns>
		public static bool CheckSize(string Value, ISet Valid)
		{
			int Count = 0;
			int i, c = Value.Length;

			for (i = 0; i < c; i++)
			{
				if (char.IsSurrogatePair(Value, i))
					i++;

				Count++;
			}

			return Valid.Contains((BigInteger)Count);
		}

		/// <summary>
		/// Checks the size of a value.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid values.</param>
		/// <returns>If the size is within accepted bounds.</returns>
		public static bool CheckSize(Array Value, ISet Valid)
		{
			return Valid.Contains((BigInteger)Value.Length);
		}

		/// <summary>
		/// Checks the size of a bit string, i.e. its number of bits.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid values.</param>
		/// <returns>If the size is within accepted bounds.</returns>
		public static bool CheckBitStringSize(byte[] Value, ISet Valid)
		{
			if (Value is null)
				throw new AsnContentException("Null value incompatible with SIZE.");

			return Valid.Contains((BigInteger)GetBitLength(Value));
		}

		/// <summary>
		/// Checks the size of a value.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid values.</param>
		/// <returns>If the size is within accepted bounds.</returns>
		public static bool CheckSize(object Value, ISet Valid)
		{
			if (Value is string s)
				return CheckSize(s, Valid);
			else if (Value is Array A)
				return CheckSize(A, Valid);
			else if (Value is null)
				throw new AsnContentException("Null value incompatible with SIZE.");
			else
			{
				throw new AsnContentException("Type incompatible with SIZE: " +
					Value.GetType().FullName);
			}
		}

		#endregion

		#region InSet

		/// <summary>
		/// Checks if a value is a member of a set.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid values.</param>
		/// <returns>If the value is in the set.</returns>
		public static bool CheckInSet(object Value, ISet Valid)
		{
			return Valid.Contains(Value);
		}

		#endregion

		#region From

		/// <summary>
		/// Checks if a value conforms to a given alphabet.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid characters.</param>
		/// <returns>If the value conforms to the alphabet.</returns>
		public static bool CheckFrom(string Value, ISet Valid)
		{
			foreach (char ch in Value)
			{
				if (!Valid.Contains(ch))
					return false;
			}

			return true;
		}

		/// <summary>
		/// Checks if a value conforms to a given alphabet.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Valid">Set of valid characters.</param>
		/// <returns>If the value conforms to the alphabet.</returns>
		public static bool CheckFrom(object Value, ISet Valid)
		{
			if (Value is string s)
				return CheckFrom(s, Valid);
			else if (Value is null)
				throw new AsnContentException("Null value incompatible with FROM.");
			else
			{
				throw new AsnContentException("Type incompatible with FROM: " +
					Value.GetType().FullName);
			}
		}

		#endregion

		// TODO: CheckContaining
		// TODO: CheckEncodedBy
		// TODO: CheckPattern
		// TODO: CheckWithComponents

		#endregion

		#region Comparisons

		/// <summary>
		/// Checks if two objects are equal.
		/// </summary>
		/// <param name="Object1">Object 1</param>
		/// <param name="Object2">Object 2</param>
		/// <returns>If objects are equal</returns>
		public static bool AreEqual(object Object1, object Object2)
		{
			if ((Object1 is null) ^ (Object2 is null))
				return false;

			if (Object1 is null)
				return true;

			if (Object1 is Array Array1 && Object2 is Array Array2)
				return AreEqual(Array1, Array2);    // Values of open types, for instance.

			return Object1.Equals(Object2);
		}

		/// <summary>
		/// Checks if two arrays are equal.
		/// </summary>
		/// <param name="Array1">Arrat 1</param>
		/// <param name="Array2">Arrat 2</param>
		/// <returns>If arrays are equal.</returns>
		public static bool AreEqual(Array Array1, Array Array2)
		{
			if ((Array1 is null) ^ (Array2 is null))
				return false;

			if (Array1 is null)
				return true;

			// Arrays of different types represent different values, for instance an
			// empty SEQUENCE (object[]) and an empty OCTET STRING (byte[]) in an open
			// type.

			if (Array1.GetType() != Array2.GetType())
				return false;

			int i, c = Array1.Length;
			if (Array2.Length != c)
				return false;

			for (i = 0; i < c; i++)
			{
				object Element1 = Array1.GetValue(i);
				object Element2 = Array2.GetValue(i);

				if (Element1 is Array A1 && Element2 is Array A2)
				{
					if (!AreEqual(A1, A2))
						return false;
				}
				else if (!AreEqual(Element1, Element2))
					return false;
			}

			return true;
		}

		/// <summary>
		/// Calculates the hash code for an object.
		/// </summary>
		/// <param name="Object">Object.</param>
		/// <returns>Hash code.</returns>
		public static int CalcHashCode(object Object)
		{
			if (Object is Array Array)
				return CalcHashCode(Array);     // Values of open types, for instance.
			else
				return Object?.GetHashCode() ?? 0;
		}

		/// <summary>
		/// Calculates the hash code for an array.
		/// </summary>
		/// <param name="Array">Array.</param>
		/// <returns>Hash code.</returns>
		public static int CalcHashCode(Array Array)
		{
			if (Array is null)
				return 0;

			int i, c = Array.Length;
			int Result = 0;
			object Element;

			for (i = 0; i < c; i++)
			{
				Element = Array.GetValue(i);

				if (Element is Array A)
					Result ^= Result << 5 ^ CalcHashCode(A);
				else
					Result ^= Result << 5 ^ (Element?.GetHashCode() ?? 0);
			}

			return Result;
		}

		#endregion
	}
}
