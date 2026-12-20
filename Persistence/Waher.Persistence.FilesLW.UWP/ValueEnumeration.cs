using System.Collections;
using System.Collections.Generic;

namespace Waher.Persistence.Files
{
	internal class ValueEnumeration : IEnumerator<object>
	{
		private IEnumerator<KeyValuePair<string, object>> e;

		public ValueEnumeration(IEnumerator<KeyValuePair<string, object>> Enumerator)
		{
			this.e = Enumerator;
		}

		public object Current
		{
			get
			{
				return this.e.Current.Value;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				return this.e.Current.Value;
			}
		}

		public void Dispose()
		{
			this.e?.Dispose();
			this.e = null;
		}

		public bool MoveNext()
		{
			return this.e.MoveNext();
		}

		public void Reset()
		{
			this.e.Reset();
		}
	}
}
