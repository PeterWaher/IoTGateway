using System;
using System.IO;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Security.SHA3.Test
{
	/// <summary>
	/// Tests that functions do not keep information about the data they have processed, and
	/// that they do not alter arrays that belong to the caller.
	/// </summary>
	[TestClass]
	public class ClearTests
	{
		private static readonly Random rnd = new();

		[TestMethod]
		[DataRow(0)]
		[DataRow(100)]
		[DataRow(136)]
		[DataRow(1000)]
		public void Test_01_ComputeVariable(int Size)
		{
			// The digest is longer than the rate (136 bytes), so the state is also permuted when
			// the digest is generated.

			byte[] Data = GetRandomBytes(Size);
			byte[] Copy = (byte[])Data.Clone();
			SHAKE256 H = new(2048);

			byte[] Digest = H.ComputeVariable(Data);
			AssertCleared(H);
			CollectionAssert.AreEqual(Copy, Data);

			using MemoryStream Stream = new(Data);
			byte[] Digest2 = H.ComputeVariable(Stream);
			AssertCleared(H);
			CollectionAssert.AreEqual(Copy, Data);

			CollectionAssert.AreEqual(Digest, Digest2);
		}

		[TestMethod]
		[DataRow(0)]
		[DataRow(100)]
		[DataRow(136)]
		[DataRow(1000)]
		public void Test_02_Absorb(int Size)
		{
			byte[] Data = GetRandomBytes(Size);
			byte[] Copy = (byte[])Data.Clone();
			byte[] Digest = new SHAKE256(2048).ComputeVariable(Data);
			SHAKE256 H = new(0);

			Keccak1600.Context Context = H.Absorb(Data);
			AssertCleared(H);
			CollectionAssert.AreEqual(Copy, Data);

			// Contexts do not depend on each other, or on the state of the function.

			Keccak1600.Context Context2 = H.Absorb(Data);
			CollectionAssert.AreEqual(Digest, Context.Squeeze(256));

			Context.Clear();
			AssertCleared(H);
			CollectionAssert.AreEqual(Digest, Context2.Squeeze(256));

			// A cleared context must not return data. It can be cleared again.

			Context.Clear();
			Assert.Throws<Exception>(() => Context.Squeeze(1));
			Assert.Throws<Exception>(() => Context.Squeeze1());
		}

		[TestMethod]
		public void Test_03_ComputeFixed()
		{
			byte[] S = GetRandomBytes(200);
			byte[] Copy = (byte[])S.Clone();
			SHAKE256 H = new(0);

			byte[] Result = H.ComputeFixed(S);
			CollectionAssert.AreEqual(Copy, S);
			CollectionAssert.AreNotEqual(Copy, Result);
			CollectionAssert.AreEqual(Result, H.ComputeFixed(S));

			// The context uses a copy of the state.

			Keccak1600.Context Context = new(S, H);
			byte[] Digest = Context.Squeeze(272);

			CollectionAssert.AreEqual(Copy[..136], Digest[..136]);
			CollectionAssert.AreEqual(Result[..136], Digest[136..]);

			Context.Clear();
			CollectionAssert.AreEqual(Copy, S);
		}

		private static byte[] GetRandomBytes(int Size)
		{
			byte[] Result = new byte[Size];
			rnd.NextBytes(Result);
			return Result;
		}

		/// <summary>
		/// Checks that the state has been cleared. The KECCAK-p permutations are invertible, so
		/// the state can be used to calculate data that has been processed.
		/// </summary>
		/// <param name="H">Hash function</param>
		private static void AssertCleared(Keccak1600 H)
		{
			CollectionAssert.AreEqual(new byte[200], H.GetState());

			foreach (FieldInfo Field in typeof(Keccak1600).GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
			{
				if (Field.FieldType == typeof(ulong))
					Assert.AreEqual(0UL, Field.GetValue(H), Field.Name);
			}
		}
	}
}
