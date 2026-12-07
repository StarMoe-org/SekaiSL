using System;
using System.Collections;
using System.Collections.Generic;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public interface IReadOnlyObservableList<TItem> : IReadOnlyObservableList<TItem, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IReadOnlyList<TItem>, global::System.Collections.Generic.IEnumerable<TItem>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IReadOnlyCollection<TItem>
	{
	}
	public interface IReadOnlyObservableList<TItem, TEmpty> : global::System.Collections.Generic.IReadOnlyList<TItem>, global::System.Collections.Generic.IEnumerable<TItem>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IReadOnlyCollection<TItem>
	{
		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListAddEvent<TItem>> ObservableAdd { get; }

		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListRemoveEvent<TItem>> ObservableRemove { get; }

		global::System.IObservable<TEmpty> ObservableClear { get; }

		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListReplaceEvent<TItem>> ObservableReplace { get; }
	}
}
