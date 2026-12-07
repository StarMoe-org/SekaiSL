using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class InterfaceCollectionFormatter<T> : CollectionFormatterBase<T, T[], global::System.Collections.Generic.ICollection<T>>
	{
		protected override void Add(T[] collection, int index, T value)
		{
			if ((uint)index >= (uint)collection.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			collection[index] = value;
			if ((uint)index >= (uint)collection.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
		}

		protected override T[] Create(int count)
		{
			return new T[count];
		}

		protected override global::System.Collections.Generic.ICollection<T> Complete(T[] intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
