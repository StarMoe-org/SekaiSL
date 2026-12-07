#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExBeatSync
	{
		public struct Info
		{
			public global::System.IntPtr playerHn;

			public uint playbackId;

			public uint barCount;

			public uint beatCount;

			public float beatProgress;

			public float bpm;

			public int offset;

			public uint numBeats;

			public global::System.IntPtr labelPtr;

			public string label
			{
				get
				{
					uint id = playbackId;
					CriAtomExPlayback criAtomExPlayback = default;
					if (new CriAtomExPlayback(id).GetStatus() == CriAtomExPlayback.Status.Removed)
					{
						return null;
					}
					return global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(labelPtr);
				}
			}
		}

		[global::System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute(global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public delegate void CbFunc(ref Info info);

		public static event CbFunc OnCallback
		{
			add
			{
				CriAtom.RegisterBeatSyncCallbackChain(value);
			}
			remove
			{
				CriAtom.UnregisterBeatSyncCallbackChain(value);
			}
		}

		[global::System.ObsoleteAttribute("SetCallback is deprecated. Use OnBeatSyncCallback event", false)]
		public static void SetCallback(CbFunc func)
		{
			CriAtom.SetBeatSyncCallback(func);
		}
	}
}

#endif
