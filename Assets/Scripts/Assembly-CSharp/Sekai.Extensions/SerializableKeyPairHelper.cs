using System.Collections.Generic;

namespace Sekai.Extensions
{
	public static class SerializableKeyPairHelper
	{
		public static global::System.Collections.Generic.Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this global::System.Collections.Generic.IEnumerable<global::Sekai.Extensions.SerializableKeyPair<TKey, TValue>> pairs)
		{
			global::System.Collections.Generic.Dictionary<TKey, TValue> dictionary = new global::System.Collections.Generic.Dictionary<TKey, TValue>();
			foreach (SerializableKeyPair<TKey, TValue> pair in pairs)
			{
				if (!dictionary.ContainsKey(pair.Key))
				{
					dictionary.Add(pair.Key, pair.Value);
				}
			}
			return dictionary;
		}
	}
}
