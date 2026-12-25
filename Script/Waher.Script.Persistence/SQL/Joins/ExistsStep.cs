using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Last step in a search that only determines if there is a row. The search is stopped when the first one is found.
	/// </summary>
	internal class ExistsStep : JoinStep
	{
		private bool found = false;

		/// <summary>
		/// If a row has been found.
		/// </summary>
		public bool Found
		{
			get => this.found;
			set => this.found = value;
		}

		/// <inheritdoc/>
		public override Task<bool> Execute()
		{
			this.found = true;
			return Task.FromResult(false);
		}
	}
}
