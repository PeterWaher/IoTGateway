using System;
using Waher.Script.Model;
using Waher.Script.Persistence.SQL.Sources;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Two joined parts. For every object in the first part, matching objects are searched for in the second.
	/// </summary>
	internal class JoinPair : JoinPart
	{
		private readonly ScriptNode on;
		private JoinPart first;
		private JoinPart second;
		private bool flipped;
		private bool keepFirst;
		private bool keepSecond;
		private JoinCondition[] conditions = Array.Empty<JoinCondition>();

		/// <summary>
		/// Two joined parts. For every object in the first part, matching objects are searched for in the second.
		/// </summary>
		/// <param name="First">Part that is enumerated.</param>
		/// <param name="Second">Part that is searched.</param>
		/// <param name="Flipped">If the first part is written to the right of the second.</param>
		/// <param name="KeepFirst">If objects in the first part are kept, if there are no matching objects in the second.</param>
		/// <param name="KeepSecond">If objects in the second part are kept, if there are no matching objects in the first.</param>
		/// <param name="On">Conditions for joining objects. Can be null.</param>
		public JoinPair(JoinPart First, JoinPart Second, bool Flipped, bool KeepFirst, bool KeepSecond, ScriptNode On)
			: base(First.Mask | Second.Mask)
		{
			this.first = First;
			this.second = Second;
			this.flipped = Flipped;
			this.keepFirst = KeepFirst;
			this.keepSecond = KeepSecond;
			this.on = On;
		}

		/// <summary>
		/// Part that is enumerated.
		/// </summary>
		public JoinPart First => this.first;

		/// <summary>
		/// Part that is searched.
		/// </summary>
		public JoinPart Second => this.second;

		/// <summary>
		/// If objects in the first part are kept, if there are no matching objects in the second.
		/// </summary>
		public bool KeepFirst => this.keepFirst;

		/// <summary>
		/// If objects in the second part are kept, if there are no matching objects in the first.
		/// </summary>
		public bool KeepSecond => this.keepSecond;

		/// <summary>
		/// Conditions for joining objects, as written. Can be null.
		/// </summary>
		public ScriptNode On => this.on;

		/// <summary>
		/// Conditions for joining objects.
		/// </summary>
		public JoinCondition[] Conditions
		{
			get => this.conditions;
			set => this.conditions = value;
		}

		/// <summary>
		/// Sources that lack an object in some rows of the part.
		/// </summary>
		/// <param name="Part">Part</param>
		/// <returns>Sources, one bit per source.</returns>
		public static long GetOptional(JoinPart Part)
		{
			if (!(Part is JoinPair Pair))
				return 0;

			long Result = GetOptional(Pair.first) | GetOptional(Pair.second);

			if (Pair.keepFirst)
				Result |= Pair.second.Mask;

			if (Pair.keepSecond)
				Result |= Pair.first.Mask;

			return Result;
		}

		/// <summary>
		/// Changes what objects are kept. If only objects in the second part are, the parts change place.
		/// </summary>
		/// <param name="KeepFirst">If objects in the first part are kept, if there are no matching objects in the second.</param>
		/// <param name="KeepSecond">If objects in the second part are kept, if there are no matching objects in the first.</param>
		public void SetKept(bool KeepFirst, bool KeepSecond)
		{
			if (KeepSecond && !KeepFirst)
			{
				JoinPart Temp = this.first;

				this.first = this.second;
				this.second = Temp;
				this.flipped = !this.flipped;
				this.keepFirst = true;
				this.keepSecond = false;
			}
			else
			{
				this.keepFirst = KeepFirst;
				this.keepSecond = KeepSecond;
			}
		}

		/// <inheritdoc/>
		public override object CreateObject(JoinRow Row)
		{
			JoinPart Left = this.flipped ? this.second : this.first;
			JoinPart Right = this.flipped ? this.first : this.second;
			JoinLeaf LeftLeaf = Left as JoinLeaf;
			JoinLeaf RightLeaf = Right as JoinLeaf;

			return new JoinedObject(
				Left.CreateObject(Row), LeftLeaf, !(LeftLeaf is null) && !Row.IsPresent(LeftLeaf),
				Right.CreateObject(Row), RightLeaf, !(RightLeaf is null) && !Row.IsPresent(RightLeaf));
		}
	}
}
