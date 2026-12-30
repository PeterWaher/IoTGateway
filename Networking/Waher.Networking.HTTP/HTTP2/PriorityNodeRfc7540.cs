//#define INFO_IN_SNIFFERS

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Events;
using Waher.Runtime.Profiling;

namespace Waher.Networking.HTTP.HTTP2
{
	/// <summary>
	/// Represents a node in a HTTP/2 priority tree
	/// </summary>
	public class PriorityNodeRfc7540 : IPriorityNode
	{
		private const int minFrameSize = 1024;

		private LinkedList<PendingRequest> pendingRequests = null;
		private LinkedList<PriorityNodeRfc7540> childNodes = null;
		private PriorityNodeRfc7540 dependentOn;
		private ProfilerThread dataThread;
		private ProfilerThread windowThread;
		private readonly Profiler profiler;
		private readonly IObservableLayer observable;
		private readonly PriorityNodeRfc7540 root;
		private readonly FlowControlRfc7540 flowControl;
		private readonly bool hasProfiler;
		private readonly bool isStream;
		private int totalChildWeights = 0;
		private int initialWindowSize;      // Size of the window, according to the settings.
		private int outputWindowSize0;      // Largest size of the window.
		private int outputWindowSize;       // Number of bytes the client can receive now. Can be negative (RFC 9113, §6.9.2).
		private int searchId = 0;           // Last search for a waiting stream that found one in this branch of the tree.
		private long virtualTime = 0;       // Start time of the child node that last received resources.
		private long finishTime = 0;        // End of the resources the node last received, in the virtual time of its parent.
		private byte weight;
		private bool customWindowSize = false;
		private bool disposed = false;

		/// <summary>
		/// Represents a node in a HTTP/2 priority tree
		/// </summary>
		/// <param name="DependentNode">Node dependency.</param>
		/// <param name="Root">Root node.</param>
		/// <param name="Stream">Corresponding HTTP/2 stream.</param>
		/// <param name="Weight">Weight assigned to the node.</param>
		/// <param name="FlowControl">Flow control object.</param>
		/// <param name="Profiler">Profiler, if available.</param>
		/// <param name="Observable">Observable object.</param>
		public PriorityNodeRfc7540(PriorityNodeRfc7540 DependentNode, PriorityNodeRfc7540 Root, Http2Stream Stream, byte Weight,
			FlowControlRfc7540 FlowControl, Profiler Profiler, IObservableLayer Observable)
		{
			this.isStream = !(Stream is null);

			if (this.isStream)
				this.initialWindowSize = FlowControl.RemoteSettings.InitialStreamWindowSize;
			else
				this.initialWindowSize = ConnectionSettings.DefaultHttp2InitialConnectionWindowSize;

			this.dependentOn = DependentNode;
			this.root = Root;
			this.Stream = Stream;
			this.weight = Weight;
			this.outputWindowSize = this.outputWindowSize0 = this.initialWindowSize;
			this.profiler = Profiler;
			this.observable = Observable;
			this.hasProfiler = !(this.profiler is null);
			this.flowControl = FlowControl;
		}

		/// <summary>
		/// Parent node.
		/// </summary>
		public PriorityNodeRfc7540 DependentOn
		{
			get => this.dependentOn;
			internal set => this.dependentOn = value;
		}

		/// <summary>
		/// Parent node in the priority tree.
		/// </summary>
		public PriorityNodeRfc7540 Parent => this.DependentOn ?? this.root;

		/// <summary>
		/// Corresponding HTTP/2 stream.
		/// </summary>
		public Http2Stream Stream { get; }

		/// <summary>
		/// Window Profiler thread, if any.
		/// </summary>
		public ProfilerThread WindowThread => this.windowThread;

		/// <summary>
		/// Window Data thread, if any.
		/// </summary>
		public ProfilerThread DataThread => this.dataThread;

		/// <summary>
		/// HTTP/2 client connection object.
		/// </summary>
		internal HttpClientConnection Connection => this.flowControl.Connection;

		internal LinkedList<PriorityNodeRfc7540> MoveChildrenFrom()
		{
			LinkedList<PriorityNodeRfc7540> Result = this.childNodes;
			this.childNodes = null;
			this.totalChildWeights = 0;
			return Result;
		}

