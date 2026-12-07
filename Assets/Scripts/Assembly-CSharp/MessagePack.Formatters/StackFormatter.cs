using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class StackFormatter<T> : CollectionFormatterBase<T, T[], global::System.Collections.Generic.Stack<T>.Enumerator, global::System.Collections.Generic.Stack<T>>
	{
		protected override int? GetCount(global::System.Collections.Generic.Stack<T> sequence)
		{
			int count = sequence.Count;
			int? num = null;
			return count;
		}

		protected override void Add(T[] collection, int index, T value)
		{
			int num = collection.Length;
			if ((uint)(num + ~index) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			collection[num + ~index] = value;
			int num2 = collection.Length;
			if ((uint)(num2 + ~index) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
		}

		protected override T[] Create(int count)
		{
			return new T[count];
		}

		protected override global::System.Collections.Generic.Stack<T>.Enumerator GetSourceEnumerator(global::System.Collections.Generic.Stack<T> source)
		{
			if (source == null)
			{
				throw new global::System.NullReferenceException();
			}
			return source.GetEnumerator();
		}

		protected override global::System.Collections.Generic.Stack<T> Complete(T[] intermediateCollection)
		{
			return new global::System.Collections.Generic.Stack<T>(intermediateCollection);
		}
	}
}
