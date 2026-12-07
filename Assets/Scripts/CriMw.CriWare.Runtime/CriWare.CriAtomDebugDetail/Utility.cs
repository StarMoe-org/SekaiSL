#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare.CriAtomDebugDetail
{
	public class Utility
	{
		public static string PtrToStringAutoOrNull(global::System.IntPtr stringPtr)
		{
			if (stringPtr == (nint)0)
			{
				return null;
			}
			return global::System.Runtime.InteropServices.Marshal.PtrToStringAuto(stringPtr);
		}
	}
}

#endif
