using System;
using System.Collections;
using System.Collections.Generic;

namespace Waher.Security.DTLS
{
	internal sealed class HandshakeReassembly
	{
		// Allocate storage for received ranges only, regardless of the advertised message length.
		private const int BlockSize = 256;

		private sealed class Block
		{
			internal readonly byte[] Data = new byte[BlockSize];
			internal readonly BitArray Present = new BitArray(BlockSize);
		}

		private readonly Dictionary<int, Block> blocks = new Dictionary<int, Block>();
		private readonly ushort epoch;
		private readonly ushort sequence;
		private readonly HandshakeType type;
		private readonly int length;
		private int received;

		internal HandshakeReassembly(ushort Epoch, ushort Sequence, HandshakeType Type, int Length, bool StartOfFlight)
		{
			this.epoch = Epoch;
			this.sequence = Sequence;
			this.type = Type;
			this.length = Length;
			this.StartOfFlight = StartOfFlight;
		}

		internal bool StartOfFlight { get; }
		internal bool Complete => this.received == this.length;

		internal bool Matches(ushort Epoch, ushort Sequence, HandshakeType Type, int Length)
		{
			return Epoch == this.epoch && Sequence == this.sequence && Type == this.type && Length == this.length;
		}

		internal bool Add(byte[] Data, int Source, int Offset, int Count)
		{
			// Validate overlapping bytes before committing any new bytes from this fragment.
			for (int i = 0; i < Count; i++)
			{
				int Pos = Offset + i;
				int Index = Pos % BlockSize;
				if (this.blocks.TryGetValue(Pos / BlockSize, out Block Existing) && Existing.Present[Index] &&
					Existing.Data[Index] != Data[Source + i])
					return false;
			}

			while (Count > 0)
			{
				int Key = Offset / BlockSize;
				if (!this.blocks.TryGetValue(Key, out Block B))
					this.blocks.Add(Key, B = new Block());

				int Index = Offset % BlockSize;
				int N = Math.Min(Count, BlockSize - Index);
				Buffer.BlockCopy(Data, Source, B.Data, Index, N);
				for (int i = Index; i < Index + N; i++)
				{
					if (!B.Present[i])
					{
						B.Present[i] = true;
						this.received++;
					}
				}

				Source += N;
				Offset += N;
				Count -= N;
			}

			return true;
		}

		internal byte[] GetMessage(byte[] Header, int Start)
		{
			byte[] Message = new byte[12 + this.length];
			Buffer.BlockCopy(Header, Start, Message, 0, 6);
			Buffer.BlockCopy(Header, Start + 1, Message, 9, 3);
			foreach (KeyValuePair<int, Block> Item in this.blocks)
			{
				int Offset = Item.Key * BlockSize;
				Buffer.BlockCopy(Item.Value.Data, 0, Message, 12 + Offset, Math.Min(BlockSize, this.length - Offset));
			}

			return Message;
		}
	}
}
