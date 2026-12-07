using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal sealed class AnonymousDisposable : global::System.IDisposable
	{
		private readonly global::System.Action _dispose;

		public AnonymousDisposable(global::System.Action dispose)
		{
			_dispose = dispose;
		}

		public void Dispose()
		{
			_dispose?.Invoke();
		}
	}
}
