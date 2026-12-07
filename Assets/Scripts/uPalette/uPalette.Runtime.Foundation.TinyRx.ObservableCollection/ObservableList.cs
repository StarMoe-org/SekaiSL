using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	[global::System.SerializableAttribute]
	public sealed class ObservableList<T> : IObservableList<T>, IObservableList<T, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IList<T>, global::System.Collections.Generic.ICollection<T>, global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable, IReadOnlyObservableList<T>, IReadOnlyObservableList<T, global::uPalette.Runtime.Foundation.TinyRx.Empty>, global::System.Collections.Generic.IReadOnlyList<T>, global::System.Collections.Generic.IReadOnlyCollection<T>, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<T> _internalList = new global::System.Collections.Generic.List<T>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListAddEvent<T>> _subjectAdd = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListAddEvent<T>>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.Empty> _subjectClear = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.Empty>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListRemoveEvent<T>> _subjectRemove = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListRemoveEvent<T>>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListReplaceEvent<T>> _subjectReplace = new global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListReplaceEvent<T>>();

		private bool _didDispose;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListAddEvent<T>> ObservableAdd => _subjectAdd;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListRemoveEvent<T>> ObservableRemove => _subjectRemove;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.Empty> ObservableClear => _subjectClear;

		public global::System.IObservable<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListReplaceEvent<T>> ObservableReplace => _subjectReplace;

		public bool IsReadOnly => false;

		public T this[int index]
		{
			get
			{
				global::System.Collections.Generic.List<T> internalList = _internalList;
				if (internalList == null)
				{
					throw new global::System.NullReferenceException();
				}
				return internalList[index];
			}
			set
			{
				T val = default;
				val = _internalList[index];
				if (!object.Equals(val, value))
				{
					_internalList[index] = value;
					global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListReplaceEvent<T>> subjectReplace = _subjectReplace;
					if (subjectReplace != null)
					{
						T oldValue = val;
						val = value;
						ListReplaceEvent<T> listReplaceEvent = default;
						subjectReplace.OnNext(new ListReplaceEvent<T>(index, oldValue, val));
					}
				}
			}
		}

		public int Count
		{
			get
			{
				global::System.Collections.Generic.List<T> internalList = _internalList;
				if (internalList == null)
				{
					throw new global::System.NullReferenceException();
				}
				return internalList.Count;
			}
		}

		public ObservableList()
		{
		}

		public ObservableList(global::System.Collections.Generic.IEnumerable<T> items)
		{
			_internalList.AddRange(items);
		}

		public void Dispose()
		{
			DisposeSubject(_subjectAdd);
			DisposeSubject(_subjectRemove);
			DisposeSubject(_subjectClear);
			DisposeSubject(_subjectReplace);
			_didDispose = true;
		}

		public void Add(T item)
		{
			_internalList.Add(item);
			int count = _internalList.Count;
			global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListAddEvent<T>> subjectAdd = _subjectAdd;
			ListAddEvent<T> listAddEvent = default;
			subjectAdd.OnNext(new ListAddEvent<T>(count + -1, item));
		}

		public void Insert(int index, T item)
		{
			_internalList.Insert(index, item);
			global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListAddEvent<T>> subjectAdd = _subjectAdd;
			ListAddEvent<T> listAddEvent = default;
			subjectAdd.OnNext(new ListAddEvent<T>(index, item));
		}

		public bool Remove(T item)
		{
			int num = _internalList.IndexOf(item);
			if ((uint)num >> 31 << 31 == 0)
			{
				_internalList.RemoveAt(num);
				global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListRemoveEvent<T>> subjectRemove = _subjectRemove;
				T value = item;
				ListRemoveEvent<T> listRemoveEvent = default;
				subjectRemove.OnNext(new ListRemoveEvent<T>(num, value));
			}
			return (uint)num >> 31 == 0;
		}

		public void RemoveAt(int index)
		{
			T val = default;
			val = _internalList[index];
			_internalList.RemoveAt(index);
			global::uPalette.Runtime.Foundation.TinyRx.Subject<global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ListRemoveEvent<T>> subjectRemove = _subjectRemove;
			ListRemoveEvent<T> listRemoveEvent = default;
			subjectRemove.OnNext(new ListRemoveEvent<T>(index, val));
		}

		public void Clear()
		{
			_internalList.Clear();
			_subjectClear.OnNext(global::uPalette.Runtime.Foundation.TinyRx.Empty.Default);
		}

		public bool Contains(T item)
		{
			return _internalList.Contains(item);
		}

		public int IndexOf(T item)
		{
			global::System.Collections.Generic.List<T> internalList = _internalList;
			if (internalList == null)
			{
				throw new global::System.NullReferenceException();
			}
			return internalList.IndexOf(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_internalList.CopyTo(array, arrayIndex);
		}

		public global::System.Collections.Generic.IEnumerator<T> GetEnumerator()
		{
			return _internalList.GetEnumerator();
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return _internalList.GetEnumerator();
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
