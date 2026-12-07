using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class GenericCollectionFormatter<TElement, TCollection> : CollectionFormatterBase<TElement, TCollection> where TCollection : global::System.Collections.Generic.ICollection<TElement>, new()
	{
		protected override TCollection Create(int count)
		{
			return new TCollection();
		}

		protected override void Add(TCollection collection, int index, TElement value)
		{
			collection.Add(value);
		}
	}
}
