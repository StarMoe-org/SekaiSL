#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare.CriMana
{
	public struct EventPoint
	{
		public global::System.IntPtr cueName;

		public uint cueNameSize;

		public ulong time;

		public ulong tunit;

		public int type;

		public global::System.IntPtr paramString;

		public uint paramStringSize;

		public uint cntCallback;
	}
}

#endif
