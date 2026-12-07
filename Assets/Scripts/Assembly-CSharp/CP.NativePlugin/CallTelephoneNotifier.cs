using System;
using System.Runtime.InteropServices;

namespace CP.NativePlugin
{
	public class CallTelephoneNotifier : global::System.IDisposable
	{
		private static CallTelephoneNotifier instance;

		private global::System.IntPtr manageHandle;

		private global::System.IntPtr nativeInstance;

		public static CallTelephoneNotifier Instance
		{
			get
			{
				CallTelephoneNotifier callTelephoneNotifier = instance;
				if (callTelephoneNotifier == null)
				{
					instance = new CallTelephoneNotifier();
					callTelephoneNotifier = instance;
				}
				return callTelephoneNotifier;
			}
		}

		public global::System.Action<global::CP.NativePlugin.CallTelephoneUseCaseType> OnReceiver
		{
			get
			{
				return CallTelephoneNotificationPluginInterface.OnReceive;
			}
			set
			{
				CallTelephoneNotificationPluginInterface.OnReceive = value;
			}
		}

		private CallTelephoneNotifier()
		{
			manageHandle = (global::System.IntPtr)global::System.Runtime.InteropServices.GCHandle.Alloc(this);
			nativeInstance = (nint)0;
		}

		public void Dispose()
		{
			global::System.IntPtr value = manageHandle;
			nativeInstance = (nint)0;
			global::System.Runtime.InteropServices.GCHandle.FromIntPtr(value).Free();
			manageHandle = (nint)0;
			global::System.GC.SuppressFinalize(this);
			instance = null;
		}
	}
}
