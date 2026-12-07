using System;

namespace UnityEngine.Rendering
{
	public static class ListBufferExtensions
	{
		public unsafe static void QuickSort<T>(this ListBuffer<T> self) where T : unmanaged, global::System.IComparable<T>
		{
			ListBuffer<T> listBuffer = self;
			CoreUnsafeUtils.QuickSort<int>(listBuffer.Count, ((ListBuffer<T>)listBuffer).BufferPtr);
		}
	}
}
