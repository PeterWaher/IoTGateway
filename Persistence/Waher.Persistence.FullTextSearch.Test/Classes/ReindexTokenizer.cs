using Waher.Persistence.FullTextSearch.Tokenizers;
using Waher.Runtime.Inventory;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	/// <summary>
	/// Tokenizes objects of class <see cref="ReindexTestClass"/>
	/// </summary>
	public class ReindexTokenizer : ITokenizer
	{
		/// <summary>
		/// Tokenizes objects of class <see cref="ReindexTestClass"/>
		/// </summary>
		public ReindexTokenizer()
		{
		}

		/// <summary>
		/// Optional method that is called before an object is tokenized.
		/// </summary>
		public static Func<ReindexTestClass, Task>? BeforeTokenize { get; set; }

		/// <summary>
		/// If the interface understands objects such as <paramref name="Object"/>.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <returns>How well objects of this type are supported.</returns>
		public Grade Supports(Type Object)
		{
			if (typeof(ReindexTestClass).IsAssignableFrom(Object))
				return Grade.Ok;
			else
				return Grade.NotAtAll;
		}

		/// <summary>
		/// Tokenizes an object.
		/// </summary>
		/// <param name="Value">Object to tokenize.</param>
		/// <param name="Process">Current tokenization process.</param>
		public async Task Tokenize(object Value, TokenizationProcess Process)
		{
			if (Value is ReindexTestClass Obj)
			{
				if (BeforeTokenize is not null)
					await BeforeTokenize(Obj);

				for (int i = 0; i < Obj.Repetitions; i++)
					StringTokenizer.Tokenize(Obj.Text, Process);
			}
		}
	}
}
