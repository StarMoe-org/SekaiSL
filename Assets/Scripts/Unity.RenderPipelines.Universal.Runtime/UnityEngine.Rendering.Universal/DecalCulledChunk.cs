using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalCulledChunk : DecalChunk
	{
		public global::UnityEngine.Vector3 cameraPosition;

		public ulong sceneCullingMask;

		public int cullingMask;

		public global::UnityEngine.CullingGroup cullingGroups;

		public int[] visibleDecalIndexArray;

		public global::Unity.Collections.NativeArray<int> visibleDecalIndices;

		public int visibleDecalCount;

		public override void RemoveAtSwapBack(int entityIndex)
		{
			RemoveAtSwapBack<int>(ref visibleDecalIndexArray, entityIndex, count);
			RemoveAtSwapBack<int>(ref visibleDecalIndices, entityIndex, count);
			count += -1;
		}

		public override void SetCapacity(int newCapacity)
		{
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref visibleDecalIndexArray, newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref visibleDecalIndices, newCapacity);
			if (cullingGroups == null)
			{
				cullingGroups = new global::UnityEngine.CullingGroup();
			}
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			if (capacity != 0)
			{
				visibleDecalIndices.Dispose();
				visibleDecalIndexArray = null;
				global::UnityEngine.CullingGroup cullingGroup = cullingGroups;
				count = 0;
				capacity = 0;
				cullingGroup.Dispose();
				cullingGroups = null;
			}
		}
	}
}