		internal void MoveChildrenTo(LinkedList<PriorityNodeRfc7540> Children)
		{
			if (!(Children is null))
			{
				if (this.childNodes is null)
					this.childNodes = new LinkedList<PriorityNodeRfc7540>();

				foreach (PriorityNodeRfc7540 Child in Children)
				{
					this.childNodes.AddLast(Child);
					Child.dependentOn = this;
					Child.finishTime = 0;
					this.totalChildWeights += Child.Weight;
				}
			}
		}

		/// <summary>
		/// Currently available resources. For a stream, this is what remains of its share of the connection window. It can send more than
		/// its share, if the client can receive it. It is therefore negative, if the stream has done so.
		/// </summary>
		public int AvailableResources
		{
			get
			{
				if (this.customWindowSize || !this.isStream)
					return this.outputWindowSize;
				else
					return this.outputWindowSize + this.OutputWindowSizeFraction - this.outputWindowSize0;
			}
		}

		/// <summary>
		/// Part of the connection window the node can use, in accordance with the weights in the tree.
		/// </summary>
		private double ResourceFraction
		{
			get
			{
				PriorityNodeRfc7540 Node = this;
				PriorityNodeRfc7540 NodeParent;
				double Result = 1;

				while (!((NodeParent = Node.dependentOn) is null))
				{
					if (NodeParent.totalChildWeights > 0)
						Result *= ((double)Node.weight) / NodeParent.totalChildWeights;

					Node = NodeParent;
				}

				return Result;
			}
		}

		/// <summary>
		/// Share of the connection window, in number of bytes.
		/// </summary>
		private int OutputWindowSizeFraction
		{
			get
			{
				if (this.isStream)
					return Math.Min(this.initialWindowSize, (int)Math.Floor(this.root.outputWindowSize0 * this.ResourceFraction));
				else
					return this.outputWindowSize0;
			}
		}

		/// <summary>
		/// If there are requests waiting for resources, and the window of the stream is not what they are waiting for.
		/// </summary>
		internal bool HasPending => this.outputWindowSize > 0 && !(this.pendingRequests?.First is null);

		/// <summary>
		/// Weight assigned to the node.
		/// </summary>
		public byte Weight
		{
			get => this.weight;
			internal set
			{
				if (this.weight != value)
				{
					if (!(this.dependentOn is null))
						this.dependentOn.totalChildWeights += value - this.weight;

					this.weight = value;
				}
			}
		}

		/// <summary>
		/// Sum of weights of children.
		/// </summary>
		public int TotalChildWeights => this.totalChildWeights;

		/// <summary>
		/// If the node has child nodes.
		/// </summary>
		public bool HasChildren => !(this.childNodes is null);

		/// <summary>
		/// First child node, if any, or null if none.
		/// </summary>
		public LinkedListNode<PriorityNodeRfc7540> FirstChild => this.childNodes?.First;

		/// <summary>
		/// Adds a child node to the node.
		/// </summary>
		/// <param name="Child">Child node.</param>
		public void AddChildDependency(PriorityNodeRfc7540 Child)
		{
			PriorityNodeRfc7540 OrgChildParent = Child.Parent;
			OrgChildParent?.RemoveChildDependency(Child);

			PriorityNodeRfc7540 Loop = this.Parent;
			while (!(Loop is null) && Loop != Child)
				Loop = Loop.Parent;

			if (!(Loop is null))
			{
				this.Parent.RemoveChildDependency(this);
				OrgChildParent.AddChildDependency(this);
			}

			if (this.childNodes is null)
				this.childNodes = new LinkedList<PriorityNodeRfc7540>();

			this.childNodes.AddLast(Child);
			Child.dependentOn = this;
			Child.finishTime = 0;

			this.totalChildWeights += Child.Weight;
		}

		/// <summary>
		/// Removes a child node from the node.
		/// </summary>
		/// <param name="Child">Child node.</param>
		/// <returns>If the child node was not found.</returns>
		public bool RemoveChildDependency(PriorityNodeRfc7540 Child)
		{
			if (this.childNodes is null)
				return false;

			if (!this.childNodes.Remove(Child))
				return false;

			Child.dependentOn = null;
			this.totalChildWeights -= Child.Weight;

			if (this.childNodes?.First is null)
				this.childNodes = null;

			return true;
		}

