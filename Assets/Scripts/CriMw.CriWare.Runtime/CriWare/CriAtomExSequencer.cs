#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExSequencer
	{
		public struct CriAtomExSequenceEventInfo
		{
			public ulong position;

			public global::System.IntPtr playerHn;

			public readonly string tag;

			public uint playbackId;

			private int type;

			public uint id;

			private uint reserved;
		}

		[global::System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute(global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public delegate void EventCbFunc(string eventParamsString);

		[global::System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute(global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public delegate void EventCallback(ref CriAtomExSequenceEventInfo criAtomExSequenceInfo);

		public static event EventCallback OnCallback
		{
			add
			{
				CriAtom.RegisterEventCallbackChain(value);
			}
			remove
			{
				CriAtom.UnregisterEventCallbackChain(value);
			}
		}

		[global::System.ObsoleteAttribute("SetEventCallback is deprecated. Use CriAtomExSequencer.OnCallback event", false)]
		public static void SetEventCallback(EventCbFunc func, string separator = "\t")
		{
			CriAtom.SetEventCallback(func, separator);
		}
	}
}

#endif
