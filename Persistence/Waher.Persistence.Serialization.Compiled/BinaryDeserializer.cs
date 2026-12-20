using System;
using System.Text;

namespace Waher.Persistence.Serialization
{
	/// <summary>
	/// Manages binary deserialization of data.
	/// </summary>
	public class BinaryDeserializer : IDeserializer
	{
		private readonly string collectionName;
		private readonly Encoding encoding;
		private byte[] data;
		private int pos;
		private int len;
		private byte bitOffset = 0;
		private readonly uint blockLimit;

		/// <summary>
		/// Manages binary deserialization of data.
		/// </summary>
		/// <param name="CollectionName">Name of current collection.</param>
		/// <param name="Encoding">Encoding to use for text.</param>
		/// <param name="Data">Binary data to deserialize.</param>
		/// <param name="BlockLimit">Maximum block index + 1</param>
		public BinaryDeserializer(string CollectionName, Encoding Encoding, byte[] Data,
			uint BlockLimit)
		{
			this.collectionName = CollectionName;
			this.encoding = Encoding;
			this.data = Data;
			this.pos = 0;
			this.len = Data.Length;
			this.blockLimit = BlockLimit;
		}

		/// <summary>
		/// Manages binary deserialization of data.
		/// </summary>
		/// <param name="CollectionName">Name of current collection.</param>
		/// <param name="Encoding">Encoding to use for text.</param>
		/// <param name="Data">Binary data to deserialize.</param>
		/// <param name="BlockLimit">Maximum block index + 1</param>
		/// <param name="Offset">Offset into binary data where deserialization begins.</param>
		public BinaryDeserializer(string CollectionName, Encoding Encoding, byte[] Data,
			uint BlockLimit, int Offset)
		{
			this.collectionName = CollectionName;
			this.encoding = Encoding;
			this.data = Data;
			this.pos = Offset;
			this.len = Data.Length;
			this.blockLimit = BlockLimit;
		}

		/// <summary>
		/// Manages binary deserialization of data.
		/// </summary>
		/// <param name="CollectionName">Name of current collection.</param>
		/// <param name="Encoding">Encoding to use for text.</param>
		/// <param name="Data">Binary data to deserialize.</param>
		/// <param name="BlockLimit">Maximum block index + 1</param>
		/// <param name="Offset">Offset into binary data where deserialization begins.</param>
		/// <param name="Length">Number of bytes to deserialize.</param>
		public BinaryDeserializer(string CollectionName, Encoding Encoding, byte[] Data,
			uint BlockLimit, int Offset, int Length)
		{
			this.collectionName = CollectionName;
			this.encoding = Encoding;
			this.data = Data;
			this.pos = Offset;
			this.len = Offset + Length;
			this.blockLimit = BlockLimit;
		}

		/// <summary>
		/// Name of current collection.
		/// </summary>
		public string CollectionName => this.collectionName;

		/// <summary>
		/// Text encoding used.
		/// </summary>
		public Encoding Encoding => this.encoding;

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public bool ReadBoolean()
		{
			return this.ReadBit();
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public byte ReadByte()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			return this.data[this.pos++];
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public short ReadInt16()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			ushort Result = this.data[this.pos + 1];
			Result <<= 8;
			Result |= this.data[this.pos];

			this.pos += 2;

			return (short)Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public int ReadInt32()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			uint Result = this.data[this.pos + 3];
			Result <<= 8;
			Result |= this.data[this.pos + 2];
			Result <<= 8;
			Result |= this.data[this.pos + 1];
			Result <<= 8;
			Result |= this.data[this.pos];

			this.pos += 4;

			return (int)Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public long ReadInt64()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			ulong Result = this.data[this.pos + 7];
			Result <<= 8;
			Result |= this.data[this.pos + 6];
			Result <<= 8;
			Result |= this.data[this.pos + 5];
			Result <<= 8;
			Result |= this.data[this.pos + 4];
			Result <<= 8;
			Result |= this.data[this.pos + 3];
			Result <<= 8;
			Result |= this.data[this.pos + 2];
			Result <<= 8;
			Result |= this.data[this.pos + 1];
			Result <<= 8;
			Result |= this.data[this.pos];

			this.pos += 8;

			return (long)Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public sbyte ReadSByte()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			return (sbyte)this.data[this.pos++];
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public ushort ReadUInt16()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			ushort Result = this.data[this.pos + 1];
			Result <<= 8;
			Result |= this.data[this.pos];

			this.pos += 2;

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public uint ReadUInt32()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			uint Result = this.data[this.pos + 3];
			Result <<= 8;
			Result |= this.data[this.pos + 2];
			Result <<= 8;
			Result |= this.data[this.pos + 1];
			Result <<= 8;
			Result |= this.data[this.pos];

			this.pos += 4;

			return Result;
		}

