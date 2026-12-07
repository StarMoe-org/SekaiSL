using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal class AnonymousObservable<T> : global::System.IObservable<T>
	{
		private readonly global::System.Func<global::System.IObserver<T>, global::System.IDisposable> _subscribe;

		public AnonymousObservable(global::System.Func<global::System.IObserver<T>, global::System.IDisposable> subscribe)
		{
			_subscribe = subscribe;
		}

		public global::System.IDisposable Subscribe(global::System.IObserver<T> observer)
		{
			global::System.Func<global::System.IObserver<T>, global::System.IDisposable> subscribe = _subscribe;
			if (subscribe == null)
			{
				throw new global::System.NullReferenceException();
			}
			return subscribe(observer);
		}
	}
}
