using System;
using System.Collections.Generic;
using Waher.Persistence;
using Waher.Script.Objects;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Row of a joined source, while it is being put together. Script in conditions is evaluated using the objects found
	/// so far.
	/// </summary>
	internal class JoinRow : Variables
	{
		private readonly object[] objects;
		private readonly long[] positions;
		private Dictionary<string, JoinName> names = null;
		private JoinPart scope = null;
		private JoinPart lastPart = null;
		private object lastObject = null;
		private long bound = 0;
		private long present = 0;

		/// <summary>
		/// Row of a joined source, while it is being put together. Script in conditions is evaluated using the objects found
		/// so far.
		/// </summary>
		/// <param name="NrSources">Number of sources.</param>
		/// <param name="ContextVariables">Variables available outside of the search.</param>
		public JoinRow(int NrSources, Variables ContextVariables)
			: base()
		{
			this.objects = new object[NrSources];
			this.positions = new long[NrSources];
			this.ContextVariables = ContextVariables;
			this.ConsoleOut = ContextVariables.ConsoleOut;
		}

		/// <summary>
		/// Sources that have been searched, one bit per source.
		/// </summary>
		public long Bound => this.bound;

		/// <summary>
		/// Sources that have an object in the row, one bit per source.
		/// </summary>
		public long Present => this.present;

		/// <summary>
		/// If a set of sources have been searched.
		/// </summary>
		/// <param name="Mask">Sources, one bit per source.</param>
		/// <returns>If all have been searched.</returns>
		public bool IsBound(long Mask)
		{
			return (this.bound & Mask) == Mask;
		}

		/// <summary>
		/// If the row has an object from a source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <returns>If the row has an object from the source.</returns>
		public bool IsPresent(JoinLeaf Source)
		{
			return (this.present & Source.Mask) != 0;
		}

		/// <summary>
		/// Sets the object from a source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <param name="Object">Object</param>
		/// <param name="Position">Position of object in the source.</param>
		public void Bind(JoinLeaf Source, object Object, long Position)
		{
			this.objects[Source.Index] = Object;
			this.positions[Source.Index] = Position;
			this.bound |= Source.Mask;
			this.present |= Source.Mask;
			this.lastPart = null;
		}

		/// <summary>
		/// Records that the row lacks objects from a set of sources.
		/// </summary>
		/// <param name="Mask">Sources, one bit per source.</param>
		public void BindMissing(long Mask)
		{
			this.bound |= Mask;
			this.present &= ~Mask;
			this.lastPart = null;
		}

		/// <summary>
		/// Removes the objects from a set of sources.
		/// </summary>
		/// <param name="Mask">Sources, one bit per source.</param>
		public void Unbind(long Mask)
		{
			this.bound &= ~Mask;
			this.present &= ~Mask;
			this.lastPart = null;
		}

		/// <summary>
		/// Gets the object from a source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <returns>Object, or null if the row lacks one.</returns>
		public object GetObject(JoinLeaf Source)
		{
			return this.IsPresent(Source) ? this.objects[Source.Index] : null;
		}

		/// <summary>
		/// Gets the position of the object from a source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <returns>Position of the object in the source.</returns>
		public long GetPosition(JoinLeaf Source)
		{
			return this.positions[Source.Index];
		}

		/// <summary>
		/// Gets the object representing a part of the row.
		/// </summary>
		/// <param name="Part">Part</param>
		/// <returns>Object</returns>
		public object GetPart(JoinPart Part)
		{
			if (this.lastPart != Part)
			{
				this.lastObject = Part.CreateObject(this);
				this.lastPart = Part;
			}

			return this.lastObject;
		}

		/// <summary>
		/// Sets the names used by the script to be evaluated.
		/// </summary>
		/// <param name="Names">Names, and what they refer to.</param>
		/// <param name="Scope">Part of the joined source the script belongs to.</param>
		public void SetNames(Dictionary<string, JoinName> Names, JoinPart Scope)
		{
			this.names = Names;
			this.scope = Scope;
		}

		/// <summary>
		/// If the collection contains a variable with a given name.
		/// </summary>
		/// <param name="Name">Variable name.</param>
		/// <returns>If a variable with that name exists.</returns>
		public override bool ContainsVariable(string Name)
		{
			return this.TryGetVariable(Name, out Variable _);
		}

		/// <summary>
		/// Tries to get a variable object, given its name.
		/// </summary>
		/// <param name="Name">Variable name.</param>
		/// <param name="Variable">Variable, if found, or null otherwise.</param>
		/// <returns>If a variable with the corresponding name was found.</returns>
		public override bool TryGetVariable(string Name, out Variable Variable)
		{
			lock (this.variables)
			{
				if (this.variables.TryGetValue(Name, out Variable))
					return true;    // Assigned by the script itself.
			}

			object Value;

			if (!(this.names is null) && this.names.TryGetValue(Name, out JoinName Reference))
			{
				switch (Reference.Kind)
				{
					case JoinNameKind.Column:
						ObjectMembers.TryGetValue(this.GetObject(Reference.Source), Name, out Value);
						Variable = CreateVariable(Name, Value);
						return true;

					case JoinNameKind.Source:
						Variable = CreateVariable(Name, Reference.Source.CreateObject(this));
						return true;

					case JoinNameKind.Context:
						return base.TryGetVariable(Name, out Variable);
				}
			}

			bool IsComplete = !(this.scope is null) && this.IsBound(this.scope.Mask);

			if (IsComplete && string.Compare(Name, "this", true) == 0)
			{
				Variable = CreateVariable(Name, this.GetPart(this.scope));
				return true;
			}
			else if (base.TryGetVariable(Name, out Variable))
				return true;
			else if (IsComplete && ObjectMembers.TryGetValue(this.GetPart(this.scope), Name, out Value))
			{
				Variable = CreateVariable(Name, Value);
				return true;
			}
			else
				return false;
		}

		private static Variable CreateVariable(string Name, object Value)
		{
			if (Value is CaseInsensitiveString Text && !(Text.Value is null))
				return new Variable(Name, new StringValue(Text.Value, true));
			else
				return new Variable(Name, Value);
		}
	}
}
