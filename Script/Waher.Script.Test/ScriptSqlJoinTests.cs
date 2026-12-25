using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Persistence.Serialization;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Test.Data;

namespace Waher.Script.Test
{
	/// <summary>
	/// Tests which rows joined searches return, and how rows are sorted and grouped. The same authors, books and reviews are
	/// searched as typed and as generic objects in the database, and as vectors, and the result is compared to a simple
	/// evaluation of each row. Nullable Boolean values in C# work as conditions in joined searches do: What is unknown, because
	/// a value is missing, is also unknown when negated.
	/// </summary>
	[TestClass]
	public class ScriptSqlJoinTests
	{
		private static readonly Author[] authors =
		[
			new() { Nr = 1, Name = "Anna", Country = "SE", Born = 1950 },
			new() { Nr = 2, Name = "Bob", Country = "NO", Born = 1970 },
			new() { Nr = 3, Name = "Cia", Country = "SE" },
			new() { Nr = 4, Name = "ANNA", Country = "US", Born = 1980 },
			new() { Nr = 5, Name = "Dan" }
		];

		private static readonly Book[] books =
		[
			new() { Nr = 1, AuthorNr = 1, Title = "Abc", Country = "SE", Year = 1980, Price = 100 },
			new() { Nr = 2, AuthorNr = 1, Title = "Bcd", Country = "NO", Year = 1990, Genre = Genre.Poetry },
			new() { Nr = 3, AuthorNr = 2, Title = "Cab", Country = "NO", Year = 1995, Price = 250 },
			new() { Nr = 4, AuthorNr = 2, Country = "SE", Year = 2001, Price = 50 },
			new() { Nr = 5, AuthorNr = 3, Title = "abc", Country = "SE", Year = 2005, Price = 200, Genre = Genre.Poetry },
			new() { Nr = 6, AuthorNr = 9, Title = "Dba", Country = "US", Year = 1960, Price = 120 },
			new() { Nr = 7, Title = "Eab", Year = 2010 },
			new() { Nr = 8, AuthorNr = 4, Title = "B%c", Country = "US", Year = 2015, Price = 100, Genre = Genre.Poetry }
		];

		private static readonly Review[] reviews =
		[
			new() { Nr = 1, BookNr = 1, Q = 5 },
			new() { Nr = 2, BookNr = 1, Q = 3 },
			new() { Nr = 3, BookNr = 3 },
			new() { Nr = 4, BookNr = 5, Q = 4 },
			new() { Nr = 5, BookNr = 8, Q = 2 },
			new() { Nr = 6, BookNr = 77, Q = 1 }
		];

		/// <summary>
		/// Typed objects, the same objects as generic objects, generic objects without the properties that have no value, and
		/// vectors of typed and of generic objects.
		/// </summary>
		private static readonly (string Authors, string Books, string Reviews)[] sources =
		[
			("Waher.Script.Test.Data.Author", "Waher.Script.Test.Data.Book", "Waher.Script.Test.Data.Review"),
			("JoinAuthors", "JoinBooks", "JoinReviews"),
			("JoinAuthors2", "JoinBooks2", "JoinReviews2"),
			("TypedAuthors", "TypedBooks", "TypedReviews"),
			("GenericAuthors", "GenericBooks", "GenericReviews")
		];

		private static readonly (string Join, bool KeepLeft, bool KeepRight)[] joins =
		[
			("inner join", false, false),
			("left outer join", true, false),
			("right outer join", false, true),
			("full outer join", true, true)
		];

		private static readonly (string Script, Func<Author, Book, bool?> Expected)[] matches =
		[
			("A.Nr=B.AuthorNr", (A, B) => A.Nr == B.AuthorNr),
			("A.Nr=B.AuthorNr and B.Price>=100", (A, B) => A.Nr == B.AuthorNr & LessOrEqual(100, B.Price)),
			("A.Country=B.Country or B.Price>200", (A, B) => A.Country == B.Country | Less(200, B.Price)),
			("A.Born<=B.Year<=2000", (A, B) => LessOrEqual(A.Born, B.Year) & B.Year <= 2000),
			("not (A.Nr=B.AuthorNr or B.Price<200)", (A, B) => !(A.Nr == B.AuthorNr | Less(B.Price, 200)))
		];