		/// <summary>
		/// Marks the branch of the tree where the node is, during a search for a stream that waits for resources.
		/// </summary>
		/// <param name="SearchId">ID of search.</param>
		internal void MarkBranch(int SearchId)
		{
			PriorityNodeRfc7540 Node = this;

			while (!(Node is null) && Node.searchId != SearchId)
			{
				Node.searchId = SearchId;
				Node = Node.dependentOn;
			}
		}

		/// <summary>
		/// Finds the child node that is next to receive resources, among the marked ones. They receive resources in proportion to their
		/// weights (RFC 7540, §5.3.2), using start-time fair queueing.
		/// </summary>
		/// <param name="SearchId">ID of search.</param>
		/// <returns>Child node, or null if there is none.</returns>
		internal PriorityNodeRfc7540 GetNextChild(int SearchId)
		{
			LinkedListNode<PriorityNodeRfc7540> Loop = this.childNodes?.First;
			PriorityNodeRfc7540 Result = null;
			long ResultStart = 0;
			long Start;

			while (!(Loop is null))
			{
				if (Loop.Value.searchId == SearchId)
				{
					Start = Math.Max(this.virtualTime, Loop.Value.finishTime);

					if (Result is null || Start < ResultStart)
					{
						Result = Loop.Value;
						ResultStart = Start;
					}
				}

				Loop = Loop.Next;
			}

			return Result;
		}

		/// <summary>
		/// Called when the stream has received resources.
		/// </summary>
		/// <param name="NrBytes">Number of bytes that will be sent.</param>
		private void ResourcesReceived(int NrBytes)
		{
			if (this.hasProfiler)
			{
				if (this.windowThread is null)
					this.CheckProfilerThreads();

				this.windowThread.NewSample(this.AvailableResources);
				this.root.windowThread.NewSample(this.root.outputWindowSize);

				this.outputWindowSize -= NrBytes;
				this.root.outputWindowSize -= NrBytes;

				this.windowThread.NewSample(this.AvailableResources);
				this.root.windowThread.NewSample(this.root.outputWindowSize);

				this.dataThread.NewSample(0);
				this.dataThread.NewSample(NrBytes);
			}
			else
			{
				this.outputWindowSize -= NrBytes;
				this.root.outputWindowSize -= NrBytes;
			}

			PriorityNodeRfc7540 Node = this;
			PriorityNodeRfc7540 NodeParent;

			while (!((NodeParent = Node.dependentOn) is null))
			{
				NodeParent.virtualTime = Math.Max(NodeParent.virtualTime, Node.finishTime);
				Node.finishTime = NodeParent.virtualTime + NrBytes * 256L / (Node.weight + 1);    // Weights 1-256 are sent as 0-255.
				Node = NodeParent;
			}
		}

		/// <summary>
		/// Requests resources from the available pool of resources in the tree. A stream only has to wait if the client cannot receive more
		/// data, on the stream or on the connection. It does not wait because it has used its share, as others might not need theirs: A
		/// client does not have to permit more data, before a larger part of its windows has been used. When streams wait, they receive
		/// resources in proportion to their weights.
		/// </summary>
		/// <param name="RequestedResources">Requested amount of resources.</param>
		/// <param name="CancellationToken">Optional Cancellation token</param>
		/// <returns>Number of resources granted.</returns>
		public Task<int> RequestAvailableResources(int RequestedResources,
			CancellationToken? CancellationToken)
		{
			int AvailableResources = this.AvailableResources;
			int RootAvailableResources = this.root.AvailableResources;
			int Available = Math.Min(RequestedResources,
				Math.Min(RootAvailableResources, this.outputWindowSize));

			if (AvailableResources >= Math.Min(Available, minFrameSize))
				Available = Math.Min(Available, AvailableResources);

#if INFO_IN_SNIFFERS
			StringBuilder sb = new StringBuilder();

			sb.Append("Stream ");
			sb.Append((this.Stream?.StreamId ?? 0).ToString());
			sb.Append(" Requests resources: Requested = ");
			sb.Append(RequestedResources.ToString());
			sb.Append(", Available = ");
			sb.Append(AvailableResources.ToString());
			sb.Append(" (at root = ");
			sb.Append(RootAvailableResources.ToString());
			sb.Append("), Granted = ");
			sb.Append(Available.ToString());

			this.observable?.Information(sb.ToString());
#endif
			if (Available <= 0)
			{
				PendingRequest Request = new PendingRequest(RequestedResources, CancellationToken);

				if (this.pendingRequests is null)
					this.pendingRequests = new LinkedList<PendingRequest>();

				this.pendingRequests.AddLast(Request);

				return Request.Task;
			}
			else
			{
				Available = Math.Min(Available, this.flowControl.RemoteSettings.MaxFrameSize);
				this.ResourcesReceived(Available);

				return Task.FromResult(Available);
			}
		}

