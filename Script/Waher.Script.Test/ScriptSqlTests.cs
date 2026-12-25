using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Persistence.Serialization;
using Waher.Persistence.XmlLedger;
using Waher.Runtime.Console;
using Waher.Runtime.Inventory;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Objects.Matrices;
using Waher.Script.Persistence.SQL.LedgerExports;
using Waher.Script.Xml;

namespace Waher.Script.Test
{
	[TestClass]
	public class ScriptSqlTests
	{
		private static FilesProvider filesProvider = null;
		private static XmlFileLedger ledger = null;

		[AssemblyInitialize]
		public static async Task AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(Expression).Assembly,
				typeof(Graphs.Graph).Assembly,
				typeof(Graphs3D.Graph3D).Assembly,
				typeof(Statistics.StatMath).Assembly,
				typeof(XmlParser).Assembly,
				typeof(System.Text.RegularExpressions.Regex).Assembly,
				typeof(Persistence.SQL.Select).Assembly,
				typeof(Content.Functions.Duration).Assembly,
				typeof(ScriptSqlTests).Assembly,
				typeof(Database).Assembly,
				typeof(FilesProvider).Assembly,
				typeof(ObjectSerializer).Assembly,
				typeof(Duration).Assembly,
				typeof(Waher.Persistence.FullTextSearch.Search).Assembly,
				typeof(FullTextSearch.Functions.Search).Assembly,
				typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
				typeof(Threading.Functions.Sleep).Assembly,
				typeof(Waher.Content.Semantic.RdfDocument).Assembly,
				typeof(XmlFileLedger).Assembly);

			filesProvider = await FilesProvider.CreateAsync("Data", "Default", 8192, 10000, 8192, Encoding.UTF8, 10000);
			Database.Register(filesProvider);

			ledger = new XmlFileLedger(Console.Out);
			Ledger.Register(ledger);

