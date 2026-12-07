using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	internal class Disposable : global::System.IDisposable
	{
		private bool _didDispose;

		private readonly global::System.Action _disposed;

		public Disposable(global::System.Action disposed)
		{
			_disposed = disposed;
		}

		public void Dispose()
		{
			if (!_didDispose)
			{
				_disposed?.Invoke();
				_didDispose = true;
			}
		}
	}
}
