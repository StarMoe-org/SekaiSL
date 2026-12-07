using System;
using System.Runtime.ExceptionServices;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal class Observer<T> : global::System.IObserver<T>
	{
		private readonly global::System.Action _onCompleted;

		private readonly global::System.Action<global::System.Exception> _onError;

		private readonly global::System.Action<T> _onNext;

		public Observer(global::System.Action<T> onNext, global::System.Action<global::System.Exception> onError = null, global::System.Action onCompleted = null)
		{
			_onNext = onNext;
			_onError = onError;
			_onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			//IL_0035: Expected VT, but got Obj
			_onNext?.Invoke(value);
		}

		public void OnError(global::System.Exception error)
		{
			global::System.Action<global::System.Exception> onError = _onError;
			if (onError != null)
			{
				onError(error);
			}
			else
			{
				global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
			}
		}

		public void OnCompleted()
		{
			_onCompleted?.Invoke();
		}
	}
}
