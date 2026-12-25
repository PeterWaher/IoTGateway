using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;

#if !LW
using Waher.Persistence.Files.Test.Classes;

namespace Waher.Persistence.Files.Test
#else
using Waher.Persistence.Files;
using Waher.Persistence.FilesLW.Test.Classes;

namespace Waher.Persistence.FilesLW.Test
#endif
{
	/// <summary>
	/// Tests conditions on Object IDs, alone and together with other conditions. The objects found do not depend on how Object IDs are
	/// represented, or if the type of the objects is known.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesObjectIdSearchTests
	{
		private const string Folder = "DataObjectIdSearch";

		private FilesProvider provider;

		[TestInitialize]
		public void TestInitialize()
		{
			DeleteFolder();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.provider is not null)
				await this.provider.DisposeAsync();

			DeleteFolder();
		}

		private static void DeleteFolder()
		{
			if (Directory.Exists(Folder))
				Directory.Delete(Folder, true);
		}

		/// <summary>
		/// Combines conditions on the Object ID with conditions on another field.
		/// </summary>
		/// <param name="Type">Type of objects. The Object ID can be a GUID, a string or a byte array.</param>
		/// <param name="Compiled">If serializers are compiled.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject), false)]
		[DataRow(typeof(ObjectIdString), false)]
		[DataRow(typeof(ObjectIdByteArray), false)]
#if !LW
		[DataRow(typeof(SlowObject), true)]
		[DataRow(typeof(ObjectIdString), true)]
		[DataRow(typeof(ObjectIdByteArray), true)]
#endif
		public async Task DBFiles_ObjectIdSearch_01_OtherConditions(Type Type, bool Compiled)
		{
			await this.CreateProvider(Compiled);

			SlowObject[] Objects = await this.CreateObjects(Type, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20);
			Filter From = new FilterFieldGreaterThan("ObjectId", CreateId(4));
			Filter[] Others = [new FilterFieldEqualTo("Value", 1), new FilterFieldGreaterThan("Value", 0)];

			foreach (int Nr in new int[] { 10, 13 })
			{
				foreach (object ObjectId in Representations(CreateId(Nr)))
				{
					foreach (Filter A in Comparisons("ObjectId", ObjectId))
					{
						await this.AssertFound(Type, Objects, A);
						await this.AssertFound(Type, Objects, new FilterNot(A));

						foreach (Filter B in Others)
						{
							await this.AssertFound(Type, Objects, new FilterAnd(A, B));
							await this.AssertFound(Type, Objects, new FilterAnd(B, From, A));
							await this.AssertFound(Type, Objects, new FilterOr(A, B));
							await this.AssertFound(Type, Objects, new FilterNot(new FilterAnd(A, B)));
						}
					}
				}
			}
		}

		/// <summary>
		/// Compares Object IDs with values that cannot be Object IDs.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Compiled">If serializers are compiled.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject), false)]
		[DataRow(typeof(ObjectIdString), false)]
		[DataRow(typeof(ObjectIdByteArray), false)]
#if !LW
		[DataRow(typeof(SlowObject), true)]
		[DataRow(typeof(ObjectIdString), true)]
		[DataRow(typeof(ObjectIdByteArray), true)]
#endif
		public async Task DBFiles_ObjectIdSearch_02_OtherValues(Type Type, bool Compiled)
		{
			await this.CreateProvider(Compiled);

			SlowObject[] Objects = await this.CreateObjects(Type, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20);
			Filter[] Others = [new FilterFieldEqualTo("Value", 1), new FilterFieldGreaterThan("Value", 0)];

			// Byte arrays are not compared with texts that are not GUIDs.
			object[] Values = Type == typeof(ObjectIdByteArray) ? [null] : [null, string.Empty, "0", "00000001-0000-000b", "Kilroy"];

			foreach (object Value in Values)
			{
				foreach (Filter A in Comparisons("ObjectId", Value))
				{
					await this.AssertFound(Type, Objects, A);
					await this.AssertFound(Type, Objects, A, "ObjectId");
					await this.AssertFound(Type, Objects, A, "-ObjectId");

					foreach (Filter B in Others)
					{
						await this.AssertFound(Type, Objects, new FilterAnd(A, B));
						await this.AssertFound(Type, Objects, new FilterOr(A, B));
					}
				}
			}
		}

		/// <summary>
		/// Sorts objects by another field, and objects with the same value by Object ID.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Compiled">If serializers are compiled.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject), false)]
		[DataRow(typeof(ObjectIdString), false)]
#if !LW
		[DataRow(typeof(SlowObject), true)]
		[DataRow(typeof(ObjectIdString), true)]
#endif
		public async Task DBFiles_ObjectIdSearch_03_SortOrder(Type Type, bool Compiled)
		{
			await this.CreateProvider(Compiled);

			SlowObject[] Objects = await this.CreateObjects(Type, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20);

			foreach (Filter Filter in Comparisons("ObjectId", CreateId(10)).Append(null))
			{
				await this.AssertFound(Type, Objects, Filter, "ObjectId");
				await this.AssertFound(Type, Objects, Filter, "-ObjectId");
				await this.AssertFound(Type, Objects, Filter, "Value", "ObjectId");
				await this.AssertFound(Type, Objects, Filter, "Value", "-ObjectId");
				await this.AssertFound(Type, Objects, Filter, "-Value", "ObjectId");
				await this.AssertFound(Type, Objects, Filter, "-Value", "-ObjectId");
			}
		}

		/// <summary>
		/// Compares Object IDs with regular expressions.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Compiled">If serializers are compiled.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject), false)]
		[DataRow(typeof(ObjectIdString), false)]
#if !LW
		[DataRow(typeof(SlowObject), true)]
		[DataRow(typeof(ObjectIdString), true)]
#endif
		public async Task DBFiles_ObjectIdSearch_04_RegularExpressions(Type Type, bool Compiled)
		{
			await this.CreateProvider(Compiled);

			SlowObject[] Objects = await this.CreateObjects(Type, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20);

			foreach (string Expression in new string[] { ".*", ".*-000[2-6]-.*", CreateId(10).ToString(), "00000001-0000-001.*", "0" })
			{
				Filter Like = new FilterFieldLikeRegEx("ObjectId", Expression);

				await this.AssertFound(Type, Objects, Like);
				await this.AssertFound(Type, Objects, Like, "ObjectId");
				await this.AssertFound(Type, Objects, new FilterNot(Like));
				await this.AssertFound(Type, Objects, new FilterAnd(Like, new FilterFieldGreaterThan("Value", 0)));
			}
		}

		/// <summary>
		/// Finds the same objects in all cultures. Some cultures sort pairs of characters as separate letters. (Examples: aa in Danish
		/// and Norwegian, dd in Welsh.) Object IDs are sorted in the same order in all cultures.
		/// </summary>
		/// <param name="Culture">Culture</param>
		[TestMethod]
		[DataRow("en-US")]
		[DataRow("da-DK")]
		[DataRow("nb-NO")]
		[DataRow("cy-GB")]
		public async Task DBFiles_ObjectIdSearch_05_Cultures(string Culture)
		{
			int[] Numbers = [0xa000, 0xaa00, 0xab00, 0xb000, 0xdd00, 0xde00, 0xff00];
			CultureInfo Bak = CultureInfo.CurrentCulture;

			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(Culture);
			try
			{
				await this.CreateProvider(false);

				foreach (Type Type in new Type[] { typeof(SlowObject), typeof(ObjectIdString) })
				{
					SlowObject[] Objects = await this.CreateObjects(Type, Numbers);
					Filter Other = new FilterFieldGreaterThan("Value", 0);

					foreach (int Nr in Numbers)
					{
						foreach (Filter Filter in Comparisons("ObjectId", CreateId(Nr)))
						{
							await this.AssertFound(Type, Objects, Filter);
							await this.AssertFound(Type, Objects, new FilterNot(Filter));
							await this.AssertFound(Type, Objects, new FilterAnd(Filter, Other));
							await this.AssertFound(Type, Objects, new FilterOr(Filter, Other));
						}
					}
				}
			}
			finally
			{
				CultureInfo.CurrentCulture = Bak;
			}
		}

		private async Task CreateProvider(bool Compiled)
		{
#if LW
			Assert.IsFalse(Compiled);
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, 10000);
#else
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, 10000, false, Compiled);
#endif
		}

		/// <summary>
		/// Creates objects of a given type.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Numbers">Numbers of objects, in increasing order.</param>
		/// <returns>Object IDs and values of the objects created, in order.</returns>
		private async Task<SlowObject[]> CreateObjects(Type Type, params int[] Numbers)
		{
			SlowObject[] Objects = [.. Numbers.Select((Nr, i) => new SlowObject() { ObjectId = CreateId(Nr), Value = i % 3 })];

			foreach (SlowObject Object in Objects)
			{
				await this.provider.Insert(Type.Name switch
				{
					nameof(ObjectIdString) => new ObjectIdString() { ObjectId = Object.ObjectId.ToString(), Value = Object.Value },
					nameof(ObjectIdByteArray) => new ObjectIdByteArray() { ObjectId = Object.ObjectId.ToByteArray(), Value = Object.Value },
					_ => (object)Object
				});
			}

			return Objects;
		}

		/// <summary>
		/// Creates an Object ID. Object IDs are sorted in the same order as the numbers.
		/// </summary>
		/// <param name="Nr">Object number.</param>
		/// <returns>Object ID</returns>
		private static Guid CreateId(int Nr)
		{
			return new Guid(1, 0, (short)Nr, 0, 0, 0, 0, 0, 0, 0, 1);
		}

		/// <summary>
		/// Different ways to represent the same Object ID.
		/// </summary>
		/// <param name="ObjectId">Object ID</param>
		/// <returns>Representations</returns>
		private static object[] Representations(Guid ObjectId)
		{
			return
			[
				ObjectId,
				ObjectId.ToString(),
				ObjectId.ToString().ToUpperInvariant(),
				ObjectId.ToString("N"),
				ObjectId.ToString("B"),
				new CaseInsensitiveString(ObjectId.ToString()),
				ObjectId.ToByteArray()
			];
		}

		/// <summary>
		/// Different ways to compare a field with a value.
		/// </summary>
		/// <param name="FieldName">Name of field.</param>
		/// <param name="Value">Value to compare with.</param>
		/// <returns>Conditions</returns>
		private static Filter[] Comparisons(string FieldName, object Value)
		{
			return
			[
				new FilterFieldLesserThan(FieldName, Value),
				new FilterFieldLesserOrEqualTo(FieldName, Value),
				new FilterFieldEqualTo(FieldName, Value),
				new FilterFieldNotEqualTo(FieldName, Value),
				new FilterFieldGreaterOrEqualTo(FieldName, Value),
				new FilterFieldGreaterThan(FieldName, Value)
			];
		}

		/// <summary>
		/// Searches for objects of a known type, generic objects and objects of any type, and checks that the expected objects are found.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Objects">Object IDs and values of all objects.</param>
		/// <param name="Filter">Filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. If empty, objects can be found in any order.</param>
		private async Task AssertFound(Type Type, SlowObject[] Objects, Filter Filter, params string[] SortOrder)
		{
			string Collection = Type == typeof(SlowObject) ? "Slow" : "Default";
			IEnumerable<SlowObject> Expected = Objects.Where(Object => Matches(Object, Filter));

			foreach (string FieldName in Enumerable.Reverse(SortOrder))
			{
				Expected = FieldName switch
				{
					"ObjectId" => Expected.OrderBy(Object => Object.ObjectId),
					"-ObjectId" => Expected.OrderByDescending(Object => Object.ObjectId),
					"Value" => Expected.OrderBy(Object => Object.Value),
					_ => Expected.OrderByDescending(Object => Object.Value)
				};
			}

			Guid[] ExpectedIds = [.. Expected.Select(Object => Object.ObjectId)];

			AssertIds(Type.Name switch
			{
				nameof(ObjectIdString) => await this.provider.Find<ObjectIdString>(0, int.MaxValue, Filter, SortOrder),
				nameof(ObjectIdByteArray) => await this.provider.Find<ObjectIdByteArray>(0, int.MaxValue, Filter, SortOrder),
				_ => (IEnumerable<object>)await this.provider.Find<SlowObject>(0, int.MaxValue, Filter, SortOrder)
			}, "Known type");

			AssertIds(await this.provider.Find<GenericObject>(Collection, 0, int.MaxValue, Filter, SortOrder), "Generic objects");
			AssertIds(await this.provider.Find(Collection, 0, int.MaxValue, Filter, SortOrder), "Any type");

			void AssertIds(IEnumerable<object> Found, string Search)
			{
				Guid[] FoundIds = [.. Found.Select(GetObjectId)];
				string Message = Search + ", filter: " + Filter + ", sort order: " + string.Join(", ", SortOrder);

				if (SortOrder.Length > 0)
					CollectionAssert.AreEqual(ExpectedIds, FoundIds, Message);
				else
					CollectionAssert.AreEquivalent(ExpectedIds, FoundIds, Message);
			}
		}

		private static Guid GetObjectId(object Object)
		{
			return Object switch
			{
				ObjectIdString o => Guid.Parse(o.ObjectId),
				ObjectIdByteArray o => new Guid(o.ObjectId),
				GenericObject o => o.ObjectId,
				_ => ((SlowObject)Object).ObjectId
			};
		}

		/// <summary>
		/// Checks if an object matches a filter.
		/// </summary>
		/// <param name="Object">Object ID and value of the object.</param>
		/// <param name="Filter">Filter. Can be null.</param>
		/// <returns>If the object is expected to be found.</returns>
		private static bool Matches(SlowObject Object, Filter Filter)
		{
			switch (Filter)
			{
				case null:
					return true;

				case FilterAnd And:
					return And.ChildFilters.All(Child => Matches(Object, Child));

				case FilterOr Or:
					return Or.ChildFilters.Any(Child => Matches(Object, Child));

				case FilterNot Not:
					return !Matches(Object, Not.ChildFilter);

				case FilterFieldLikeRegEx Like:
					return Regex.IsMatch(Object.ObjectId.ToString(), "^(" + Like.RegularExpression + ")$");
			}

			FilterFieldValue Condition = (FilterFieldValue)Filter;
			int Order;

			if (Condition.FieldName == "Value")
				Order = Object.Value.CompareTo((int)Condition.Value);
			else if (Condition.Value is null)
				Order = 1;
			else if (Condition.Value is byte[] Bin)
				Order = Object.ObjectId.CompareTo(new Guid(Bin));
			else if (Guid.TryParse(Condition.Value.ToString(), out Guid ObjectId))
				Order = Object.ObjectId.CompareTo(ObjectId);
			else
				Order = string.Compare(Object.ObjectId.ToString(), Condition.Value.ToString());

			return Condition switch
			{
				FilterFieldLesserThan => Order < 0,
				FilterFieldLesserOrEqualTo => Order <= 0,
				FilterFieldEqualTo => Order == 0,
				FilterFieldNotEqualTo => Order != 0,
				FilterFieldGreaterOrEqualTo => Order >= 0,
				_ => Order > 0
			};
		}
	}
}
