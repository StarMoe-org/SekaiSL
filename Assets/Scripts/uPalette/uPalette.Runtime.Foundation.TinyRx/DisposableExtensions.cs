using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	public static class DisposableExtensions
	{
		internal static void DisposeWith(this global::System.IDisposable self, CompositeDisposable compositeDisposable)
		{
			compositeDisposable.Add(self);
		}
	}
}
