using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine.Jobs;

namespace UnityEngine.Rendering.Universal
{
	internal abstract class DecalChunk : global::System.IDisposable
	{
		public int count { get; protected set; }

		public int capacity { get; protected set; }

		public global::Unity.Jobs.JobHandle currentJobHandle { get; set; }

		public virtual void Push()
		{
			count++;
		}

		public abstract void RemoveAtSwapBack(int index);

		public abstract void SetCapacity(int capacity);

		public virtual void Dispose()
		{
		}

		protected void ResizeNativeArray(ref global::UnityEngine.Jobs.TransformAccessArray array, DecalProjector[] decalProjectors, int capacity)
		{
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			transformAccessArray = new global::UnityEngine.Jobs.TransformAccessArray(capacity);
			if (array.isCreated)
			{
				if (array.length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						transformAccessArray.Add(decalProjectors[(nint)num].transform);
						if (num2 + 1 >= array.length)
						{
							break;
						}
						num++;
						num2++;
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

		protected unsafe void RemoveAtSwapBack<T>(ref global::Unity.Collections.NativeArray<T> array, int index, int count) where T : struct
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(array);
			System.Runtime.CompilerServices.Unsafe.Write((byte*)unsafeBufferPointerWithoutChecks + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)unsafeBufferPointerWithoutChecks + (count + -1) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>()));
		}

		protected void RemoveAtSwapBack<T>(ref T[] array, int index, int count)
		{
			T[] array2 = array;
			int num = array2.Length;
			if ((uint)(count + -1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)index >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[index] = array2[count + -1];
		}
	}
}