		private static readonly (string Script, Func<Author, Book, bool?> Expected)[] conditions =
		[
			("A.Country=\"SE\" and B.Price>100", (A, B) => A?.Country == "SE" & Less(100, B?.Price)),
			("A.Country=\"SE\" or B.Price>100", (A, B) => A?.Country == "SE" | Less(100, B?.Price)),
			("A.Country=\"SE\" xor B.Price>100", (A, B) => A?.Country == "SE" ^ Less(100, B?.Price)),
			("not (B.Price>100)", (A, B) => !Less(100, B?.Price)),
			("not (A.Country=\"SE\" and B.Price>100)", (A, B) => !(A?.Country == "SE" & Less(100, B?.Price))),
			("100<=B.Price<=200", (A, B) => LessOrEqual(100, B?.Price) & LessOrEqual(B?.Price, 200)),
			("not (100<B.Price<200)", (A, B) => !(Less(100, B?.Price) & Less(B?.Price, 200))),
			("A.Born+30<B.Year", (A, B) => Less(A?.Born + 30, B?.Year)),
			("A.Country=B.Country", (A, B) => A?.Country == B?.Country),
			("A.Country<>B.Country", (A, B) => A?.Country != B?.Country),
			("B.Price=null", (A, B) => B?.Price is null),
			("B.Price<>null and A.Born=null", (A, B) => B?.Price is not null && A?.Born is null),
			("A.Name=\"anna\"", (A, B) => A?.Name == "anna"),
			("B.Genre=Waher.Script.Test.Data.Genre.Poetry", (A, B) => B?.Genre == Genre.Poetry),
			("B.Genre=\"Poetry\" or B.Genre=\"None\"", (A, B) => B?.Genre == Genre.Poetry),
			("not (B.Genre=\"Poetry\")", (A, B) => B?.Genre != Genre.Poetry),
			("B.Genre<\"Poetry\"", (A, B) => B?.Genre < Genre.Poetry),
			("B.Price in [100,200]", (A, B) => B?.Price is 100 or 200),
			("B.Price not in [100,200]", (A, B) => B?.Price is not (100 or 200)),
			("Price>Limit", (A, B) => Less(100, B?.Price)),
			("this.Price>Limit", (A, B) => Less(100, B?.Price)),
			("Title=\"Cab\" or Name=\"BOB\"", (A, B) => B?.Title == "Cab" | A?.Name == "bob"),
			("Title=Title", (A, B) => B?.Title == "Abc"),   // The second is the variable, as in other searches.
			("Country=\"SE\"", (A, B) => Each(A, B, (Nr, Country) => Country == "SE")),
			("not (Country=\"SE\")", (A, B) => Each(A, B, (Nr, Country) => Country != "SE")),
			("Nr=2 or Price>200", (A, B) => Each(A, B, (Nr, Country) => Nr == 2 | Less(200, B?.Price)))
		];

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			foreach (string Collection in new string[] { "JoinAuthors", "JoinBooks", "JoinReviews", "JoinAuthors2", "JoinBooks2", "JoinReviews2" })
				await Database.Clear(Collection);

			await Database.Insert(authors);
			await Database.Insert(books);
			await Database.Insert(reviews);

			foreach (Author A in authors)
				await Insert("JoinAuthors2", ("Nr", A.Nr), ("Name", A.Name), ("Country", A.Country), ("Born", A.Born));

			foreach (Book B in books)
			{
				await Insert("JoinBooks2", ("Nr", B.Nr), ("AuthorNr", B.AuthorNr), ("Title", B.Title), ("Country", B.Country),
					("Year", B.Year), ("Price", B.Price), ("Genre", B.Genre));
			}

			foreach (Review R in reviews)
				await Insert("JoinReviews2", ("Nr", R.Nr), ("BookNr", R.BookNr), ("Q", R.Q));
		}

		private static Task Insert(string Collection, params (string Name, object Value)[] Properties)
		{
			return Database.Insert(new GenericObject(Collection, string.Empty, Guid.Empty,
				[.. Properties.Where(P => P.Value is not null).Select(P => new KeyValuePair<string, object>(P.Name, P.Value))]));
		}

