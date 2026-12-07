using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class InterfaceDictionaryFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, global::System.Collections.Generic.Dictionary<TKey, TValue>, global::System.Collections.Generic.IDictionary<TKey, TValue>>
	{
		protected override void Add(global::System.Collections.Generic.Dictionary<TKey, TValue> collection, int index, TKey key, TValue value)
		{
			collection.Add(key, value);
		}

		protected override global::System.Collections.Generic.Dictionary<TKey, TValue> Create(int count)
		{
			return new global::System.Collections.Generic.Dictionary<TKey, TValue>(count);
		}

		protected override global::System.Collections.Generic.IDictionary<TKey, TValue> Complete(global::System.Collections.Generic.Dictionary<TKey, TValue> intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
