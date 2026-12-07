using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class LinkedListFormatter<T> : CollectionFormatterBase<T, global::System.Collections.Generic.LinkedList<T>, global::System.Collections.Generic.LinkedList<T>.Enumerator, global::System.Collections.Generic.LinkedList<T>>
	{
		protected override void Add(global::System.Collections.Generic.LinkedList<T> collection, int index, T value)
		{
			global::System.Collections.Generic.LinkedListNode<T> linkedListNode = collection.AddLast(value);
		}

		protected override global::System.Collections.Generic.LinkedList<T> Complete(global::System.Collections.Generic.LinkedList<T> intermediateCollection)
		{
			return intermediateCollection;
		}

		protected override global::System.Collections.Generic.LinkedList<T> Create(int count)
		{
			return new global::System.Collections.Generic.LinkedList<T>();
		}

		protected override global::System.Collections.Generic.LinkedList<T>.Enumerator GetSourceEnumerator(global::System.Collections.Generic.LinkedList<T> source)
		{
			if (source == null)
			{
				throw new global::System.NullReferenceException();
			}
			return source.GetEnumerator();
		}
	}
}
