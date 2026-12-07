using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	public class ReadOnlyObservableProperty<T> : global::System.IObservable<T>
	{
		private readonly IObservableProperty<T> _source;

		private bool _didDispose;

		public T Value => _source.Value;

		public ReadOnlyObservableProperty(IObservableProperty<T> source)
		{
			_source = source;
		}

		public global::System.IDisposable Subscribe(global::System.IObserver<T> observer)
		{
			if (!_didDispose)
			{
				return _source.Subscribe(observer);
			}
			throw new global::System.ObjectDisposedException("ReadOnlyObservableProperty");
		}

		public void Dispose()
		{
			if (!_didDispose)
			{
				_source.Dispose();
				_didDispose = true;
				return;
			}
			throw new global::System.ObjectDisposedException("ReadOnlyObservableProperty");
		}
	}
}
