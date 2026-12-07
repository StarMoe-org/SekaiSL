using System;
using System.Collections.Generic;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal class Subject<T> : global::System.IObserver<T>, global::System.IObservable<T>
	{
		private readonly global::System.Collections.Generic.HashSet<global::System.IObserver<T>> _observers = new global::System.Collections.Generic.HashSet<global::System.IObserver<T>>();

		public bool DidDispose { get; private set; }

		public bool DidTerminate { get; private set; }

		public global::System.Exception Error { get; private set; }

		public global::System.IDisposable Subscribe(global::System.IObserver<T> observer)
		{
			if (DidTerminate)
			{
				global::System.Exception error = Error;
				global::System.IObserver<T> observer2 = observer;
				if (error != null)
				{
					observer2.OnError(Error);
				}
				else
				{
					observer2.OnCompleted();
				}
			}
			bool flag = _observers.Add(observer);
			return new Disposable(() =>
			{
				Subject<T> subject = this;
				if (subject == null)
				{
					throw new global::System.NullReferenceException();
				}
				subject.OnObserverDispose(observer);
			});
		}

		public void OnNext(T value)
		{
			global::System.Collections.Generic.HashSet<global::System.IObserver<T>>.Enumerator enumerator = default;
			foreach (global::System.IObserver<T> observer in _observers)
			{
				observer.OnNext(value);
			}
		}

		public void OnError(global::System.Exception error)
		{
			global::System.Collections.Generic.HashSet<global::System.IObserver<T>>.Enumerator enumerator = default;
			foreach (global::System.IObserver<T> observer in _observers)
			{
				observer.OnError(error);
			}
			DidTerminate = true;
			Error = error;
		}

		public void OnCompleted()
		{
			global::System.Collections.Generic.HashSet<global::System.IObserver<T>>.Enumerator enumerator = default;
			foreach (global::System.IObserver<T> observer in _observers)
			{
				observer.OnCompleted();
			}
			DidTerminate = true;
		}

		public void Dispose()
		{
			_observers.Clear();
			DidDispose = true;
		}

		private void OnObserverDispose(global::System.IObserver<T> value)
		{
			bool flag = _observers.Remove(value);
		}
	}
}
