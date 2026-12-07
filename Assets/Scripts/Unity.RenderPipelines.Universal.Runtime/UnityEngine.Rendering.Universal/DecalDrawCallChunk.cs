using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawCallChunk : DecalChunk
	{
		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToDecals;

		public global::Unity.Collections.NativeArray<float> renderingLayerMasks;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalSubDrawCall> subCalls;

		public global::Unity.Collections.NativeArray<int> subCallCounts;

		public unsafe int subCallCount
		{
			get
			{
				return *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(subCallCounts) + 0L * (long)(uint)sizeof(int));
			}
			set
			{
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(subCallCounts) + 0L * (long)(uint)sizeof(int)) = value;
			}
		}

		public override void RemoveAtSwapBack(int entityIndex)
		{
			RemoveAtSwapBack<global::Unity.Mathematics.float4x4>(ref decalToWorlds, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float4x4>(ref normalToDecals, entityIndex, count);
			RemoveAtSwapBack<float>(ref renderingLayerMasks, entityIndex, count);
			RemoveAtSwapBack<DecalSubDrawCall>(ref subCalls, entityIndex, count);
			count += -1;
		}

		public override void SetCapacity(int newCapacity)
		{
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref decalToWorlds, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref normalToDecals, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref renderingLayerMasks, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref subCalls, newCapacity);
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			subCallCounts.Dispose();
			if (capacity != 0)
			{
				decalToWorlds.Dispose();
				normalToDecals.Dispose();
				renderingLayerMasks.Dispose();
				subCalls.Dispose();
				count = 0;
				capacity = 0;
			}
		}
	}
}
