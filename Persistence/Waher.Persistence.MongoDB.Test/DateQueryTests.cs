using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Test.Classes;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class DateQueryTests : PersistenceTestBase
	{
		/// <summary>
		/// Dates are compared by the points in time they represent. Dates without a time zone are in local time.
		/// </summary>
		/// <param name="Index">If dates are indexed.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_01_SortAndFilterDates(bool Index)
		{
			const int NrDates = 24;

			if (Index)
				await this.Provider.AddIndex("Dates", ["Field"]);

			for (int i = 0; i < NrDates; i++)
			{
				await this.Provider.Insert(new GenericObject("Dates", string.Empty, Guid.Empty,
					new KeyValuePair<string, object>("Field", CreateDate(i, i % 3)),
					new KeyValuePair<string, object>("Ordinal", i)));
			}

			for (int Kind = 0; Kind < 4; Kind++)
			{
				object Value = CreateDate(10, Kind);

				await AssertFound(new FilterFieldEqualTo("Field", Value), i => i == 10);
				await AssertFound(new FilterFieldNotEqualTo("Field", Value), i => i != 10);
				await AssertFound(new FilterFieldLesserThan("Field", Value), i => i < 10);
				await AssertFound(new FilterFieldLesserOrEqualTo("Field", Value), i => i <= 10);
				await AssertFound(new FilterFieldGreaterThan("Field", Value), i => i > 10);
				await AssertFound(new FilterFieldGreaterOrEqualTo("Field", Value), i => i >= 10);
			}

			async Task AssertFound(Filter Filter, Predicate<int> Expected)
			{
				IEnumerable<GenericObject> Found = await this.Provider.Find<GenericObject>("Dates", 0, int.MaxValue, Filter, "Field");

				CollectionAssert.AreEqual(Enumerable.Range(0, NrDates).Where(i => Expected(i)).ToArray(),
					Found.Select(Obj => (int)Obj["Ordinal"]).ToArray(), Filter.ToString());
			}
		}

		/// <summary>
		/// Creates a date.
		/// </summary>
		/// <param name="Nr">Number of half hours after midnight, universal time.</param>
		/// <param name="Kind">0 = universal time, 1 = local time, 2 = local time without time zone, 3 = with offset.</param>
		/// <returns>Date</returns>
		private static object CreateDate(int Nr, int Kind)
		{
			DateTime TP = new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc).AddMinutes(30 * Nr);

			return Kind switch
			{
				0 => (object)TP,
				1 => TP.ToLocalTime(),
				2 => DateTime.SpecifyKind(TP.ToLocalTime(), DateTimeKind.Unspecified),
				_ => new DateTimeOffset(TP).ToOffset(TimeSpan.FromHours(5))
			};
		}

		/// <summary>
		/// Members with an offset can be compared with dates without one.
		/// </summary>
		/// <param name="MemberName">Name of member.</param>
		[TestMethod]
		[DataRow(nameof(Simple.DateTimeOffset))]
		[DataRow(nameof(Simple.DateTime))]
		public async Task Test_02_MembersWithOffset(string MemberName)
		{
			const int NrDates = 24;

			for (int i = 0; i < NrDates; i++)
			{
				await this.Provider.Insert(new Simple()
				{
					Int = i,
					DateTime = (DateTime)CreateDate(i, i % 3),
					DateTimeOffset = (DateTimeOffset)CreateDate(i, 3)
				});
			}

			for (int Kind = 0; Kind < 4; Kind++)
			{
				object Value = CreateDate(10, Kind);

				await AssertFound(new FilterFieldEqualTo(MemberName, Value), i => i == 10);
				await AssertFound(new FilterFieldNotEqualTo(MemberName, Value), i => i != 10);
				await AssertFound(new FilterFieldLesserThan(MemberName, Value), i => i < 10);
				await AssertFound(new FilterFieldLesserOrEqualTo(MemberName, Value), i => i <= 10);
				await AssertFound(new FilterFieldGreaterThan(MemberName, Value), i => i > 10);
				await AssertFound(new FilterFieldGreaterOrEqualTo(MemberName, Value), i => i >= 10);
				await AssertFound(new FilterNot(new FilterFieldLesserThan(MemberName, Value)), i => i >= 10);
				await AssertFound(new FilterAnd(new FilterFieldGreaterThan(MemberName, Value), new FilterFieldLesserThan("Int", 20)), i => i > 10 && i < 20);
			}

			async Task AssertFound(Filter Filter, Predicate<int> Expected)
			{
				IEnumerable<Simple> Found = await this.Provider.Find<Simple>(0, int.MaxValue, Filter, nameof(Simple.Int));

				CollectionAssert.AreEqual(Enumerable.Range(0, NrDates).Where(i => Expected(i)).ToArray(),
					Found.Select(Obj => Obj.Int).ToArray(), Filter.ToString());
			}
		}

		/// <summary>
		/// Dates with a time zone that are stored as text are read as universal time.
		/// </summary>
		/// <param name="Text">Date in text form.</param>
		[TestMethod]
		[DataRow("2026-12-24T12:30:00+02:00")]
		[DataRow("2026-12-24T10:30:00Z")]
		public async Task Test_03_DatesStoredAsText(string Text)
		{
			DateTime Expected = new(2026, 12, 24, 10, 30, 0, DateTimeKind.Utc);
			DateTime?[] Results =
			[
				(await Convert<Simple>(Text)).DateTime,
				(await Convert<Classes.Nullable>(Text)).DateTime,
				(await Convert<SimpleArrays>(new string[] { Text })).DateTime[0],
				(await Convert<NullableArrays>(new string[] { Text })).DateTime[0]
			];

			foreach (DateTime? Result in Results)
			{
				Assert.AreEqual(Expected, Result);
				Assert.AreEqual(DateTimeKind.Utc, Result.Value.Kind);
			}

			async Task<T> Convert<T>(object Value)
				where T : class
			{
				string Collection = "Dates" + typeof(T).Name;

				await this.Provider.Insert(new GenericObject(Collection, typeof(T).FullName, Guid.Empty,
					new KeyValuePair<string, object>("DateTime", Value)));

				return (await this.Provider.Find<T>(Collection, 0, 2, null)).Single();
			}
		}
	}
}
