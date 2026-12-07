using System;
using System.Collections;
using System.Collections.Generic;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public interface IObservableDictionary<TKey, TValue> : IObservableDictionary<TKey, TValue, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IDictionary<TKey, TValue>, global::System.Collections.Generic.ICollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.IEnumerable
	{
	}
	public interface IObservableDictionary<TKey, TValue, TEmpty> : global::System.Collections.Generic.IDictionary<TKey, TValue>, global::System.Collections.Generic.ICollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.IEnumerable
	{
		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryAddEvent<TKey, TValue>> ObservableAdd { get; }

		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryRemoveEvent<TKey, TValue>> ObservableRemove { get; }

		global::System.IObservable<TEmpty> ObservableClear { get; }

		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryReplaceEvent<TKey, TValue>> ObservableReplace { get; }
	}
}
