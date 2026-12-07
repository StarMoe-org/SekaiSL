using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	[global::System.SerializableAttribute]
	public sealed class ObservableDictionary<TKey, TValue> : IObservableDictionary<TKey, TValue>, IObservableDictionary<TKey, TValue, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IDictionary<TKey, TValue>, global::System.Collections.Generic.ICollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.Collections.IEnumerable, IReadOnlyObservableDictionary<TKey, TValue>, IReadOnlyObservableDictionary<TKey, TValue, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>, global::System.Collections.Generic.IReadOnlyCollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, global::System.IDisposable, global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::UnityEngine.SerializeField]
		private TKey[] _keys;

		[global::UnityEngine.SerializeField]
		private TValue[] _values;

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryAddEvent<TKey, TValue>> _subjectAdd = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryAddEvent<TKey, TValue>>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.Empty> _subjectClear = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.Empty>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryRemoveEvent<TKey, TValue>> _subjectRemove = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryRemoveEvent<TKey, TValue>>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryReplaceEvent<TKey, TValue>> _subjectReplace = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryReplaceEvent<TKey, TValue>>();

		private bool _didDispose;

		private global::System.Collections.Generic.Dictionary<TKey, TValue> _internalDictionary;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryAddEvent<TKey, TValue>> ObservableAdd => _subjectAdd;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryRemoveEvent<TKey, TValue>> ObservableRemove => _subjectRemove;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.Empty> ObservableClear => _subjectClear;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryReplaceEvent<TKey, TValue>> ObservableReplace => _subjectReplace;

		public bool IsReadOnly => false;

		public TValue this[TKey key]
		{
			get
			{
				return _internalDictionary[key];
			}
			set
			{
				TValue val = _internalDictionary[key];
				if (!object.Equals(val, value))
				{
					_internalDictionary[key] = value;
					global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryReplaceEvent<TKey, TValue>> subjectReplace = _subjectReplace;
					DictionaryReplaceEvent<TKey, TValue> dictionaryReplaceEvent = default;
					subjectReplace.OnNext(new DictionaryReplaceEvent<TKey, TValue>(key, val, value));
				}
			}
		}

		public global::System.Collections.Generic.ICollection<TKey> Keys => _internalDictionary.Keys;

		public global::System.Collections.Generic.ICollection<TValue> Values => _internalDictionary.Values;

		public int Count => _internalDictionary.Count;

		global::System.Collections.Generic.IEnumerable<TKey> global::System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>.Keys => Keys;

		global::System.Collections.Generic.IEnumerable<TValue> global::System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>.Values => Values;

		public ObservableDictionary()
			: this(new global::System.Collections.Generic.Dictionary<TKey, TValue>())
		{
		}

		public ObservableDictionary(global::System.Collections.Generic.Dictionary<TKey, TValue> source)
		{
			_internalDictionary = source;
		}

		public void Dispose()
		{
			DisposeSubject(_subjectAdd);
			DisposeSubject(_subjectRemove);
			DisposeSubject(_subjectClear);
			DisposeSubject(_subjectReplace);
			_didDispose = true;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return _internalDictionary.TryGetValue(key, out value);
		}

		public void Add(TKey key, TValue value)
		{
			_internalDictionary.Add(key, value);
			global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryAddEvent<TKey, TValue>> subjectAdd = _subjectAdd;
			DictionaryAddEvent<TKey, TValue> dictionaryAddEvent = default;
			subjectAdd.OnNext(new DictionaryAddEvent<TKey, TValue>(key, value));
		}

		public void Add(global::System.Collections.Generic.KeyValuePair<TKey, TValue> item)
		{
			Add(item.Key, item.Value);
		}

		public bool Remove(TKey key)
		{
			bool flag = _internalDictionary.TryGetValue(key, out var value);
			if (flag)
			{
				bool flag2 = _internalDictionary.Remove(key);
				global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.DictionaryRemoveEvent<TKey, TValue>> subjectRemove = _subjectRemove;
				DictionaryRemoveEvent<TKey, TValue> dictionaryRemoveEvent = default;
				subjectRemove.OnNext(new DictionaryRemoveEvent<TKey, TValue>(key, value));
			}
			return flag;
		}

		public bool Remove(global::System.Collections.Generic.KeyValuePair<TKey, TValue> item)
		{
			return Remove(item.Key);
		}

		public void Clear()
		{
			_internalDictionary.Clear();
			_subjectClear.OnNext(global::uPalette.Runtime.Foundation.TinyRx.Empty.Default);
		}

		public bool Contains(global::System.Collections.Generic.KeyValuePair<TKey, TValue> item)
		{
			return _internalDictionary.Contains(item);
		}

		public bool ContainsKey(TKey key)
		{
			return _internalDictionary.ContainsKey(key);
		}

		void global::System.Collections.Generic.ICollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>.CopyTo(global::System.Collections.Generic.KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			((global::System.Collections.Generic.ICollection<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>)_internalDictionary).CopyTo(array, arrayIndex);
		}

		public global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return _internalDictionary.GetEnumerator();
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void OnBeforeSerialize()
		{
			_keys = new TKey[_internalDictionary.Count];
			_values = new TValue[_internalDictionary.Count];
			global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator = _internalDictionary.GetEnumerator();
			long num = 0L;
			int num2 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<TKey, TValue> current = enumerator.Current;
					_keys[(nint)num] = current.Key;
					_values[(nint)num] = current.Value;
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void OnAfterDeserialize()
		{
			_internalDictionary = new global::System.Collections.Generic.Dictionary<TKey, TValue>(_keys.Length);
			TKey[] keys = _keys;
			long num = 4L;
			while (true)
			{
				int num2 = keys.Length;
				if (num + -4L >= num2)
				{
					return;
				}
				if ((uint)(num + -4L) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				TValue[] values = _values;
				if ((uint)(num + -4L) >= (uint)values.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<TKey, TValue> internalDictionary = _internalDictionary;
				if (internalDictionary == null)
				{
					break;
				}
				internalDictionary.Add(keys[(nint)(num + -4L)], values[(nint)(num + -4L)]);
				keys = _keys;
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		private static void DisposeSubject<TSubjectValue>(global::uPalette.Runtime.Foundation.TinyRx.Subject<TSubjectValue> subject)
		{
			if (!subject.DidDispose)
			{
				if (!subject.DidTerminate)
				{
					subject.OnCompleted();
				}
				subject.Dispose();
			}
		}
	}
}
