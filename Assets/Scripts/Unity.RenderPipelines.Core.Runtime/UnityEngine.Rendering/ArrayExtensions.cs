using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Jobs;

namespace UnityEngine.Rendering
{
	public static class ArrayExtensions
	{
		public unsafe static void ResizeArray<T>(this ref global::Unity.Collections.NativeArray<T> array, int capacity) where T : struct
		{
			global::Unity.Collections.NativeArray<T> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<T>(capacity, global::Unity.Collections.Allocator.Persistent, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(array);
			global::Unity.Collections.NativeArray<T> src = array;
			if (unsafeBufferPointerWithoutChecks != null)
			{
				int length = array.Length;
				global::Unity.Collections.NativeArray<T> nativeArray2 = array;
				global::Unity.Collections.NativeArray<T>.Copy(src, nativeArray, length);
				array.Dispose();
			}
			array = nativeArray;
		}

		public static void ResizeArray(this ref global::UnityEngine.Jobs.TransformAccessArray array, int capacity)
		{
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			transformAccessArray = new global::UnityEngine.Jobs.TransformAccessArray(capacity);
			if (array.isCreated)
			{
				if (array.length >= 1)
				{
					int num = 0;
					while (true)
					{
						transformAccessArray.Add(array[num]);
						if (num + 1 >= array.length)
						{
							break;
						}
						num++;
					}
					array.Dispose();
				}
				else
				{
					array.Dispose();
				}
			}
			array = transformAccessArray;
		}

		public static void ResizeArray<T>(ref T[] array, int capacity)
		{
			if (array != null)
			{
				global::System.Array.Resize(ref array, capacity);
			}
			else
			{
				array = new T[capacity];
			}
		}
	}
}
