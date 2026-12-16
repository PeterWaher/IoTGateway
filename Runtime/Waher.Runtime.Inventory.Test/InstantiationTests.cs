using System;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Runtime.Inventory.Test.Definitions;

namespace Waher.Runtime.Inventory.Test
{
	[TestClass]
	public class InstantiationTests
	{
		private DisposeCounter counter;

		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(InstantiationTests).Assembly);
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			this.counter = Types.InstantiateDefault<DisposeCounter>(false, 1, 2);
			Assert.AreEqual(0, this.counter.Count);

			await Types.StartAllModules(10000);
		
			Assert.AreEqual(0, this.counter.Count);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await Types.StopAllModules();

			Assert.AreEqual(1, this.counter.Count);
		}

		[TestMethod]
		public void Test_01_DefaultConstructor()
		{
			DefaultConstructor Obj = Types.Instantiate<DefaultConstructor>(false);
			Assert.IsNotNull(Obj);
		}

		[TestMethod]
		public void Test_02_OneArgument()
		{
			OneArgument Obj = Types.Instantiate<OneArgument>(false, 1);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(1, Obj.N);
		}

		[TestMethod]
		public void Test_03_OneArgument_Default()
		{
			OneArgument Obj = Types.Instantiate<OneArgument>(false);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(0, Obj.N);
		}

		[TestMethod]
		public void Test_03_TwoArguments()
		{
			TwoArguments Obj = Types.Instantiate<TwoArguments>(false, 1, "Hello");
			Assert.IsNotNull(Obj);
			Assert.AreEqual(1, Obj.N);
			Assert.AreEqual("Hello", Obj.S);
		}

		[TestMethod]
		public void Test_04_TwoArguments_OneDefault()
		{
			TwoArguments Obj = Types.Instantiate<TwoArguments>(false, 1);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(1, Obj.N);
			Assert.AreEqual(string.Empty, Obj.S);
		}

		[TestMethod]
		public void Test_05_TwoArguments_TwoDefault()
		{
			TwoArguments Obj = Types.Instantiate<TwoArguments>(false);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(0, Obj.N);
			Assert.AreEqual(string.Empty, Obj.S);
		}

		[TestMethod]
		public void Test_06_Nested()
		{
			Nested Obj = Types.Instantiate<Nested>(false);
			Assert.IsNotNull(Obj);
			Assert.IsNotNull(Obj.DefaultConstructor);
			Assert.IsNotNull(Obj.OneArgument);
			Assert.AreEqual(0, Obj.OneArgument.N);
			Assert.IsNotNull(Obj.TwoArguments);
			Assert.AreEqual(0, Obj.TwoArguments.N);
			Assert.AreEqual(string.Empty, Obj.TwoArguments.S);
		}

		[TestMethod]
		public void Test_07_DefaultImplementation_Interface()
		{
			IExample Obj = Types.Instantiate<IExample>(false);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(9.0, Obj.Eval(3));
		}

		[TestMethod]
		public void Test_08_DefaultImplementation_AbstractClass()
		{
			IExample Obj = Types.Instantiate<Example>(false);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(9.0, Obj.Eval(3));
		}

		[TestMethod]
		public void Test_09_Singleton()
		{
			SingletonClass Obj = Types.Instantiate<SingletonClass>(false);
			SingletonClass Obj2 = Types.Instantiate<SingletonClass>(false);
			Assert.IsNotNull(Obj);
			Assert.IsNotNull(Obj2);
			Assert.AreEqual(Obj.Rnd, Obj2.Rnd);
		}

		[TestMethod]
		public void Test_10_InternalClass()
		{
			InternalClass Obj = Types.Instantiate<InternalClass>(false);
			Assert.IsNotNull(Obj);
		}

		[TestMethod]
		public void Test_11_InternalConstructor()
		{
			InternalConstructor Obj = Types.Instantiate<InternalConstructor>(false);
			Assert.IsNotNull(Obj);
		}

		[TestMethod]
		public void Test_12_PrivateConstructor()
		{
			PrivateConstructor Obj = Types.Instantiate<PrivateConstructor>(false);
			Assert.IsNotNull(Obj);
		}

		[TestMethod]
		public void Test_13_RegisterSingleton()
		{
			SingletonClass Obj = new SingletonClass();
			SingletonClass Obj2;

			if (Types.IsSingletonRegistered(typeof(SingletonClass)))
			{
				Obj2 = Types.Instantiate<SingletonClass>(false);
				Types.UnregisterSingleton(Obj2);

				Assert.AreNotEqual(Obj.Rnd, Obj2.Rnd);
			}

			Types.RegisterSingleton(Obj);

			Obj2 = Types.Instantiate<SingletonClass>(false);
			Assert.IsNotNull(Obj2);
			Assert.AreEqual(Obj.Rnd, Obj2.Rnd);
		}

		[TestMethod]
		public void Test_14_RegisterDefaultImplementation()
		{
			IExample Example1 = Types.Instantiate<IExample>(false);
			Assert.IsNotNull(Example1);
			Assert.AreEqual(9.0, Example1.Eval(3));

			Types.RegisterDefaultImplementation(typeof(IExample), typeof(Example2));

			IExample Example2 = Types.Instantiate<IExample>(false);
			Assert.IsNotNull(Example2);
			Assert.AreEqual(6.0, Example2.Eval(3));

			Types.UnregisterDefaultImplementation(typeof(IExample), typeof(Example2));

			IExample Example3 = Types.Instantiate<IExample>(false);
			Assert.IsNotNull(Example3);
			Assert.AreEqual(9.0, Example3.Eval(3));
		}

		[TestMethod]
		public void Test_15_ParamsSealed()
		{
			ParamsArguments ParamsArguments = Types.Instantiate<ParamsArguments>(false,
				typeof(InstantiationTests).Assembly,
				new Assembly[] { typeof(Types).Assembly },
				new SealedClass[] { new SealedClass("A", "B", "C") });
			Assert.IsNotNull(ParamsArguments);
		}

		[TestMethod]
		public void Test_16_NullArguments()
		{
			TwoArguments Obj = Types.Instantiate<TwoArguments>(false, 1, null);
			Assert.IsNotNull(Obj);
			Assert.AreEqual(1, Obj.N);
			Assert.IsNull(Obj.S);
		}

		[TestMethod]
		public void Test_17_ParamsSingleton()
		{
			ParamsExample ParamsExample = Types.Instantiate<ParamsExample>(false,
				(object)(new SealedClass[] { new SealedClass("A", "B", "C") }));
			Assert.IsNotNull(ParamsExample);
		}

		[TestMethod]
		public void Test_18_SingletonInterfaceDefaultImplementation()
		{
			ISingleton Obj = Types.InstantiateDefault<ISingleton>(false, "Hello");
			ISingleton Obj2 = Types.InstantiateDefault<ISingleton>(false);
			
			Assert.IsNotNull(Obj);
			Assert.AreEqual("Hello", Obj.String);

			Assert.IsNotNull(Obj2);
			Assert.AreEqual("Hello", Obj2.String);

			Assert.AreEqual(Obj.Value, Obj2.Value);
		}

		[TestMethod]
		public void Test_19_ReleaseSingletonWhenStoppingModules()
		{
			ISingleton Obj = Types.InstantiateDefault<ISingleton>(false, "Hello");
			ISingleton Obj2 = Types.InstantiateDefault<ISingleton>(false);

			Assert.IsNotNull(Obj);
			Assert.AreEqual("Hello", Obj.String);

			Assert.IsNotNull(Obj2);
			Assert.AreEqual("Hello", Obj2.String);

			Assert.AreEqual(Obj.Value, Obj2.Value);

			Types.StopAllModules();

			ISingleton Obj3 = Types.InstantiateDefault<ISingleton>(false);
			
			Assert.IsNotNull(Obj3);
			Assert.AreEqual(string.Empty, Obj3.String);

			Assert.AreNotEqual(Obj.Value, Obj3.Value);
		}

		[TestMethod]
		public void Test_20_DisposeCounter()
		{
			DisposeCounter Obj = Types.Instantiate<DisposeCounter>(false, 2, 3);

			Assert.IsNotNull(Obj);
			Assert.AreEqual(2, Obj.A);
			Assert.AreEqual(3, Obj.B);
			Assert.AreEqual(0, Obj.Count);

			Types.StopAllModules();

			Assert.AreEqual(1, Obj.Count);
		}

		[TestMethod]
		public void Test_21_SelfReferencingConstructor()
		{
			// The first constructor requires an instance of the class itself. It is
			// skipped, and the next constructor is used instead.

			SelfReferencing Obj = Types.Instantiate<SelfReferencing>(false);

			Assert.IsNotNull(Obj);
			Assert.AreEqual(0, Obj.N);
			Assert.IsFalse(Obj.Copied);

			SelfReferencing Obj2 = Types.Instantiate<SelfReferencing>(false, Obj);

			Assert.IsNotNull(Obj2);
			Assert.IsTrue(Obj2.Copied);
		}

		[TestMethod]
		public void Test_22_OnlySelfReferencingConstructor()
		{
			MissingMethodException ex = Assert.ThrowsExactly<MissingMethodException>(
				() => Types.Instantiate<OnlySelfReferencing>(false));

			Assert.Contains(typeof(OnlySelfReferencing).FullName, ex.Message);
			Assert.Contains("the type itself", ex.Message);
			Assert.Contains("infinite recursion", ex.Message);

			Assert.IsNull(Types.Instantiate<OnlySelfReferencing>(true));

			OnlySelfReferencing Parent = Types.Instantiate<OnlySelfReferencing>(false, (object)null);
			OnlySelfReferencing Child = Types.Instantiate<OnlySelfReferencing>(false, Parent);

			Assert.IsNotNull(Parent);
			Assert.IsNull(Parent.Parent);
			Assert.IsNotNull(Child);
			Assert.AreSame(Parent, Child.Parent);
		}

		[TestMethod]
		public void Test_23_CircularConstructors()
		{
			MissingMethodException ex = Assert.ThrowsExactly<MissingMethodException>(
				() => Types.Instantiate<CircularA>(false));

			Assert.Contains(typeof(CircularB).FullName, ex.Message);
			Assert.Contains(typeof(CircularA).FullName, ex.Message);
			Assert.Contains("a type already being instantiated", ex.Message);

			CircularA A = Types.Instantiate<CircularA>(false, new CircularB(null));

			Assert.IsNotNull(A);
			Assert.IsNotNull(A.B);

			// Arguments of other types can be instantiated after failing:

			Nested Obj = Types.Instantiate<Nested>(false);
			Assert.IsNotNull(Obj);
		}

		[TestMethod]
		public void Test_24_FindBest_DefaultConstructors()
		{
			int NrCreated = GradedWithArgument.NrCreated;

			IGraded Best = Types.FindBest<IGraded, int>(1);

			Assert.IsInstanceOfType<GradedDefault>(Best);
			Assert.AreEqual(NrCreated, GradedWithArgument.NrCreated);

			Assert.IsNull(Types.FindBest<IGraded, int>(0));
			Assert.AreEqual(NrCreated, GradedWithArgument.NrCreated);

			// Classes without default constructors can still be instantiated explicitly:

			GradedWithArgument Obj = Types.Instantiate<GradedWithArgument>(false);

			Assert.IsNotNull(Obj);
			Assert.AreEqual(0, Obj.N);
			Assert.AreEqual(NrCreated + 1, GradedWithArgument.NrCreated);
		}
	}
}
