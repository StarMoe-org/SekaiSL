using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	public interface IObservableProperty<T> : global::System.IObservable<T>, global::System.IDisposable
	{
		T Value { get; set; }

		void SetValueAndNotify(T value);

		void SetValueAndNotNotify(T value);
	}
}
