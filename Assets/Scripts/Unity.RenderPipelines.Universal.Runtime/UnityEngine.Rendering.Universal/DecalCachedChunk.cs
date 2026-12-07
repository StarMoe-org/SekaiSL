using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalCachedChunk : DecalChunk
	{
		public global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public int passIndexDBuffer;

		public int passIndexEmissive;

		public int passIndexScreenSpace;

		public int passIndexGBuffer;

		public int drawOrder;

		public bool isCreated;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToWorlds;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> sizeOffsets;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> drawDistances;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> angleFades;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> uvScaleBias;

		public global::Unity.Collections.NativeArray<int> layerMasks;

		public global::Unity.Collections.NativeArray<ulong> sceneLayerMasks;

		public global::Unity.Collections.NativeArray<float> fadeFactors;

		public global::Unity.Collections.NativeArray<global::UnityEngine.BoundingSphere> boundingSpheres;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalScaleMode> scaleModes;

		public global::Unity.Collections.NativeArray<uint> renderingLayerMasks;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> positions;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotation;

		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> scales;

		public global::Unity.Collections.NativeArray<bool> dirty;

		public global::UnityEngine.BoundingSphere[] boundingSphereArray;

		public override void RemoveAtSwapBack(int entityIndex)
		{
			RemoveAtSwapBack<global::Unity.Mathematics.float4x4>(ref decalToWorlds, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float4x4>(ref normalToWorlds, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float4x4>(ref sizeOffsets, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float2>(ref drawDistances, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float2>(ref angleFades, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float4>(ref uvScaleBias, entityIndex, count);
			RemoveAtSwapBack<int>(ref layerMasks, entityIndex, count);
			RemoveAtSwapBack<ulong>(ref sceneLayerMasks, entityIndex, count);
			RemoveAtSwapBack<float>(ref fadeFactors, entityIndex, count);
			RemoveAtSwapBack<global::UnityEngine.BoundingSphere>(ref boundingSphereArray, entityIndex, count);
			RemoveAtSwapBack<global::UnityEngine.BoundingSphere>(ref boundingSpheres, entityIndex, count);
			RemoveAtSwapBack<DecalScaleMode>(ref scaleModes, entityIndex, count);
			RemoveAtSwapBack<uint>(ref renderingLayerMasks, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float3>(ref positions, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.quaternion>(ref rotation, entityIndex, count);
			RemoveAtSwapBack<global::Unity.Mathematics.float3>(ref scales, entityIndex, count);
			RemoveAtSwapBack<bool>(ref dirty, entityIndex, count);
			count += -1;
		}

		public override void SetCapacity(int newCapacity)
		{
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref decalToWorlds, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref normalToWorlds, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref sizeOffsets, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref drawDistances, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref angleFades, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref uvScaleBias, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref layerMasks, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref sceneLayerMasks, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref fadeFactors, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref boundingSpheres, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref scaleModes, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref renderingLayerMasks, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref positions, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref rotation, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref scales, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref dirty, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref boundingSphereArray, newCapacity);
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			if (capacity != 0)
			{
				decalToWorlds.Dispose();
				normalToWorlds.Dispose();
				sizeOffsets.Dispose();
				drawDistances.Dispose();
				angleFades.Dispose();
				uvScaleBias.Dispose();
				layerMasks.Dispose();
				sceneLayerMasks.Dispose();
				fadeFactors.Dispose();
				boundingSpheres.Dispose();
				scaleModes.Dispose();
				renderingLayerMasks.Dispose();
				positions.Dispose();
				rotation.Dispose();
				scales.Dispose();
				dirty.Dispose();
				count = 0;
				capacity = 0;
			}
		}
	}
}
