using System;
using System.Collections.Generic;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal sealed class CompositeDisposable : global::System.IDisposable
	{
		private readonly global::System.Collections.Generic.List<global::System.IDisposable> _disposables;

		public bool IsDisposed { get; private set; }

		public int Count => _disposables.Count;

		public CompositeDisposable()
		{
			_disposables = new global::System.Collections.Generic.List<global::System.IDisposable>();
		}

		public CompositeDisposable(int capacity)
		{
			if ((uint)capacity >> 31 << 31 == 0)
			{
				_disposables = new global::System.Collections.Generic.List<global::System.IDisposable>(capacity);
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("capacity");
		}

		public void Dispose()
		{
			foreach (global::System.IDisposable disposable in _disposables)
			{
				disposable.Dispose();
			}
			global::System.Collections.Generic.List<global::System.IDisposable> disposables = _disposables;
			int count = disposables.Count;
			disposables.Clear();
			IsDisposed = true;
		}

		public void Add(global::System.IDisposable item)
		{
			if (item != null)
			{
				if (IsDisposed)
				{
					item.Dispose();
				}
				else
				{
					_disposables.Add(item);
				}
				return;
			}
			throw new global::System.ArgumentNullException("item");
		}

		public bool Remove(global::System.IDisposable item)
		{
			if (item != null)
			{
				bool flag = IsDisposed;
				if (!flag)
				{
					item.Dispose();
					bool flag2 = _disposables.Remove(item);
				}
				return !flag;
			}
			throw new global::System.ArgumentNullException("item");
		}

		public void Clear()
		{
			foreach (global::System.IDisposable disposable in _disposables)
			{
				disposable.Dispose();
			}
			global::System.Collections.Generic.List<global::System.IDisposable> disposables = _disposables;
			int count = disposables.Count;
			disposables.Clear();
		}

		public bool Contains(global::System.IDisposable item)
		{
			if (item != null)
			{
				return _disposables.Contains(item);
			}
			throw new global::System.ArgumentNullException("item");
		}
	}
}
