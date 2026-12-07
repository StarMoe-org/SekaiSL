using System.Collections.Generic;
using System.Linq;

namespace MessagePack.Formatters
{
	public sealed class InterfaceLookupFormatter<TKey, TElement> : CollectionFormatterBase<global::System.Linq.IGrouping<TKey, TElement>, global::System.Collections.Generic.Dictionary<TKey, global::System.Linq.IGrouping<TKey, TElement>>, global::System.Linq.ILookup<TKey, TElement>>
	{
		protected override void Add(global::System.Collections.Generic.Dictionary<TKey, global::System.Linq.IGrouping<TKey, TElement>> collection, int index, global::System.Linq.IGrouping<TKey, TElement> value)
		{
			collection.Add(value.Key, value);
		}

		protected override global::System.Linq.ILookup<TKey, TElement> Complete(global::System.Collections.Generic.Dictionary<TKey, global::System.Linq.IGrouping<TKey, TElement>> intermediateCollection)
		{
			return new Lookup<TKey, TElement>(intermediateCollection);
		}

		protected override global::System.Collections.Generic.Dictionary<TKey, global::System.Linq.IGrouping<TKey, TElement>> Create(int count)
		{
			return new global::System.Collections.Generic.Dictionary<TKey, global::System.Linq.IGrouping<TKey, TElement>>(count);
		}
	}
}