			await Types.StartAllModules(10000);
		}

		[AssemblyCleanup]
		public static async Task AssemblyCleanup()
		{
			await Types.StopAllModules();

			if (filesProvider is not null)
			{
				await filesProvider.DisposeAsync();
				filesProvider = null;
			}
		}

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			await Database.Clear("Orders");
			await Database.Clear("WebUsers");

			await Database.Insert(new Data.Order()
			{
				OrderID = 1,
				CustomerID = 2,
				OrderDate = new DateTime(2020, 04, 30)
			});

			await Database.Insert(new Data.Order()
			{
				OrderID = 2,
				CustomerID = 3,
				OrderDate = new DateTime(2020, 05, 1)
			});

			await Database.Insert(new Data.Order()
			{
				OrderID = 3,
				CustomerID = 4,
				OrderDate = new DateTime(2020, 05, 2)
			});

			await Database.Clear("Customers");

			await Database.Insert(new Data.Customer()
			{
				CustomerID = 1,
				CustomerName = "P1",
				ContactName = "CP1",
				Country = "C1"
			});

			await Database.Insert(new Data.Customer()
			{
				CustomerID = 2,
				CustomerName = "P2",
				ContactName = "CP2",
				Country = "C2"
			});

			await Database.Insert(new Data.Customer()
			{
				CustomerID = 3,
				CustomerName = "P3",
				ContactName = "CP3",
				Country = "C2"
			});
		}

		private static async Task Test(string Script, object[][] ExpectedOutput)
		{
			Variables v = [];
			Expression Exp = new(Script);
			object Obj = await Exp.EvaluateAsync(v);
			ConsoleOut.WriteLine(Expression.ToExpressionString(Obj));

			ObjectMatrix M = Obj as ObjectMatrix;
			int NrRows, RowIndex;
			int NrColumns, ColumnIndex;

			Assert.IsNotNull(M, "Object matrix expected.");
			Assert.AreEqual(NrRows = ExpectedOutput.Length, M.Rows, "Number of rows in response incorrect.");

			for (RowIndex = 0; RowIndex < NrRows; RowIndex++)
			{
				object[] ExpectedRow = ExpectedOutput[RowIndex];
				IVector Row = M.GetRow(RowIndex);

				Assert.IsNotNull(Row, "Object row vector expected.");
				Assert.AreEqual(NrColumns = ExpectedRow.Length, Row.Dimension, "Number of columns in response incorrect.");

				for (ColumnIndex = 0; ColumnIndex < NrColumns; ColumnIndex++)
				{
					object Expected = ExpectedRow[ColumnIndex];
					object Value = Row.GetElement(ColumnIndex).AssociatedObjectValue;

					if (Expected is double ExpectedDouble &&
						Value is double ExpectedValue &&
						ExpectedDouble != 0)
					{
						double Diff = ExpectedValue / ExpectedDouble - 1.0;

						if (Math.Abs(Diff) > 1e-10)
						{
							Assert.Fail("Expected " + Expected.ToString() + ", but was " +
								Value.ToString() + " (" + (100.0 * Diff).ToString() + "%)");
						}
					}
					else
						Assert.AreEqual(Expected, Value);
				}
			}

			ScriptParsingTests.AssertParentNodesAndSubsexpressions(Exp);

			ConsoleOut.WriteLine();
			Exp.ToXml(ConsoleOut.Writer);
			ConsoleOut.WriteLine();
		}

		private static async Task Test(string Script, object[] ExpectedOutput)
		{
			Variables v = [];
			Expression Exp = new(Script);
			object Obj = await Exp.EvaluateAsync(v);
			ConsoleOut.WriteLine(Expression.ToExpressionString(Obj));

			Array V = Obj as Array;
			int Count, Index;

			Assert.IsNotNull(V, "Vector expected.");
			Assert.AreEqual(Count = ExpectedOutput.Length, V.Length, "Number of elements in response incorrect.");
			for (Index = 0; Index < Count; Index++)
			{
				object Expected = ExpectedOutput[Index];
				object Value = V.GetValue(Index);

				if (Expected is double ExpectedDouble &&
					Value is double ExpectedValue &&
					ExpectedDouble != 0)
				{
					double Diff = ExpectedValue / ExpectedDouble - 1.0;

					if (Math.Abs(Diff) > 1e-10)
					{
						Assert.Fail("Expected " + Expected.ToString() + ", but was " +
							Value.ToString() + " (" + (100.0 * Diff).ToString() + "%)");
					}
				}
				else
					Assert.AreEqual(Expected, Value);
			}

			ScriptParsingTests.AssertParentNodesAndSubsexpressions(Exp);

			ConsoleOut.WriteLine();
			Exp.ToXml(ConsoleOut.Writer);
			ConsoleOut.WriteLine();
		}

		private static async Task Test(string Script, double ExpectedOutput)
		{
			Variables v = [];
			Expression Exp = new(Script);
			object Obj = await Exp.EvaluateAsync(v);
			Assert.AreEqual(ExpectedOutput, Obj);
			ScriptParsingTests.AssertParentNodesAndSubsexpressions(Exp);
		}

		#region SELECT

		[TestMethod]
		public async Task SELECT_Test_01_Orders()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Orders",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[2d, 3d, new DateTime(2020, 5, 1)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_02_Orders_Typed()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Waher.Script.Test.Data.Order",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[2d, 3d, new DateTime(2020, 5, 1)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_03_Customers()
		{
			await Test("Select CustomerID, CustomerName, ContactName, Country from Customers",
				[
					[1d, "P1", "CP1", "C1"],
					[2d, "P2", "CP2", "C2"],
					[3d, "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_04_Customers_Typed()
		{
			await Test("Select CustomerID, CustomerName, ContactName, Country from Waher.Script.Test.Data.Customer as Customers",
				[
					[1d, "P1", "CP1", "C1"],
					[2d, "P2", "CP2", "C2"],
					[3d, "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_05_INNER_JOIN()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders inner join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_06_INNER_JOIN_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders inner join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_07_LEFT_OUTER_JOIN()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left outer join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_08_LEFT_OUTER_JOIN_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_09_LEFT_OUTER_JOIN_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_10_LEFT_OUTER_JOIN_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_11_RIGHT_OUTER_JOIN()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right outer join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_12_RIGHT_OUTER_JOIN_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_13_RIGHT_OUTER_JOIN_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_14_RIGHT_OUTER_JOIN_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_15_FULL_OUTER_JOIN()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full outer join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null],
					[null, null, "P1", "CP1", "C1"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_16_FULL_OUTER_JOIN_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null],
					[null, null, "P1", "CP1", "C1"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_17_FULL_OUTER_JOIN_3()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null],
					[null, null, "P1", "CP1", "C1"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_18_FULL_OUTER_JOIN_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null],
					[null, null, "P1", "CP1", "C1"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_19_FULL_OUTER_JOIN_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null],
					[null, null, "P1", "CP1", "C1"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_20_FULL_OUTER_JOIN_Typed_3()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null],
					[null, null, "P1", "CP1", "C1"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_21_CROSS_JOIN()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers where Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_22_CROSS_JOIN_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers",
				[
					[1d, new DateTime(2020, 4, 30), "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[1d, new DateTime(2020, 4, 30), "P3", "CP3", "C2"],
					[2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1"],
					[2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 2), "P1", "CP1", "C1"],
					[3d, new DateTime(2020, 5, 2), "P2", "CP2", "C2"],
					[3d, new DateTime(2020, 5, 2), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_23_CROSS_JOIN_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers where Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_24_CROSS_JOIN_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers",
				[
					[1d, new DateTime(2020, 4, 30), "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[1d, new DateTime(2020, 4, 30), "P3", "CP3", "C2"],
					[2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1"],
					[2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 2), "P1", "CP1", "C1"],
					[3d, new DateTime(2020, 5, 2), "P2", "CP2", "C2"],
					[3d, new DateTime(2020, 5, 2), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_25_Orders_WHERE()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Orders where OrderID=2",
				[
					[2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_26_Orders_WHERE_Typed()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Waher.Script.Test.Data.Order as Orders where OrderID=2",
				[
					[2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_27_Customers_WHERE()
		{
			await Test("Select CustomerID, CustomerName, ContactName, Country from Customers where CustomerID=2",
				[
					[2d, "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_28_Customers_WHERE_Typed()
		{
			await Test("Select CustomerID, CustomerName, ContactName, Country from Waher.Script.Test.Data.Customer as Customers where CustomerID=2",
				[
					[2d, "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_29_INNER_JOIN_WHERE()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders inner join Customers on Orders.CustomerID=Customers.CustomerID where OrderID=2",
				[
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_30_INNER_JOIN_WHERE_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders inner join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where OrderID=2",
				[
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_31_LEFT_OUTER_JOIN_WHERE()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_32_LEFT_OUTER_JOIN_WHERE_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left join Customers on Orders.CustomerID=Customers.CustomerID where Orders.CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_33_LEFT_OUTER_JOIN_WHERE_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_34_LEFT_OUTER_JOIN_WHERE_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where Orders.CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_35_RIGHT_OUTER_JOIN_WHERE()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_36_RIGHT_OUTER_JOIN_WHERE_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right join Customers on Orders.CustomerID=Customers.CustomerID where Customers.CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_37_RIGHT_OUTER_JOIN_WHERE_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_38_RIGHT_OUTER_JOIN_WHERE_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where Customers.CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_39_FULL_OUTER_JOIN_WHERE()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_40_FULL_OUTER_JOIN_WHERE_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_41_FULL_OUTER_JOIN_3_WHERE()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_42_FULL_OUTER_JOIN_WHERE_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_43_FULL_OUTER_JOIN_WHERE_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_44_FULL_OUTER_JOIN_3_WHERE_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_45_CROSS_JOIN_WHERE()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers where Orders.CustomerID=Customers.CustomerID and OrderID=2",
				[
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_46_CROSS_JOIN_WHERE_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers where Orders.OrderID=2",
				[
					[2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1"],
					[2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_47_CROSS_JOIN_WHERE_Typed()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers where Orders.CustomerID=Customers.CustomerID and OrderID=2",
				[
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_48_CROSS_JOIN_WHERE_Typed_2()
		{
			await Test("Select Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers where Orders.OrderID=2",
				[
					[2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1"],
					[2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_49_SELF_JOIN()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Orders o1 inner join Orders o2 on o1.OrderID=o2.CustomerID",
				[
					[2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)],
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_50_SELF_JOIN_2()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Orders o1, Orders o2 where o1.OrderID=o2.CustomerID",
				[
					[2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)],
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_51_SELF_JOIN_Typed()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Waher.Script.Test.Data.Order o1 inner join Waher.Script.Test.Data.Order o2 on o1.OrderID=o2.CustomerID",
				[
					[2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)],
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_52_SELF_JOIN_Typed_2()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Waher.Script.Test.Data.Order o1, Waher.Script.Test.Data.Order o2 where o1.OrderID=o2.CustomerID",
				[
					[2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)],
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_53_JOIN_3_SOURCES()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Orders o1 inner join Orders o2 on o1.OrderID=o2.CustomerID inner join Orders o3 on o2.OrderID=o3.CustomerID",
				[
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_54_JOIN_3_SOURCES_2()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Orders o1, Orders o2, Orders o3 where o1.OrderID=o2.CustomerID and o2.OrderID=o3.CustomerID",
				[
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_55_JOIN_3_SOURCES_Typed()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Waher.Script.Test.Data.Order o1 inner join Waher.Script.Test.Data.Order o2 on o1.OrderID=o2.CustomerID inner join Waher.Script.Test.Data.Order o3 on o2.OrderID=o3.CustomerID",
				[
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_56_JOIN_3_SOURCES_Typed_2()
		{
			await Test("Select o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Waher.Script.Test.Data.Order o1, Waher.Script.Test.Data.Order o2, Waher.Script.Test.Data.Order o3 where o1.OrderID=o2.CustomerID and o2.OrderID=o3.CustomerID",
				[
					[3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_57_Custom_Filters()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Orders where (OrderID & 1)=1",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_58_Custom_Filters_Typed()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Waher.Script.Test.Data.Order where (OrderID & 1)=1",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_59_GroupBy_Iterative()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Sum(A), Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B",
				[
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ],
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_60_GroupBy_Iterative_OrderBy()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Sum(A), Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B order by B",
				[
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ],
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_61_GroupBy_FullVector()
		{
			await Database.Clear("Collection1");

			Variables v = [];
			double[] Var =
			[
				(double)await Expression.EvalAsync("x:=0..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=1..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=2..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=3..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=4..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=5..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=6..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v)
			];

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Median(A), Variance(A), StdDev(A) from Collection1 group by B",
				[
					[ 0d, 50001d, Var[0], Math.Sqrt(Var[0]) ],
					[ 1d, 50002d, Var[1], Math.Sqrt(Var[1]) ],
					[ 2d, 50003d, Var[2], Math.Sqrt(Var[2]) ],
					[ 3d, 50004d, Var[3], Math.Sqrt(Var[3]) ],
					[ 4d, 50005d, Var[4], Math.Sqrt(Var[4]) ],
					[ 5d, 49999d, Var[5], Math.Sqrt(Var[5]) ],
					[ 6d, 50000d, Var[6], Math.Sqrt(Var[6]) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_62_GroupBy_FullVector_OrderBy()
		{
			await Database.Clear("Collection1");

			Variables v = [];
			double[] Var =
			[
				(double)await Expression.EvalAsync("x:=0..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=1..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=2..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=3..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=4..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=5..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=6..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v)
			];

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Median(A), Variance(A), StdDev(A) from Collection1 group by B order by B",
				[
					[ 0d, 50001d, Var[0], Math.Sqrt(Var[0]) ],
					[ 1d, 50002d, Var[1], Math.Sqrt(Var[1]) ],
					[ 2d, 50003d, Var[2], Math.Sqrt(Var[2]) ],
					[ 3d, 50004d, Var[3], Math.Sqrt(Var[3]) ],
					[ 4d, 50005d, Var[4], Math.Sqrt(Var[4]) ],
					[ 5d, 49999d, Var[5], Math.Sqrt(Var[5]) ],
					[ 6d, 50000d, Var[6], Math.Sqrt(Var[6]) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_63_GroupBy_Having()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Sum(A), Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B having Sum(A)>714270000",
				[
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_64_Top()
		{
			await Test("Select top 2 OrderID, CustomerID, OrderDate from Orders",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_65_Offset()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Orders offset 1",
				[
					[2d, 3d, new DateTime(2020, 5, 1)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_66_Top_Offset()
		{
			await Test("Select Top 1 OrderID, CustomerID, OrderDate from Orders offset 1",
				[
					[2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_67_Distinct()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select distinct B from Collection1",
				[
					0d,
					1d,
					2d,
					3d,
					4d,
					5d,
					6d
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_68_OrderBy()
		{
			await Test("Select OrderID, CustomerID, OrderDate from Orders order by OrderID desc",
				[
					[3d, 4d, new DateTime(2020, 5, 2)],
					[2d, 3d, new DateTime(2020, 5, 1)],
					[1d, 2d, new DateTime(2020, 4, 30)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_69_GroupBy_OrderBy()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B order by S",
				[
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ],
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_70_GroupBy_Top()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select top 2 B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B",
				[
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_71_GroupBy_Offset()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B offset 2",
				[
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ],
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ],
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_72_GroupBy_Top_Offset()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select top 2 B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B offset 2",
				[
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ]
				]);
		}

		#endregion

		#region SELECT GENERIC

		[TestMethod]
		public async Task SELECT_Test_GENERIC_01_Orders()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Orders",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[2d, 3d, new DateTime(2020, 5, 1)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_02_Orders_Typed()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Waher.Script.Test.Data.Order",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[2d, 3d, new DateTime(2020, 5, 1)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_03_Customers()
		{
			await Test("Select generic CustomerID, CustomerName, ContactName, Country from Customers",
				[
					[1d, "P1", "CP1", "C1"],
					[2d, "P2", "CP2", "C2"],
					[3d, "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_04_Customers_Typed()
		{
			await Test("Select generic CustomerID, CustomerName, ContactName, Country from Waher.Script.Test.Data.Customer as Customers",
				[
					[1d, "P1", "CP1", "C1"],
					[2d, "P2", "CP2", "C2"],
					[3d, "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_05_INNER_JOIN()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders inner join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_06_INNER_JOIN_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders inner join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_07_LEFT_OUTER_JOIN()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left outer join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_08_LEFT_OUTER_JOIN_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_09_LEFT_OUTER_JOIN_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_10_LEFT_OUTER_JOIN_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"],
					[3d, new DateTime(2020, 5, 02), null, null, null]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_11_RIGHT_OUTER_JOIN()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right outer join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_12_RIGHT_OUTER_JOIN_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_13_RIGHT_OUTER_JOIN_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_14_RIGHT_OUTER_JOIN_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[null, null, "P1", "CP1", "C1"],
					[1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2"],
					[2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2"]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_15_FULL_OUTER_JOIN()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full outer join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 02), null, null, null ],
					[ null, null, "P1", "CP1", "C1" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_16_FULL_OUTER_JOIN_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full join Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 02), null, null, null ],
					[ null, null, "P1", "CP1", "C1" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_17_FULL_OUTER_JOIN_3()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 02), null, null, null ],
					[ null, null, "P1", "CP1", "C1" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_18_FULL_OUTER_JOIN_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 02), null, null, null ],
					[ null, null, "P1", "CP1", "C1" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_19_FULL_OUTER_JOIN_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 02), null, null, null ],
					[ null, null, "P1", "CP1", "C1" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_20_FULL_OUTER_JOIN_Typed_3()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 02), null, null, null ],
					[ null, null, "P1", "CP1", "C1" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_21_CROSS_JOIN()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers where Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_22_CROSS_JOIN_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers",
				[
					[ 1d, new DateTime(2020, 4, 30), "P1", "CP1", "C1" ],
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 1d, new DateTime(2020, 4, 30), "P3", "CP3", "C2" ],
					[ 2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1" ],
					[ 2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 2), "P1", "CP1", "C1" ],
					[ 3d, new DateTime(2020, 5, 2), "P2", "CP2", "C2" ],
					[ 3d, new DateTime(2020, 5, 2), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_23_CROSS_JOIN_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers where Orders.CustomerID=Customers.CustomerID",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_24_CROSS_JOIN_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers",
				[
					[ 1d, new DateTime(2020, 4, 30), "P1", "CP1", "C1" ],
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ],
					[ 1d, new DateTime(2020, 4, 30), "P3", "CP3", "C2" ],
					[ 2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1" ],
					[ 2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2" ],
					[ 3d, new DateTime(2020, 5, 2), "P1", "CP1", "C1" ],
					[ 3d, new DateTime(2020, 5, 2), "P2", "CP2", "C2" ],
					[ 3d, new DateTime(2020, 5, 2), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_25_Orders_WHERE()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Orders where OrderID=2",
				[
					[ 2d, 3d, new DateTime(2020, 5, 1) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_26_Orders_WHERE_Typed()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Waher.Script.Test.Data.Order as Orders where OrderID=2",
				[
					[ 2d, 3d, new DateTime(2020, 5, 1) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_27_Customers_WHERE()
		{
			await Test("Select generic CustomerID, CustomerName, ContactName, Country from Customers where CustomerID=2",
				[
					[ 2d, "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_28_Customers_WHERE_Typed()
		{
			await Test("Select generic CustomerID, CustomerName, ContactName, Country from Waher.Script.Test.Data.Customer as Customers where CustomerID=2",
				[
					[ 2d, "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_29_INNER_JOIN_WHERE()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders inner join Customers on Orders.CustomerID=Customers.CustomerID where OrderID=2",
				[
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_30_INNER_JOIN_WHERE_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders inner join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where OrderID=2",
				[
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_31_LEFT_OUTER_JOIN_WHERE()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_32_LEFT_OUTER_JOIN_WHERE_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders left join Customers on Orders.CustomerID=Customers.CustomerID where Orders.CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_33_LEFT_OUTER_JOIN_WHERE_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_34_LEFT_OUTER_JOIN_WHERE_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders left join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where Orders.CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_35_RIGHT_OUTER_JOIN_WHERE()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_36_RIGHT_OUTER_JOIN_WHERE_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders right join Customers on Orders.CustomerID=Customers.CustomerID where Customers.CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_37_RIGHT_OUTER_JOIN_WHERE_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_38_RIGHT_OUTER_JOIN_WHERE_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders right join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where Customers.CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_39_FULL_OUTER_JOIN_WHERE()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_40_FULL_OUTER_JOIN_WHERE_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders full join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_41_FULL_OUTER_JOIN_3_WHERE()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders outer join Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_42_FULL_OUTER_JOIN_WHERE_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_43_FULL_OUTER_JOIN_WHERE_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders full join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_44_FULL_OUTER_JOIN_3_WHERE_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders outer join Waher.Script.Test.Data.Customer as Customers on Orders.CustomerID=Customers.CustomerID where CustomerID=2",
				[
					[ 1d, new DateTime(2020, 4, 30), "P2", "CP2", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_45_CROSS_JOIN_WHERE()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers where Orders.CustomerID=Customers.CustomerID and OrderID=2",
				[
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_46_CROSS_JOIN_WHERE_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Orders, Customers where Orders.OrderID=2",
				[
					[ 2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1" ],
					[ 2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_47_CROSS_JOIN_WHERE_Typed()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers where Orders.CustomerID=Customers.CustomerID and OrderID=2",
				[
					[ 2d, new DateTime(2020, 5, 01), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_48_CROSS_JOIN_WHERE_Typed_2()
		{
			await Test("Select generic Orders.OrderID, Orders.OrderDate, Customers.CustomerName, Customers.ContactName, Customers.Country from Waher.Script.Test.Data.Order as Orders, Waher.Script.Test.Data.Customer as Customers where Orders.OrderID=2",
				[
					[ 2d, new DateTime(2020, 5, 1), "P1", "CP1", "C1" ],
					[ 2d, new DateTime(2020, 5, 1), "P2", "CP2", "C2" ],
					[ 2d, new DateTime(2020, 5, 1), "P3", "CP3", "C2" ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_49_SELF_JOIN()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Orders o1 inner join Orders o2 on o1.OrderID=o2.CustomerID",
				[
					[ 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ],
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_50_SELF_JOIN_2()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Orders o1, Orders o2 where o1.OrderID=o2.CustomerID",
				[
					[ 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ],
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_51_SELF_JOIN_Typed()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Waher.Script.Test.Data.Order o1 inner join Waher.Script.Test.Data.Order o2 on o1.OrderID=o2.CustomerID",
				[
					[ 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ],
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_52_SELF_JOIN_Typed_2()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate from Waher.Script.Test.Data.Order o1, Waher.Script.Test.Data.Order o2 where o1.OrderID=o2.CustomerID",
				[
					[ 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ],
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_53_JOIN_3_SOURCES()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Orders o1 inner join Orders o2 on o1.OrderID=o2.CustomerID inner join Orders o3 on o2.OrderID=o3.CustomerID",
				[
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_54_JOIN_3_SOURCES_2()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Orders o1, Orders o2, Orders o3 where o1.OrderID=o2.CustomerID and o2.OrderID=o3.CustomerID",
				[
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_55_JOIN_3_SOURCES_Typed()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Waher.Script.Test.Data.Order o1 inner join Waher.Script.Test.Data.Order o2 on o1.OrderID=o2.CustomerID inner join Waher.Script.Test.Data.Order o3 on o2.OrderID=o3.CustomerID",
				[
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_56_JOIN_3_SOURCES_Typed_2()
		{
			await Test("Select generic o1.OrderID, o1.CustomerID, o1.OrderDate, o2.OrderID, o2.CustomerID, o2.OrderDate, o3.OrderID, o3.CustomerID, o3.OrderDate from Waher.Script.Test.Data.Order o1, Waher.Script.Test.Data.Order o2, Waher.Script.Test.Data.Order o3 where o1.OrderID=o2.CustomerID and o2.OrderID=o3.CustomerID",
				[
					[ 3d, 4d, new DateTime(2020, 5, 2), 2d, 3d, new DateTime(2020, 5, 1), 1d, 2d, new DateTime(2020, 4, 30) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_57_Custom_Filters()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Orders where (OrderID & 1)=1",
				[
					[ 1d, 2d, new DateTime(2020, 4, 30) ],
					[ 3d, 4d, new DateTime(2020, 5, 2) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_58_Custom_Filters_Typed()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Waher.Script.Test.Data.Order where (OrderID & 1)=1",
				[
					[ 1d, 2d, new DateTime(2020, 4, 30) ],
					[ 3d, 4d, new DateTime(2020, 5, 2) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_59_GroupBy_Iterative()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Sum(A), Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B",
				[
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ],
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_60_GroupB_Iterative_OrderBy()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Sum(A), Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B order by B",
				[
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ],
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_61_GroupBy_FullVector()
		{
			await Database.Clear("Collection1");

			Variables v = [];
			double[] Var =
			[
				(double)await Expression.EvalAsync("x:=0..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=1..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=2..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=3..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=4..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=5..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=6..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v)
			];

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Median(A), Variance(A), StdDev(A) from Collection1 group by B",
				[
					[ 0d, 50001d, Var[0], Math.Sqrt(Var[0]) ],
					[ 1d, 50002d, Var[1], Math.Sqrt(Var[1]) ],
					[ 2d, 50003d, Var[2], Math.Sqrt(Var[2]) ],
					[ 3d, 50004d, Var[3], Math.Sqrt(Var[3]) ],
					[ 4d, 50005d, Var[4], Math.Sqrt(Var[4]) ],
					[ 5d, 49999d, Var[5], Math.Sqrt(Var[5]) ],
					[ 6d, 50000d, Var[6], Math.Sqrt(Var[6]) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_62_GroupBy_FullVector_OrderBy()
		{
			await Database.Clear("Collection1");

			Variables v = [];
			double[] Var =
			[
				(double)await Expression.EvalAsync("x:=0..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=1..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=2..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=3..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=4..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=5..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v),
				(double)await Expression.EvalAsync("x:=6..99999|7;n:=count(x);E:=avg(x);sum((x-E)^2)/n;", v)
			];

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Median(A), Variance(A), StdDev(A) from Collection1 group by B order by B",
				[
					[ 0d, 50001d, Var[0], Math.Sqrt(Var[0]) ],
					[ 1d, 50002d, Var[1], Math.Sqrt(Var[1]) ],
					[ 2d, 50003d, Var[2], Math.Sqrt(Var[2]) ],
					[ 3d, 50004d, Var[3], Math.Sqrt(Var[3]) ],
					[ 4d, 50005d, Var[4], Math.Sqrt(Var[4]) ],
					[ 5d, 49999d, Var[5], Math.Sqrt(Var[5]) ],
					[ 6d, 50000d, Var[6], Math.Sqrt(Var[6]) ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_63_GroupBy_Having()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Sum(A), Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B having Sum(A)>714270000",
				[
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_64_Top()
		{
			await Test("Select generic top 2 OrderID, CustomerID, OrderDate from Orders",
				[
					[1d, 2d, new DateTime(2020, 4, 30)],
					[2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_65_Offset()
		{
			await Test("Select Generic OrderID, CustomerID, OrderDate from Orders offset 1",
				[
					[2d, 3d, new DateTime(2020, 5, 1)],
					[3d, 4d, new DateTime(2020, 5, 2)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_66_Top_Offset()
		{
			await Test("Select generic Top 1 OrderID, CustomerID, OrderDate from Orders offset 1",
				[
					[2d, 3d, new DateTime(2020, 5, 1)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_67_Distinct()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic distinct B from Collection1",
				[
					0d,
					1d,
					2d,
					3d,
					4d,
					5d,
					6d
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_68_OrderBy()
		{
			await Test("Select generic OrderID, CustomerID, OrderDate from Orders order by OrderID desc",
				[
					[3d, 4d, new DateTime(2020, 5, 2)],
					[2d, 3d, new DateTime(2020, 5, 1)],
					[1d, 2d, new DateTime(2020, 4, 30)]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_69_GroupBy_OrderBy()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B order by S",
				[
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ],
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ],
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_70_GroupBy_Top()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic top 2 B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B",
				[
					[ 0d, 714264285d, 0d, 0d, 99995d, (0d + 99995d) / 2, 0d, 99995d, 0d, 131071d, 116859d, 14286d ],
					[ 1d, 714278571d, 0d, 1d, 99996d, (1d + 99996d) / 2, 1d, 99996d, 0d, 131071d, 65609d, 14286d ]
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_71_GroupBy_Offset()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B offset 2",
				[
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ],
					[ 4d, 714321429d, 0d, 4d, 99999d, (4d + 99999d) / 2, 4d, 99999d, 0d, 131071d, 22971d, 14286d ],
					[ 5d, 714235715d, 0d, 5d, 99993d, (5d + 99993d) / 2, 5d, 99993d, 0d, 131071d, 108521d, 14285d ],
					[ 6d, 714250000d, 0d, 6d, 99994d, (6d + 99994d) / 2, 6d, 99994d, 0d, 131071d, 130998d, 14285d ],
				]);
		}

		[TestMethod]
		public async Task SELECT_Test_GENERIC_72_GroupBy_Top_Offset()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"select generic top 2 B, Sum(A) S, Prod(A), Min(A), Max(A), Average(A), First(A), Last(A), And(A), Or(A), Xor(A), Count(*) from Collection1 group by B offset 2",
				[
					[ 2d, 714292857d, 0d, 2d, 99997d, (2d + 99997d) / 2, 2d, 99997d, 0d, 131071d, 51231d, 14286d ],
					[ 3d, 714307143d, 0d, 3d, 99998d, (3d + 99998d) / 2, 3d, 99998d, 0d, 131071d, 457d, 14286d ]
				]);
		}

		#endregion

		#region INSERT

		[TestMethod]
		public async Task INSERT_Test_01_INSERT_VALUES()
		{
			await Test(
				"insert into WebUsers (UserName, Password) values (\"User01\", \"Pwd01\");" +
				"select UserName, Password from WebUsers where UserName=\"User01\" order by UserName",
				[
					[ "User01", "Pwd01" ]
				]);
		}

		[TestMethod]
		public async Task INSERT_Test_02_INSERT_SELECT_Columns()
		{
			await Test(
				"ToStr(i):=i<10?\"0\"+i:i;" +
				"insert into WebUsers select UserName, Password from [foreach i in 2..10 do {UserName:\"User\"+ToStr(i),Password:\"Pwd\"+ToStr(i)}];" +
				"select UserName, Password from WebUsers where UserName>=\"User02\" and UserName<=\"User10\" order by UserName",
				[
					[ "User02", "Pwd02" ],
					[ "User03", "Pwd03" ],
					[ "User04", "Pwd04" ],
					[ "User05", "Pwd05" ],
					[ "User06", "Pwd06" ],
					[ "User07", "Pwd07" ],
					[ "User08", "Pwd08" ],
					[ "User09", "Pwd09" ],
					[ "User10", "Pwd10" ]
				]);
		}

		[TestMethod]
		public async Task INSERT_Test_03_INSERT_SELECT_Objects()
		{
			await Test(
				"insert into WebUsers select * from [foreach i in 11..20 do {UserName:\"User\"+i,Password:\"Pwd\"+i}];" +
				"select UserName, Password from WebUsers where UserName>=\"User11\" and UserName<=\"User20\" order by UserName",
				[
					[ "User11", "Pwd11" ],
					[ "User12", "Pwd12" ],
					[ "User13", "Pwd13" ],
					[ "User14", "Pwd14" ],
					[ "User15", "Pwd15" ],
					[ "User16", "Pwd16" ],
					[ "User17", "Pwd17" ],
					[ "User18", "Pwd18" ],
					[ "User19", "Pwd19" ],
					[ "User20", "Pwd20" ]
				]);
		}

		[TestMethod]
		public async Task INSERT_Test_04_INSERT_OBJECT()
		{
			await Test(
				"insert into WebUsers object {UserName:\"User21\",Password:\"Pwd21\"};" +
				"select UserName, Password from WebUsers where UserName=\"User21\" order by UserName",
				[
					[ "User21", "Pwd21" ]
				]);
		}

		[TestMethod]
		public async Task INSERT_Test_05_INSERT_OBJECTS_1()
		{
			await Test(
				"insert into WebUsers objects " +
				"[{UserName:\"User22\",Password:\"Pwd22\"}," +
				"{UserName:\"User23\",Password:\"Pwd23\"}," +
				"{UserName:\"User24\",Password:\"Pwd24\"}];" +
				"select UserName, Password from WebUsers where UserName>=\"User22\" and UserName<=\"User24\" order by UserName",
				[
					[ "User22", "Pwd22" ],
					[ "User23", "Pwd23" ],
					[ "User24", "Pwd24" ]
				]);
		}

		[TestMethod]
		public async Task INSERT_Test_06_INSERT_OBJECTS_2()
		{
			await Test(
				"insert into WebUsers objects [foreach i in 25..27 do {UserName:\"User\"+i,Password:\"Pwd\"+i}];" +
				"select UserName, Password from WebUsers where UserName>=\"User25\" and UserName<=\"User27\" order by UserName",
				[
					[ "User25", "Pwd25" ],
					[ "User26", "Pwd26" ],
					[ "User27", "Pwd27" ]
				]);
		}

		[TestMethod]
		public async Task INSERT_Test_07_INSERT_OBJECTS_3()
		{
			await Test(
				"insert into WebUsers objects {foreach i in 28..30 do {UserName:\"User\"+i,Password:\"Pwd\"+i}};" +
				"select UserName, Password from WebUsers where UserName>=\"User28\" and UserName<=\"User30\" order by UserName",
				[
					[ "User28", "Pwd28" ],
					[ "User29", "Pwd29" ],
					[ "User30", "Pwd30" ]
				]);
		}

		#endregion

		#region DELETE

		[TestMethod]
		public async Task DELETE_Test_01()
		{
			await Database.Clear("Collection1");

			await Test(
				"insert into Collection1 objects {foreach i in 0..99999 do {A:i,B:i MOD 7}};" +
				"delete from Collection1 where A MOD 2 = 0", 50000);

			await Test(
				"select count(*) from Collection1", 50000);
		}

		#endregion

		#region RECORD

		[TestMethod]
		public async Task RECORD_Test_01_DEFAULT_OBJECT()
		{
			await Test(
				"record into WebUsers object {UserName:\"User21\",Password:\"Pwd21\"};",
				1);
		}

		[TestMethod]
		public async Task RECORD_Test_02_DEFAULT_OBJECTS_1()
		{
			await Test(
				"record into WebUsers objects " +
				"{UserName:\"User22\",Password:\"Pwd22\"}," +
				"{UserName:\"User23\",Password:\"Pwd23\"}," +
				"{UserName:\"User24\",Password:\"Pwd24\"};",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_03_DEFAULT_OBJECTS_2()
		{
			await Test(
				"record into WebUsers objects [foreach i in 25..27 do {UserName:\"User\"+i,Password:\"Pwd\"+i}];",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_04_NEW_OBJECT()
		{
			await Test(
				"record into WebUsers new object {UserName:\"User21\",Password:\"Pwd21\"};",
				1);
		}

		[TestMethod]
		public async Task RECORD_Test_05_NEW_OBJECTS_1()
		{
			await Test(
				"record into WebUsers new objects " +
				"{UserName:\"User22\",Password:\"Pwd22\"}," +
				"{UserName:\"User23\",Password:\"Pwd23\"}," +
				"{UserName:\"User24\",Password:\"Pwd24\"};",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_06_NEW_OBJECTS_2()
		{
			await Test(
				"record into WebUsers new objects [foreach i in 25..27 do {UserName:\"User\"+i,Password:\"Pwd\"+i}];",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_07_UPDATE_OBJECT()
		{
			await Test(
				"record into WebUsers update object {UserName:\"User21\",Password:\"Pwd21\"};",
				1);
		}

		[TestMethod]
		public async Task RECORD_Test_08_UPDATE_OBJECTS_1()
		{
			await Test(
				"record into WebUsers update objects " +
				"{UserName:\"User22\",Password:\"Pwd22\"}," +
				"{UserName:\"User23\",Password:\"Pwd23\"}," +
				"{UserName:\"User24\",Password:\"Pwd24\"};",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_09_UPDATE_OBJECTS_2()
		{
			await Test(
				"record into WebUsers update objects [foreach i in 25..27 do {UserName:\"User\"+i,Password:\"Pwd\"+i}];",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_10_DELETE_OBJECT()
		{
			await Test(
				"record into WebUsers delete object {UserName:\"User21\",Password:\"Pwd21\"};",
				1);
		}

		[TestMethod]
		public async Task RECORD_Test_11_DELETE_OBJECTS_1()
		{
			await Test(
				"record into WebUsers delete objects " +
				"{UserName:\"User22\",Password:\"Pwd22\"}," +
				"{UserName:\"User23\",Password:\"Pwd23\"}," +
				"{UserName:\"User24\",Password:\"Pwd24\"};",
				3);
		}

		[TestMethod]
		public async Task RECORD_Test_12_DELETE_OBJECTS_2()
		{
			await Test(
				"record into WebUsers delete objects [foreach i in 25..27 do {UserName:\"User\"+i,Password:\"Pwd\"+i}];",
				3);
		}

		#endregion

		#region Dates

		private const int NrDates = 40;

		/// <summary>
		/// Creates objects with dates in universal time, in local time, without time zone and with an offset.
		/// </summary>
		private static async Task CreateDates()
		{
			await Database.Clear("Dates");
			await Database.Clear("DateNumbers");

			for (int i = 0; i < NrDates; i++)
			{
				int Nr = (i * 7) % NrDates;

				await Database.Insert(new GenericObject("Dates", string.Empty, Guid.Empty,
					new KeyValuePair<string, object>("Nr", Nr),
					new KeyValuePair<string, object>("Created", CreateDate(Nr, i))));

				await Database.Insert(new GenericObject("DateNumbers", string.Empty, Guid.Empty,
					new KeyValuePair<string, object>("Nr", Nr)));
			}
		}

		private static object CreateDate(int Nr, int Kind)
		{
			DateTime TP = new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc).AddMinutes(30 * Nr);

			return (Kind % 4) switch
			{
				0 => (object)TP,
				1 => TP.ToLocalTime(),
				2 => DateTime.SpecifyKind(TP.ToLocalTime(), DateTimeKind.Unspecified),
				_ => new DateTimeOffset(TP).ToOffset(TimeSpan.FromHours(5))
			};
		}

		private static async Task<int[]> GetNumbers(string Script, Variables Variables)
		{
			Array Result = Assert.IsInstanceOfType<Array>(await new Expression(Script).EvaluateAsync(Variables), Script);

			return [.. Result.Cast<object>().Select(Nr => Convert.ToInt32(Nr))];
		}

		/// <summary>
		/// Dates are compared by the points in time they represent, whether the database or script evaluates the condition. Dates
		/// without a time zone are in local time.
		/// </summary>
		/// <param name="Script">Script, except for the condition.</param>
		/// <param name="Field">Reference to the date in the condition.</param>
		/// <param name="Ranges">If ranges are tested also.</param>
		[TestMethod]
		[DataRow("select Nr from Dates where ", "Created", true)]
		[DataRow("select Nr from Dates where ", "Created.AddDays(0)", true)]
		[DataRow("X:=select * from Dates;select Nr from X where ", "Created", true)]
		[DataRow("select D.Nr from Dates D inner join DateNumbers O on D.Nr=O.Nr where ", "D.Created", false)]
		[DataRow("select Nr from Dates group by Nr having ", "Max(Created)", true)]
		public async Task DATES_Test_01_Conditions(string Script, string Field, bool Ranges)
		{
			await CreateDates();

			for (int Kind = 0; Kind < 4; Kind++)
			{
				Variables v = new()
				{
					{ "T1", CreateDate(10, Kind) },
					{ "T2", CreateDate(20, Kind + 1) }
				};

				await AssertFound("#=T1", Nr => Nr == 10);
				await AssertFound("T1===#", Nr => Nr == 10);
				await AssertFound("#<>T1", Nr => Nr != 10);
				await AssertFound("#<T1", Nr => Nr < 10);
				await AssertFound("#<=T1", Nr => Nr <= 10);
				await AssertFound("#>T1", Nr => Nr > 10);
				await AssertFound("T1<=#", Nr => Nr >= 10);
				await AssertFound("# in [T1,T2]", Nr => Nr == 10 || Nr == 20);
				await AssertFound("# in {T1,T2}", Nr => Nr == 10 || Nr == 20);
				await AssertFound("# not in [T1,T2]", Nr => Nr != 10 && Nr != 20);
				await AssertFound("#>=T1 and #<T2", Nr => Nr >= 10 && Nr < 20);
				await AssertFound("#<T1 or #>T2", Nr => Nr < 10 || Nr > 20);
				await AssertFound("#<T2 xor #<T1", Nr => Nr >= 10 && Nr < 20);
				await AssertFound("not (#<T1)", Nr => Nr >= 10);

				if (Ranges)
				{
					await AssertFound("T1<=#<T2", Nr => Nr >= 10 && Nr < 20);
					await AssertFound("T2>=#>T1", Nr => Nr > 10 && Nr <= 20);
				}

				async Task AssertFound(string Condition, Predicate<int> Expected)
				{
					string s = Script + Condition.Replace("#", Field);
					int[] Numbers = await GetNumbers(s, v);

					Array.Sort(Numbers);
					CollectionAssert.AreEqual(Enumerable.Range(0, NrDates).Where(Nr => Expected(Nr)).ToArray(), Numbers,
						s + ", T1: " + v["T1"] + ", found: " + string.Join(", ", Numbers));
				}
			}
		}

		/// <summary>
		/// Dates are sorted by the points in time they represent, whether the database or script sorts them.
		/// </summary>
		[TestMethod]
		[DataRow("select Nr from Dates order by Created")]
		[DataRow("select Nr from Dates order by Created.AddDays(0)")]
		public async Task DATES_Test_02_OrderBy(string Script)
		{
			await CreateDates();

			int[] Expected = [.. Enumerable.Range(0, NrDates)];

			CollectionAssert.AreEqual(Expected, await GetNumbers(Script, []));

			Array.Reverse(Expected);
			CollectionAssert.AreEqual(Expected, await GetNumbers(Script + " desc", []));
		}

		/// <summary>
		/// Timestamps and properties in the ledger are compared by the points in time they represent.
		/// </summary>
		[TestMethod]
		public async Task DATES_Test_03_Ledger()
		{
			for (int Kind = 0; Kind < 4; Kind++)
			{
				Variables v = new()
				{
					{ "T1", CreateDate(10, Kind) },
					{ "T2", CreateDate(20, Kind + 1) }
				};
				ExportCounter Counter = new(new ExportToJson());
				ExportCondition Condition = new(Counter, new Expression("Timestamp>=T1 and Created<T2").Root, v, null);

				await Condition.StartCollection("Dates");
				await Condition.StartBlock("Block");

				for (int Nr = 0; Nr < NrDates; Nr++)
				{
					await Condition.StartEntry(Guid.NewGuid().ToString(), string.Empty, EntryType.New, (DateTimeOffset)CreateDate(Nr, 3));
					await Condition.ReportProperty("Created", CreateDate(Nr, Nr));
					await Condition.EndEntry();
				}

				await Condition.EndBlock();
				await Condition.EndCollection();

				Assert.AreEqual(10, Counter.NrEntries, "T1: " + v["T1"]);
			}
		}

		/// <summary>
		/// Conditions in statements that change objects compare dates in the same way.
		/// </summary>
		/// <param name="Field">Reference to the date in the condition.</param>
		[TestMethod]
		[DataRow("Created")]
		[DataRow("Created.AddDays(0)")]
		public async Task DATES_Test_04_UpdateAndDelete(string Field)
		{
			for (int Kind = 0; Kind < 4; Kind++)
			{
				Variables v = new()
				{
					{ "T1", CreateDate(10, Kind) },
					{ "T2", CreateDate(20, Kind + 1) }
				};

				await CreateDates();

				await Expression.EvalAsync("update Dates set Found=true where " + Field + ">=T1", v);
				CollectionAssert.AreEqual(Enumerable.Range(10, NrDates - 10).ToArray(),
					await GetNumbers("select Nr from Dates where Found=true order by Nr", v));

				await Expression.EvalAsync("delete from Dates where " + Field + "<T2", v);
				CollectionAssert.AreEqual(Enumerable.Range(20, NrDates - 20).ToArray(),
					await GetNumbers("select Nr from Dates order by Nr", v));
			}
		}

		/// <summary>
		/// Outside of searches, script compares dates and times of day as they are written, regardless of time zones.
		/// </summary>
		[TestMethod]
		public async Task DATES_Test_05_OutsideOfSearches()
		{
			await ScriptEvaluationTests.Test("DateTime(2026,12,24)=DateTimeUtc(2026,12,24)", true);
			await ScriptEvaluationTests.Test("DateTime(2026,12,24)<=DateTimeUtc(2026,12,24)<DateTime(2026,12,24,0,0,1)", true);
			await ScriptEvaluationTests.Test("DateTimeUtc(2026,12,24) in [DateTime(2026,12,24)]", true);
		}

		#endregion

		/* TODO:
		 *	SELECT
		 *		UNION	
		 */

	}
}
