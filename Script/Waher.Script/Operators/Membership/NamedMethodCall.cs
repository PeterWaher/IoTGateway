using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Linq;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Operators.Vectors;

namespace Waher.Script.Operators.Membership
{
	/// <summary>
	/// Named method call operator.
	/// </summary>
	public class NamedMethodCall : NullCheckUnaryOperator
	{
		private readonly string name;
		private readonly ScriptNode[] parameters;
		private readonly int nrParameters;

		/// <summary>
		/// Named method call operator.
		/// </summary>
		/// <param name="Operand">Operand.</param>
		/// <param name="Name">Name</param>
		/// <param name="Parameters">Method arguments.</param>
		/// <param name="NullCheck">If null should be returned if operand is null.</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression containing script.</param>
		public NamedMethodCall(ScriptNode Operand, string Name, ScriptNode[] Parameters, bool NullCheck,
			int Start, int Length, Expression Expression)
			: base(Operand, NullCheck, Start, Length, Expression)
		{
			this.name = Name;

			this.parameters = Parameters;
			this.parameters?.SetParent(this);

			this.nrParameters = Parameters.Length;
			this.isAsync = true;
		}

		/// <summary>
		/// Name
		/// </summary>
		public string Name => this.name;

		/// <summary>
		/// Method arguments.
		/// </summary>
		public ScriptNode[] Parameters => this.parameters;

		/// <summary>
		/// If the node (or its decendants) include asynchronous evaluation. Asynchronous nodes should be evaluated using
		/// <see cref="ScriptNode.EvaluateAsync(Variables)"/>.
		/// </summary>
		public override bool IsAsynchronous => true;

		/// <summary>
		/// Evaluates the node, using the variables provided in the <paramref name="Variables"/> collection.
		/// </summary>
		/// <param name="Operand">Operand.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Result.</returns>
		public override IElement Evaluate(IElement Operand, Variables Variables)
		{
			return this.EvaluateAsync(Operand, Variables).Result;
		}

		/// <summary>
		/// Evaluates the node, using the variables provided in the <paramref name="Variables"/> collection.
		/// </summary>
		/// <param name="Operand">Operand.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Result.</returns>
		public override async Task<IElement> EvaluateAsync(IElement Operand, Variables Variables)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack(); // Uses more of the stack than most nodes, and nodes can be nested.

			object Object = Operand.AssociatedObjectValue;
			Type T;
			IElement[] Arguments;
			object Instance;
			int i;

			if (Object is null && this.nullCheck)
				return ObjectValue.Null;

			T = Object as Type;
			if (T is null)
			{
				T = Object?.GetType() ?? typeof(object);
				Instance = Object;
			}
			else
			{
				this.Expression?.CheckStaticMethod(T, this.name);
				Instance = null;
			}

			this.Expression?.CheckObject(Instance);

			Arguments = new IElement[this.nrParameters];
			for (i = 0; i < this.nrParameters; i++)
				Arguments[i] = await this.parameters[i].EvaluateAsync(Variables);

			IElement Result = await this.EvaluateAsync(T, Instance, Arguments, Variables);

			if (Result is null)
			{
				if (Operand.IsScalar)
					throw new ScriptRuntimeException("Invalid number or type of parameters.", this);

				ChunkedList<IElement> Elements = new ChunkedList<IElement>();

				foreach (IElement Item in Operand.ChildElements)
					Elements.Add(await this.EvaluateAsync(Item, Variables));

				return Operand.Encapsulate(Elements, this);
			}

			return Result;
		}

		/// <summary>
		/// Executes a code-behind method.
		/// </summary>
		/// <param name="T">Type</param>
		/// <param name="Instance">Object instance, or null if static method.</param>
		/// <param name="Arguments">Method arguments.</param>
		/// <param name="Variables">Variables. If null, argument extensions will not be evaluated.</param>
		/// <returns>Result, or null if no suitable method found.</returns>
		public async Task<IElement> EvaluateAsync(Type T, object Instance, IElement[] Arguments, Variables Variables)
		{
			// The node can be evaluated by several threads at the same time, each one with its own set
			// of variables. The node only remembers information about methods, never values of a call.

			object[] ArgumentValues = new object[this.nrParameters];
			bool[] Extend = null;
			MethodRec[] Methods;
			MethodRec Method;

			lock (this.synchObject)
			{
				if (this.lastType != T)
				{
					this.lastType = null;
					this.method = null;
					this.methods = this.GetMethods(T);
					this.lastType = T;
				}

				Methods = this.methods;
				Method = this.method;
			}

			if (Method is null || !this.CanCall(Method, Instance, Arguments, Variables, ArgumentValues, out Extend))
			{
				MethodRec Found = null;

				foreach (MethodRec Rec in Methods)
				{
					if (Rec != Method && this.CanCall(Rec, Instance, Arguments, Variables, ArgumentValues, out Extend))
					{
						Found = Rec;
						break;
					}
				}

				if (Found is null)
					return null;

				Method = Found;

				lock (this.synchObject)
				{
					if (this.lastType == T)
						this.method = Method;
				}
			}

			if (Extend is null)
				return await this.EvaluateAsync(Instance, Method, Arguments, ArgumentValues, Variables);

			if (Method.HasByReference)
				throw new ScriptException("Canonical extensions of method calls having reference type arguments not supported.");   // TODO

			return await this.EvaluateCanonicalAsync(Instance, Method, Arguments, ArgumentValues, Extend, Variables);
		}

