using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Runtime.Inventory;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Things;
using Waher.Things.Metering;

namespace Waher.IoTGateway.ScriptExtensions.Functions
{
	/// <summary>
	/// Gets a node object on the gateway.
	/// </summary>
	public class GetNode : FunctionMultiVariate
	{
		/// <summary>
		/// Gets a node object on the gateway.
		/// </summary>
		/// <param name="NodeId">Node ID</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public GetNode(ScriptNode NodeId, int Start, int Length, Expression Expression)
			: base(new ScriptNode[] { NodeId }, argumentTypes1Scalar, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Gets a node object on the gateway.
		/// </summary>
		/// <param name="NodeId">Node ID</param>
		/// <param name="SourceId">Source ID</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public GetNode(ScriptNode NodeId, ScriptNode SourceId, int Start, int Length, Expression Expression)
			: base(new ScriptNode[] { NodeId, SourceId }, argumentTypes2Scalar, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Gets a node object on the gateway.
		/// </summary>
		/// <param name="NodeId">Node ID</param>
		/// <param name="SourceId">Source ID</param>
		/// <param name="Partition">Partition</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public GetNode(ScriptNode NodeId, ScriptNode SourceId, ScriptNode Partition, int Start, int Length, Expression Expression)
			: base(new ScriptNode[] { NodeId, SourceId, Partition }, argumentTypes3Scalar, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Gets a node object on the gateway.
		/// </summary>
		/// <param name="NodeId">Node ID</param>
		/// <param name="SourceId">Source ID</param>
		/// <param name="Partition">Partition</param>
		/// <param name="Jid">JID of remote host.</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public GetNode(ScriptNode NodeId, ScriptNode SourceId, ScriptNode Partition, ScriptNode Jid, int Start, int Length, Expression Expression)
			: base(new ScriptNode[] { NodeId, SourceId, Partition, Jid }, argumentTypes4Scalar, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Name of the function
		/// </summary>
		public override string FunctionName => nameof(GetNode);

		/// <summary>
		/// Default Argument names
		/// </summary>
		public override string[] DefaultArgumentNames => new string[] { "NodeId", "SourceId", "Partition", "JID" };

		/// <summary>
		/// If the node (or its decendants) include asynchronous evaluation. Asynchronous nodes should be evaluated using
		/// <see cref="ScriptNode.EvaluateAsync(Variables)"/>.
		/// </summary>
		public override bool IsAsynchronous => true;

		/// <summary>
		/// Evaluates the function.
		/// </summary>
		/// <param name="Arguments">Function arguments.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Function result.</returns>
		public override IElement Evaluate(IElement[] Arguments, Variables Variables)
		{
			return this.EvaluateAsync(Arguments, Variables).Result;
		}

		/// <summary>
		/// Evaluates the function.
		/// </summary>
		/// <param name="Arguments">Function arguments.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Function result.</returns>
		public override async Task<IElement> EvaluateAsync(IElement[] Arguments, Variables Variables)
		{
			INode Result;
			int c = Arguments.Length;

			if (c == 0)
				return ObjectValue.Null;
			else
			{
				object Arg0 = Arguments[0].AssociatedObjectValue;
				IDataSource Source;
				string SourceId;

				if (c == 1)
				{
					if (Arg0 is IThingReference ThingReference)
					{
						if (!TryGetDataSource(ThingReference.SourceId, out Source))
							return ObjectValue.Null;

						Result = await Source.GetNodeAsync(ThingReference);
					}
					else
					{
						SourceId = MeteringTopology.SourceID;
						if (!TryGetDataSource(SourceId, out Source))
							return ObjectValue.Null;

						Result = await Source.GetNodeAsync(new ThingReference(Arg0?.ToString() ?? string.Empty, SourceId));
					}
				}
				else
				{
					string NodeId = Arg0?.ToString() ?? string.Empty;
					object Arg1 = Arguments[1].AssociatedObjectValue;

					SourceId = Arg1?.ToString() ?? string.Empty;

					if (c == 2)
					{
						if (!TryGetDataSource(SourceId, out Source))
							return ObjectValue.Null;

						Result = await Source.GetNodeAsync(new ThingReference(NodeId, SourceId));
					}
					else
					{
						object Arg2 = Arguments[2].AssociatedObjectValue;
						string PartitionId = Arg2?.ToString() ?? string.Empty;

						if (c == 3)
						{
							if (!TryGetDataSource(SourceId, out Source))
								return ObjectValue.Null;

							Result = await Source.GetNodeAsync(new ThingReference(NodeId, SourceId, PartitionId));
						}
						else
						{
							object Arg3 = Arguments[3].AssociatedObjectValue;
							string Jid = Arg3?.ToString().Trim() ?? string.Empty;

							if (string.Compare(Gateway.XmppClient.BareJID, Jid, true) == 0)
							{
								if (!TryGetDataSource(SourceId, out Source))
									return ObjectValue.Null;

								Result = await Source.GetNodeAsync(new ThingReference(NodeId, SourceId, PartitionId));
							}
							else
								Result = new ExternalNode(NodeId, SourceId, PartitionId, Jid);
						}
					}
				}
			}

			if (Result is null)
				return ObjectValue.Null;
			else
			{
				RequestOrigin Origin = await GetOriginOfRequest(this, Variables);

				if (!await Result.CanViewAsync(Origin))
					throw new UnauthorizedAccessException("Access to node denied.");

				return new ObjectValue(Result);
			}
		}

		/// <summary>
		/// Gets the origin of a request.
		/// </summary>
		/// <param name="Variables">Current variables collection.</param>
		/// <returns>Origin of request.</returns>
		public static Task<RequestOrigin> GetOriginOfRequest(Variables Variables)
		{
			if (Variables.TryGetVariable("this", out Variable v) && v.ValueObject is IRequestOrigin Origin)
				return Origin.GetOrigin();
			else if (Variables.TryGetVariable("QuickLoginUser", out v) && v.ValueObject is IRequestOrigin Origin2)
				return Origin2.GetOrigin();
			else if (Variables.TryGetVariable("User", out v) && v.ValueObject is IRequestOrigin Origin3)
				return Origin3.GetOrigin();
			else
				return Task.FromResult(new RequestOrigin(Gateway.XmppClient.BareJID, null, null, null, null));
		}

		/// <summary>
		/// Gets the origin of a request made by a function in script. Script that is checked, using
		/// <see cref="Expression.NestedScriptCheck"/>, has been written by someone else. It does not have the access rights of the
		/// gateway, but those of the object it belongs to, which is available as "this" in its context.
		/// </summary>
		/// <param name="Function">Function making the request.</param>
		/// <param name="Variables">Current variables collection.</param>
		/// <returns>Origin of request.</returns>
		/// <exception cref="UnauthorizedAccessException">If the script is checked, and does not belong to an object having access rights.</exception>
		public static Task<RequestOrigin> GetOriginOfRequest(ScriptNode Function, Variables Variables)
		{
			if (Function.Expression?.NestedScriptCheck is null)
				return GetOriginOfRequest(Variables);

			// Variables can be assigned by the script. Variables of its context cannot.

			if (!(Variables.ContextVariables is null) &&
				Variables.ContextVariables.TryGetVariable("this", out Variable v) &&
				v.ValueObject is IRequestOrigin Origin)
			{
				return Origin.GetOrigin();
			}

			throw new UnauthorizedAccessException("Access to node denied.");
		}

		/// <summary>
		/// Tries to get a data source, from its data source ID.
		/// </summary>
		/// <param name="SourceId">Data Source ID</param>
		/// <param name="Source">Source, if found, null otherwise.</param>
		/// <returns>If a source with the given ID was found.</returns>
		public static bool TryGetDataSource(string SourceId, out IDataSource Source)
		{
			if (!Types.TryGetModuleParameter("Sources", out IDataSource[] Sources))
			{
				Source = null;
				return false;
			}

			if (Sources != sources)
			{
				Dictionary<string, IDataSource> SourceById = new Dictionary<string, IDataSource>();
				Add(SourceById, Sources);
				sourceById = SourceById;
				sources = Sources;
			}

			return sourceById.TryGetValue(SourceId, out Source);
		}

		private static void Add(Dictionary<string, IDataSource> SourceById, IEnumerable<IDataSource> Sources)
		{
			foreach (IDataSource Source in Sources)
			{
				SourceById[Source.SourceID] = Source;

				if (Source.HasChildren)
					Add(SourceById, Source.ChildSources);
			}
		}

		private static IDataSource[] sources = null;
		private static Dictionary<string, IDataSource> sourceById = null;
	}
}
