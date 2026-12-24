using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Runtime.Inventory.Test.Definitions;

namespace Waher.Runtime.Inventory.Test
{
	[TestClass]
	public class ModuleTests
	{
		[TestInitialize]
		public void TestInitialize()
		{
			TestModule.Events.Clear();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await Types.StopAllModules();
		}

		[TestMethod]
		public async Task Test_01_StartAndStop()
		{
			Assert.IsTrue(await Types.StartAllModules(10000));
			AssertEvents("Start FirstModule", "Start SecondModule", "Start ThirdModule");

			await Types.StopAllModules();
			AssertEvents("Stop ThirdModule", "Stop SecondModule", "Stop FirstModule");
		}

		[TestMethod]
		public async Task Test_02_CancelStart()
		{
			using CancellationTokenSource Cancel = new();

			void CancelInSecondModule(object Sender, EventArgs e)
			{
				if (Sender is SecondModule)
					Cancel.Cancel();
			}

			TestModule.Starting += CancelInSecondModule;
			try
			{
				Assert.IsFalse(await Types.StartAllModules(10000, null, null, null, Cancel.Token));
			}
			finally
			{
				TestModule.Starting -= CancelInSecondModule;
			}

			AssertEvents("Start FirstModule", "Start SecondModule");

			// Only the modules that have been started are stopped:

			await Types.StopAllModules();
			AssertEvents("Stop SecondModule", "Stop FirstModule");
		}

		private static void AssertEvents(params string[] Expected)
		{
			CollectionAssert.AreEqual(Expected, TestModule.Events);
			TestModule.Events.Clear();
		}
	}
}
