using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.HTTP2;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Test flow control implementation for HTTP/2, as defined in RFC 9218
	/// </summary>
	[TestClass]
	public class Http20FlowControlRfc9218Tests
	{
		[TestMethod]
		public async Task Test_01_BasicFlowControl()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc9218 Node));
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
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);
			FlowControl.AddStreamForTest(3, 3, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			Task<int> T = FlowControl.RequestResources(3, 10000, null);
			Assert.IsFalse(T.IsCompleted);

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc9218 Node1));
			Assert.AreEqual(0, Node1.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.AreEqual(1, Stream1.StreamId);

			Assert.AreEqual(65535, FlowControl.ReleaseConnectionResources(65535));
			Assert.AreEqual(65535, FlowControl.ReleaseStreamResources(1, 65535));
			Assert.IsTrue(FlowControl.RemoveStream(1));

			Assert.AreEqual(10000, await T);

			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(3, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc9218 Node2));
			Assert.AreEqual(0, Node2.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);
		}

		[TestMethod]
		public async Task Test_03_Cancellation()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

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
		public async Task Test_04_ReleaseStreamResources()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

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
		public async Task Test_05_ReleaseConnectionResources()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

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
		public async Task Test_06_ReleaseResources()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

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

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc9218 Node));
			Assert.AreEqual(0, Node.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_07_MaxFrameSize()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

			Assert.AreEqual(16384, await FlowControl.RequestResources(1, 20000, null));
			Assert.AreEqual(16384, await FlowControl.RequestResources(1, 20000, null));
			Assert.AreEqual(16384, await FlowControl.RequestResources(1, 20000, null));
			Assert.AreEqual(16383, await FlowControl.RequestResources(1, 20000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc9218 Node));
			Assert.AreEqual(0, Node.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream));
			Assert.AreEqual(1, Stream.StreamId);
		}

		[TestMethod]
		public async Task Test_08_AsymmetricSiblingStreams()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);
			FlowControl.AddStreamForTest(3, 0, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(1, out PriorityNodeRfc9218 Node1));
			Assert.AreEqual(45535, Node1.AvailableResources);
			Assert.AreEqual(45535, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(1, out Http2Stream Stream1));
			Assert.AreEqual(1, Stream1.StreamId);

			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(3, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(3, 10000, null));

			Assert.IsTrue(FlowControl.TryGetPriorityNode(3, out PriorityNodeRfc9218 Node2));
			Assert.AreEqual(20000, Node2.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream2));
			Assert.AreEqual(3, Stream2.StreamId);

			Task<int> T1 = FlowControl.RequestResources(1, 10000, null);
			Task<int> T2 = FlowControl.RequestResources(3, 10000, null);

			Assert.IsFalse(T1.IsCompleted);
			Assert.IsFalse(T2.IsCompleted);

			FlowControl.ReleaseConnectionResources(5000);

			Assert.AreEqual(5000, await T2);
			Assert.IsFalse(T1.IsCompleted);

			Assert.AreEqual(45535, Node1.AvailableResources);
			Assert.AreEqual(15000, Node2.AvailableResources);
			Assert.AreEqual(0, FlowControl.Root.AvailableResources);

			T2 = FlowControl.RequestResources(3, 10000, null);
			Assert.IsFalse(T2.IsCompleted);

			FlowControl.ReleaseConnectionResources(30000);

			Assert.AreEqual(10000, await T2);
			Assert.AreEqual(10000, await T1);

			Assert.AreEqual(35535, Node1.AvailableResources);
			Assert.AreEqual(5000, Node2.AvailableResources);
			Assert.AreEqual(10000, FlowControl.Root.AvailableResources);
		}

		[TestMethod]
		public async Task Test_09_RemoveStream()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);

			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(10000, await FlowControl.RequestResources(1, 10000, null));
			Assert.AreEqual(5535, await FlowControl.RequestResources(1, 10000, null));

			DateTime Start = DateTime.Now;
			_ = Task.Delay(1000, CancellationToken.None).ContinueWith((_) => FlowControl.RemoveStream(1));

			Assert.AreEqual(-1, await FlowControl.RequestResources(1, 10000, null));

			Assert.IsGreaterThanOrEqualTo(1, DateTime.Now.Subtract(Start).TotalSeconds);

			Assert.IsFalse(FlowControl.TryGetStream(1, out _));
		}

		[TestMethod]
		public async Task Test_10_ResourcesAndRemovedStreams()
		{
			ConnectionSettings LocalSettings = new();
			ConnectionSettings RemoteSettings = new();
			using FlowControlRfc9218 FlowControl = new(LocalSettings, RemoteSettings, null);

			FlowControl.AddStreamForTest(1, 3, false);
			FlowControl.AddStreamForTest(3, 3, false);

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
		public async Task Test_11_Waits_For_Stream_Resources()
		{
			using FlowControlRfc9218 FlowControl = Create(10000);

			FlowControl.AddStreamForTest(1, 3, false);
			FlowControl.AddStreamForTest(3, 3, false);

			Assert.AreEqual(10000, await UseAll(FlowControl, 1));

			Task<int> T = FlowControl.RequestResources(1, 5000, null);

			FlowControl.ReleaseConnectionResources(10000);
			FlowControl.ReleaseStreamResources(3, 5000);
			Assert.IsFalse(T.IsCompleted);

			FlowControl.ReleaseStreamResources(1, 3000);
			Assert.AreEqual(3000, await T.WaitAsync(timeout));
		}

		/// <summary>
		/// Streams that wait receive resources in order of urgency (RFC 9218, §10). A stream that waits for its own window does not stop
		/// others.
		/// </summary>
		[TestMethod]
		public async Task Test_12_Most_Urgent_Stream_First()
		{
			using FlowControlRfc9218 FlowControl = Create(20000);

			FlowControl.AddStreamForTest(1, 7, false);
			FlowControl.AddStreamForTest(3, 0, false);
			FlowControl.AddStreamForTest(5, 3, false);
			FlowControl.AddStreamForTest(7, 0, false);

			Assert.AreEqual(20000, await UseAll(FlowControl, 7));
			await UseConnection(FlowControl);

			Task<int> T1 = FlowControl.RequestResources(1, 1000, null);
			Task<int> T3 = FlowControl.RequestResources(3, 1000, null);
			Task<int> T5 = FlowControl.RequestResources(5, 1000, null);
			Task<int> T7 = FlowControl.RequestResources(7, 1000, null);

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T3.WaitAsync(timeout));
			Assert.IsFalse(T5.IsCompleted);

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T5.WaitAsync(timeout));
			Assert.IsFalse(T1.IsCompleted);

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T1.WaitAsync(timeout));
			Assert.IsFalse(T7.IsCompleted);
		}

		[TestMethod]
		public async Task Test_13_Changed_Priority()
		{
			using FlowControlRfc9218 FlowControl = Create(20000);

			FlowControl.AddStreamForTest(1, 3, false);
			FlowControl.AddStreamForTest(3, 3, false);

			await UseConnection(FlowControl);

			Task<int> T1 = FlowControl.RequestResources(1, 1000, null);
			Task<int> T3 = FlowControl.RequestResources(3, 1000, null);

			Assert.IsTrue(FlowControl.TryGetStream(3, out Http2Stream Stream3));
			Assert.IsTrue(FlowControl.UpdatePriority(Stream3, 1, false));
			Assert.AreEqual(1, Stream3.Rfc9218Priority);

			FlowControl.ReleaseConnectionResources(1000);
			Assert.AreEqual(1000, await T3.WaitAsync(timeout));
			Assert.IsFalse(T1.IsCompleted);
		}

		/// <summary>
		/// The client can change the window size of streams that are open. Their windows can become negative, and the window of the connection
		/// is not changed (RFC 9113, §6.9.2).
		/// </summary>
		[TestMethod]
		public async Task Test_14_Changed_Window_Size()
		{
			using FlowControlRfc9218 FlowControl = Create(20000);

			FlowControl.AddStreamForTest(1, 3, false);
			FlowControl.AddStreamForTest(3, 3, false);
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
		public void Test_15_Largest_Window()
		{
			using FlowControlRfc9218 FlowControl = Create(65535);

			FlowControl.AddStreamForTest(1, 3, false);

			Assert.AreEqual(int.MaxValue, FlowControl.ReleaseStreamResources(1, int.MaxValue - 65535));
			Assert.IsLessThan(0, FlowControl.ReleaseStreamResources(1, 1));

			Assert.AreEqual(int.MaxValue, FlowControl.ReleaseConnectionResources(int.MaxValue - 65535));
			Assert.IsLessThan(0, FlowControl.ReleaseConnectionResources(1));
		}

		[TestMethod]
		public async Task Test_16_Cancelled_Request()
		{
			using FlowControlRfc9218 FlowControl = Create(20000);
			using CancellationTokenSource Cancel = new();

			FlowControl.AddStreamForTest(1, 0, false);
			FlowControl.AddStreamForTest(3, 3, false);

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
		public void Test_17_Number_Of_Streams(int AnnouncedByClient)
		{
			using FlowControlRfc9218 FlowControl = new(new ConnectionSettings(65535, 16384, 10, 4096, false, true),
				new ConnectionSettings(65535, 16384, AnnouncedByClient, 4096, false, true), null);

			for (int i = 1; i < 20; i += 2)
				Assert.AreNotEqual(-1, FlowControl.AddStreamForTest(i, 3, false));

			Assert.AreEqual(-1, FlowControl.AddStreamForTest(21, 3, false));
			Assert.IsTrue(FlowControl.RemoveStream(1));
			Assert.AreNotEqual(-1, FlowControl.AddStreamForTest(21, 3, false));
		}

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(5);

		private static FlowControlRfc9218 Create(int StreamWindowSize)
		{
			return new FlowControlRfc9218(new ConnectionSettings(), new ConnectionSettings(StreamWindowSize, 16384, 100, 4096, false, true), null);
		}

		/// <summary>
		/// Changes the window size of streams, as if the client had sent new settings.
		/// </summary>
		private static void SetWindowSize(FlowControlRfc9218 FlowControl, int Size)
		{
			ConnectionSettings Settings = FlowControl.RemoteSettings;

			Assert.IsTrue(ConnectionSettings.TryParse(true, [0, 4, (byte)(Size >> 24), (byte)(Size >> 16), (byte)(Size >> 8), (byte)Size], ref Settings));
			FlowControl.RemoteSettingsUpdated();
		}

		/// <summary>
		/// Sends as much as possible on a stream.
		/// </summary>
		/// <returns>Number of bytes that could be sent, before the stream had to wait.</returns>
		private static async Task<int> UseAll(FlowControlRfc9218 FlowControl, int StreamId)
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
		private static async Task UseConnection(FlowControlRfc9218 FlowControl)
		{
			for (int i = 101; FlowControl.Root.AvailableResources > 0; i += 2)
			{
				FlowControl.AddStreamForTest(i, 3, false);
				await UseAll(FlowControl, i);
				FlowControl.RemoveStream(i);
			}
		}
	}
}