		/// <summary>
		/// Checks if a method can be called using a set of arguments.
		/// </summary>
		/// <param name="Method">Method</param>
		/// <param name="Instance">Object instance, or null if static method.</param>
		/// <param name="Arguments">Method arguments.</param>
		/// <param name="Variables">Variables. If null, argument extensions will not be evaluated.</param>
		/// <param name="ArgumentValues">Receives the argument values to use when calling the method.</param>
		/// <param name="Extend">Arguments that need to be extended canonically, or null if there are no such arguments.</param>
		/// <returns>If the method can be called.</returns>
		private bool CanCall(MethodRec Method, object Instance, IElement[] Arguments, Variables Variables,
			object[] ArgumentValues, out bool[] Extend)
		{
			Extend = null;

			if (Method.Method.IsStatic != (Instance is null))
				return false;

			if (Method.MethodType != MethodType.Method)
				return true;

			for (int i = 0; i < this.nrParameters; i++)
			{
				Type PT = Method.Parameters[i].ParameterType;
				IElement Argument = Arguments[i];
				object Value;

				if (PT.IsByRef && ((Value = Argument.AssociatedObjectValue) is null ||
					Argument.TryConvertTo(PT.GetElementType(), out Value)))
				{
					ArgumentValues[i] = Value;
				}
				else if (Argument.TryConvertTo(PT, out Value))
					ArgumentValues[i] = Value;
				else
				{
					if (Argument.IsScalar || Variables is null)
						return false;

					if (Extend is null)
						Extend = new bool[this.nrParameters];

					Extend[i] = true;
					ArgumentValues[i] = null;
				}
			}

			return true;
		}

		private async Task<IElement> EvaluateAsync(object Instance, MethodRec Method, IElement[] Arguments,
			object[] ArgumentValues, Variables Variables)
		{
			object Value;

			switch (Method.MethodType)
			{
				case MethodType.Method:
				default:
					Value = Method.Method.Invoke(Instance, ArgumentValues);
					Value = await WaitPossibleTask(Value);
					this.Expression?.CheckMemberValue(Instance, Value);

					if (Method.HasByReference)
					{
						for (int i = 0; i < this.nrParameters; i++)
						{
							if (!Method.Parameters[i].ParameterType.IsByRef)
								continue;

							this.Expression?.CheckMemberValue(Instance, ArgumentValues[i]);

							if (this.parameters[i] is VariableReference Ref)
								Variables[Ref.VariableName] = ArgumentValues[i];
							else
								Operators.PatternMatch.Match(this.parameters[i], Expression.Encapsulate(ArgumentValues[i]), Variables, this);
						}
					}

					break;

				case MethodType.LambdaProperty:
					Value = Method.Method.Invoke(Instance, Types.NoParameters);
					Value = await WaitPossibleTask(Value);
					this.Expression?.CheckMemberValue(Instance, Value);

					if (!(Value is ILambdaExpression LambdaExpression))
						throw new ScriptRuntimeException("Lambda expression property expected.", this);

					Value = await LambdaExpression.EvaluateAsync(Arguments, Variables);
					break;

				case MethodType.LambdaIndexProperty:
					object[] Index;

					if (Method.Parameters[0].ParameterType == typeof(string))
						Index = new object[] { this.name };
					else
						Index = new object[] { Expression.ConvertTo(this.name, Method.Parameters[0].ParameterType, this) };

					Value = Method.Method.Invoke(Instance, Index);

					Value = await WaitPossibleTask(Value);
					this.Expression?.CheckMemberValue(Instance, Value);

					LambdaExpression = Value as ILambdaExpression;
					if (LambdaExpression is null)
						throw new ScriptRuntimeException("Lambda expression property expected.", this);

					Value = await LambdaExpression.EvaluateAsync(Arguments, Variables);
					break;
			}

			return Expression.Encapsulate(Value);
		}

		private async Task<IElement> EvaluateCanonicalAsync(object Instance, MethodRec Method, IElement[] Arguments,
			object[] ArgumentValues, bool[] Extend, Variables Variables)
		{
			IEnumerator<IElement>[] Enumerators = null;
			ICollection<IElement> Children;
			IEnumerator<IElement> e;
			IElement First = null;
			int i, c = 0;

			for (i = 0; i < this.nrParameters; i++)
			{
				if (Extend[i])
				{
					if (Arguments[i].IsScalar)
					{
						if (!Arguments[i].TryConvertTo(Method.Parameters[i].ParameterType, out ArgumentValues[i]))
							throw new ScriptRuntimeException("Inconsistent argument types.", this);
					}
					else
					{
						Children = Arguments[i].ChildElements;
						if (First is null)
						{
							Enumerators = new IEnumerator<IElement>[this.nrParameters];
							First = Arguments[i];
							c = Children.Count;
						}
						else if (c != Children.Count)
							throw new ScriptRuntimeException("Incompatible dimensions.", this);

						Enumerators[i] = Children.GetEnumerator();
					}
				}
			}

