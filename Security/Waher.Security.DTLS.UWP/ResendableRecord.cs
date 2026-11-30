using System;
using System.Collections.Generic;
using System.Text;

namespace Waher.Security.DTLS
{
    internal class ResendableRecord
    {
		public ushort Epoch;
		public ContentType Type;
		public byte[] Fragment;
		public bool More;
	}
}
