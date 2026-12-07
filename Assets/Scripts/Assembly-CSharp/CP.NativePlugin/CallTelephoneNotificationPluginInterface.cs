using System;

namespace CP.NativePlugin
{
	public static class CallTelephoneNotificationPluginInterface
	{
		public delegate void ReceiveNoificationDelegate(global::System.IntPtr nativeCaseType);

		public static global::System.Action<global::CP.NativePlugin.CallTelephoneUseCaseType> OnReceive;

		public static global::System.IntPtr Alloc(ref global::System.IntPtr manageHandle)
		{
			return (nint)0;
		}

		public static void SetReceiver(ref global::System.IntPtr nativeInstance)
		{
		}

		public static void ClearReceiver(ref global::System.IntPtr nativeInstance)
		{
		}

		public static void Free(ref global::System.IntPtr nativeInstance)
		{
		}
	}
}