		private static async Task<Variables> CreateVariables()
		{
			Variables Result = new()
			{
				{ "Limit", 100 },
				{ "Title", "Abc" }
			};

			for (int i = 0; i < 3; i++)
			{
				(string Authors, string Books, string Reviews) = sources[i];

				if (i != 1)
				{
					string Prefix = i == 0 ? "Typed" : "Generic";

					await Expression.EvalAsync(Prefix + "Authors:=select * from " + Authors + ";" + Prefix + "Books:=select * from " +
						Books + ";" + Prefix + "Reviews:=select * from " + Reviews, Result);
				}
			}

			return Result;
		}

		private static bool? Less(int? x, int? y)
		{
			return x.HasValue && y.HasValue ? x < y : null;
		}

		private static bool? LessOrEqual(int? x, int? y)
		{
			return x.HasValue && y.HasValue ? x <= y : null;
		}

		/// <summary>
		/// If several sources have a property used in a condition, the condition has to hold for all of them.
		/// </summary>
		private static bool? Each(Author A, Book B, Func<int, string, bool?> Condition)
		{
			return (A is null ? true : Condition(A.Nr, A.Country)) & (B is null ? true : Condition(B.Nr, B.Country));
		}

		private static IEnumerable<(TLeft Left, TRight Right)> Join<TLeft, TRight>(IEnumerable<TLeft> Left, IEnumerable<TRight> Right,
			Func<TLeft, TRight, bool?> On, bool KeepLeft, bool KeepRight)
		{
			foreach (TLeft L in Left)
			{
				bool Found = false;

				foreach (TRight R in Right)
				{
					if (On(L, R) == true)
					{
						Found = true;
						yield return (L, R);
					}
				}

				if (!Found && KeepLeft)
					yield return (L, default);
			}

			if (KeepRight)
			{
				foreach (TRight R in Right)
				{
					if (!Left.Any(L => On(L, R) == true))
						yield return (default, R);
				}
			}
		}

		private static int? Sum(IEnumerable<int?> Values)
		{
			return Values.Any(Value => Value.HasValue) ? Values.Sum() : null;
		}

		private static string Show(params object[] Row)
		{
			return string.Join(", ", Row.Select(Value => Value switch
			{
				null => "null",
				IVector V => Show([.. V.VectorElements]),
				IElement E when !ReferenceEquals(E, E.AssociatedObjectValue) => Show(E.AssociatedObjectValue),
				IFormattable F => F.ToString(null, CultureInfo.InvariantCulture),
				_ => Value.ToString()
			}));
		}

		/// <summary>
		/// Gets the rows of a search. Each row is presented as text.
		/// </summary>
		private static async Task<string[]> GetRows(string Script, Variables Variables, int NrColumns = int.MaxValue)
		{
			IElement Result = await new Expression(Script).Root.EvaluateAsync(Variables);

			if (Result.AssociatedObjectValue is null)
				return [];
			else if (Result is IMatrix Matrix)
				return [.. Matrix.VectorElements.Select(Row => Show([.. ((IVector)Row).VectorElements.Take(NrColumns)]))];
			else
				return [.. ((IVector)Result).VectorElements.Select(Value => Show(Value))];
		}

		private static async Task AssertRows(string Script, Variables Variables, IEnumerable<string> Expected)
		{
			string[] Rows = await GetRows(Script, Variables);
			string[] ExpectedRows = [.. Expected];

			Array.Sort(Rows, StringComparer.Ordinal);
			Array.Sort(ExpectedRows, StringComparer.Ordinal);

			AssertEqual(ExpectedRows, Rows, Script);
		}

		private static async Task AssertOrderedRows(string Script, Variables Variables, int NrColumns, IEnumerable<string> Expected)
		{
			AssertEqual([.. Expected], await GetRows(Script, Variables, NrColumns), Script);
		}

		private static void AssertEqual(string[] Expected, string[] Rows, string Script)
		{
			Assert.AreEqual(string.Join("; ", Expected), string.Join("; ", Rows), Script);
		}

		#region Joined searches

