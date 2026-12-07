using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct IntersectionCompare : global::System.Collections.Generic.IComparer<global::Unity.Mathematics.int2>
	{
		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> points;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges;

		public unsafe fixed double xvasort[4];

		public unsafe fixed double xvbsort[4];

		public unsafe int Compare(global::Unity.Mathematics.int2 a, global::Unity.Mathematics.int2 b)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges);
			int x = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (a.x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
			int y = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (a.x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points);
			int x2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (a.y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
			int y2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (a.y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
			double x3 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			int x4 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (b.x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
			int y3 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (b.x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
			int x5 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (b.y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
			int y4 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (b.y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
			*(double*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvasort[0]) + 0L) = x3;
			double x6 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (y & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			((double*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvasort[0]))[1] = x6;
			double x7 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			((double*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvasort[0]))[2] = x7;
			double x8 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (y2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			((double*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvasort[0]))[3] = x8;
			double x9 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x4 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			*(double*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvbsort[0]) + 0L) = x9;
			double x10 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (y3 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			((double*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvbsort[0]))[1] = x10;
			double x11 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			((double*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvbsort[0]))[2] = x11;
			double x12 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (y4 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
			((double*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvbsort[0]))[3] = x12;
			ModuleHandle.InsertionSort<double, XCompare>((void*)((ulong)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) + 32uL), 0, 3, default);
			ModuleHandle.InsertionSort<double, XCompare>((void*)((ulong)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) + 64uL), 0, 3, default);
			long num = -32L;
			double num2;
			double num3;
			while (true)
			{
				num2 = *(double*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvasort[0]) + (num + 32L));
				num3 = *(double*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref xvbsort[0]) + (num + 32L));
				if (num2 - num3 != 0.0)
				{
					break;
				}
				if (num + 8L != 0L)
				{
					num += 8L;
					continue;
				}
				return 1;
			}
			return (!(num2 < num3)) ? 1 : (-1);
		}
	}
}
