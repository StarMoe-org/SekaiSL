using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal static class ObservableImplExtensions
	{
		public static global::System.IDisposable Subscribe<T>(this global::System.IObservable<T> self, global::System.Action<T> onNext, global::System.Action<global::System.Exception> onError = null, global::System.Action onCompleted = null)
		{
			return self.Subscribe(new Observer<T>(onNext, onError, onCompleted));
		}

		public static global::System.IObservable<T> Skip<T>(this global::System.IObservable<T> self, int count)
		{
			return new AnonymousObservable<T>((global::System.IObserver<T> observer) =>
			{
				int currentCount = 0;
				CompositeDisposable compositeDisposable = new CompositeDisposable();
				global::System.IObservable<T> self2 = self;
				global::System.Action<T> onNext = (T x) =>
				{
					int num = currentCount;
					if (num >= count)
					{
						observer.OnNext(x);
						num = currentCount;
					}
					currentCount = num + 1;
				};
				global::System.IObserver<T> observer2 = observer;
				if (observer2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Action<global::System.Exception> onError = observer2.OnError;
				global::System.IObserver<T> observer3 = observer;
				if (observer3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				compositeDisposable.Add(self2.Subscribe(onNext, onError, observer3.OnCompleted));
				return compositeDisposable;
			});
		}

		public static global::System.IObservable<(T oldValue, T newValue)> PairWithPrevious<T>(this global::System.IObservable<T> self, T initialValue)
		{
			return new AnonymousObservable<(T, T)>((global::System.IObserver<(T oldValue, T newValue)> observer) =>
			{
				T val = initialValue;
				T oldValue = val;
				CompositeDisposable compositeDisposable = new CompositeDisposable();
				global::System.IObservable<T> self2 = self;
				global::System.Action<T> onNext = (T x) =>
				{
					global::System.IObserver<(T, T)> observer4 = observer;
					T item = oldValue;
					(T, T) tuple = default;
					observer4.OnNext((item, x));
					oldValue = x;
				};
				global::System.IObserver<(T, T)> observer2 = observer;
				if (observer2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Action<global::System.Exception> onError = observer2.OnError;
				global::System.IObserver<(T, T)> observer3 = observer;
				if (observer3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				compositeDisposable.Add(self2.Subscribe(onNext, onError, observer3.OnCompleted));
				return compositeDisposable;
			});
		}
	}
}
