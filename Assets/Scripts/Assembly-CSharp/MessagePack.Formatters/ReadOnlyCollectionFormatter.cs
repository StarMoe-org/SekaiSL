using System;
using System.Collections.ObjectModel;

namespace MessagePack.Formatters
{
	public sealed class ReadOnlyCollectionFormatter<T> : CollectionFormatterBase<T, T[], global::System.Collections.ObjectModel.ReadOnlyCollection<T>>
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

		protected override global::System.Collections.ObjectModel.ReadOnlyCollection<T> Complete(T[] intermediateCollection)
		{
			return new global::System.Collections.ObjectModel.ReadOnlyCollection<T>(intermediateCollection);
		}

		protected override T[] Create(int count)
		{
			return new T[count];
		}
	}
}