		/// <summary>
		/// Reads a block link
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public uint ReadBlockLink()
		{
			uint BlockIndex = this.ReadUInt32();

			if (BlockIndex >= this.blockLimit)
				return 0;
			else
				return BlockIndex;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public ulong ReadUInt64()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			ulong Result = this.data[this.pos + 7];
			Result <<= 8;
			Result |= this.data[this.pos + 6];
			Result <<= 8;
			Result |= this.data[this.pos + 5];
			Result <<= 8;
			Result |= this.data[this.pos + 4];
			Result <<= 8;
			Result |= this.data[this.pos + 3];
			Result <<= 8;
			Result |= this.data[this.pos + 2];
			Result <<= 8;
			Result |= this.data[this.pos + 1];
			Result <<= 8;
			Result |= this.data[this.pos];

			this.pos += 8;

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public decimal ReadDecimal()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			int[] A = new int[4];
			int i;

			for (i = 0; i < 4; i++)
				A[i] = this.ReadInt32();

			return new decimal(A);
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public double ReadDouble()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			double Result = BitConverter.ToDouble(this.data, this.pos);

			this.pos += 8;
	
			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public float ReadSingle()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			float Result = BitConverter.ToSingle(this.data, this.pos);

			this.pos += 4;

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public DateTime ReadDateTime()
		{
			DateTimeKind Kind = (DateTimeKind)this.ReadBits(2);
			DateTime Result = new DateTime(this.ReadInt64(), Kind);

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public DateTimeOffset ReadDateTimeOffset()
		{
			long Ticks = this.ReadInt64();
			TimeSpan Offset = this.ReadTimeSpan();
			DateTimeOffset Result = new DateTimeOffset(Ticks, Offset);

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public TimeSpan ReadTimeSpan()
		{
			return new TimeSpan(this.ReadInt64());
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public char ReadChar()
		{
			return (char)this.ReadUInt16();
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <param name="EnumType">Type of enum to read.</param>
		/// <returns>Deserialized value.</returns>
		public Enum ReadEnum(Type EnumType)
		{
			string s = this.ReadString();
			Enum Result = (Enum)Enum.Parse(EnumType, s);

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public byte[] ReadByteArray()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			int c = (int)this.ReadVariableLengthUInt64();
			byte[] Result = new byte[c];

			Buffer.BlockCopy(this.data, this.pos, Result, 0, c);
			this.pos += c;

			return Result;
		}

		/// <summary>
		/// Deserializes raw bytes.
		/// </summary>
		/// <param name="NrBytes">Number of bytes.</param>
		/// <returns>Deserialized value.</returns>
		public byte[] ReadRaw(int NrBytes)
		{
			byte[] Result = new byte[NrBytes];

			Buffer.BlockCopy(this.data, this.pos, Result, 0, NrBytes);
			this.pos += NrBytes;

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public string ReadString()
		{
			int c = (int)this.ReadVariableLengthUInt64();
			string Result = this.encoding.GetString(this.data, this.pos, c);

			this.pos += c;

			return Result;
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public CaseInsensitiveString ReadCaseInsensitiveString()
		{
			return (CaseInsensitiveString)this.ReadString();
		}

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public Guid ReadGuid()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

#if WINDOWS_UWP
			byte[] Data = new byte[16];
			Buffer.BlockCopy(this.data, this.pos, Data, 0, 16);
			Guid Result = new Guid(Data);
#else
			Guid Result = new Guid(this.data.AsSpan(this.pos, 16));
#endif
			this.pos += 16;

			return Result;
		}

		/// <summary>
		/// Deserializes a variable-length 16-bit signed integer value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public short ReadVariableLengthInt16()
		{
			ushort i = this.ReadVariableLengthUInt16();
			short j = (short)(i >> 1);
			if ((i & 1) != 0)
				return (short)(-j - 1);
			else
				return j;
		}

		/// <summary>
		/// Deserializes a variable-length 32-bit signed integer value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public int ReadVariableLengthInt32()
		{
			uint i = this.ReadVariableLengthUInt32();
			int j = (int)(i >> 1);
			if ((i & 1) != 0)
				return -j - 1;
			else
				return j;
		}

		/// <summary>
		/// Deserializes a variable-length 64-bit signed integer value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public long ReadVariableLengthInt64()
		{
			ulong i = this.ReadVariableLengthUInt64();
			long j = (long)(i >> 1);
			if ((i & 1) != 0)
				return -j - 1;
			else
				return j;
		}

		/// <summary>
		/// Deserializes a variable-length 16-bit unsigned integer value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public ushort ReadVariableLengthUInt16()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			byte b = this.data[this.pos++];
			ushort Result = (byte)(b & 0x7f);
			int Offset = 0;

			while ((b & 0x80) != 0)
			{
				Offset += 7;
				b = this.data[this.pos++];
				Result |= (ushort)((b & 0x7f) << Offset);
			}

			return Result;
		}

		/// <summary>
		/// Deserializes a variable-length 32-bit unsigned integer value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public uint ReadVariableLengthUInt32()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			byte b = this.data[this.pos++];
			uint Result = (byte)(b & 0x7f);
			int Offset = 0;

			while ((b & 0x80) != 0)
			{
				Offset += 7;
				b = this.data[this.pos++];
				Result |= (uint)((b & 0x7f) << Offset);
			}

			return Result;
		}

		/// <summary>
		/// Deserializes a variable-length 64-bit unsigned integer value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public ulong ReadVariableLengthUInt64()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			byte b = this.data[this.pos++];
			ulong Result = (byte)(b & 0x7f);
			int Offset = 0;

			while ((b & 0x80) != 0)
			{
				Offset += 7;
				b = this.data[this.pos++];
				Result |= (ulong)(((long)(b & 0x7f)) << Offset);
			}

			return Result;
		}

		/// <summary>
		/// Deserializes a bit.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public bool ReadBit()
		{
			bool Result = ((this.data[this.pos] >> this.bitOffset) & 1) != 0;

			this.bitOffset++;
			if (this.bitOffset == 8)
			{
				this.pos++;
				this.bitOffset = 0;
			}

			return Result;
		}

		/// <summary>
		/// Deserializes a value consisting of a fixed number of bits.
		/// </summary>
		/// <param name="NrBits">Number of bits to deserialize.</param>
		/// <returns>Deserialized value.</returns>
		public uint ReadBits(int NrBits)
		{
			uint Result = 0;
			int Offset = 0;
			int c;
			byte b;

			while (NrBits > 0)
			{
				c = Math.Min(NrBits, 8 - this.bitOffset);
				b = (byte)(this.data[this.pos] >> this.bitOffset);

				this.bitOffset += (byte)c;
				NrBits -= c;

				if (this.bitOffset == 8)
				{
					Result |= (uint)(b << Offset);
					this.bitOffset = 0;
					this.pos++;
				}
				else
				{
					b &= (byte)(0xff >> (8 - c));
					Result |= (uint)(b << Offset);
				}

				Offset += c;
			}

			return Result;
		}

		/// <summary>
		/// Flushes any bit field values.
		/// </summary>
		public void FlushBits()
		{
			if (this.bitOffset > 0)
			{
				this.pos++;
				this.bitOffset = 0;
			}
		}

		/// <summary>
		/// Current position.
		/// </summary>
		public int Position
		{
			get => this.pos;

			set
			{
				this.pos = value;
				this.bitOffset = 0;
			}
		}

		/// <summary>
		/// Current bit-offset.
		/// </summary>
		public int BitOffset => this.bitOffset;

		/// <summary>
		/// Binary data being parsed.
		/// </summary>
		public byte[] Data => this.data;

		/// <summary>
		/// Number of bytes left to read.
		/// </summary>
		public int BytesLeft
		{
			get
			{
				int Result = this.len - this.pos;

				if (this.bitOffset > 0)
					Result--;

				return Result;
			}
		}

		/// <summary>
		/// Resets the serializer, allowing for the serialization of another object using the same resources.
		/// </summary>
		/// <param name="Data">Binary data buffer.</param>
		public void Restart(byte[] Data)
		{
			this.data = Data;
			this.pos = 0;
			this.len = Data.Length;
			this.bitOffset = 0;
		}

		/// <summary>
		/// Resets the serializer, allowing for the serialization of another object using the same resources.
		/// </summary>
		/// <param name="Data">Binary data buffer.</param>
		/// <param name="Offset">Offset into binary data where deserialization begins.</param>
		public void Restart(byte[] Data, int Offset)
		{
			this.data = Data;
			this.pos = Offset;
			this.len = Data.Length;
			this.bitOffset = 0;
		}

		/// <summary>
		/// Resets the serializer, allowing for the serialization of another object using the same resources.
		/// </summary>
		/// <param name="Data">Binary data buffer.</param>
		/// <param name="Offset">Offset into binary data where deserialization begins.</param>
		/// <param name="Length">Number of bytes to deserialize.</param>
		public void Restart(byte[] Data, int Offset, int Length)
		{
			this.data = Data;
			this.pos = Offset;
			this.len = Offset + Length;
			this.bitOffset = 0;
		}

		/// <summary>
		/// Gets a bookmark of the current position.
		/// </summary>
		/// <returns>Bookmark</returns>
		public StreamBookmark GetBookmark()
		{
			return new StreamBookmark(this.pos, this.bitOffset);
		}

		/// <summary>
		/// Sets the current position to the position contained in a bookmark.
		/// </summary>
		/// <param name="Bookmark">Bookmark</param>
		public void SetBookmark(StreamBookmark Bookmark)
		{
			this.pos = Bookmark.Position;
			this.bitOffset = Bookmark.BitOffset;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipBoolean()
		{
			this.SkipBit();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipByte()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos++;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipInt16()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 2;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipInt32()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 4;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipInt64()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 8;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipSByte()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos++;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipUInt16()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 2;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipUInt32()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 4;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipUInt64()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 8;
		}

		/// <summary>
		/// Skips a block link.
		/// </summary>
		public void SkipBlockLink()
		{
			this.SkipUInt32();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipDecimal()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 16;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		/// <returns>Deserialized value.</returns>
		public void SkipDouble()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 8;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipSingle()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 4;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipDateTime()
		{
			this.SkipBits(2);
			this.SkipInt64();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipDateTimeOffset()
		{
			this.SkipInt64();
			this.SkipInt64();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipTimeSpan()
		{
			this.SkipInt64();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipChar()
		{
			this.SkipUInt16();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipEnum()
		{
			this.SkipString();
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipByteArray()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			int c = (int)this.ReadVariableLengthUInt64();
			this.pos += c;
		}

		/// <summary>
		/// Skips raw bytes.
		/// </summary>
		/// <param name="NrBytes">Number of bytes.</param>
		public void SkipRaw(int NrBytes)
		{
			this.pos += NrBytes;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipString()
		{
			int c = (int)this.ReadVariableLengthUInt64();
			this.pos += c;
		}

		/// <summary>
		/// Skips a value.
		/// </summary>
		public void SkipGuid()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			this.pos += 16;
		}

		/// <summary>
		/// Skips a variable-length integer value.
		/// </summary>
		public void SkipVariableLengthInteger()
		{
			if (this.bitOffset > 0)
				this.FlushBits();

			byte b = this.data[this.pos++];

			while ((b & 0x80) != 0)
				b = this.data[this.pos++];
		}

		/// <summary>
		/// Skips a bit.
		/// </summary>
		public void SkipBit()
		{
			this.bitOffset++;
			if (this.bitOffset == 8)
			{
				this.pos++;
				this.bitOffset = 0;
			}
		}

		/// <summary>
		/// Skips a value consisting of a fixed number of bits.
		/// </summary>
		/// <param name="NrBits">Number of bits to deserialize.</param>
		public void SkipBits(int NrBits)
		{
			int c;

			while (NrBits > 0)
			{
				c = Math.Min(NrBits, 8 - this.bitOffset);

				this.bitOffset += (byte)c;
				NrBits -= c;

				if (this.bitOffset == 8)
				{
					this.bitOffset = 0;
					this.pos++;
				}
			}
		}

	}
}
