using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	[global::Unity.Burst.BurstCompileAttribute]
	internal struct ReflectionProbeMinMaxZJob : global::Unity.Jobs.IJobFor
	{
		public Fixed2<global::Unity.Mathematics.float4x4> worldToViews;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleReflectionProbe> reflectionProbes;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> minMaxZs;

		public unsafe void Execute(int index)
		{
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleReflectionProbe>)reflectionProbes).Length;
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(reflectionProbes);
			int num = index;
			int num2 = index;
			int num3 = length;
			int num4 = num2;
			global::UnityEngine.Rendering.VisibleReflectionProbe visibleReflectionProbe = *(global::UnityEngine.Rendering.VisibleReflectionProbe*)((byte*)unsafeBufferPointerWithoutChecks + (num - num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} * length) * (uint)sizeof(global::UnityEngine.Rendering.VisibleReflectionProbe));
			int num5 = index;
			int num6 = length;
			int num7 = num5;
			global::Unity.Mathematics.float4x4 float4x5 = this.worldToViews[num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			}];
			global::Unity.Mathematics.float3 float5 = visibleReflectionProbe.bounds.center;
			global::Unity.Mathematics.float3 float6 = visibleReflectionProbe.bounds.extents;
			int num8 = 0;
			float num9 = float.MaxValue;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			float num10 = float.MinValue;
			while (num8 + 1 != 8)
			{
				int num11 = num8 + 1;
				float num12 = ((!((num9 < -(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) | ((uint)(global::System.BitConverter.SingleToInt32Bits(-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) & 0x7FFFFFFF) > 2139095040u))) ? (-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) : num9);
				bool flag4 = (((uint)(num8 + 1) >> 2) & 1) != 0;
				bool flag5 = (((uint)(num8 + 1) >> 1) & 1) != 0;
				bool flag6 = !flag3;
				num10 = ((!((num10 > -(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) | ((uint)(global::System.BitConverter.SingleToInt32Bits(-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) & 0x7FFFFFFF) > 2139095040u))) ? (-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) : num10);
				flag3 = flag6;
				flag2 = flag5;
				flag = flag4;
				num9 = num12;
				num8 = num11;
			}
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(minMaxZs) + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = ((!((num9 < -(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) | ((uint)(global::System.BitConverter.SingleToInt32Bits(-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) & 0x7FFFFFFF) > 2139095040u))) ? (-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) : num9),
				y = ((!((num10 > -(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) | ((uint)(global::System.BitConverter.SingleToInt32Bits(-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) & 0x7FFFFFFF) > 2139095040u))) ? (-(float4x5.c3.z + (float4x5.c2.z * (float5.z + float6.z * (float)((int)((flag ? 1u : 0u) << 1) + -1)) + (float4x5.c1.z * (float5.y + float6.y * (float)((int)((flag2 ? 1u : 0u) << 1) + -1)) + float4x5.c0.z * (float5.x + float6.x * (float)((int)((flag3 ? 1u : 0u) << 1) + -1)))))) : num10)
			};
		}
	}
}
