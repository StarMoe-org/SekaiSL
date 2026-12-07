using System;
using System.Collections.Generic;

namespace CP
{
	[global::System.SerializableAttribute]
	public class KeyAndValue<TKey, TValue>
	{
		public TKey Key;

		public TValue Value;

		public KeyAndValue(TKey key, TValue value)
		{
			Key = key;
			Value = value;
		}

		public KeyAndValue(global::System.Collections.Generic.KeyValuePair<TKey, TValue> pair)
		{
			Key = pair.Key;
			Value = pair.Value;
		}
	}
}