		/// <summary>
		/// Gives resources to the first request that waits for them. <see cref="HasPending"/> must be true, and the client must be able to
		/// receive more data on the connection.
		/// </summary>
		internal void TriggerPending()
		{
			PendingRequest Request = this.pendingRequests.First.Value;
			int NrBytes = Math.Min(Math.Min(Request.Requested, this.flowControl.RemoteSettings.MaxFrameSize),
				Math.Min(this.root.outputWindowSize, this.outputWindowSize));

			this.pendingRequests.RemoveFirst();

			if (Request.Complete(NrBytes))
				this.ResourcesReceived(NrBytes);
		}

		/// <summary>
		/// Releases stream resources back to the stream, as a result of a client sending a
		/// WINDOW_UPDATE frame with Stream ID > 0.
		/// </summary>
		/// <param name="Resources">Amount of resources released back</param>
		/// <returns>Size of current window. Negative = error</returns>
		public int ReleaseStreamResources(int Resources)
		{
			if (this.outputWindowSize > int.MaxValue - Resources)
				return -2;

			int NewSize = this.outputWindowSize + Resources;    // Can still be negative.

			if (this.hasProfiler)
			{
				if (this.windowThread is null)
					this.CheckProfilerThreads();

				this.windowThread.NewSample(this.AvailableResources);
				this.windowThread.Event("StreamWindowUpdate");

				this.outputWindowSize = NewSize;

				this.windowThread.NewSample(this.AvailableResources);
			}
			else
				this.outputWindowSize = NewSize;

#if INFO_IN_SNIFFERS
			StringBuilder sb = new StringBuilder();

			sb.Append("Stream ");
			sb.Append((this.Stream?.StreamId ?? 0).ToString());
			sb.Append(" State: New Size = ");
			sb.Append(NewSize.ToString());
#endif

			if (NewSize > this.outputWindowSize0)
			{
				this.outputWindowSize0 = NewSize;
				this.customWindowSize = true;
				
				// Note: Client allowed to increase a particular stream's window size beyond
				//       the initial stream size defined for the connection.

#if INFO_IN_SNIFFERS
				sb.Append(", New Max Size = ");
				sb.Append(this.outputWindowSize0.ToString());
#endif
			}

#if INFO_IN_SNIFFERS
			sb.Append(", Available Resources = ");
			sb.Append(this.AvailableResources.ToString());
			sb.Append(" (at root = ");
			sb.Append(this.root.AvailableResources.ToString());
			sb.Append(')');

			this.observable?.Information(sb.ToString());
#endif
			this.flowControl.TriggerPendingLocked();

			return Math.Max(this.outputWindowSize, 0);
		}

