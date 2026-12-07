using Unity.Collections;
using UnityEngine.Jobs;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalEntityChunk : DecalChunk
	{
		public global::UnityEngine.Material material;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalEntity> decalEntities;

		public DecalProjector[] decalProjectors;

		public global::UnityEngine.Jobs.TransformAccessArray transformAccessArray;

		public override void Push()
		{
			count += 1;
		}

		public override void RemoveAtSwapBack(int entityIndex)
		{
			RemoveAtSwapBack<DecalEntity>(ref decalEntities, entityIndex, count);
			RemoveAtSwapBack<DecalProjector>(ref decalProjectors, entityIndex, count);
			transformAccessArray.RemoveAtSwapBack(entityIndex);
			count += -1;
		}

		public override void SetCapacity(int newCapacity)
		{
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref decalEntities, newCapacity);
			ResizeNativeArray(decalProjectors: decalProjectors, array: ref transformAccessArray, capacity: newCapacity);
			global::UnityEngine.Rendering.ArrayExtensions.ResizeArray(ref decalProjectors, newCapacity);
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			if (capacity != 0)
			{
				decalEntities.Dispose();
				transformAccessArray.Dispose();
				decalProjectors = null;
				count = 0;
				capacity = 0;
			}
		}
	}
}
