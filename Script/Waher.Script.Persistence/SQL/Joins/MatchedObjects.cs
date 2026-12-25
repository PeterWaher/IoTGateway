using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Remembers what objects in a source have matched objects in another.
	/// </summary>
	internal class MatchedObjects
	{
		private readonly Dictionary<object, bool> keys = new Dictionary<object, bool>();
		private readonly JoinLeaf source;

		/// <summary>
		/// Remembers what objects in a source have matched objects in another.
		/// </summary>
		/// <param name="Part">Part of the joined source whose objects are remembered.</param>
		public MatchedObjects(JoinPart Part)
		{
			this.source = Part as JoinLeaf;
		}

		/// <summary>
		/// Forgets all objects.
		/// </summary>
		public void Clear()
		{
			this.keys.Clear();
		}

		/// <summary>
		/// Remembers that the object in the row has matched.
		/// </summary>
		/// <param name="Row">Row</param>
		public async Task Add(JoinRow Row)
		{
			object Key = await this.GetKey(Row);

			if (!(Key is null))
				this.keys[Key] = true;
		}

		/// <summary>
		/// Checks if the object in the row has matched.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <returns>If the object has matched. Null, if there is no way to recognize the object.</returns>
		public async Task<bool?> Contains(JoinRow Row)
		{
			object Key = await this.GetKey(Row);

			return Key is null ? (bool?)null : this.keys.ContainsKey(Key);
		}

		private async Task<object> GetKey(JoinRow Row)
		{
			if (this.source is null)
				return null;
			else if (this.source.HasPositions)
				return Row.GetPosition(this.source);
			else if (!this.source.IsDatabase)
				return null;

			object Id = await Database.TryGetObjectId(Row.GetObject(this.source));

			return Id is Guid Guid && Guid == Guid.Empty ? null : Id;
		}
	}
}
