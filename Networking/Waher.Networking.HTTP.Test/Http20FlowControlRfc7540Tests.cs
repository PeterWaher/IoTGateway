using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.HTTP2;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Test flow control implementation for HTTP/2, as defined in RFC 7540
	/// </summary>
	[TestClass]
	public class Http20FlowControlRfc7540Tests
	{
		[TestMethod]
		public async Task Test_01_BasicFlowControl()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node));
			Assert.AreEqual(0, Node.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_02_SiblingStreams()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(2767, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(2767, await FlowControl.RequestResources(3, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.AreEqual(0, Node1.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node2));
			Assert.AreEqual(0, Node2.AvailableResources);
			Assert.AreEqual(1, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.AreEqual(1, Stream1.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
		}

		[TestMethod]
		public async Task Test_03_ChildDependencies()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3);
			FlowControl.AddStreamForTest(5, 16, 3, false);
			FlowControl.AddStreamForTest(7, 16, 3, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(2767, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(5, 10000, null));
			Assert.AreEqual(6383, await FlowControl.RequestResources(5, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(7, 10000, null));
			Assert.AreEqual(6383, await FlowControl.RequestResources(7, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.AreEqual(0, Node1.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node2));
			Assert.AreEqual(32767, Node2.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(5, out PriorityNodeRfc7540 Node3));
			Assert.AreEqual(0, Node3.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(7, out PriorityNodeRfc7540 Node4));
			Assert.AreEqual(0, Node4.AvailableResources);
			Assert.AreEqual(2, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.AreEqual(1, Stream1.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(5, out Http2Stream Stream3));
			Assert.AreEqual(5, Stream3.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(7, out Http2Stream Stream4));
			Assert.AreEqual(7, Stream4.StreamId);
		}

		[TestMethod]
		public async Task Test_04_Cancellation()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			DateTime Start = DateTime.Now;
			CancellationTokenSource Cancel = new();
			Cancel.CancelAfter(1000);
			await Assert.ThrowsAsync<OperationCanceledException>(async () =>
			{
				await FlowControl.RequestResources(1, 10000, Cancel.Token);
			});

			Assert.IsGreaterThanOrEqualTo(1, DateTime.Now.Subtract(Start).TotalSeconds);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_05_ReleaseStreamResources()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, FlowControl.ReleaseStreamResources(1, 10000));

			DateTime Start = DateTime.Now;
			CancellationTokenSource Cancel = new();
			Cancel.CancelAfter(1000);
			await Assert.ThrowsAsync<OperationCanceledException>(async () =>
			{
				await FlowControl.RequestResources(1, 10000, Cancel.Token);
			});

			Assert.IsGreaterThanOrEqualTo(1, DateTime.Now.Subtract(Start).TotalSeconds);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_06_ReleaseConnectionResources()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, FlowControl.ReleaseConnectionResources(10000));

			DateTime Start = DateTime.Now;
			CancellationTokenSource Cancel = new();
			Cancel.CancelAfter(1000);
			await Assert.ThrowsAsync<OperationCanceledException>(async () =>
			{
				await FlowControl.RequestResources(1, 10000, Cancel.Token);
			});

			Assert.IsGreaterThanOrEqualTo(1, DateTime.Now.Subtract(Start).TotalSeconds);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}


		[TestMethod]
		public async Task Test_07_ReleaseResources()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, FlowControl.ReleaseStreamResources(1, 10000));
			Assert.AreEqual(10000, FlowControl.ReleaseConnectionResources(10000));

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node));
			Assert.AreEqual(0, Node.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_08_MaxFrameSize()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(16384, await FlowControl.RequestResources(1, 20000, null));
			Assert.AreEqual(16384, await FlowControl.RequestResources(1, 20000, null));
			Assert.AreEqual(16384, await FlowControl.RequestResources(1, 20000, null));
			Assert.AreEqual(16383, await FlowControl.RequestResources(1, 20000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node));
			Assert.AreEqual(0, Node.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_09_AsymmetricSiblingStreams()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 10, 0, false);
			FlowControl.AddStreamForTest(3, 30, 0, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(6383, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(9151, await FlowControl.RequestResources(3, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.AreEqual(0, Node1.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node2));
			Assert.AreEqual(0, Node2.AvailableResources);
			Assert.AreEqual(1, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.AreEqual(1, Stream1.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
		}

		[TestMethod]
		public async Task Test_10_AsymmetricChildDependencies()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 10, 0, false);
			FlowControl.AddStreamForTest(3, 30, 0, false);
			FlowControl.AddStreamForTest(5, 10, 3, false);
			FlowControl.AddStreamForTest(7, 30, 3, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(6383, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(5, 10000, null));
			Assert.AreEqual(2287, await FlowControl.RequestResources(5, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(7, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(7, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(7, 10000, null));
			Assert.AreEqual(6863, await FlowControl.RequestResources(7, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.AreEqual(0, Node1.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node2));
			Assert.AreEqual(49151, Node2.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(5, out PriorityNodeRfc7540 Node3));
			Assert.AreEqual(0, Node3.AvailableResources);
			Assert.IsTrue(FlowControl.TryGetPriorityNode(7, out PriorityNodeRfc7540 Node4));
			Assert.AreEqual(0, Node4.AvailableResources);
			Assert.AreEqual(2, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.AreEqual(1, Stream1.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(5, out Http2Stream Stream3));
			Assert.AreEqual(5, Stream3.StreamId);
			Assert.IsTrue(FlowControl.TryGetStream(7, out Http2Stream Stream4));
			Assert.AreEqual(7, Stream4.StreamId);
		}

		[TestMethod]
		public async Task Test_11_RemoveStream()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			DateTime Start = DateTime.Now;
			_ = Task.Delay(1000, CancellationToken.None).ContinueWith((_) => FlowControl.RemoveStream(1), CancellationToken.None);

			Assert.AreEqual(-1, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsGreaterThanOrEqualTo(1, DateTime.Now.Subtract(Start).TotalSeconds);

			Assert.IsFalse(FlowControl.TryGetStream(1, out _));
		}

		[TestMethod]
		public async Task Test_12_ResourcesAndRemovedStreams()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));

			FlowControl.RemoveStream(1);

			Assert.AreEqual(65535, FlowControl.ReleaseConnectionResources(20000));
			Assert.AreEqual(-1, FlowControl.ReleaseStreamResources(1, 20000));

			Assert.IsFalse(FlowControl.TryGetPriorityNode(1, out _));
			Assert.AreEqual(65535, FlowControl.Root.AvailableResources);

			Assert.IsFalse(FlowControl.TryGetStream(1, out _));
			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
		}

		[TestMethod]
		public async Task Test_13_ChangingRelativeWindowSizes()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(2767, await FlowControl.RequestResources(1, 10000, null));

			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(2767, await FlowControl.RequestResources(3, 10000, null));

			FlowControl.ReleaseConnectionResources(32768);
			FlowControl.ReleaseStreamResources(1, 32768);
			FlowControl.RemoveStream(1);

			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(2768, await FlowControl.RequestResources(3, 10000, null));

			Assert.IsFalse(FlowControl.TryGetPriorityNode(1, out _));
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node2));
			Assert.AreEqual(0, Node2.AvailableResources);
			Assert.AreEqual(1, FlowControl.Root.AvailableResources);

			Assert.IsFalse(FlowControl.TryGetStream(1, out _));
			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
		}

		[TestMethod]
		public async Task Test_14_BasicExclusiveFlowControl()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 16, 0, true);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node));
			Assert.AreEqual(0, Node.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_15_EdgeSniff()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 255, 0, true);  // .md
			
			// 1: TX, D4200, ES
			Assert.AreEqual(4200, await FlowControl.RequestResources(1, 4200, null));
			Assert.IsTrue(FlowControl.RemoveStream(1));

			FlowControl.AddStreamForTest(3, 255, 0, true);  // .cssx
			FlowControl.AddStreamForTest(5, 219, 3, true);  // .js
			FlowControl.AddStreamForTest(7, 182, 5, true);  // .png

			// 7: TX, EH, D16384, D1732 ES
			Assert.AreEqual(16384, await FlowControl.RequestResources(7, 18116, null));
			Assert.AreEqual(1732, await FlowControl.RequestResources(7, 1732, null));
			Assert.IsTrue(FlowControl.RemoveStream(7));

			// 5: TX, EH, D2165 ES
			Assert.AreEqual(2165, await FlowControl.RequestResources(5, 2165, null));
			Assert.IsTrue(FlowControl.RemoveStream(5));

			// 3: TX, EH
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.IsTrue(FlowControl.RemoveStream(3));
		}

		[TestMethod]
		public async Task Test_16_ExclusiveReprioritize()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();

			FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 16, 0, false);
			FlowControl.AddStreamForTest(3, 16, 0, false);

			// Exclusive root dependency: stream 5 becomes sole root child, and
			// streams 1 and 3 must become children of 5.
			FlowControl.AddStreamForTest(5, 16, 0, true);

			Assert.IsTrue(FlowControl.TryGetStream(5, out Http2Stream Stream5));

			// Legal RFC 7540 reprioritization: 5 is made dependent on one of its
			// dependencies. Correct behavior is tree reordering.
			Assert.IsTrue(FlowControl.UpdatePriority(Stream5, 16, 1, false));

			Task<bool> RemoveTask = Task.Run(() => FlowControl.RemoveStream(5));
			Task Completed = await Task.WhenAny(RemoveTask, Task.Delay(TimeSpan.FromSeconds(2)));

			Assert.AreSame(RemoveTask, Completed,
				"RemoveStream(5) did not finish. This reproduces the CPU spin in RemoveStreamLocked/AddChildDependency.");

			Assert.IsTrue(await RemoveTask);

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node3));

			Assert.AreSame(FlowControl.Root, Node1.Parent);
			Assert.AreSame(Node1, Node3.Parent);

			FlowControl.Dispose();
		}

		[TestMethod]
		public void Test_17_ExclusiveAddMovesParentPointers()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();

			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 16, 0, false);
			FlowControl.AddStreamForTest(3, 16, 0, false);
			FlowControl.AddStreamForTest(5, 16, 0, true);

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node3));
			Assert.IsTrue(FlowControl.TryGetPriorityNode(5, out PriorityNodeRfc7540 Node5));

			Assert.AreSame(FlowControl.Root, Node5.Parent);
			Assert.AreSame(Node5, Node1.Parent);
			Assert.AreSame(Node5, Node3.Parent);

			Assert.IsTrue(FlowControl.RemoveStream(5));

			Assert.AreSame(FlowControl.Root, Node1.Parent);
			Assert.AreSame(FlowControl.Root, Node3.Parent);
		}

		[TestMethod]
		public void Test_18_UpdatePriorityExclusiveRootMovesSiblings()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();

			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 16, 0, false);
			FlowControl.AddStreamForTest(3, 16, 0, false);
			FlowControl.AddStreamForTest(5, 16, 0, false);

			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream3));
			Assert.IsTrue(FlowControl.UpdatePriority(Stream3, 16, 0, true));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc7540 Node1));
			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc7540 Node3));
			Assert.IsTrue(FlowControl.TryGetPriorityNode(5, out PriorityNodeRfc7540 Node5));

			Assert.AreSame(FlowControl.Root, Node3.Parent);
			Assert.AreSame(Node3, Node1.Parent);
			Assert.AreSame(Node3, Node5.Parent);
		}

		[TestMethod]
		public void Test_19_UpdatePrioritySelfDependencyIsRejected()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();

			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 16, 0, false);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.IsFalse(FlowControl.UpdatePriority(Stream1, 16, 1, false));

			Assert.IsTrue(FlowControl.RemoveStream(1));
		}

		[TestMethod]
		public void Test_20_AddStreamSelfDependencyIsRejected()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();

			using FlowControlRfc7540 FlowControl = new(LocalSettings, RemoteSettings, null);

			Assert.IsTrue(FlowControl.AddStreamForTest(1, 16, 1, false) < 0);
			Assert.IsFalse(FlowControl.TryGetPriorityNode(1, out _));
		}

		/// <summary>
		/// Weights are used when streams have to wait. A stream does not have to wait for others that do not need their share: The client might
		/// not permit more data, before a larger part of its windows has been used.
		/// </summary>
		[TestMethod]
		public async Task Test_21_Resources_Others_Do_Not_Use()
		{
			using FlowControlRfc7540 FlowControl = Create(65535);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3);
			FlowControl.AddStreamForTest(5);

			Assert.AreEqual(65535, await UseAll(FlowControl, 1));
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);
		}

		[TestMethod]
		public async Task Test_22_Waits_For_Stream_Resources()
		{
			using FlowControlRfc7540 FlowControl = Create(10000);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3);

			Assert.AreEqual(10000, await UseAll(FlowControl, 1));

			Task<int> T = FlowControl.RequestResources(1, 5000, null);

			FlowControl.ReleaseConnectionResources(10000);
			FlowControl.ReleaseStreamResources(3, 5000);
			Assert.IsFalse(T.IsCompleted);

			FlowControl.ReleaseStreamResources(1, 3000);
			Assert.AreEqual(3000, await T.WaitAsync(timeout));
		}

		/// <summary>
		/// Streams that wait receive resources in proportion to their weights (RFC 7540, §5.3.2). Weights 1-256 are sent as 0-255 (§6.2).
		/// </summary>
		[TestMethod]
		public async Task Test_23_Weights_Of_Waiting_Streams()
		{
			using FlowControlRfc7540 FlowControl = Create(1000000);

			FlowControl.AddStreamForTest(1, 0, 0, false);
			FlowControl.AddStreamForTest(3, 2, 0, false);
			FlowControl.AddStreamForTest(5, 5, 0, false);
			FlowControl.AddStreamForTest(7);

			Assert.AreEqual(65535, await UseAll(FlowControl, 7));
			Assert.IsTrue(FlowControl.RemoveStream(7));

			Task<int>[] Requests = new Task<int>[3];
			int[] Received = new int[3];
			int i, j;

			for (i = 0; i < 3; i++)
				Requests[i] = FlowControl.RequestResources(i * 2 + 1, 1000, null);

			for (i = 0; i < 1000; i++)
			{
				FlowControl.ReleaseConnectionResources(1000);

				for (j = 0; j < 3; j++)
				{
					if (Requests[j].IsCompleted)
					{
						Received[j] += await Requests[j];
						Requests[j] = FlowControl.RequestResources(j * 2 + 1, 1000, null);
					}
				}
			}

			Assert.AreEqual(100000.0, Received[0], 2000);
			Assert.AreEqual(300000.0, Received[1], 2000);
			Assert.AreEqual(600000.0, Received[2], 2000);
		}

		/// <summary>
		/// A stream that waits only receives resources, if the streams it depends on cannot use them (RFC 7540, §5.3.1).
		/// </summary>
		[TestMethod]
		public async Task Test_24_Dependent_Stream_Waits()
		{
			using FlowControlRfc7540 FlowControl = Create(20000);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3, 16, 1, false);

			await UseConnection(FlowControl);

			Task<int> T1 = FlowControl.RequestResources(1, 20000, null);
			Task<int> T3 = FlowControl.RequestResources(3, 10000, null);

			FlowControl.ReleaseConnectionResources(16384);
			Assert.AreEqual(16384, await T1.WaitAsync(timeout));
			Assert.IsFalse(T3.IsCompleted);

			T1 = FlowControl.RequestResources(1, 20000, null);

			FlowControl.ReleaseConnectionResources(10000);
			Assert.AreEqual(3616, await T1.WaitAsync(timeout));     // The window of stream 1 has now been used.
			Assert.AreEqual(6384, await T3.WaitAsync(timeout));
		}

		[TestMethod]
		public async Task Test_25_Waiting_Stream_Is_Removed()
		{
			using FlowControlRfc7540 FlowControl = Create(20000);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3, 16, 1, false);

			await UseConnection(FlowControl);

			Task<int> T1 = FlowControl.RequestResources(1, 1000, null);
			Task<int> T3 = FlowControl.RequestResources(3, 1000, null);

			Assert.IsTrue(FlowControl.RemoveStream(1));
			Assert.AreEqual(-1, await T1.WaitAsync(timeout));
			Assert.IsFalse(T3.IsCompleted);

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T3.WaitAsync(timeout));
		}

		[TestMethod]
		public async Task Test_26_Changed_Priority()
		{
			using FlowControlRfc7540 FlowControl = Create(20000);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3, 16, 1, false);

			await UseConnection(FlowControl);

			Task<int> T1 = FlowControl.RequestResources(1, 1000, null);
			Task<int> T3 = FlowControl.RequestResources(3, 1000, null);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.IsTrue(FlowControl.UpdatePriority(Stream1, 16, 3, false));

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T3.WaitAsync(timeout));
			Assert.IsFalse(T1.IsCompleted);
		}

		/// <summary>
		/// The client can change the window size of streams that are open. Their windows can become negative, and the window of the connection
		/// is not changed (RFC 9113, §6.9.2).
		/// </summary>
		[TestMethod]
		public async Task Test_27_Changed_Window_Size()
		{
			ConnectionSettings RemoteSettings = new(20000, 16384, 100, 4096, false, false);
			using FlowControlRfc7540 FlowControl = new(new ConnectionSettings(), RemoteSettings, null);

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3, 16, 1, false);
			Assert.AreEqual(15000, await FlowControl.RequestResources(1, 15000, null));

			SetWindowSize(FlowControl, 10000);      // Window of stream 1: -5000
			Assert.AreEqual(50535, FlowControl.Root.AvailableResources);

			Task<int> T = FlowControl.RequestResources(1, 1000, null);
			Assert.IsFalse(T.IsCompleted);

			FlowControl.ReleaseStreamResources(1, 5000);
			Assert.IsFalse(T.IsCompleted);

			SetWindowSize(FlowControl, 10700);
			Assert.AreEqual(700, await T.WaitAsync(timeout));
			Assert.AreEqual(10700, await UseAll(FlowControl, 3));
		}

		/// <summary>
		/// Windows can have up to 2^31-1 bytes (RFC 9113, §6.9.1).
		/// </summary>
		[TestMethod]
		public void Test_28_Largest_Window()
		{
			using FlowControlRfc7540 FlowControl = Create(65535);

			FlowControl.AddStreamForTest(1);

			Assert.AreEqual(int.MaxValue, FlowControl.ReleaseStreamResources(1, int.MaxValue - 65535));
			Assert.IsLessThan(0, FlowControl.ReleaseStreamResources(1, 1));

			Assert.AreEqual(int.MaxValue, FlowControl.ReleaseConnectionResources(int.MaxValue - 65535));
			Assert.IsLessThan(0, FlowControl.ReleaseConnectionResources(1));
		}

		[TestMethod]
		public async Task Test_29_Cancelled_Request()
		{
			using FlowControlRfc7540 FlowControl = Create(20000);
			using CancellationTokenSource Cancel = new();

			FlowControl.AddStreamForTest(1);
			FlowControl.AddStreamForTest(3, 16, 1, false);

			await UseConnection(FlowControl);

			Task<int> T1 = FlowControl.RequestResources(1, 1000, Cancel.Token);
			Task<int> T3 = FlowControl.RequestResources(3, 1000, null);

			Cancel.Cancel();
			await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => T1.WaitAsync(timeout));

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T3.WaitAsync(timeout));
		}

		/// <summary>
		/// The server decides how many streams the client can open. The number announced by the client is for streams opened by the server
		/// (RFC 9113, §5.1.2).
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(int.MaxValue)]
		public void Test_30_Number_Of_Streams(int AnnouncedByClient)
		{
			using FlowControlRfc7540 FlowControl = new(new ConnectionSettings(65535, 16384, 10, 4096, false, false),
				new ConnectionSettings(65535, 16384, AnnouncedByClient, 4096, false, false), null);

			for (int i = 1; i < 20; i += 2)
				Assert.AreNotEqual(-1, FlowControl.AddStreamForTest(i));

			Assert.AreEqual(-1, FlowControl.AddStreamForTest(21));
			Assert.IsTrue(FlowControl.RemoveStream(1));
			Assert.AreNotEqual(-1, FlowControl.AddStreamForTest(21));
		}

		/// <summary>
		/// The client decides which streams depend on each other. If each stream depends on the previous one, the stack must not overflow, as
		/// that terminates the process.
		/// </summary>
		[TestMethod]
		public async Task Test_31_Long_Chain_Of_Streams()
		{
			const int NrStreams = 20000;

			FlowControlRfc7540 FlowControl = new(new ConnectionSettings(65535, 16384, NrStreams, 4096, false, false),
				new ConnectionSettings(65535, 16384, NrStreams, 4096, false, false), null);

			for (int i = 0; i < NrStreams; i++)
				FlowControl.AddStreamForTest(i * 2 + 1, 16, Math.Max(i * 2 - 1, 0), false);

			SetWindowSize(FlowControl, 1000);
			Assert.AreEqual(1000, await UseAll(FlowControl, NrStreams * 2 - 1));

			Assert.IsTrue(FlowControl.RemoveStream(NrStreams + 1));
			FlowControl.Dispose();
		}

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(5);

		private static FlowControlRfc7540 Create(int StreamWindowSize)
		{
			return new FlowControlRfc7540(new ConnectionSettings(), new ConnectionSettings(StreamWindowSize, 16384, 100, 4096, false, false), null);
		}

		/// <summary>
		/// Changes the window size of streams, as if the client had sent new settings.
		/// </summary>
		private static void SetWindowSize(FlowControlRfc7540 FlowControl, int Size)
		{
			ConnectionSettings Settings = FlowControl.RemoteSettings;

			Assert.IsTrue(ConnectionSettings.TryParse(true, [0, 4, (byte)(Size >> 24), (byte)(Size >> 16), (byte)(Size >> 8), (byte)Size], ref Settings));
			FlowControl.RemoteSettingsUpdated();
		}

		/// <summary>
		/// Sends as much as possible on a stream.
		/// </summary>
		/// <returns>Number of bytes that could be sent, before the stream had to wait.</returns>
		private static async Task<int> UseAll(FlowControlRfc7540 FlowControl, int StreamId)
		{
			using CancellationTokenSource Cancel = new();
			int Result = 0;

			while (true)
			{
				Task<int> T = FlowControl.RequestResources(StreamId, 100000, Cancel.Token);

				if (T.IsCompleted)
					Result += await T;
				else
				{
					Cancel.Cancel();
					return Result;
				}
			}
		}

		/// <summary>
		/// Uses the entire window of the connection, for streams that are not open afterwards.
		/// </summary>
		private static async Task UseConnection(FlowControlRfc7540 FlowControl)
		{
			for (int i = 101; FlowControl.Root.AvailableResources > 0; i += 2)
			{
				FlowControl.AddStreamForTest(i);
				await UseAll(FlowControl, i);
				FlowControl.RemoveStream(i);
			}
		}
	}
}
