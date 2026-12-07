using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct TessLink
	{
		internal global::Unity.Collections.NativeArray<int> roots;

		internal global::Unity.Collections.NativeArray<int> ranks;

		internal unsafe static TessLink CreateLink(int count, global::Unity.Collections.Allocator allocator)
		{
			global::Unity.Collections.NativeArray<int> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<int>(count, allocator);
			global::Unity.Collections.NativeArray<int> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<int>(count, allocator);
			if (count >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num2;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 0;
					if ((uint)count == num + 1L)
					{
						break;
					}
					num++;
					num2++;
				}
				return new TessLink
				{
					roots = nativeArray,
					ranks = nativeArray2
				};
			}
			return new TessLink
			{
				roots = nativeArray,
				ranks = nativeArray2
			};
		}

		internal static void DestroyLink(TessLink link)
		{
			((global::Unity.Collections.NativeArray<int>)link.ranks).Dispose();
			((global::Unity.Collections.NativeArray<int>)link.roots).Dispose();
		}

		internal unsafe int Find(int x)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(roots);
			int num = x;
			while (true)
			{
				int num2 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (num2 == num)
				{
					break;
				}
				num = num2;
			}
			int num3 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (x & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			long num4 = x & 0x3FFFFFFFFFFFFFFFL;
			while (num3 != num)
			{
				*(int*)((byte*)unsafeBufferPointerWithoutChecks + num4 * (uint)sizeof(int)) = num;
				int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				num4 = num3 & 0x3FFFFFFFFFFFFFFFL;
				num3 = num5;
			}
			return num;
		}

		internal unsafe void Link(int x, int y)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(roots);
			int num = x;
			while (true)
			{
				int num2 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (num2 == num)
				{
					break;
				}
				num = num2;
			}
			int num3 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (x & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			long num4 = x & 0x3FFFFFFFFFFFFFFFL;
			while (num3 != num)
			{
				*(int*)((byte*)unsafeBufferPointerWithoutChecks + num4 * (uint)sizeof(int)) = num;
				int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				num4 = num3 & 0x3FFFFFFFFFFFFFFFL;
				num3 = num5;
			}
			int num6 = y;
			while (true)
			{
				int num7 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (num7 == num6)
				{
					break;
				}
				num6 = num7;
			}
			int num8 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (y & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			long num9 = y & 0x3FFFFFFFFFFFFFFFL;
			while (num8 != num6)
			{
				*(int*)((byte*)unsafeBufferPointerWithoutChecks + num9 * (uint)sizeof(int)) = num6;
				int num10 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				num9 = num8 & 0x3FFFFFFFFFFFFFFFL;
				num8 = num10;
			}
			if (num == num6)
			{
				return;
			}
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(ranks);
			int num11 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			int num12 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			if (num11 < num12)
			{
				*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num6;
				return;
			}
			*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num;
			if (num12 >= num11)
			{
				*(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) + 1;
			}
		}
	}
}
