using System.Threading;

namespace Sekai.Extensions
{
	public static class CancellationTokenSourceExtensions
	{
		public static void SafeCreate(ref global::System.Threading.CancellationTokenSource self)
		{
			self.SafeCancel();
			self?.Dispose();
			self = new global::System.Threading.CancellationTokenSource();
		}

		public static void SafeDispose(ref global::System.Threading.CancellationTokenSource self)
		{
			self.SafeCancel();
			self?.Dispose();
			self = null;
		}

		public static void SafeDisposeNotAssignNull(ref global::System.Threading.CancellationTokenSource self)
		{
			self.SafeCancel();
			self?.Dispose();
		}

		public static void SafeCancel(this global::System.Threading.CancellationTokenSource self)
		{
			if (self != null && !self.IsCancellationRequested)
			{
				self.Cancel();
			}
		}

		public static bool IsSafeToUse(this global::System.Threading.CancellationTokenSource self)
		{
			if (self != null)
			{
				return !self.IsCancellationRequested;
			}
			return false;
		}
	}
}
