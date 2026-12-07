using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class SortedListFormatter<TKey, TValue> : DictionaryFormatterBase<TKey, TValue, global::System.Collections.Generic.SortedList<TKey, TValue>, global::System.Collections.Generic.SortedList<TKey, TValue>>
	{
		protected override void Add(global::System.Collections.Generic.SortedList<TKey, TValue> collection, int index, TKey key, TValue value)
		{
			collection.Add(key, value);
		}

		protected override global::System.Collections.Generic.SortedList<TKey, TValue> Complete(global::System.Collections.Generic.SortedList<TKey, TValue> intermediateCollection)
		{
			return intermediateCollection;
		}

		protected override global::System.Collections.Generic.SortedList<TKey, TValue> Create(int count)
		{
			return new global::System.Collections.Generic.SortedList<TKey, TValue>(count);
		}
	}
}
