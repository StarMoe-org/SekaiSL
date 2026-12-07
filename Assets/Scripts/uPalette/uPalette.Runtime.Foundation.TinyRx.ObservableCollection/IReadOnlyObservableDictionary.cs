using System;
using System.Collections;
using System.Collections.Generic;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public interface IReadOnlyObservableDictionary<TKey, TValue> : IReadOnlyObservableDictionary<TKey, TValue, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IReadOnlyCollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>
	{
	}
	public interface IReadOnlyObservableDictionary<TKey, TValue, TEmpty> : global::System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IReadOnlyCollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>
	{
		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryAddEvent<TKey, TValue>> ObservableAdd { get; }

		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryRemoveEvent<TKey, TValue>> ObservableRemove { get; }

		global::System.IObservable<TEmpty> ObservableClear { get; }

		global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryReplaceEvent<TKey, TValue>> ObservableReplace { get; }
	}
}
