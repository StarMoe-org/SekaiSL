using System;

namespace uPalette.Runtime.Foundation.TinyRx.ObservableProperty
{
	public interface IReadOnlyObservableProperty<T> : global::System.IObservable<T>, global::System.IDisposable
	{
		T Value { get; }
	}
}
