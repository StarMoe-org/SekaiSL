#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriStructMemory<Type> : global::System.IDisposable
	{
		private global::System.Runtime.InteropServices.GCHandle gch;

		public byte[] bytes { get; private set; }

		public global::System.IntPtr ptr => gch.AddrOfPinnedObject();

		public CriStructMemory()
		{
			bytes = new byte[global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(Type))];
			gch = global::System.Runtime.InteropServices.GCHandle.Alloc(bytes, global::System.Runtime.InteropServices.GCHandleType.Pinned);
		}

		public CriStructMemory(int num)
		{
			bytes = new byte[global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(Type)) * num];
			gch = global::System.Runtime.InteropServices.GCHandle.Alloc(bytes, global::System.Runtime.InteropServices.GCHandleType.Pinned);
		}

		public void Dispose()
		{
			gch.Free();
		}
	}
}

#endif
