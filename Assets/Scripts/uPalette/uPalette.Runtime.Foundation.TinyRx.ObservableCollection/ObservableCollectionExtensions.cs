using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public static class ObservableCollectionExtensions
	{
		public static IReadOnlyObservableList<TValue> ToReadOnly<TValue>(this IObservableList<TValue> self)
		{
			IReadOnlyObservableList<TValue> readOnlyObservableList;
			if (self != null)
			{
				readOnlyObservableList = self as IReadOnlyObservableList<TValue>;
				if (readOnlyObservableList == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				readOnlyObservableList = null;
			}
			return readOnlyObservableList;
		}
	}
}