		/// <summary>
		/// All kinds of conditions decide which rows are returned, regardless of how the sources are joined.
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(3)]
		public async Task JOIN_Test_01_Conditions(int JoinIndex)
		{
			Variables v = await CreateVariables();
			(string Joined, bool KeepLeft, bool KeepRight) = joins[JoinIndex];

			for (int i = 0; i < matches.Length; i++)
			{
				(string On, Func<Author, Book, bool?> IsMatch) = matches[i];
				(Author A, Book B)[] Rows = [.. Join(authors, books, IsMatch, KeepLeft, KeepRight)];

				for (int k = 0; k < sources.Length; k++)
				{
					(string Authors, string Books, string _) = sources[k];
					string Script = "select A.Nr, B.Nr from " + Authors + " A " + Joined + " " + Books + " B on " + On;

					await AssertRows(Script, v, Rows.Select(Row => Show(Row.A?.Nr, Row.B?.Nr)));

					// All conditions are tested on all sources. With other ways to match objects, each condition is tested on one of them.

					for (int l = i == 0 ? 0 : (i + k) % sources.Length; l < conditions.Length; l += i == 0 ? 1 : sources.Length)
					{
						(string Condition, Func<Author, Book, bool?> Expected) = conditions[l];

						await AssertRows(Script + " where " + Condition, v,
							Rows.Where(Row => Expected(Row.A, Row.B) == true).Select(Row => Show(Row.A?.Nr, Row.B?.Nr)));
					}
				}
			}
		}
		/// <summary>
		/// Wildcards can be used for properties of objects in the database.
		/// </summary>
		[TestMethod]
		public async Task JOIN_Test_02_Like()
		{
			Variables v = await CreateVariables();
			(string Script, Func<Author, Book, bool?> Expected)[] Conditions =
			[
				("B.Title like \"%b%\"", (A, B) => B?.Title?.Contains('b')),
				("B.Title not like \"%b%\"", (A, B) => !B?.Title?.Contains('b')),
				("not (Title like \"%b%\")", (A, B) => !B?.Title?.Contains('b')),
				("Title like \"%b%\" or A.Nr=1", (A, B) => B?.Title?.Contains('b') | A?.Nr == 1),
				("Title not like \"%b%\" or A.Nr=1", (A, B) => !B?.Title?.Contains('b') | A?.Nr == 1)
			];

			foreach ((string Joined, bool KeepLeft, bool KeepRight) in joins)
			{
				(Author A, Book B)[] Rows = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, KeepLeft, KeepRight)];

				foreach ((string Authors, string Books, string _) in sources.Take(3))
				{
					foreach ((string Condition, Func<Author, Book, bool?> Expected) in Conditions)
					{
						await AssertRows("select A.Nr, B.Nr from " + Authors + " A " + Joined + " " + Books + " B on A.Nr=B.AuthorNr where " +
							Condition, v, Rows.Where(Row => Expected(Row.A, Row.B) == true).Select(Row => Show(Row.A?.Nr, Row.B?.Nr)));
					}
				}
			}
		}

		/// <summary>
		/// Three sources can be joined, in any combination of ways.
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(3)]
		public async Task JOIN_Test_03_ThreeSources(int JoinIndex)
		{
			Variables v = await CreateVariables();
			(string Script, Func<Author, Book, Review, bool?> Expected)[] Conditions =
			[
				("true", (A, B, R) => true),
				("R.Q>2 or A.Country=\"SE\"", (A, B, R) => Less(2, R?.Q) | A?.Country == "SE"),
				("not (Q>2 and B.Price>=100)", (A, B, R) => !(Less(2, R?.Q) & LessOrEqual(100, B?.Price))),
				("Nr<=3", (A, B, R) => (A is null || A.Nr <= 3) & (B is null || B.Nr <= 3) & (R is null || R.Nr <= 3))
			];
			(string Join1, bool KeepLeft1, bool KeepRight1) = joins[JoinIndex];
			(Author A, Book B)[] Rows1 = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, KeepLeft1, KeepRight1)];

			for (int i = 0; i < joins.Length; i++)
			{
				(string Join2, bool KeepLeft2, bool KeepRight2) = joins[i];
				((Author A, Book B) Left, Review R)[] Rows = [.. Join(Rows1, reviews, (Row, R) => Row.B?.Nr == R.BookNr, KeepLeft2, KeepRight2)];

				for (int k = 0; k < Conditions.Length; k++)
				{
					(string Condition, Func<Author, Book, Review, bool?> Expected) = Conditions[k];
					(string Authors, string Books, string Reviews) = sources[(JoinIndex + i + k) % sources.Length];

					await AssertRows("select A.Nr, B.Nr, R.Nr from " + Authors + " A " + Join1 + " " + Books + " B on A.Nr=B.AuthorNr " +
						Join2 + " " + Reviews + " R on B.Nr=R.BookNr where " + Condition, v,
						Rows.Where(Row => Expected(Row.Left.A, Row.Left.B, Row.R) == true).
						Select(Row => Show(Row.Left.A?.Nr, Row.Left.B?.Nr, Row.R?.Nr)));
				}
			}
		}

		/// <summary>
		/// Rows are sorted, before the first rows are taken. Missing values are sorted first.
		/// </summary>
		[TestMethod]
		public async Task JOIN_Test_04_OrderBy()
		{
			Variables v = await CreateVariables();

			foreach ((string Joined, bool KeepLeft, bool KeepRight) in new[] { joins[0], joins[3] })
			{
				(Author A, Book B)[] Rows = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, KeepLeft, KeepRight)];
				(string Script, IOrderedEnumerable<(Author A, Book B)> Expected)[] Orders =
				[
					("B.Price, ", Rows.OrderBy(Row => Row.B?.Price)),
					("Price desc, ", Rows.OrderByDescending(Row => Row.B?.Price)),
					("Price*2 desc, ", Rows.OrderByDescending(Row => Row.B?.Price)),
					("X, ", Rows.OrderBy(Row => (Row.B?.Price ?? 0) + Row.A?.Nr)),
					("Name desc, ", Rows.OrderByDescending(Row => Row.A?.Name.LowerCase, StringComparer.Ordinal)),
					("Nr desc, ", Rows.OrderByDescending(Row => Row.A?.Nr ?? Row.B?.Nr)),
					(string.Empty, Rows.OrderBy(Row => 0))
				];

				foreach ((string Authors, string Books, string _) in sources)
				{
					foreach ((string Order, IOrderedEnumerable<(Author A, Book B)> Expected) in Orders)
					{
						IEnumerable<string> Sorted = Expected.ThenBy(Row => Row.A?.Nr).ThenBy(Row => Row.B?.Nr).
							Select(Row => Show(Row.A?.Nr, Row.B?.Nr));
						string Script = "A.Nr, B.Nr, (B.Price ?? 0)+A.Nr X from " + Authors + " A " + Joined + " " + Books +
							" B on A.Nr=B.AuthorNr order by " + Order + "A.Nr, B.Nr";

						await AssertOrderedRows("select " + Script, v, 2, Sorted);
						await AssertOrderedRows("select top 3 " + Script, v, 2, Sorted.Take(3));
						await AssertOrderedRows("select top 4 " + Script + " offset 2", v, 2, Sorted.Skip(2).Take(4));
					}
				}
			}
		}

		/// <summary>
		/// Rows can be grouped. Missing values are not aggregated.
		/// </summary>
		[TestMethod]
		public async Task JOIN_Test_05_GroupBy()
		{
			Variables v = await CreateVariables();

			foreach ((string Joined, bool KeepLeft, bool KeepRight) in joins)
			{
				(Author A, Book B)[] Rows = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, KeepLeft, KeepRight)];

				foreach ((string Authors, string Books, string _) in sources)
				{
					string From = " from " + Authors + " A " + Joined + " " + Books + " B on A.Nr=B.AuthorNr group by ";

					await AssertOrderedRows("select A.Country X, count(*) N, sum(Price) S, min(B.Price), average(B.Price)*2" + From + "A.Country X order by X", v, 5,
						Rows.GroupBy(Row => Row.A?.Country).OrderBy(G => G.Key, StringComparer.Ordinal).Select(G => Show(G.Key, G.Count(),
						Sum(G.Select(Row => Row.B?.Price)), G.Min(Row => Row.B?.Price), G.Average(Row => Row.B?.Price) * 2)));

					await AssertOrderedRows("select B.Country, max(Year) M" + From + "B.Country having count(*)>1 order by M desc", v, 2,
						Rows.GroupBy(Row => Row.B?.Country).Where(G => G.Count() > 1).OrderByDescending(G => G.Max(Row => Row.B?.Year)).
						Select(G => Show(G.Key, G.Max(Row => Row.B?.Year))));

					await AssertRows("select Title, count(*)" + From + "Title", v,
						Rows.GroupBy(Row => Row.B?.Title).Select(G => Show(G.Key, G.Count())));

					await AssertOrderedRows("select UpperCase(A.Name ?? \"\"), count(*) N" + From + "A.Name X order by N desc, X", v, 2,
						Rows.GroupBy(Row => Row.A?.Name.LowerCase).OrderByDescending(G => G.Count()).ThenBy(G => G.Key, StringComparer.Ordinal).
						Select(G => Show(G.Key?.ToUpper() ?? string.Empty, G.Count())));
				}
			}

			foreach ((string Authors, string Books, string _) in sources)
			{
				await AssertOrderedRows("select A.Nr X, median(Price) from " + Authors + " A left outer join " + Books +
					" B on A.Nr=B.AuthorNr and B.Nr<>4 group by A.Nr X order by X", v, 2, ["1, 100", "2, 250", "3, 200", "4, 100", "5, null"]);
			}
		}

		/// <summary>
		/// Values are missing if a row has no object from a source, or if an object lacks a property. They are not replaced by constants
		/// (Q) or variables (Title).
		/// </summary>
		[TestMethod]
		public async Task JOIN_Test_06_MissingValues()
		{
			Variables v = await CreateVariables();
			(Author A, Book B)[] Rows1 = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, true, true)];
			((Author A, Book B) Left, Review R)[] Rows = [.. Join(Rows1, reviews, (Row, R) => Row.B?.Nr == R.BookNr, true, true)];

			foreach ((string Authors, string Books, string Reviews) in sources)
			{
				await AssertRows("select A.Nr, B.Year*2, Year+A.Nr, Title, Q, B.Title, R.Q from " + Authors + " A full outer join " + Books +
					" B on A.Nr=B.AuthorNr full outer join " + Reviews + " R on B.Nr=R.BookNr", v,
					Rows.Select(Row => Show(Row.Left.A?.Nr, Row.Left.B?.Year * 2, Row.Left.B?.Year + Row.Left.A?.Nr, Row.Left.B?.Title, Row.R?.Q, Row.Left.B?.Title, Row.R?.Q)));

				v["Rows"] = await Expression.EvalAsync("select * from " + Books + " B left outer join " + Authors +
					" A on B.AuthorNr=A.Nr where B.Country<>null order by B.Nr", v);

				AssertEqual([.. books.Where(B => B.Country is not null).Select(B => Show(B.Nr, B.Title,
					authors.FirstOrDefault(A => A.Nr == B.AuthorNr)?.Name))],
					await GetRows("[foreach Row in Rows do [Row.Nr, Row.Title, Row.Name]]", v), Books);
			}
		}

		/// <summary>
		/// Object IDs can be used in conditions.
		/// </summary>
		[TestMethod]
		public async Task JOIN_Test_07_ObjectIds()
		{
			Variables v = await CreateVariables();
			(string Script, Func<Author, Book, bool?> Expected)[] Conditions =
			[
				("A.ObjectId=Id", (A, B) => A?.Nr == 2),
				("A.ObjectId<>Id", (A, B) => A?.Nr != 2),
				("ObjectId=Id", (A, B) => A?.Nr == 2),
				("A.ObjectId in [Id]", (A, B) => A?.Nr == 2),
				("A.ObjectId=Id or B.Nr=1", (A, B) => A?.Nr == 2 || B?.Nr == 1),
				("not (A.ObjectId=Id) and B.Price>50", (A, B) => A?.Nr != 2 & Less(50, B?.Price))
			];

			foreach ((string Authors, string Books, string _) in sources.Take(3))
			{
				await Expression.EvalAsync("Id:=select top 1 ObjectId from " + Authors + " where Nr=2", v);

				foreach ((string Joined, bool KeepLeft, bool KeepRight) in joins)
				{
					(Author A, Book B)[] Rows = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, KeepLeft, KeepRight)];

					foreach ((string Condition, Func<Author, Book, bool?> Expected) in Conditions)
					{
						await AssertRows("select A.Nr, B.Nr from " + Authors + " A " + Joined + " " + Books + " B on A.Nr=B.AuthorNr where " +
							Condition, v, Rows.Where(Row => Expected(Row.A, Row.B) == true).Select(Row => Show(Row.A?.Nr, Row.B?.Nr)));
					}
				}

				await AssertRows("select A.Nr, C.Name from " + Authors + " A inner join " + Authors + " C on A.ObjectId=C.ObjectId", v,
					authors.Select(A => Show(A.Nr, A.Name)));

				// Object IDs can be combined with other conditions, also on columns that have an index.

				await AssertRows("select A.Nr, C.Nr from " + Authors + " A inner join " + Authors + " C on A.ObjectId=C.ObjectId where C.Nr>2", v,
					authors.Where(A => A.Nr > 2).Select(A => Show(A.Nr, A.Nr)));

				await AssertRows("select A.Nr, C.Nr from " + Authors + " A inner join " + Authors + " C on A.ObjectId=C.ObjectId or C.Nr=1", v,
					Join(authors, authors, (A, C) => A.Nr == C.Nr || C.Nr == 1, false, false).Select(Row => Show(Row.Left.Nr, Row.Right.Nr)));
			}
		}

		/// <summary>
		/// The same parsed search can be evaluated several times, with different variables.
		/// </summary>
		[TestMethod]
		public async Task JOIN_Test_08_Repeated()
		{
			Variables v = await CreateVariables();
			(Author A, Book B)[] Rows = [.. Join(authors, books, (A, B) => A.Nr == B.AuthorNr, true, true)];

			foreach ((string Authors, string Books, string _) in sources)
			{
				Expression Search = new("select A.Country X, count(*) N, sum(Price) from " + Authors + " A full outer join " + Books +
					" B on A.Nr=B.AuthorNr where B.Price>Limit or A.Nr>=MinNr group by A.Country X order by X");

				foreach ((int Limit, int MinNr) in new (int, int)[] { (50, 6), (100, 4), (300, 5), (50, 6) })
				{
					v["Limit"] = Limit;
					v["MinNr"] = MinNr;

					IMatrix Result = (IMatrix)await Search.Root.EvaluateAsync(v);

					AssertEqual([.. Rows.Where(Row => Row.B?.Price > Limit || Row.A?.Nr >= MinNr).GroupBy(Row => Row.A?.Country).
						OrderBy(G => G.Key, StringComparer.Ordinal).Select(G => Show(G.Key, G.Count(), Sum(G.Select(Row => Row.B?.Price))))],
						[.. Result.VectorElements.Select(Row => Show([.. ((IVector)Row).VectorElements]))], Search.Script);
				}
			}
		}

		/// <summary>
		/// Values that typed objects make available by name can be used, just as properties can.
		/// </summary>
		[TestMethod]
		[DataRow("this.Agent=\"Agent 2\"")]
		[DataRow("A.Agent=\"Agent 2\"")]
		[DataRow("Agent=\"Agent 2\"")]
		public async Task JOIN_Test_09_Indexers(string Condition)
		{
			Variables v = await CreateVariables();

			foreach ((string Joined, bool _, bool _) in joins)
			{
				foreach (int i in new int[] { 0, 3 })
				{
					await AssertRows("select A.Nr, B.Nr from " + sources[i].Authors + " A " + Joined + " " + sources[i].Books +
						" B on A.Nr=B.AuthorNr where " + Condition, v, ["2, 3", "2, 4"]);
				}
			}
		}

		#endregion

		#region Order and groups, one source

		/// <summary>
		/// The opposite of like.
		/// </summary>
		[TestMethod]
		public async Task ROWS_Test_01_NotLike()
		{
			Variables v = await CreateVariables();
			string[] Expected = [.. books.Where(B => B.Title is not null && !B.Title.Contains('b')).Select(B => Show(B.Nr))];

			foreach ((string _, string Books, string _) in sources.Take(3))
			{
				await AssertRows("select Nr from " + Books + " where Title not like \"%b%\" and Title<>null", v, Expected);
				await AssertRows("select Nr from " + Books + " where not (Title like \"%b%\") and Title<>null", v, Expected);
			}

			// The wildcard is * in FindObjects.

			await AssertRows("[foreach B in FindObjects(Waher.Script.Test.Data.Book,0,100,\"Title not like \\\"*b*\\\" and Title<>null\",\"Nr\") do B.Nr]",
				v, Expected);
		}

		/// <summary>
		/// Rows are sorted, before the first rows are taken. Missing values, and what is calculated from them, are sorted first.
		/// </summary>
		[TestMethod]
		public async Task ROWS_Test_02_OrderBy()
		{
			Variables v = await CreateVariables();
			v.Remove("Title");		// If a value is missing, and a variable has the same name, the variable is used, if sources are not joined.

			(string Script, IEnumerable<Book> Expected)[] Orders =
			[
				("Price, Nr", books.OrderBy(B => B.Price).ThenBy(B => B.Nr)),
				("Price desc, Nr", books.OrderByDescending(B => B.Price).ThenBy(B => B.Nr)),
				("Price+0, Nr desc", books.OrderBy(B => B.Price).ThenByDescending(B => B.Nr)),
				("(Nr mod 3) desc, Nr", books.OrderByDescending(B => B.Nr % 3).ThenBy(B => B.Nr)),
				("X desc, Nr", books.OrderByDescending(B => B.Price).ThenBy(B => B.Nr)),
				("Country, X, Nr", books.OrderBy(B => B.Country, StringComparer.Ordinal).ThenBy(B => B.Price).ThenBy(B => B.Nr))
			];

			foreach ((string _, string Books, string _) in sources)
			{
				foreach ((string Order, IEnumerable<Book> Expected) in Orders)
				{
					IEnumerable<string> Sorted = Expected.Select(B => Show(B.Nr, B.Title));
					string Script = "Nr, Title, Price*2 X from " + Books + " order by " + Order;

					await AssertOrderedRows("select " + Script, v, 2, Sorted);
					await AssertOrderedRows("select top 3 " + Script, v, 2, Sorted.Take(3));
					await AssertOrderedRows("select top 3 " + Script + " offset 2", v, 2, Sorted.Skip(2).Take(3));
				}
			}
		}

		/// <summary>
		/// Each value, or calculated value, gives one group. Missing values are not aggregated.
		/// </summary>
		[TestMethod]
		public async Task ROWS_Test_03_GroupBy()
		{
			Variables v = await CreateVariables();
			IGrouping<string, Book>[] Countries = [.. books.GroupBy(B => B.Country)];
			string ShowGroup(IGrouping<string, Book> G) => Show(G.Key, G.Count(), Sum(G.Select(B => B.Price)), G.Min(B => B.Price),
				G.Max(B => B.Price), G.Average(B => B.Price));

			foreach ((string Authors, string Books, string _) in sources)
			{
				string Script = "select Country X, count(*) N, sum(Price) S, min(Price), max(Price), average(Price) from " + Books + " group by Country X ";

				await AssertRows(Script, v, Countries.Select(ShowGroup));
				await AssertOrderedRows(Script + "order by X", v, 6, Countries.OrderBy(G => G.Key, StringComparer.Ordinal).Select(ShowGroup));
				await AssertOrderedRows(Script + "order by X desc", v, 6, Countries.OrderByDescending(G => G.Key, StringComparer.Ordinal).Select(ShowGroup));
				await AssertOrderedRows(Script + "order by S desc", v, 6, Countries.OrderByDescending(G => Sum(G.Select(B => B.Price))).Select(ShowGroup));
				await AssertOrderedRows(Script + "having count(*)>1 order by X", v, 6,
					Countries.Where(G => G.Count() > 1).OrderBy(G => G.Key, StringComparer.Ordinal).Select(ShowGroup));

				await AssertOrderedRows("select (Nr mod 3), count(*), max(Year) from " + Books + " group by (Nr mod 3) order by (Nr mod 3) desc", v, 3,
					books.GroupBy(B => B.Nr % 3).OrderByDescending(G => G.Key).Select(G => Show(G.Key, G.Count(), G.Max(B => B.Year))));

				await AssertOrderedRows("select UpperCase(Name), count(*) from " + Authors + " group by Name order by Name", v, 2,
					["ANNA, 2", "BOB, 1", "CIA, 1", "DAN, 1"]);

				await AssertRows("select count(*) N, sum(Price) S, min(Price), max(Price), average(Price) from " + Books, v,
					[Show(books.Length, books.Sum(B => B.Price), books.Min(B => B.Price), books.Max(B => B.Price), books.Average(B => B.Price))]);
			}
		}

		#endregion
	}
}
