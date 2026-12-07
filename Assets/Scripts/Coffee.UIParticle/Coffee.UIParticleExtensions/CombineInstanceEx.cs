using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal class CombineInstanceEx
	{
		private int count;

		public long hash = -1L;

		public int index = -1;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> combineInstances = new global::System.Collections.Generic.List<global::UnityEngine.CombineInstance>(32);

		public global::UnityEngine.Mesh mesh;

		public global::UnityEngine.Matrix4x4 transform;

		public void Combine()
		{
			int num = count;
			if (num != 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> list = combineInstances;
				if (num == 1)
				{
					mesh = list[0].mesh;
					transform = combineInstances[0].transform;
					return;
				}
				global::UnityEngine.CombineInstance[] array = CombineInstanceArrayPool.Get(list);
				mesh = MeshPool.Rent();
				mesh.CombineMeshes(array, mergeSubMeshes: true, useMatrices: true);
				transform = global::UnityEngine.Matrix4x4.identity;
				array.Clear();
			}
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> list = combineInstances;
			for (int num = 0; num < list.Count; num++)
			{
				global::UnityEngine.CombineInstance value = list[num];
				MeshPool.Return(value.mesh);
				value.mesh = null;
				combineInstances[num] = value;
				list = combineInstances;
			}
			list.Clear();
			MeshPool.Return(mesh);
			mesh = null;
			count = 0;
			hash = -1L;
			index = -1;
		}

		public void Push(global::UnityEngine.Mesh mesh, global::UnityEngine.Matrix4x4 transform)
		{
			combineInstances.Add(new global::UnityEngine.CombineInstance
			{
				mesh = mesh,
				transform = transform
			});
			count++;
		}
	}
}
