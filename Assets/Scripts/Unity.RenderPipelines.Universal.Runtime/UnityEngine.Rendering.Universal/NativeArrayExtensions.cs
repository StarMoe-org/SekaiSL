using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering.Universal
{
	internal static class NativeArrayExtensions
	{
		public unsafe static ref T UnsafeElementAt<T>(this global::Unity.Collections.NativeArray<T> array, int index) where T : struct
		{
			return ref global::System.Runtime.CompilerServices.Unsafe.AsRef<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(array) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
		}

		public unsafe static ref T UnsafeElementAtMutable<T>(this global::Unity.Collections.NativeArray<T> array, int index) where T : struct
		{
			return ref global::System.Runtime.CompilerServices.Unsafe.AsRef<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(array) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
		}
	}
}
