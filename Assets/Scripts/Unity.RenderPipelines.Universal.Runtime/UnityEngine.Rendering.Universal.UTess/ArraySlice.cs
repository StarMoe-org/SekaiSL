using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering.Universal.UTess
{
	[global::System.Diagnostics.DebuggerTypeProxyAttribute(typeof(ArraySliceDebugView<>))]
	[global::System.Diagnostics.DebuggerDisplayAttribute("Length = {Length}")]
	internal struct ArraySlice<T> : global::System.IEquatable<global::UnityEngine.Rendering.Universal.UTess.ArraySlice<T>> where T : struct
	{
		[global::Unity.Collections.LowLevel.Unsafe.NativeDisableUnsafePtrRestrictionAttribute]
		internal unsafe byte* m_Buffer;

		internal int m_Stride;

		internal int m_Length;

		public unsafe T this[int index]
		{
			get
			{
				//IL_0101: Expected VT, but got I4
				return (T)(object)(m_Buffer[(long)m_Stride * (long)index] | (m_Buffer[(long)m_Stride * (long)index + 1L] << 8) | (m_Buffer[(long)m_Stride * (long)index + 2L] << 16) | (m_Buffer[(long)m_Stride * (long)index + 3L] << 24));
			}
			[global::Unity.Collections.LowLevel.Unsafe.WriteAccessRequiredAttribute]
			set
			{
				byte* buffer = m_Buffer;
				int stride = m_Stride;
				buffer[(long)stride * (long)index] = (byte)((uint)(object)value & (uint)(object)default(T));
				buffer[(long)stride * (long)index + 1L] = (byte)(((uint)(object)value >> 8) & (uint)(object)default(T));
				buffer[(long)stride * (long)index + 2L] = (byte)(((uint)(object)value >> 16) & (uint)(object)default(T));
				buffer[(long)stride * (long)index + 3L] = (byte)((uint)(object)value >> 24);
			}
		}

		public int Stride => m_Stride;

		public int Length => m_Length;

		public unsafe ArraySlice(global::Unity.Collections.NativeArray<T> array, int start, int length)
		{
			m_Stride = global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<T>();
			void* unsafePtr = array.GetUnsafePtr();
			int stride = m_Stride;
			m_Length = length;
			m_Buffer = (byte*)unsafePtr + stride * start;
		}

		public unsafe bool Equals(ArraySlice<T> other)
		{
			byte* buffer = m_Buffer;
			if ((ulong)other.m_Buffer == (ulong)buffer)
			{
				if (m_Stride != other.m_Stride)
				{
					return false;
				}
				return m_Length == other.m_Length;
			}
			return false;
		}

		public unsafe override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (!(obj is ArraySlice<T>))
				{
					return false;
				}
				ArraySlice<T> reference = (ArraySlice<T>)obj;
				byte* buffer = reference.m_Buffer;
				int stride = reference.m_Stride;
				int length = reference.m_Length;
				if ((ulong)buffer != (ulong)m_Buffer)
				{
					return false;
				}
				if (m_Stride != stride)
				{
					return false;
				}
				return m_Length == length;
			}
			return false;
		}

		public unsafe override int GetHashCode()
		{
			return ((((int)m_Buffer * 397) ^ m_Stride) * 397) ^ m_Length;
		}

		public unsafe static bool operator ==(ArraySlice<T> left, ArraySlice<T> right)
		{
			if ((ulong)right.m_Buffer != (ulong)left.m_Buffer)
			{
				return false;
			}
			if (left.m_Stride != right.m_Stride)
			{
				return false;
			}
			return left.m_Length == right.m_Length;
		}

		public unsafe static bool operator !=(ArraySlice<T> left, ArraySlice<T> right)
		{
			if ((ulong)right.m_Buffer != (ulong)left.m_Buffer)
			{
				return true;
			}
			if (left.m_Stride != right.m_Stride)
			{
				return true;
			}
			return left.m_Length != right.m_Length;
		}

		public unsafe static ArraySlice<T> ConvertExistingDataToArraySlice(void* dataPointer, int stride, int length)
		{
			string message;
			string paramName;
			if ((uint)length >> 31 << 31 == 0)
			{
				if ((uint)stride >> 31 << 31 == 0)
				{
					return new ArraySlice<T>
					{
						m_Buffer = (byte*)dataPointer,
						m_Stride = stride,
						m_Length = length
					};
				}
				message = $"Invalid stride '{stride}'. It must be greater than 0.";
				paramName = "stride";
			}
			else
			{
				message = $"Invalid length of '{length}'. It must be greater than 0.";
				paramName = "length";
			}
			throw new global::System.ArgumentException(message, paramName);
		}

		internal unsafe void* GetUnsafeReadOnlyPtr()
		{
			return m_Buffer;
		}

		internal unsafe void CopyTo(T[] array)
		{
			global::System.Runtime.InteropServices.GCHandle gCHandle = global::System.Runtime.InteropServices.GCHandle.Alloc(array, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemCpyStride((void*)gCHandle.AddrOfPinnedObject(), 4, m_Buffer, m_Stride, 4, m_Length);
			gCHandle.Free();
		}

		internal T[] ToArray()
		{
			T[] array = new T[m_Length];
			CopyTo(array);
			return array;
		}
	}
}
