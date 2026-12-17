using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.Sniffers;

namespace Waher.Networking.Cluster.Test
{
	[TestClass]
	public class EndpointLifecycleTests
	{
		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(5);

		[TestMethod]
		public async Task DisposeAsync_WaitsForSharedCleanup()
		{
			DelayedSniffer Sniffer = new();
			ClusterEndpoint Endpoint = new(EndpointTests.clusterAddress, 12345, "UnitTest", Sniffer);
			Task First = Task.Run(() => Endpoint.DisposeAsync());
			Task Second = Task.CompletedTask;

			try
			{
				await Sniffer.Started.Task.WaitAsync(timeout);
				Second = Endpoint.DisposeAsync();

				Assert.IsFalse(First.IsCompleted);
				Assert.IsFalse(Second.IsCompleted);
			}
			finally
			{
				Sniffer.Release.TrySetResult();
				await Task.WhenAll(First, Second).WaitAsync(timeout);
			}

			Assert.AreEqual(1, Sniffer.DisposeCount);
		}

		private sealed class DelayedSniffer : InMemorySniffer
		{
			internal readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
			internal readonly TaskCompletionSource Release = new(TaskCreationOptions.RunContinuationsAsynchronously);
			internal int DisposeCount;

			internal DelayedSniffer()
				: base("Delayed cleanup")
			{
			}

			public override async Task DisposeAsync()
			{
				Interlocked.Increment(ref this.DisposeCount);
				this.Started.TrySetResult();
				await this.Release.Task;
				await base.DisposeAsync();
			}
		}

		[TestMethod]
		public async Task IsEndpoint_ChecksAllClientsAndReturnsOnMiss()
		{
			ClusterEndpoint Endpoint = new(EndpointTests.clusterAddress, 12345, "UnitTest");
			try
			{
				// Exercise the retry lookup without depending on packet loss or a retransmission.
				const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
				FieldInfo Incoming = typeof(ClusterEndpoint).GetField("incoming", Flags);
				MethodInfo IsEndpoint = typeof(ClusterEndpoint).GetMethod("IsEndpoint", Flags);
				Assert.IsNotNull(Incoming);
				Assert.IsNotNull(IsEndpoint);

				object Clients = Incoming.GetValue(Endpoint);
				IPEndPoint Last = Endpoint.Endpoints[^1];

				Task<bool> Lookup(int Port) => Task.Run(() =>
					(bool)IsEndpoint.Invoke(Endpoint, [Clients, Last.Address.ToString(), Port]));

				Assert.IsTrue(await Lookup(Last.Port).WaitAsync(timeout));
				Assert.IsFalse(await Lookup(0).WaitAsync(timeout));
			}
			finally
			{
				await Endpoint.DisposeAsync().WaitAsync(timeout);
			}
		}
	}
}
