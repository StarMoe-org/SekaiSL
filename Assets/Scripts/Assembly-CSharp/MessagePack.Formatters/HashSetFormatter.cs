using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class HashSetFormatter<T> : CollectionFormatterBase<T, global::System.Collections.Generic.HashSet<T>, global::System.Collections.Generic.HashSet<T>.Enumerator, global::System.Collections.Generic.HashSet<T>>
	{
		protected override int? GetCount(global::System.Collections.Generic.HashSet<T> sequence)
		{
			int count = sequence.Count;
			int? num = null;
			return count;
		}

		protected override void Add(global::System.Collections.Generic.HashSet<T> collection, int index, T value)
		{
			bool flag = collection.Add(value);
		}

		protected override global::System.Collections.Generic.HashSet<T> Complete(global::System.Collections.Generic.HashSet<T> intermediateCollection)
		{
			return intermediateCollection;
		}

		protected override global::System.Collections.Generic.HashSet<T> Create(int count)
		{
			return new global::System.Collections.Generic.HashSet<T>();
		}

		protected override global::System.Collections.Generic.HashSet<T>.Enumerator GetSourceEnumerator(global::System.Collections.Generic.HashSet<T> source)
		{
			if (source == null)
			{
				throw new global::System.NullReferenceException();
			}
			return source.GetEnumerator();
		}
	}
}
