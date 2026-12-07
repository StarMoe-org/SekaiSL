using System;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	public struct ListBuffer<T> where T : unmanaged
	{
		private unsafe T* m_BufferPtr;

		private int m_Capacity;

		private unsafe int* m_CountPtr;

		internal unsafe T* BufferPtr => m_BufferPtr;

		public unsafe int Count => *m_CountPtr;

		public int Capacity => m_Capacity;

		public unsafe ref T this[in int index]
		{
			get
			{
				int num = index;
				if ((uint)num >> 31 << 31 == 0 && num < Count)
				{
					return ref global::System.Runtime.CompilerServices.Unsafe.AsRef<T>((byte*)m_BufferPtr + (long)index * (long)sizeof(T));
				}
				throw new global::System.IndexOutOfRangeException($"Expected a value between 0 and {Count}, but received {index}.");
			}
		}

		public unsafe ListBuffer(T* bufferPtr, int* countPtr, int capacity)
		{
			m_BufferPtr = bufferPtr;
			m_Capacity = capacity;
			m_CountPtr = countPtr;
		}

		public unsafe ref T GetUnchecked(in int index)
		{
			return ref global::System.Runtime.CompilerServices.Unsafe.AsRef<T>((byte*)m_BufferPtr + (long)index * (long)sizeof(T));
		}

		public unsafe bool TryAdd(in T value)
		{
			int count = Count;
			int capacity = m_Capacity;
			if (count < capacity)
			{
				int count2 = Count;
				T val = value;
				global::System.Runtime.CompilerServices.Unsafe.AsRef<T>((byte*)m_BufferPtr + (long)sizeof(T) * (long)count2) = val;
				int* countPtr = m_CountPtr;
				(*countPtr)++;
			}
			return count < capacity;
		}

		public unsafe void CopyTo(T* dstBuffer, int startDstIndex, int copyCount)
		{
			global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemCpy((byte*)dstBuffer + (long)sizeof(T) * (long)startDstIndex, m_BufferPtr, global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<T>() * copyCount);
		}

		public unsafe bool TryCopyTo(ListBuffer<T> other)
		{
			ListBuffer<T> listBuffer = other;
			int count = listBuffer.Count;
			int count2 = Count;
			if (count2 + count < listBuffer.m_Capacity)
			{
				ListBuffer<T> listBuffer2 = listBuffer;
				int count3 = listBuffer2.Count;
				T* bufferPtr = m_BufferPtr;
				int num = global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<T>();
				global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemCpy((byte*)listBuffer.m_BufferPtr + (long)count3 * (long)sizeof(T), bufferPtr, Count * num);
				int countPtr = *listBuffer2.m_CountPtr;
				int count4 = Count;
				*listBuffer2.m_CountPtr = count4 + countPtr;
			}
			return count2 + count < listBuffer.m_Capacity;
		}

		public unsafe bool TryCopyFrom(T* srcPtr, int count)
		{
			int count2 = Count;
			int capacity = m_Capacity;
			if (count2 + count <= capacity)
			{
				global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemCpy((byte*)m_BufferPtr + (long)Count * (long)sizeof(T), srcPtr, global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<T>() * count);
				int* countPtr = m_CountPtr;
				*countPtr += count;
			}
			return count2 + count <= capacity;
		}
	}
}