		/// <summary>
		/// Releases connection resources back, as a result of a client sending a
		/// WINDOW_UPDATE frame with Stream ID = 0.
		/// </summary>
		/// <param name="Resources">Amount of resources released back</param>
		/// <returns>Size of current window. Negative = error</returns>
		public int ReleaseConnectionResources(int Resources)
		{
			if (this.outputWindowSize > int.MaxValue - Resources)
				return -1;

			int NewSize = this.outputWindowSize + Resources;

			if (this.hasProfiler)
			{
				if (this.windowThread is null)
					this.CheckProfilerThreads();

				this.windowThread.NewSample(this.AvailableResources);
				this.windowThread.Event("ConnectionWindowUpdate");

				this.outputWindowSize = NewSize;

				this.windowThread.NewSample(this.AvailableResources);
			}
			else
				this.outputWindowSize = NewSize;

#if INFO_IN_SNIFFERS
			StringBuilder sb = new StringBuilder();

			sb.Append("Stream ");
			sb.Append((this.Stream?.StreamId ?? 0).ToString());
			sb.Append(" State: New Size = ");
			sb.Append(NewSize.ToString());
#endif

			if (NewSize > this.outputWindowSize0)
			{
				this.outputWindowSize0 = NewSize;

#if INFO_IN_SNIFFERS
				sb.Append(", New Max Size = ");
				sb.Append(this.outputWindowSize0.ToString());
#endif
			}

#if INFO_IN_SNIFFERS
			sb.Append(", Available Resources = ");
			sb.Append(this.AvailableResources.ToString());

			if (!(this.root is null))
			{
				sb.Append(" (at root = ");
				sb.Append(this.root.AvailableResources.ToString());
				sb.Append(')');
			}

			this.observable?.Information(sb.ToString());
#endif
			this.flowControl.TriggerPendingLocked();

			return NewSize;
		}

		/// <summary>
		/// Current output window size.
		/// </summary>
		public int OutputWindowSize => this.outputWindowSize0;

		/// <summary>
		/// Sets a new initial window size of the node. The current window changes by the same number of bytes (RFC 9113, §6.9.2), and can
		/// become negative. Child nodes are not affected.
		/// </summary>
		/// <param name="ConnectionWindowSize">Connection Window size</param>
		/// <param name="StreamWindowSize">Stream Window size</param>
		/// <param name="Trigger">If pending streams should be triggered.</param>
		public void SetNewWindowSize(int ConnectionWindowSize, int StreamWindowSize, bool Trigger)
		{
			int WindowSize = this.isStream ? StreamWindowSize : ConnectionWindowSize;
			long Diff = (long)WindowSize - this.initialWindowSize;

			if (this.hasProfiler)
				this.windowThread?.NewSample(this.AvailableResources);

			this.initialWindowSize = WindowSize;
			this.outputWindowSize0 = (int)Math.Min(this.outputWindowSize0 + Diff, int.MaxValue);
			this.outputWindowSize = (int)Math.Min(this.outputWindowSize + Diff, int.MaxValue);

			if (this.hasProfiler)
			{
				this.windowThread?.Event("Settings");
				this.windowThread?.NewSample(this.AvailableResources);
			}

			if (Trigger)
				this.flowControl.TriggerPendingLocked();
		}

		/// <summary>
		/// Disposes the node and its children, and releases any pending tasks.
		/// </summary>
		public void Dispose()
		{
			Stack<PriorityNodeRfc7540> ToDispose = new Stack<PriorityNodeRfc7540>();    // Clients decide how deep the tree is.

			ToDispose.Push(this);

			while (ToDispose.Count > 0)
				ToDispose.Pop().Dispose(ToDispose);
		}

		private void Dispose(Stack<PriorityNodeRfc7540> ToDispose)
		{
			if (!this.disposed)
			{
				this.disposed = true;

				LinkedListNode<PendingRequest> RequestLoop = this.pendingRequests?.First;

				while (!(RequestLoop is null))
				{
					RequestLoop.Value.Complete(-1);
					RequestLoop = RequestLoop.Next;
				}

				this.pendingRequests = null;

				LinkedListNode<PriorityNodeRfc7540> ChildLoop = this.childNodes?.First;

				while (!(ChildLoop is null))
				{
					ToDispose.Push(ChildLoop.Value);
					ChildLoop = ChildLoop.Next;
				}

				this.childNodes = null;

				if (this.isStream)
					this.Stream.State = StreamState.Closed;

				if (this.hasProfiler)
				{
					this.windowThread?.NewSample(this.outputWindowSize);
					this.windowThread?.Idle();
					this.windowThread?.Stop();

					this.dataThread?.NewSample(0);
					this.dataThread?.Idle();
					this.dataThread?.Stop();
				}
			}
		}

