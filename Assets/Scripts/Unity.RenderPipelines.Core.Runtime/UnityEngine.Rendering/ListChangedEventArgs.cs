using System;

namespace UnityEngine.Rendering
{
	public sealed class ListChangedEventArgs<T> : global::System.EventArgs
	{
		public readonly int index;

		public readonly T item;

		public ListChangedEventArgs(int index, T item)
		{
			this.item = item;
			this.index = index;
		}
	}
}
