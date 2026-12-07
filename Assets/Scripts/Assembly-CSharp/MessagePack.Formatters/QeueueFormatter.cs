using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class QeueueFormatter<T> : CollectionFormatterBase<T, global::System.Collections.Generic.Queue<T>, global::System.Collections.Generic.Queue<T>.Enumerator, global::System.Collections.Generic.Queue<T>>
	{
		protected override int? GetCount(global::System.Collections.Generic.Queue<T> sequence)
		{
			int count = sequence.Count;
			int? num = null;
			return count;
		}

		protected override void Add(global::System.Collections.Generic.Queue<T> collection, int index, T value)
		{
			collection.Enqueue(value);
		}

		protected override global::System.Collections.Generic.Queue<T> Create(int count)
		{
			return new global::System.Collections.Generic.Queue<T>(count);
		}

		protected override global::System.Collections.Generic.Queue<T>.Enumerator GetSourceEnumerator(global::System.Collections.Generic.Queue<T> source)
		{
			if (source == null)
			{
				throw new global::System.NullReferenceException();
			}
			return source.GetEnumerator();
		}

		protected override global::System.Collections.Generic.Queue<T> Complete(global::System.Collections.Generic.Queue<T> intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