			if (First is null)
				return await this.EvaluateAsync(Instance, Method, Arguments, ArgumentValues, Variables);

			ChunkedList<IElement> Elements = new ChunkedList<IElement>();
			Arguments = (IElement[])Arguments.Clone();

			while (true)
			{
				for (i = 0; i < this.nrParameters; i++)
				{
					if (!Extend[i])
						continue;

					if (!(e = Enumerators[i]).MoveNext())
						break;

					Arguments[i] = e.Current;
				}

				if (i < this.nrParameters)
					break;

				Elements.Add(await this.EvaluateCanonicalAsync(Instance, Method, Arguments, ArgumentValues, Extend, Variables));
			}

			for (i = 0; i < this.nrParameters; i++)
			{
				if (Extend[i])
					Enumerators[i].Dispose();
			}

			return First.Encapsulate(Elements, this);
		}

		private MethodRec[] GetMethods(Type Type)
		{
			ChunkedList<MethodRec> Result = new ChunkedList<MethodRec>();
			ParameterInfo[] ParameterInfo;
			IEnumerable<MethodInfo> Methods = Type.GetRuntimeMethods();

			foreach (MethodInfo MI in Methods)
			{
				if (MI.IsAbstract || !MI.IsPublic || MI.Name != this.name)
					continue;

				ParameterInfo = MI.GetParameters();
				if (ParameterInfo.Length != this.nrParameters)
					continue;

				Result.Add(new MethodRec()
				{
					Method = MI,
					Parameters = ParameterInfo,
					MethodType = MethodType.Method,
					HasByReference = Array.Exists(ParameterInfo, (P) => P.ParameterType.IsByRef)
				});
			}

			if (Result.Count == 0)
			{
				PropertyInfo PI = Type.GetRuntimeProperty(this.name);
				if (!(PI is null) && PI.GetIndexParameters().Length == 0)
				{
					if (!PI.CanRead)
						throw new ScriptRuntimeException("Property cannot be read: " + this.name, this);
					else if (!PI.GetMethod.IsPublic)
						throw new ScriptRuntimeException("Property not accessible: " + this.name, this);
					else
					{
						Result.Add(new MethodRec()
						{
							Method = PI.GetMethod,
							Parameters = Array.Empty<ParameterInfo>(),
							MethodType = MethodType.LambdaProperty
						});
					}
				}
				else if (VectorIndex.TryGetIndexProperty(Type, true, false, out PI, out ParameterInfo[] Parameters))
				{
					Result.Add(new MethodRec()
					{
						Method = PI.GetMethod,
						Parameters = Parameters,
						MethodType = MethodType.LambdaIndexProperty
					});
				}
			}

			return Result.ToArray();
		}

		private enum MethodType
		{
			Method,
			LambdaProperty,
			LambdaIndexProperty
		}

		private class MethodRec
		{
			public MethodInfo Method;
			public ParameterInfo[] Parameters;
			public MethodType MethodType;
			public bool HasByReference;
		}

		private Type lastType = null;
		private MethodRec method = null;
		private MethodRec[] methods = null;
		private readonly object synchObject = new object();

		/// <summary>
		/// Calls the callback method for all child nodes.
		/// </summary>
		/// <param name="Callback">Callback method to call.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		/// <param name="Order">Order to traverse the nodes.</param>
		/// <returns>If the process was completed.</returns>
		public override bool ForAllChildNodes(ScriptNodeEventHandler Callback, object State, SearchMethod Order)
		{
			int i;

			if (Order == SearchMethod.DepthFirst)
			{
				if (!this.parameters.ForAllChildNodes(Callback, State, Order))
					return false;
			}

			ScriptNode Node;

			for (i = 0; i < this.nrParameters; i++)
			{
				Node = this.parameters[i];
				if (!(Node is null))
				{
					bool b = !Callback(Node, out ScriptNode NewNode, State);
					if (!(NewNode is null))
					{
						this.parameters[i] = Node = NewNode;
						NewNode.SetParent(this);
					}

					if (b || (Order == SearchMethod.TreeOrder && !Node.ForAllChildNodes(Callback, State, Order)))
						return false;
				}
			}

			if (Order == SearchMethod.BreadthFirst)
			{
				if (!this.parameters.ForAllChildNodes(Callback, State, Order))
					return false;
			}

			return true;
		}

		/// <inheritdoc/>
		public override bool Equals(object obj)
		{
			return obj is NamedMethodCall O &&
				this.name == O.name &&
				AreEqual(this.parameters, O.parameters) &&
				base.Equals(obj);
		}

		/// <inheritdoc/>
		public override int GetHashCode()
		{
			int Result = base.GetHashCode();
			Result ^= Result << 5 ^ GetHashCode(this.name);
			Result ^= Result << 5 ^ GetHashCode(this.parameters);
			return Result;
		}
	}
}
