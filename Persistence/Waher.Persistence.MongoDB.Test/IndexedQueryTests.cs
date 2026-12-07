using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;
using Waher.Persistence.Filters;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class IndexedQueryTests : PersistenceTestBase
	{
		private const int ObjectsToEnumerate = 1000;
		private static readonly DateTime MinDT = new(1950, 6, 7, 8, 9, 10);
		private static readonly DateTime MaxDT = new(1990, 2, 3, 4, 5, 6);

		[TestInitialize]
		public Task InitializeIndices()
		{
			return this.CreateIndices();
		}

		private async Task<SortedDictionary<Guid, Simple>> CreateObjects(int Count, bool SortStrings = false)
		{
			Simple[] Objects = new Simple[Count];
			for (int i = 0; i < Count; i++)
			{
				Simple Obj = this.CreateSimple(this.MaxStringLength);
				if (SortStrings)
				{
					// Fixed-width digits have the same order across string collations.
					Obj.ShortString = "key" + (Count - i).ToString("D4");
					Obj.CIString = (i & 1) == 0 ? Obj.ShortString : Obj.ShortString.ToUpperInvariant();
				}
				Objects[i] = Obj;
			}

			await this.Provider.Insert(Objects);
			SortedDictionary<Guid, Simple> Result = [];
			foreach (Simple Object in Objects)
				Result.Add(Object.ObjectId, Object);

			return Result;
		}

		private async Task<SortedDictionary<Guid, Default>> CreateDefaultObjects(int Count)
		{
			Default[] Objects = new Default[Count];
			for (int i = 0; i < Count; i++)
				Objects[i] = this.CreateDefault(this.MaxStringLength);

			await this.Provider.Insert(Objects);
			SortedDictionary<Guid, Default> Result = [];
			foreach (Default Object in Objects)
				Result.Add(Object.ObjectId, Object);

			return Result;
		}

		[TestMethod]
		public async Task Test_01_EnumerateByCollection()
		{
			await this.TestEnumeration(false, false);
		}

		[TestMethod]
		public async Task Test_02_EnumerateByType()
		{
			await this.TestEnumeration(true, false);
		}

		[TestMethod]
		public async Task Test_03_EnumerateInDescendingOrder()
		{
			await this.TestEnumeration(true, true);
		}

		private async Task TestEnumeration(bool Typed, bool Backwards)
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate, true);
			await this.CheckOrder(Objects, Typed, Backwards, ["Byte", "-DateTime"], Index1Compare);
			await this.CheckOrder(Objects, Typed, Backwards, ["ShortString"], Index2Compare);
			await this.CheckOrder(Objects, Typed, Backwards, ["CIString"], Index3Compare);
		}

		private async Task CheckOrder(SortedDictionary<Guid, Simple> Objects, bool Typed, bool Backwards,
			string[] Order, Comparison<Simple> Compare)
		{
			if (Backwards)
				Order = Order.Select(Field => Field.StartsWith('-') ? Field[1..] : "-" + Field).ToArray();

			IEnumerable<Simple> Results = Typed ? await this.Provider.Find<Simple>(0, int.MaxValue, Order) :
				(await this.Provider.Find("Default", 0, int.MaxValue, Order)).Cast<Simple>();
			HashSet<Guid> Expected = new(Objects.Keys);
			Simple Previous = null;
			foreach (Simple Obj in Results)
			{
				Assert.IsTrue(Expected.Remove(Obj.ObjectId));
				if (Previous is not null)
				{
					if (Backwards)
						AssertEx.GreaterOrEqual(Compare(Previous, Obj), 0);
					else
						AssertEx.LessOrEqual(Compare(Previous, Obj), 0);
				}
				Previous = Obj;
			}
			Assert.IsEmpty(Expected);
		}

		[TestMethod]
		public async Task Test_04_ReadSortedWindows()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Simple[] Ordered = Objects.Values.OrderBy(Obj => Obj.Byte).ThenByDescending(Obj => Obj.DateTime).ToArray();
			await this.AssertObjectWindows(Ordered, "Byte", "-DateTime");
		}

		[TestMethod]
		public async Task Test_05_UpdateIndexedValues()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			foreach (Guid Id in Objects.Keys.ToArray())
			{
				Simple Updated = this.CreateSimple(this.MaxStringLength);
				Updated.ObjectId = Id;
				await this.Provider.Update(Updated);
				AssertEqual(Updated, await this.Provider.TryLoadObject<Simple>(Id));
				Objects[Id] = Updated;
			}
			foreach (Simple Obj in Objects.Values)
				AssertEqual(Obj, await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
			await this.CheckOrder(Objects, true, false, ["Byte", "-DateTime"], Index1Compare);
		}

		[TestMethod]
		public async Task Test_06_DeleteThreeIndexedObjects()
		{
			await this.TestDeleteObjects(3);
		}

		[TestMethod]
		public async Task Test_07_DeleteOneHundredIndexedObjects()
		{
			await this.TestDeleteObjects(100);
		}

		[TestMethod]
		public async Task Test_08_DeleteOneThousandIndexedObjects()
		{
			await this.TestDeleteObjects(1000);
		}

		private async Task TestDeleteObjects(int Count)
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(Count);
			Random Random = new(1793);
			List<Simple> Remaining = Objects.Values.ToList();
			while (Remaining.Count > 0)
			{
				int i = Random.Next(Remaining.Count);
				await this.Provider.Delete(Remaining[i]);
				Remaining.RemoveAt(i);
			}
			Assert.IsEmpty(await this.Provider.Find<Simple>(0, int.MaxValue));
			Assert.IsEmpty(await this.Provider.Find<Simple>(0, int.MaxValue, "Byte", "-DateTime"));
		}

		[TestMethod]
		public async Task Test_09_ClearIndexedCollection()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			Assert.IsNotNull(await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
			await this.Provider.Clear("Default");
			Assert.IsEmpty(await this.Provider.Find<Simple>(0, int.MaxValue, "Byte", "-DateTime"));
			Assert.IsNull(await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
		}

		[TestMethod]
		public async Task Test_10_FirstValueAtBoundary()
		{
			await this.TestFindBoundary(true);
		}

		[TestMethod]
		public async Task Test_11_LastValueAtBoundary()
		{
			await this.TestFindBoundary(false);
		}

		private async Task TestFindBoundary(bool First)
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			for (int i = 0; i <= byte.MaxValue; i++)
			{
				Filter Within = First ? new FilterFieldGreaterOrEqualTo("Byte", i) : new FilterFieldLesserOrEqualTo("Byte", i);
				Filter Outside = First ? new FilterFieldLesserThan("Byte", i) : new FilterFieldGreaterThan("Byte", i);
				foreach (bool Inside in new[] { true, false })
				{
					bool Ascending = First == Inside;
					IEnumerable<byte> Values = Objects.Values.Select(Obj => Obj.Byte).Where(Value =>
						Inside == (First ? Value >= i : Value <= i));
					byte? Expected = (Ascending ? Values.OrderBy(Value => Value) : Values.OrderByDescending(Value => Value))
						.Select(Value => (byte?)Value).FirstOrDefault();
					Simple Actual = (await this.Provider.Find<Simple>(0, 1, Inside ? Within : Outside, Ascending ? "Byte" : "-Byte")).SingleOrDefault();
					Assert.AreEqual(Expected, Actual?.Byte);
				}
			}
		}

		private static int Index1Compare(Simple Obj1, Simple Obj2)
		{
			int i = Obj1.Byte.CompareTo(Obj2.Byte);
			if (i != 0)
				return i;

			i = Obj1.DateTime.CompareTo(Obj2.DateTime);
			if (i != 0)
				return -i;

			return 0;
		}

		private static int Index2Compare(Simple Obj1, Simple Obj2)
		{
			return Obj1.ShortString.CompareTo(Obj2.ShortString);
		}

		private static int Index3Compare(Simple Obj1, Simple Obj2)
		{
			return Obj1.CIString.CompareTo(Obj2.CIString);
		}

		[TestMethod]
		public async Task Test_12_FilterEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldEqualTo("Byte", 100));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Same(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.NotSame(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_13_FilterNotEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldNotEqualTo("Byte", 100));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.NotSame(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Same(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_14_FilterGreaterThanOrEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldGreaterOrEqualTo("Byte", 100));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.GreaterOrEqual(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Less(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_15_FilterLesserThanOrEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLesserOrEqualTo("Byte", 100));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.LessOrEqual(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Greater(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_16_FilterGreaterThan()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldGreaterThan("Byte", 100));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.LessOrEqual(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_17_FilterLesserThan()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLesserThan("Byte", 100));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Less(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.GreaterOrEqual(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_18_FilterLikeRegEx()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLikeRegEx("ShortString", "A.*B.*"));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.ShortString.StartsWith('A'));
				Assert.IsTrue(Obj.ShortString.Contains('B'));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(Obj2.ShortString.StartsWith('A') && Obj2.ShortString.Contains('B'));
		}

		[TestMethod]
		public async Task Test_19_FilterLikeRegExWithCharacterClass()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLikeRegEx("ShortString", "[AB].*"));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.ShortString.StartsWith('A') || Obj.ShortString.StartsWith('B'));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(Obj2.ShortString.StartsWith('A') || Obj2.ShortString.StartsWith('B'));
		}

		[TestMethod]
		public async Task Test_20_FilterNot_EqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldEqualTo("Byte", 100)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.NotSame(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Same(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_21_FilterNot_NotEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldNotEqualTo("Byte", 100)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Same(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.NotSame(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_22_FilterNot_GreaterThanOrEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldGreaterOrEqualTo("Byte", 100)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Less(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.GreaterOrEqual(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_23_FilterNot_LesserThanOrEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldLesserOrEqualTo("Byte", 100)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.GreaterOrEqual(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.LessOrEqual(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_24_FilterNot_GreaterThan()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldGreaterThan("Byte", 100)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.LessOrEqual(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Greater(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_25_FilterNot_LesserThan()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldLesserThan("Byte", 100)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.GreaterOrEqual(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Less(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_26_FilterNot_LikeRegEx()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldLikeRegEx("ShortString", "A.*B.*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsFalse(Obj.ShortString.StartsWith('A') && Obj.ShortString.Contains('B'));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.ShortString.StartsWith('A') && Obj2.ShortString.Contains('B'));
		}

		[TestMethod]
		public async Task Test_27_NegatedRegexWithCharacterClass()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldLikeRegEx("ShortString", "[AB].*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsFalse(Obj.ShortString.StartsWith('A') || Obj.ShortString.StartsWith('B'));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.ShortString.StartsWith('A') || Obj2.ShortString.StartsWith('B'));
		}

		[TestMethod]
		public async Task Test_28_FilterNot_Not_EqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterNot(new FilterFieldEqualTo("Byte", 100))));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Same(Obj.Byte, 100);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.NotSame(Obj2.Byte, 100);
		}

		[TestMethod]
		public async Task Test_29_FilterOr()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterOr(
				new FilterFieldEqualTo("Byte", 100),
				new FilterFieldEqualTo("Byte", 200),
				new FilterFieldLikeRegEx("ShortString", "A.*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.Byte == 100 || Obj.Byte == 200 || Obj.ShortString.StartsWith('A'));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(Obj2.Byte == 100 || Obj2.Byte == 200 || Obj2.ShortString.StartsWith('A'));
		}

		[TestMethod]
		public async Task Test_30_OneRange_Closed()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterOrEqualTo("Byte", 100),
				new FilterFieldLesserOrEqualTo("Byte", 200)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.GreaterOrEqual(Obj.Byte, 100);
				AssertEx.LessOrEqual(Obj.Byte, 200);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.Byte < 100 || Obj2.Byte > 200);
		}

		[TestMethod]
		public async Task Test_31_OneRange_Open()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("Byte", 100),
				new FilterFieldLesserThan("Byte", 200)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				AssertEx.Less(Obj.Byte, 200);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.Byte <= 100 || Obj2.Byte >= 200);
		}

		[TestMethod]
		public async Task Test_32_TwoRanges_Closed()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;
			int NrFalsePositives = 0;
			int NrFalseNegatives = 0;
			int RecNr = 0;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterOrEqualTo("Byte", 100),
				new FilterFieldLesserOrEqualTo("Byte", 200),
				new FilterFieldGreaterOrEqualTo("DateTime", MinDT),
				new FilterFieldLesserOrEqualTo("DateTime", MaxDT)));

			foreach (Simple Obj in Results)
			{
				RecNr++;

				try
				{
					Assert.IsNotNull(Obj);
					AssertEx.GreaterOrEqual(Obj.Byte, 100);
					AssertEx.LessOrEqual(Obj.Byte, 200);
					AssertEx.GreaterOrEqual(Obj.DateTime, MinDT);
					AssertEx.LessOrEqual(Obj.DateTime, MaxDT);
					Assert.IsTrue(Objects.Remove(Obj.ObjectId));
				}
				catch (AssertFailedException)
				{
					NrFalsePositives++;
				}
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte < 100 || Obj2.Byte > 200 || Obj2.DateTime < MinDT || Obj2.DateTime > MaxDT;
				if (!b)
					NrFalseNegatives++;
			}

			Assert.AreEqual(0, NrFalsePositives);
			Assert.AreEqual(0, NrFalseNegatives);
		}

		[TestMethod]
		public async Task Test_33_TwoRanges_Open()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("Byte", 100),
				new FilterFieldLesserThan("Byte", 200),
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT)));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				AssertEx.Less(Obj.Byte, 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte <= 100 || Obj2.Byte >= 200 || Obj2.DateTime <= MinDT || Obj2.DateTime >= MaxDT;
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_34_TwoRanges_Open_AdditionalFilter()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("Byte", 100),
				new FilterFieldLesserThan("Byte", 200),
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterFieldLikeRegEx("ShortString", "[A-Z].*")));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				AssertEx.Less(Obj.Byte, 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Obj.ShortString[0] >= 'A' && Obj.ShortString[0] <= 'Z');
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte <= 100 || Obj2.Byte >= 200 || Obj2.DateTime <= MinDT || Obj2.DateTime >= MaxDT || Obj2.ShortString[0] < 'A' || Obj2.ShortString[0] > 'Z';
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_35_TwoOpenRanges_MinMin()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("Byte", 100),
				new FilterFieldGreaterThan("DateTime", MinDT)));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				AssertEx.Greater(Obj.DateTime, MinDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte <= 100 || Obj2.DateTime <= MinDT;
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_36_TwoOpenRanges_MinMax()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("Byte", 100),
				new FilterFieldLesserThan("DateTime", MaxDT)));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte <= 100 || Obj2.DateTime >= MaxDT;
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_37_TwoOpenRanges_MaxMin()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldLesserThan("Byte", 200),
				new FilterFieldGreaterThan("DateTime", MinDT)));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Less(Obj.Byte, 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte >= 200 || Obj2.DateTime <= MinDT;
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_38_TwoOpenRanges_MaxMax()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldLesserThan("Byte", 200),
				new FilterFieldLesserThan("DateTime", MaxDT)));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Less(Obj.Byte, 200);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte >= 200 || Obj2.DateTime >= MaxDT;
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_39_TwoRanges_Normalization()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterOr(
					new FilterFieldGreaterThan("Byte", 200),
					new FilterFieldLesserThan("Byte", 100))));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.Byte < 100 || Obj.Byte > 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.DateTime <= MinDT || Obj2.DateTime >= MaxDT || (Obj2.Byte >= 100 && Obj2.Byte <= 200);
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_40_Or_RegularExpressions()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterOr(
				new FilterFieldLikeRegEx("ShortString", "[AB].*"),
				new FilterFieldLikeRegEx("ShortString", "[XY].*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue("ABXY".Contains(Obj.ShortString[0]));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse("ABXY".Contains(Obj2.ShortString[0]));
		}

		[TestMethod]
		public async Task Test_41_SortOrder()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate, true);
			Simple Prev = null;
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterOr(
					new FilterFieldGreaterThan("Byte", 200),
					new FilterFieldLesserThan("Byte", 100))), "SByte", "ShortString");

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.Byte < 100 || Obj.Byte > 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));

				if (Prev is not null)
				{
					Assert.IsTrue(Prev.SByte < Obj.SByte ||
						(Prev.SByte == Obj.SByte && string.Compare(Prev.ShortString, Obj.ShortString) <= 0));
				}

				Prev = Obj;
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.DateTime <= MinDT || Obj2.DateTime >= MaxDT || (Obj2.Byte >= 100 && Obj2.Byte <= 200);
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_42_Paging()
		{
			await this.CreateObjects(ObjectsToEnumerate);
			Filter Filter = new FilterAnd(
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterOr(
					new FilterFieldGreaterThan("Byte", 200),
					new FilterFieldLesserThan("Byte", 100)));
			IEnumerable<Simple> All = await this.Provider.Find<Simple>(0, int.MaxValue, Filter, "SByte", "ShortString");
			Simple[] Expected = All.Skip(20).Take(10).ToArray();
			Simple[] Page = (await this.Provider.Find<Simple>(20, 10, Filter, "SByte", "ShortString")).ToArray();

			Assert.HasCount(10, Expected);
			Assert.HasCount(Expected.Length, Page);
			for (int i = 0; i < Expected.Length; i++)
				AssertEqual(Expected[i], Page[i]);
		}

		[TestMethod]
		public async Task Test_43_DefaultValue()
		{
			SortedDictionary<Guid, Default> Objects = await this.CreateDefaultObjects(ObjectsToEnumerate);

			IEnumerable<Default> Results = await this.Provider.Find<Default>(0, int.MaxValue, new FilterFieldLesserOrEqualTo("Byte", 10));
			foreach (Default Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.LessOrEqual(Obj.Byte, 10);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Default Obj2 in Objects.Values)
				AssertEx.Greater(Obj2.Byte, 10);
		}

		[TestMethod]
		public async Task Test_44_MixedTypes()
		{
			SortedDictionary<Guid, Default> Objects1 = await this.CreateDefaultObjects(ObjectsToEnumerate);
			SortedDictionary<Guid, Simple> Objects2 = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Default> Results = await this.Provider.Find<Default>(0, int.MaxValue, new FilterFieldLesserOrEqualTo("Byte", 10));
			foreach (Default Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.LessOrEqual(Obj.Byte, 10);
				Assert.IsTrue(Objects1.Remove(Obj.ObjectId));
			}

			foreach (Default Obj2 in Objects1.Values)
				AssertEx.Greater(Obj2.Byte, 10);

			IEnumerable<Simple> Results2 = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLesserOrEqualTo("Byte", 10));
			foreach (Simple Obj in Results2)
			{
				Assert.IsNotNull(Obj);
				AssertEx.LessOrEqual(Obj.Byte, 10);
				Assert.IsTrue(Objects2.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects2.Values)
				AssertEx.Greater(Obj2.Byte, 10);
		}

		[TestMethod]
		public async Task Test_45_FilterLikeRegEx_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLikeRegEx("CIString", "A.*B.*"));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.CIString.StartsWith("A"));
				Assert.IsTrue(Obj.CIString.Contains("B"));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(Obj2.CIString.StartsWith("A") && Obj2.CIString.Contains("B"));
		}

		[TestMethod]
		public async Task Test_46_FilterLikeRegExWithCharacterClass_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLikeRegEx("CIString", "[AB].*"));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.CIString.StartsWith("A") || Obj.CIString.StartsWith("B"));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(Obj2.CIString.StartsWith("A") || Obj2.CIString.StartsWith("B"));
		}

		[TestMethod]
		public async Task Test_47_FilterNot_LikeRegEx_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue,
				new FilterNot(new FilterFieldLikeRegEx("CIString", "A.*B.*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsFalse(Obj.CIString.StartsWith("A") && Obj.CIString.Contains("B"));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.CIString.StartsWith("A") && Obj2.CIString.Contains("B"));
		}

		[TestMethod]
		public async Task Test_48_FilterNot_LikeRegExWithCharacterClass_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterNot(new FilterFieldLikeRegEx("CIString", "[AB].*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsFalse(Obj.CIString.StartsWith("A") || Obj.CIString.StartsWith("B"));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.CIString.StartsWith("A") || Obj2.CIString.StartsWith("B"));
		}

		[TestMethod]
		public async Task Test_49_FilterOr_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterOr(
				new FilterFieldEqualTo("Byte", 100),
				new FilterFieldEqualTo("Byte", 200),
				new FilterFieldLikeRegEx("CIString", "A.*")));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.Byte == 100 || Obj.Byte == 200 || Obj.CIString.StartsWith("A"));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(Obj2.Byte == 100 || Obj2.Byte == 200 || Obj2.CIString.StartsWith("A"));
		}

		[TestMethod]
		public async Task Test_50_TwoRanges_Open_AdditionalFilter_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("Byte", 100),
				new FilterFieldLesserThan("Byte", 200),
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterFieldLikeRegEx("CIString", "[A-Z].*")));

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.Byte, 100);
				AssertEx.Less(Obj.Byte, 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(char.ToUpper(Obj.CIString[0]) >= 'A' &&
					char.ToUpper(Obj.CIString[0]) <= 'Z');
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.Byte <= 100 || Obj2.Byte >= 200 || Obj2.DateTime <= MinDT || Obj2.DateTime >= MaxDT || char.ToUpper(Obj2.CIString[0]) < 'A' || char.ToUpper(Obj2.CIString[0]) > 'Z';
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_51_Or_RegularExpressions_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterOr(
				new FilterFieldLikeRegEx("CIString", "[AB].*"),
				new FilterFieldLikeRegEx("CIString", "[XY].*")));
			CaseInsensitiveString s = "ABXY";

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsGreaterThanOrEqualTo(0, s.IndexOf(Obj.CIString[0]));
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsFalse(s.IndexOf(Obj2.CIString[0]) >= 0);
		}

		[TestMethod]
		public async Task Test_52_SortOrder_CaseInsensitive()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate, true);
			Simple Prev = null;
			bool b;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterOr(
					new FilterFieldGreaterThan("Byte", 200),
					new FilterFieldLesserThan("Byte", 100))), "SByte", "CIString");

			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				Assert.IsTrue(Obj.Byte < 100 || Obj.Byte > 200);
				AssertEx.Greater(Obj.DateTime, MinDT);
				AssertEx.Less(Obj.DateTime, MaxDT);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));

				if (Prev is not null)
				{
					Assert.IsTrue(Prev.SByte < Obj.SByte ||
						(Prev.SByte == Obj.SByte && string.Compare(Prev.CIString, Obj.CIString) <= 0));
				}

				Prev = Obj;
			}

			foreach (Simple Obj2 in Objects.Values)
			{
				b = Obj2.DateTime <= MinDT || Obj2.DateTime >= MaxDT || (Obj2.Byte >= 100 && Obj2.Byte <= 200);
				Assert.IsTrue(b);
			}
		}

		[TestMethod]
		public async Task Test_53_Paging_CaseInsensitive()
		{
			await this.CreateObjects(ObjectsToEnumerate);
			Filter Filter = new FilterAnd(
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterOr(
					new FilterFieldGreaterThan("Byte", 200),
					new FilterFieldLesserThan("Byte", 100)));
			IEnumerable<Simple> All = await this.Provider.Find<Simple>(0, int.MaxValue, Filter, "SByte", "CIString");
			Simple[] Expected = All.Skip(20).Take(10).ToArray();
			Simple[] Page = (await this.Provider.Find<Simple>(20, 10, Filter, "SByte", "CIString")).ToArray();

			Assert.HasCount(10, Expected);
			Assert.HasCount(Expected.Length, Page);
			for (int i = 0; i < Expected.Length; i++)
				AssertEqual(Expected[i], Page[i]);
		}

		[TestMethod]
		public async Task Test_54_Custom()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue,
				new FilterCustom<Simple>((Obj) => Obj.Byte + Obj.SByte > 0), "SByte", "CIString");

			foreach (Simple Item in Results)
			{
				Assert.IsTrue(Item.Byte + Item.SByte > 0);
				Assert.IsTrue(Objects.Remove(Item.ObjectId));
			}

			foreach (Simple Obj in Objects.Values)
				Assert.IsLessThanOrEqualTo(0, Obj.Byte + Obj.SByte);
		}

		[TestMethod]
		public async Task Test_55_Custom_And_1()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterFieldGreaterThan("DateTime", MinDT),
				new FilterFieldLesserThan("DateTime", MaxDT),
				new FilterCustom<Simple>((Obj) => Obj.Byte + Obj.SByte > 0)),
				"SByte", "CIString");

			foreach (Simple Item in Results)
			{
				Assert.IsTrue(Item.DateTime > MinDT && Item.DateTime < MaxDT && Item.Byte + Item.SByte > 0);
				Assert.IsTrue(Objects.Remove(Item.ObjectId));
			}

			foreach (Simple Obj in Objects.Values)
			{
				Assert.IsTrue(
					Obj.DateTime <= MinDT ||
					Obj.DateTime >= MaxDT ||
					Obj.Byte + Obj.SByte <= 0);
			}
		}

		[TestMethod]
		public async Task Test_56_Custom_And_2()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterAnd(
				new FilterCustom<Simple>((Obj) => Obj.Byte > Obj.SByte),
				new FilterCustom<Simple>((Obj) => Obj.Byte + Obj.SByte > 0)),
				"SByte", "CIString");

			foreach (Simple Item in Results)
			{
				Assert.IsTrue(Item.Byte > Item.SByte && Item.Byte + Item.SByte > 0);
				Assert.IsTrue(Objects.Remove(Item.ObjectId));
			}

			foreach (Simple Obj in Objects.Values)
			{
				Assert.IsTrue(
					Obj.Byte <= Obj.SByte ||
					Obj.Byte + Obj.SByte <= 0);
			}
		}

		[TestMethod]
		public async Task Test_57_ObjectId_EqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid[] Guids = new Guid[Objects.Count];
			Objects.Keys.CopyTo(Guids, 0);
			int i = ObjectsToEnumerate / 2;
			Guid Id = Guids[i];

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldEqualTo("ObjectId", Id));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Same(Obj.ObjectId, Id);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.NotSame(Obj2.ObjectId, Id);
		}

		[TestMethod]
		public async Task Test_58_ObjectId_GreaterThan()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid[] Guids = new Guid[Objects.Count];
			Objects.Keys.CopyTo(Guids, 0);
			int i = ObjectsToEnumerate / 2;
			Guid Id = Guids[i];

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldGreaterThan("ObjectId", Id));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.ObjectId, Id);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.LessOrEqual(Obj2.ObjectId, Id);
		}

		[TestMethod]
		public async Task Test_59_ObjectId_GreaterOrEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid[] Guids = new Guid[Objects.Count];
			Objects.Keys.CopyTo(Guids, 0);
			int i = ObjectsToEnumerate / 2;
			Guid Id = Guids[i];

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldGreaterOrEqualTo("ObjectId", Id));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.GreaterOrEqual(Obj.ObjectId, Id);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Less(Obj2.ObjectId, Id);
		}

		[TestMethod]
		public async Task Test_60_ObjectId_LesserThan()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid[] Guids = new Guid[Objects.Count];
			Objects.Keys.CopyTo(Guids, 0);
			int i = ObjectsToEnumerate / 2;
			Guid Id = Guids[i];

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLesserThan("ObjectId", Id));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Less(Obj.ObjectId, Id);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.GreaterOrEqual(Obj2.ObjectId, Id);
		}

		[TestMethod]
		public async Task Test_61_ObjectId_LesserOrEqualTo()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid[] Guids = new Guid[Objects.Count];
			Objects.Keys.CopyTo(Guids, 0);
			int i = ObjectsToEnumerate / 2;
			Guid Id = Guids[i];

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue, new FilterFieldLesserOrEqualTo("ObjectId", Id));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.LessOrEqual(Obj.ObjectId, Id);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				AssertEx.Greater(Obj2.ObjectId, Id);
		}

		[TestMethod]
		public async Task Test_62_ObjectId_AND()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid[] Guids = new Guid[Objects.Count];
			Objects.Keys.CopyTo(Guids, 0);
			int i = ObjectsToEnumerate / 2;
			Guid Id = Guids[i];

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue,
				new FilterAnd(
				new FilterFieldGreaterOrEqualTo("ObjectId", Id),
				new FilterCustom<Simple>(O => Sum(O.ObjectId) >= 0x80)));
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.GreaterOrEqual(Obj.ObjectId, Id);
				AssertEx.GreaterOrEqual(Sum(Obj.ObjectId), 0x80);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsTrue(Obj2.ObjectId.CompareTo(Id) < 0 || Sum(Obj2.ObjectId) < 0x80);
		}

		[TestMethod]
		public async Task Test_63_ObjectId_Order()
		{
			SortedDictionary<Guid, Simple> Objects = await this.CreateObjects(ObjectsToEnumerate);
			Guid Last = Guid.Empty;

			IEnumerable<Simple> Results = await this.Provider.Find<Simple>(0, int.MaxValue,
				new FilterCustom<Simple>(O => Sum(O.ObjectId) >= 0x80), "ObjectId");
			foreach (Simple Obj in Results)
			{
				Assert.IsNotNull(Obj);
				AssertEx.Greater(Obj.ObjectId, Last);
				AssertEx.GreaterOrEqual(Sum(Obj.ObjectId), 0x80);
				Assert.IsTrue(Objects.Remove(Obj.ObjectId));
				Last = Obj.ObjectId;
			}

			foreach (Simple Obj2 in Objects.Values)
				Assert.IsLessThan(0x80, Sum(Obj2.ObjectId));
		}

		private static byte Sum(Guid ID)
		{
			byte Result = 0;

			foreach (byte b in ID.ToByteArray())
				Result += b;

			return Result;
		}
	}
}