		/// <summary>
		/// Checks the node has the corresponding profiler threads created.
		/// </summary>
		public void CheckProfilerThreads()
		{
			if (this.hasProfiler)
			{
				if (this.dataThread is null && this.isStream)
				{
					this.dataThread = HttpClientConnection.CreateProfilerDataThread(this.profiler, this.Stream.StreamId);
					this.dataThread.NewSample(0);
				}

				if (this.windowThread is null)
				{
					this.windowThread = HttpClientConnection.CreateProfilerWindowThread(this.profiler, this.Stream?.StreamId ?? 0);
					this.windowThread.NewSample(this.AvailableResources);
				}
			}
		}

		/// <summary>
		/// Exports the priorty node to PlantUML format.
		/// </summary>
		/// <param name="Output">UML diagram will be exported here.</param>
		public void ExportPlantUml(StringBuilder Output)
		{
			if (this.isStream)
			{
				Output.Append("object \"Stream ");
				Output.Append(this.Stream.StreamId.ToString());
				Output.Append("\" as S");
				Output.Append(this.Stream.StreamId.ToString());
				Output.AppendLine(" {");
				Output.Append("resource = \"");
				Output.Append(GetResourceFromLabel(this.Stream.StreamThread?.Label));
				Output.AppendLine("\"");
				Output.Append("pendingRequests = ");
				Output.AppendLine(this.pendingRequests?.Count.ToString() ?? "0");
			}
			else
				Output.AppendLine("object \"Root\" as S {");

			Output.Append("childNodes = ");
			Output.AppendLine(this.childNodes?.Count.ToString() ?? "0");
			Output.Append("maxFrameSize = ");
			Output.AppendLine(this.flowControl.RemoteSettings.MaxFrameSize.ToString());
			Output.Append("resourceFraction = ");
			Output.AppendLine(CommonTypes.Encode(this.ResourceFraction));
			Output.Append("totalChildWeights = ");
			Output.AppendLine(this.totalChildWeights.ToString());
			Output.Append("windowSize0 = ");
			Output.AppendLine(this.outputWindowSize0.ToString());
			Output.Append("windowSize = ");
			Output.AppendLine(this.outputWindowSize.ToString());
			Output.Append("windowSizeFraction = ");
			Output.AppendLine(this.OutputWindowSizeFraction.ToString());
			Output.Append("weight = ");
			Output.AppendLine(this.weight.ToString());
			Output.Append("AvailableResources = ");
			Output.AppendLine(this.AvailableResources.ToString());
			Output.AppendLine("}");
			Output.AppendLine();

			Output.Append('S');
			Output.Append((this.dependentOn ?? this.root)?.Stream?.StreamId.ToString());
			Output.Append(" *-- S");
			Output.AppendLine(this.Stream?.StreamId.ToString());
			Output.AppendLine();
		}

		internal static string GetResourceFromLabel(string Label)
		{
			if (string.IsNullOrEmpty(Label))
				return string.Empty;

			int i = Label.IndexOf('(');
			if (i >= 0)
				Label = Label.Substring(i + 1).TrimStart();
			else
				return Label;

			i = Label.LastIndexOf(')');
			if (i > 0)
				Label = Label.Substring(0, i).TrimEnd();

			return Label;
		}

		internal void ExportStates(StringBuilder sb, int Indent, Dictionary<int, bool> Exported)
		{
			int StreamId = this.Stream?.StreamId ?? 0;
			if (Exported.ContainsKey(StreamId))
				return;

			Exported[StreamId] = true;

			int AvailableResources = this.AvailableResources;

			for (int i = 1; i < Indent; i++)
				sb.Append("| ");

			if (Indent > 0)
				sb.Append("+-");

			sb.Append(StreamId.ToString());
			sb.Append(": Available = ");
			sb.Append(AvailableResources.ToString());

			if (!(this.root is null))
			{
				int RootAvailableResources = this.root.AvailableResources;

				sb.Append(" (at root = ");
				sb.Append(RootAvailableResources.ToString());
				sb.Append(')');
			}

			sb.AppendLine();

			if (!(this.childNodes is null))
			{
				Indent++;

				foreach (PriorityNodeRfc7540 ChildNode in this.childNodes)
					ChildNode.ExportStates(sb, Indent, Exported);
			}
		}
	}
}
