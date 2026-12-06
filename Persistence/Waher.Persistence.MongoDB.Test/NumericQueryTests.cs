using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class NumericQueryTests : PersistenceTestBase
	{
		[TestMethod]
		public async Task Test_01_SortAndFilterMixedNumericTypes()
		{
			// Include a Boolean to exercise comparisons between numeric and nonnumeric fields.
			object[] Values = [false, (byte)1, (short)2, 3, 4L, (sbyte)5, (ushort)6, 7U, 8UL, 9M, 10D, 11F];
			await this.Provider.AddIndex("Numbers", ["Field"]);
			for (int i = 0; i < Values.Length; i++)
			{
				GenericObject Obj = new("Numbers", string.Empty, Guid.Empty,
					new KeyValuePair<string, object>("Field", Values[i]),
					new KeyValuePair<string, object>("Ordinal", i));
				await this.Provider.Insert(Obj);
			}

			FilterFieldGreaterOrEqualTo Numeric = new("Field", (byte)1);
			IEnumerable<GenericObject> Sorted = await this.Provider.Find<GenericObject>("Numbers", 0, int.MaxValue, Numeric, "Field");
			CollectionAssert.AreEqual(Enumerable.Range(1, Values.Length - 1).ToArray(), Sorted.Select(Obj => (int)Obj["Ordinal"]).ToArray());
			for (int i = 0; i < Values.Length; i++)
			{
				FilterFieldLesserThan Filter = new("Field", Values[i]);
				int[] Expected = Enumerable.Range(0, Values.Length).Where(j => Filter.Compare(Values[j])).ToArray();
				IEnumerable<GenericObject> Smaller = await this.Provider.Find<GenericObject>("Numbers", 0, int.MaxValue, Filter, "Field");
				CollectionAssert.AreEqual(Expected, Smaller.Select(Obj => (int)Obj["Ordinal"]).ToArray());
			}
		}
	}
}
