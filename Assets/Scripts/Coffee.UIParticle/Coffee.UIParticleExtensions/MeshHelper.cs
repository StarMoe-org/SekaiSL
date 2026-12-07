using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class MeshHelper
	{
		private static readonly global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx> s_CachedInstance;

		private static int count;

		public static global::System.Collections.Generic.List<bool> activeMeshIndices { get; private set; }

		public static void Init()
		{
			global::System.Collections.Generic.List<bool> list = new global::System.Collections.Generic.List<bool>();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MeshHelper).TypeHandle);
			activeMeshIndices = list;
		}

		static MeshHelper()
		{
			s_CachedInstance = new global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx>(8);
			int num = 8;
			while (true)
			{
				s_CachedInstance.Add(new CombineInstanceEx());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		private static CombineInstanceEx Get(int index, long hash)
		{
			if (count >= 1)
			{
				global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx> list = s_CachedInstance;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (list[count + -1].hash == hash)
				{
					global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx> list2 = s_CachedInstance;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					return list2[count + -1];
				}
			}
			if (s_CachedInstance.Count <= count)
			{
				CombineInstanceEx item = new CombineInstanceEx();
				s_CachedInstance.Add(item);
			}
			global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx> list3 = s_CachedInstance;
			if (list3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			CombineInstanceEx combineInstanceEx = list3[count];
			int index2 = combineInstanceEx.index;
			combineInstanceEx.hash = hash;
			if (index2 == -1)
			{
				combineInstanceEx.index = index;
				count++;
			}
			return combineInstanceEx;
		}

		public static global::UnityEngine.Mesh GetTemporaryMesh()
		{
			return MeshPool.Rent();
		}

		public static void Push(int index, long hash, global::UnityEngine.Mesh mesh, global::UnityEngine.Matrix4x4 transform)
		{
			int vertexCount = mesh.vertexCount;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MeshHelper).TypeHandle);
			if (vertexCount > 0)
			{
				CombineInstanceEx combineInstanceEx = Get(index, hash);
				combineInstanceEx.Push(mesh, transform);
				activeMeshIndices[combineInstanceEx.index] = true;
			}
			else
			{
				DiscardTemporaryMesh(mesh);
			}
		}

		public static void Clear()
		{
			count = 0;
			activeMeshIndices.Clear();
			foreach (CombineInstanceEx item in s_CachedInstance)
			{
				item.Clear();
			}
		}

		public static void CombineMesh(global::UnityEngine.Mesh result)
		{
			if (count == 0)
			{
				return;
			}
			int num = 0;
			global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx> list;
			while (true)
			{
				int num2 = count;
				list = s_CachedInstance;
				if (num >= num2)
				{
					break;
				}
				list[num].Combine();
				num++;
			}
			global::UnityEngine.CombineInstance[] array = CombineInstanceArrayPool.Get(list, count);
			result.CombineMeshes(array, mergeSubMeshes: false, useMatrices: true);
			array.Clear();
			result.RecalculateBounds();
		}

		public static void DiscardTemporaryMesh(global::UnityEngine.Mesh mesh)
		{
			MeshPool.Return(mesh);
		}
	}
}
