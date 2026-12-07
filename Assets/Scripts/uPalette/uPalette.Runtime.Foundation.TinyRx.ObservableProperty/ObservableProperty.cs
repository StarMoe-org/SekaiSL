using System;
using System.Collections.Generic;
using UnityEngine;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	[global::System.SerializableAttribute]
	public class ObservableProperty<T> : IObservableProperty<T>, global::System.IObservable<T>, global::System.IDisposable, IReadOnlyObservableProperty<T>
	{
		private readonly global::System.Collections.Generic.HashSet<global::System.IObserver<T>> _observers = new global::System.Collections.Generic.HashSet<global::System.IObserver<T>>();

		private bool _didDispose;

		[global::UnityEngine.SerializeField]
		private T _value;

		public T Value
		{
			get
			{
				return _value;
			}
			set
			{
				SetValue(value);
			}
		}

		public ObservableProperty()
		{
		}

		public ObservableProperty(T initialValueOrReference)
		{
			_value = initialValueOrReference;
		}

		public void Dispose()
		{
			foreach (global::System.IObserver<T> observer in _observers)
			{
				observer.OnCompleted();
			}
			_observers.Clear();
			_didDispose = true;
		}

		public global::System.IDisposable Subscribe(global::System.IObserver<T> observer)
		{
			bool didDispose = _didDispose;
			global::System.IObserver<T> observer2 = observer;
			global::System.Action disposed;
			if (didDispose)
			{
				observer2.OnCompleted();
				disposed = null;
			}
			else
			{
				observer2.OnNext(_value);
				bool flag = _observers.Add(observer);
				disposed = () =>
				{
					OnObserverDispose(observer);
				};
			}
			return new global::uPalette.Runtime.Foundation.TinyRx.Disposable(disposed);
		}

		public void SetValueAndNotify(T value)
		{
			_value = value;
			Notify(value);
		}

		public void SetValueAndNotNotify(T value)
		{
			_value = value;
		}

		private void OnObserverDispose(global::System.IObserver<T> value)
		{
			if (_observers.Remove(value))
			{
				value.OnCompleted();
			}
		}

		private void Notify(T value)
		{
			foreach (global::System.IObserver<T> observer in _observers)
			{
				observer.OnNext(value);
			}
		}

		internal void SetValue(T value, bool forceNotify = false)
		{
			if (!forceNotify)
			{
				if (!EqualsInternal(_value, value))
				{
					_value = value;
					Notify(value);
				}
			}
			else
			{
				_value = value;
				Notify(value);
			}
		}

		protected virtual bool EqualsInternal(T a, T b)
		{
			return global::System.Collections.Generic.EqualityComparer<T>.Default.Equals(a, b);
		}
	}
}
