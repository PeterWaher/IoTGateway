using System.Security.Authentication;

namespace Waher.Runtime.Geo.Test
{
	[TestClass]
	public sealed class GeoBoxCollectionTests
	{
		[TestMethod]
		public void Test_01_Add_SingleBox()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));

			collection.Add(box);

			Console.WriteLine(collection.Export());

			Assert.AreEqual(1, collection.Count);
			Assert.IsTrue(collection.Contains(box));
		}

		[TestMethod]
		public void Test_02_Add_MultipleBoxes()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box1 = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			var box2 = new GeoBoundingBox(new GeoPosition(-10, -20), new GeoPosition(0, 0));
			var box3 = new GeoBoundingBox(new GeoPosition(50, 60), new GeoPosition(70, 80));

			collection.Add(box1);
			collection.Add(box2);
			collection.Add(box3);

			Console.WriteLine(collection.Export());

			Assert.AreEqual(3, collection.Count);
			Assert.IsTrue(collection.Contains(box1));
			Assert.IsTrue(collection.Contains(box2));
			Assert.IsTrue(collection.Contains(box3));
		}

		[TestMethod]
		public void Test_03_Add_DuplicateBox()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));

			collection.Add(box);
			// Adding the same box again should not throw or increase count
			collection.Add(box);

			Console.WriteLine(collection.Export());

			Assert.AreEqual(1, collection.Count);
		}

		[TestMethod]
		public void Test_04_Add_DuplicateBoxIdDifferentInstance()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box1 = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			var box2 = new GeoBoundingBox(box1.BoxId, new GeoPosition(11, 20), new GeoPosition(30, 40));

			collection.Add(box1);

			Console.WriteLine(collection.Export());

			Assert.Throws<ArgumentException>(() => collection.Add(box2));
		}

		[TestMethod]
		public void Test_05_Remove_ExistingBox()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));

			collection.Add(box);
			bool removed = collection.Remove(box);

			Console.WriteLine(collection.Export());

			Assert.IsTrue(removed);
			Assert.AreEqual(0, collection.Count);
			Assert.IsFalse(collection.Contains(box));
		}

		[TestMethod]
		public void Test_06_Remove_NonExistentBox()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));

			bool removed = collection.Remove(box);

			Console.WriteLine(collection.Export());

			Assert.IsFalse(removed);
			Assert.AreEqual(0, collection.Count);
		}

		[TestMethod]
		public void Test_07_Clear_Collection()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>
			{
				new(new GeoPosition(10, 20), new GeoPosition(30, 40)),
				new(new GeoPosition(-10, -20), new GeoPosition(0, 0))
			};

			collection.Clear();

			Console.WriteLine(collection.Export());

			Assert.AreEqual(0, collection.Count);
		}

		[TestMethod]
		public void Test_08_CopyTo_Array()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box1 = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			var box2 = new GeoBoundingBox(new GeoPosition(-10, -20), new GeoPosition(0, 0));
			collection.Add(box1);
			collection.Add(box2);

			var array = new GeoBoundingBox[5];
			collection.CopyTo(array, 1);

			Console.WriteLine(collection.Export());

			Assert.IsNull(array[0]);
			Assert.IsNotNull(array[1]);
			Assert.IsNotNull(array[2]);
			Assert.IsNull(array[3]);
			Assert.IsNull(array[4]);
			Assert.IsTrue(array[1].Equals(box1) || array[1].Equals(box2));
			Assert.IsTrue(array[2].Equals(box1) || array[2].Equals(box2));
		}

		[TestMethod]
		public void Test_09_ToArray()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box1 = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			var box2 = new GeoBoundingBox(new GeoPosition(-10, -20), new GeoPosition(0, 0));
			collection.Add(box1);
			collection.Add(box2);

			var array = collection.ToArray();

			Console.WriteLine(collection.Export());

			Assert.HasCount(2, array);
			Assert.IsTrue(Array.Exists(array, b => b.Equals(box1)));
			Assert.IsTrue(Array.Exists(array, b => b.Equals(box2)));
		}

		[TestMethod]
		public void Test_10_Enumeration()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box1 = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			var box2 = new GeoBoundingBox(new GeoPosition(-10, -20), new GeoPosition(0, 0));
			collection.Add(box1);
			collection.Add(box2);

			var found = new List<GeoBoundingBox>();
			foreach (var box in collection)
				found.Add(box);

			Console.WriteLine(collection.Export());

			Assert.HasCount(2, found);
			Assert.IsTrue(found.Exists(b => b.Equals(box1)));
			Assert.IsTrue(found.Exists(b => b.Equals(box2)));
		}

		[TestMethod]
		public void Test_11_Find_PositionInsideBox()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			collection.Add(box);

			var pos = new GeoPosition(20, 30);
			var results = collection.Find(pos);

			Console.WriteLine(collection.Export());

			Assert.HasCount(1, results);
			Assert.IsTrue(results[0].Equals(box));
		}

		[TestMethod]
		public void Test_12_Find_PositionOutsideBox()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40));
			collection.Add(box);

			var pos = new GeoPosition(50, 60);
			var results = collection.Find(pos);

			Console.WriteLine(collection.Export());

			Assert.IsEmpty(results);
		}

		[TestMethod]
		public void Test_13_Find_PositionOnBoundary_Inclusive()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40), true, true);
			collection.Add(box);

			var pos = new GeoPosition(10, 20);
			var results = collection.Find(pos);

			Console.WriteLine(collection.Export());

			Assert.HasCount(1, results);
			Assert.IsTrue(results[0].Equals(box));
		}

		[TestMethod]
		public void Test_14_Find_PositionOnBoundary_Exclusive()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box = new GeoBoundingBox(new GeoPosition(10, 20), new GeoPosition(30, 40), false, false);
			collection.Add(box);

			var pos = new GeoPosition(10, 20);
			var results = collection.Find(pos);

			Console.WriteLine(collection.Export());

			Assert.IsEmpty(results);
		}

		[TestMethod]
		public void Test_15_Find_MultipleBoxesContainingPosition()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var box1 = new GeoBoundingBox(new GeoPosition(0, 0), new GeoPosition(50, 50));
			var box2 = new GeoBoundingBox(new GeoPosition(10, 10), new GeoPosition(30, 30));
			var box3 = new GeoBoundingBox(new GeoPosition(20, 20), new GeoPosition(40, 40));
			collection.Add(box1);
			collection.Add(box2);
			collection.Add(box3);

			var pos = new GeoPosition(25, 25);
			var results = collection.Find(pos);

			Console.WriteLine(collection.Export());

			Assert.HasCount(3, results);
			Assert.IsTrue(Array.Exists(results, b => b.Equals(box1)));
			Assert.IsTrue(Array.Exists(results, b => b.Equals(box2)));
			Assert.IsTrue(Array.Exists(results, b => b.Equals(box3)));
		}

		[TestMethod]
		public void Test_16_Find_EmptyCollection()
		{
			var collection = new GeoBoxCollection<GeoBoundingBox>();
			var pos = new GeoPosition(10, 20);

			var results = collection.Find(pos);

			Console.WriteLine(collection.Export());

			Assert.IsEmpty(results);
		}
		[TestMethod]
		public void Test_17_Add_Boxes_Exceeding_MaxCellCount_CreatesSubGrid()
		{
			// Use a small grid and cell size to force sub-grid creation quickly

			int GridSize = 2;
			int MaxCellCount = 2;
			GeoBoxCollection<GeoBoundingBox> Collection = new(GridSize, MaxCellCount);

			// All boxes overlap the same cell, so adding more than maxCellCount should trigger a sub-grid

			GeoPosition BaseMin = new(10, 10);
			GeoPosition BaseMax = new(20, 20);
			List<GeoBoundingBox> Boxes = [];

			for (int i = 0; i < MaxCellCount + 2; i++)
			{
				// Slightly offset each box to ensure they all overlap the same cell

				GeoPosition Min = new(10 + i * 0.01, 10 + i * 0.01);
				GeoPosition Max = new(20 - i * 0.01, 20 - i * 0.01);
				GeoBoundingBox Box = new(Min, Max);

				Boxes.Add(Box);
				Collection.Add(Box);
			}

			Console.WriteLine(Collection.Export());

			// All boxes should be present in the collection

			Assert.AreEqual(MaxCellCount + 2, Collection.Count);

			foreach (var box in Boxes)
				Assert.IsTrue(Collection.Contains(box));

			// All boxes should be found by a point in the overlapping region
			var testPoint = new GeoPosition(15, 15);
			var found = Collection.Find(testPoint);
			Assert.HasCount(MaxCellCount + 2, found);
			foreach (var box in Boxes)
				Assert.IsTrue(Array.Exists(found, b => b.Equals(box)));
		}

		[TestMethod]
		public void Test_18_Add_Boxes_Exceeding_MaxCellCount_MultipleCells()
		{
			int gridSize = 2;
			int maxCellCount = 2;
			var collection = new GeoBoxCollection<GeoBoundingBox>(gridSize, maxCellCount);

			// Add boxes that each fit into a different cell, then add more to one cell to force a split
			var boxes = new List<GeoBoundingBox>
			{
				new(new GeoPosition(0, 0), new GeoPosition(10, 10)),   // Cell 1
				new(new GeoPosition(0, 10), new GeoPosition(10, 20)),  // Cell 2
				new(new GeoPosition(10, 0), new GeoPosition(20, 10)),  // Cell 3
				new(new GeoPosition(10, 10), new GeoPosition(20, 20)), // Cell 4
			};

			foreach (var box in boxes)
				collection.Add(box);

			// Now add more boxes to the first cell to exceed maxCellCount
			for (int i = 0; i < maxCellCount + 1; i++)
			{
				var min = new GeoPosition(1 + i * 0.1, 1 + i * 0.1);
				var max = new GeoPosition(2 + i * 0.1, 2 + i * 0.1);
				var box = new GeoBoundingBox(min, max);
				collection.Add(box);
				boxes.Add(box);
			}

			Console.WriteLine(collection.Export());

			Assert.AreEqual(4 + maxCellCount + 1, collection.Count);

			// All boxes should be found by a point in their respective regions
			Assert.HasCount(1, collection.Find(new GeoPosition(5, 5))); // Cell 1
			Assert.HasCount(1, collection.Find(new GeoPosition(5, 15))); // Cell 2
			Assert.HasCount(1, collection.Find(new GeoPosition(15, 5))); // Cell 3
			Assert.HasCount(1, collection.Find(new GeoPosition(15, 15))); // Cell 4
		}

		[TestMethod]
		[DataRow(100, 2, 2)]
		[DataRow(100, 4, 4)]
		[DataRow(100, 8, 8)]
		[DataRow(100, 12, 12)]
		[DataRow(100, 16, 16)]
		[DataRow(500, 2, 2)]
		[DataRow(500, 4, 4)]
		[DataRow(500, 8, 8)]
		[DataRow(500, 12, 12)]
		[DataRow(500, 16, 16)]
		[DataRow(1000, 2, 2)]
		[DataRow(1000, 4, 4)]
		[DataRow(1000, 8, 8)]
		[DataRow(1000, 12, 12)]
		[DataRow(1000, 16, 16)]
		[DataRow(5000, 2, 2)]
		[DataRow(5000, 4, 4)]
		[DataRow(5000, 8, 8)]
		[DataRow(5000, 12, 12)]
		[DataRow(5000, 16, 16)]
		[DataRow(10000, 2, 2)]
		[DataRow(10000, 4, 4)]
		[DataRow(10000, 8, 8)]
		[DataRow(10000, 12, 12)]
		[DataRow(10000, 16, 16)]
		public void Test_19_IntegrityCheck(int N, int GridSize, int MaxCellCount)
		{
			GeoBoxCollection<GeoBoundingBox> Collection = new(GridSize, MaxCellCount);
			GeoBoundingBox[] Boxes = new GeoBoundingBox[N];
			GeoBoundingBox Box;
			int i, j;

			for (i = 0; i < N; i++)
			{
				Box = GeoPositionCollectionBenchmarkingTests.RandomBoundingBox(10, 10);
				Boxes[i] = Box;

				Collection.Add(Box);
			}

			Assert.AreEqual(N, Collection.Count);

			for (i = 0; i < N; i++)
				Assert.IsTrue(Collection.Contains(Boxes[i]));

			for (i = 0; i < N; i += 2)
				Assert.IsTrue(Collection.Remove(Boxes[i]));

			Assert.AreEqual(N / 2, Collection.Count);

			for (i = 0; i < N; i++)
			{
				if ((i & 1) == 0)
					Assert.IsFalse(Collection.Contains(Boxes[i]), "Box not expected in collection after removal.");
				else
					Assert.IsTrue(Collection.Contains(Boxes[i]), "Box expected in collection.");
			}

			for (i = 0; i < N; i++)
			{
				GeoSpatialObjectReference Pos = GeoPositionCollectionBenchmarkingTests.RandomPosition();
				GeoBoundingBox[] Result = Collection.Find(Pos.Location);
				SortedDictionary<string, bool> Found = [];

				foreach (GeoBoundingBox Box2 in Result)
				{
					Assert.IsTrue(Box2.Contains(Pos.Location));
					Assert.IsFalse(Found.ContainsKey(Box2.BoxId), "Box found twice.");
					Found[Box2.BoxId] = true;
				}

				for (j = 0; j < N; j++)
				{
					GeoBoundingBox Box2 = Boxes[j];

					bool ShouldContain = ((j & 1) != 0) && Box2.Contains(Pos.Location);
					bool Contains = Array.Exists(Result, p => p.BoxId == Box2.BoxId);

					if (ShouldContain ^ Contains)
					{
						Console.Out.WriteLine("Position: " + Pos.Location.ToString());
						Console.Out.WriteLine("Normalized Position: " + Pos.Location.NormalizedValue);
						Console.Out.WriteLine("Box: " + Box2.ToString());
						Console.Out.WriteLine("Normalized Box: " + Box2.ToNormalizedString());
						Console.Out.WriteLine();
						Console.Out.WriteLine(Collection.Export());

						Collection.Find(Pos.Location);

						Assert.Fail((ShouldContain ?
							"Box that should be found, was not found: " :
							"Box that should not be found, was found: ") + Box2.BoxId);
					}
				}
			}

			// TODO: Test altitudes as well
		}

		/// <summary>
		/// Many boxes covering the same area (for example from many users looking at the same city) must not divide the cells along the
		/// edges of the area over and over again.
		/// </summary>
		[TestMethod]
		[DataRow(0.0000001)]
		[DataRow(0.001)]
		[DataRow(0.1)]
		[DataRow(5.0)]
		[DataRow(100.0)]
		public void Test_20_Add_SameArea(double Size)
		{
			const int NrBoxes = 200;
			GeoBoxCollection<GeoBoundingBox> Collection = [];
			List<GeoBoundingBox> Boxes = [];

			for (int i = 1; i <= NrBoxes; i++)
			{
				GeoBoundingBox Box = new(new GeoPosition(-40, -70), new GeoPosition(-40 + Size, -70 + Size));

				Boxes.Add(Box);
				Collection.Add(Box);

				if (i <= 50 && i % 10 == 0)
					AssertLimitedSize(Collection, 8);  // Fails early, if the size grows exponentially.
			}

			AssertLimitedSize(Collection, 8);

			Assert.HasCount(NrBoxes, Collection.Find(new GeoPosition(-40 + Size / 2, -70 + Size / 2)));
			Assert.HasCount(NrBoxes, Collection.Find(new GeoPosition(-40, -70)));
			Assert.HasCount(NrBoxes, Collection.Find(new GeoPosition(-40 + Size, -70 + Size)));
			Assert.IsEmpty(Collection.Find(new GeoPosition(-40.001, -70)));
			Assert.IsEmpty(Collection.Find(new GeoPosition(-39.999 + Size, -70)));

			foreach (GeoBoundingBox Box in Boxes)
				Assert.IsTrue(Collection.Remove(Box));

			AssertEmpty(Collection);
		}

		/// <summary>
		/// There is a limit to how many times cells can be divided. Boxes must be found also after this limit has been reached.
		/// </summary>
		[TestMethod]
		[DataRow(0.0, 8, 8)]
		[DataRow(0.000000001, 8, 8)]
		[DataRow(0.0, 2, 2)]
		[DataRow(0.0, 5, 3)]
		[DataRow(0.0, 16, 4)]
		public void Test_21_Add_TinyAreas(double Size, int GridSize, int MaxCellCount)
		{
			const int NrBoxes = 200;
			GeoBoxCollection<GeoBoundingBox> Collection = new(GridSize, MaxCellCount);

			for (int i = 0; i < NrBoxes; i++)
				Collection.Add(new GeoBoundingBox(new GeoPosition(59.3, 18.05), new GeoPosition(59.3 + Size, 18.05 + Size)));

			Assert.HasCount(NrBoxes, Collection.Find(new GeoPosition(59.3 + Size / 2, 18.05 + Size / 2)));
			AssertLimitedSize(Collection, GridSize);

			foreach (GeoBoundingBox Box in Collection.ToArray())
				Assert.IsTrue(Collection.Remove(Box));

			AssertEmpty(Collection);
		}

		[TestMethod]
		[DataRow(90.0, 5.0)]
		[DataRow(-90.0, 5.0)]
		[DataRow(5.0, 180.0)]
		[DataRow(5.0, -180.0)]
		[DataRow(90.0, 180.0)]
		[DataRow(-90.0, -180.0)]
		public void Test_22_Find_PositionOnEdgeOfMap(double Latitude, double Longitude)
		{
			GeoBoxCollection<GeoBoundingBox> Collection = [];
			GeoPosition Position = new(Latitude, Longitude);
			double Size = 80;

			for (int i = 1; i <= 30; i++)
			{
				Collection.Add(new GeoBoundingBox(
					new GeoPosition(Math.Max(Latitude - Size, -90), Math.Max(Longitude - Size, -180)),
					new GeoPosition(Math.Min(Latitude + Size, 90), Math.Min(Longitude + Size, 180))));

				Assert.HasCount(i, Collection.Find(Position), "Size: " + Size.ToString());
				Size /= 2;
			}
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public void Test_23_Remove_NothingLeft(bool OldestFirst)
		{
			GeoBoxCollection<GeoBoundingBox> Collection = [];
			List<GeoBoundingBox> Boxes = [];
			Random Rnd = new(23);

			for (int i = 0; i < 1000; i++)
			{
				double Latitude = 55 + Rnd.NextDouble() * 5;
				double Longitude = 12 + Rnd.NextDouble() * 5;
				GeoBoundingBox Box = new(new GeoPosition(Latitude, Longitude), new GeoPosition(Latitude + 0.01, Longitude + 0.01));

				Boxes.Add(Box);
				Collection.Add(Box);
			}

			Assert.IsGreaterThan(1, CountElements(Collection.Export(), "Grid"));

			if (!OldestFirst)
				Boxes.Reverse();

			foreach (GeoBoundingBox Box in Boxes)
				Assert.IsTrue(Collection.Remove(Box));

			AssertEmpty(Collection);
		}

		/// <summary>
		/// Compares searches with the result of checking all boxes one by one, while boxes of very different sizes are added, moved
		/// and removed. Many boxes cover the same areas, or share an edge or a corner.
		/// </summary>
		[TestMethod]
		[DataRow(24, 8, 8)]
		[DataRow(25, 8, 1)]
		[DataRow(26, 2, 2)]
		[DataRow(27, 3, 5)]
		[DataRow(28, 16, 4)]
		public void Test_24_CompareWithAllBoxes(int Seed, int GridSize, int MaxCellCount)
		{
			GeoBoxCollection<GeoBoundingBox> Collection = new(GridSize, MaxCellCount);
			List<GeoBoundingBox> Boxes = [];
			Random Rnd = new(Seed);

			for (int i = 0; i < 3000; i++)
			{
				int Action = Boxes.Count == 0 ? 0 : Rnd.Next(10);

				if (Action < 6)
				{
					GeoBoundingBox Box = RandomArea(Rnd, Boxes, Guid.NewGuid().ToString());

					Boxes.Add(Box);
					Collection.Add(Box);
				}
				else if (Action < 8)
				{
					GeoBoundingBox Box = Boxes[Rnd.Next(Boxes.Count)];
					GeoBoundingBox NewArea = RandomArea(Rnd, Boxes, Box.BoxId);

					Box.Min.Latitude = NewArea.Min.Latitude;
					Box.Min.Longitude = NewArea.Min.Longitude;
					Box.Max.Latitude = NewArea.Max.Latitude;
					Box.Max.Longitude = NewArea.Max.Longitude;

					Assert.IsTrue(Collection.Moved(Box));
				}
				else
				{
					int Index = Rnd.Next(Boxes.Count);

					Assert.IsTrue(Collection.Remove(Boxes[Index]));
					Boxes.RemoveAt(Index);
				}

				AssertSameAsAllBoxes(Collection, Boxes, new GeoPosition(Rnd.NextDouble() * 180 - 90, Rnd.NextDouble() * 360 - 180));

				if (Boxes.Count > 0)
				{
					GeoBoundingBox Box = Boxes[Rnd.Next(Boxes.Count)];
					GeoPosition Min = Box.Min;
					GeoPosition Max = Box.Max;

					AssertSameAsAllBoxes(Collection, Boxes, Min);
					AssertSameAsAllBoxes(Collection, Boxes, Max);
					AssertSameAsAllBoxes(Collection, Boxes, new GeoPosition(Min.Latitude, Max.Longitude));
					AssertSameAsAllBoxes(Collection, Boxes, new GeoPosition((Min.Latitude + Max.Latitude) / 2, Min.Longitude));
				}
			}

			Assert.HasCount(Collection.Count, Boxes);
			AssertLimitedSize(Collection, GridSize);

			foreach (GeoBoundingBox Box in Boxes)
				Assert.IsTrue(Collection.Remove(Box));

			AssertEmpty(Collection);
		}

		/// <summary>
		/// Creates a random area. The size varies from about 10 cm to large parts of the world, and the area can include the meridian at
		/// longitude 180. Some areas are the same as others, or begin where others begin or end.
		/// </summary>
		private static GeoBoundingBox RandomArea(Random Rnd, List<GeoBoundingBox> Boxes, string BoxId)
		{
			int Kind = Boxes.Count == 0 ? 5 : Rnd.Next(6);
			GeoPosition Min;

			if (Kind < 4)
			{
				GeoBoundingBox Other = Boxes[Rnd.Next(Boxes.Count)];

				if (Kind < 2)
				{
					return new GeoBoundingBox(BoxId, new GeoPosition(Other.Min.Latitude, Other.Min.Longitude),
						new GeoPosition(Other.Max.Latitude, Other.Max.Longitude));
				}

				GeoPosition Corner = Kind == 2 ? Other.Min : Other.Max;
				Min = new GeoPosition(Corner.Latitude, Corner.Longitude);
			}
			else if (Kind == 4)
				Min = new GeoPosition(Rnd.Next(17) * 11.25 - 90, Rnd.Next(33) * 11.25 - 180);   // Edges of cells
			else
				Min = new GeoPosition(Rnd.NextDouble() * 180 - 90, Rnd.NextDouble() * 360 - 180);

			double MaxLatitude = Math.Min(Min.Latitude + Math.Pow(10, Rnd.NextDouble() * 8 - 6), 90);
			double MaxLongitude = Min.Longitude + Math.Pow(10, Rnd.NextDouble() * 8 - 6);

			if (MaxLongitude > 180)
				MaxLongitude -= 360;

			return new GeoBoundingBox(BoxId, Min, new GeoPosition(MaxLatitude, MaxLongitude));
		}

		private static void AssertSameAsAllBoxes(GeoBoxCollection<GeoBoundingBox> Collection, List<GeoBoundingBox> Boxes, GeoPosition Position)
		{
			string[] Expected = [.. Boxes.Where(Box => Box.Contains(Position)).Select(Box => Box.BoxId)];
			string[] Found = [.. Collection.Find(Position).Select(Box => Box.BoxId)];

			CollectionAssert.AreEquivalent(Expected, Found, "Position: " + Position.ToString());
		}

		/// <summary>
		/// Checks that the size of the collection is proportional to the number of boxes. A box can overlap all cells in the first grid.
		/// On deeper levels, it overlaps at most one more cell than the width of a grid, in each direction. Boxes including the meridian
		/// at longitude 180 are divided into two parts.
		/// </summary>
		private static void AssertLimitedSize(GeoBoxCollection<GeoBoundingBox> Collection, int GridSize)
		{
			string Xml = Collection.Export();
			int NrReferences = CountElements(Xml, "NBoxRef") + CountElements(Xml, "FullNBox");
			int NrGrids = CountElements(Xml, "Grid");
			int MaxReferences = 2 * GridSize * GridSize + (GridSize + 1) * (GridSize + 1);

			Assert.IsLessThanOrEqualTo(MaxReferences * Collection.Count, NrReferences, "Number of references, " + Collection.Count.ToString() + " boxes.");
			Assert.IsLessThanOrEqualTo(4 * Collection.Count + 1, NrGrids, "Number of grids, " + Collection.Count.ToString() + " boxes.");
		}

		/// <summary>
		/// Checks that only the first grid is left in the collection, without any cells.
		/// </summary>
		private static void AssertEmpty(GeoBoxCollection<GeoBoundingBox> Collection)
		{
			string Xml = Collection.Export();

			Assert.AreEqual(0, Collection.Count);
			Assert.AreEqual(1, CountElements(Xml, "Grid"), "Number of grids left.");
			Assert.AreEqual(0, CountElements(Xml, "Cell"), "Number of cells left.");
		}

		private static int CountElements(string Xml, string ElementName)
		{
			string Start = "<" + ElementName;
			int Result = 0;
			int i = 0;

			while ((i = Xml.IndexOf(Start, i, StringComparison.Ordinal)) >= 0)
			{
				i += Start.Length;

				if (!char.IsLetter(Xml[i]))
					Result++;
			}

			return Result;
		}
	}
}
