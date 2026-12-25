using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Security.SHA3.Test
{
	/// <summary>
	/// Tests with large arrays. The number of bits in an array of 256 MB, or larger, cannot be
	/// represented by an int.
	/// </summary>
	[TestClass]
	public class LargeArrayTests
	{
		[TestMethod]
		public void Test_01_256_MB()
		{
			byte[] Data = new byte[0x10000000];
			byte[] FromArray = null;
			byte[] FromContext = null;
			byte[] FromStream = null;

			new Random(1).NextBytes(Data);

			Parallel.Invoke(
				() => FromArray = new SHAKE128(256).ComputeVariable(Data),
				() => FromContext = new SHAKE128(0).Absorb(Data).Squeeze(32),
				() => FromStream = new SHAKE128(256).ComputeVariable(new MemoryStream(Data)));

			Assert.AreEqual(Convert.ToHexString(FromStream), Convert.ToHexString(FromArray));
			Assert.AreEqual(Convert.ToHexString(FromStream), Convert.ToHexString(FromContext));

			if (Shake128.IsSupported)
				Assert.AreEqual(Convert.ToHexString(Shake128.HashData(Data, 32)), Convert.ToHexString(FromArray));
		}
	}
}
