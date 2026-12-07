using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class MeshPool
	{
		private static readonly global::System.Collections.Generic.Stack<global::UnityEngine.Mesh> s_Pool;

		private static readonly global::System.Collections.Generic.HashSet<int> s_HashPool;

		public static void Init()
		{
		}

		static MeshPool()
		{
			s_Pool = new global::System.Collections.Generic.Stack<global::UnityEngine.Mesh>(32);
			s_HashPool = new global::System.Collections.Generic.HashSet<int>();
			int num = 32;
			while (true)
			{
				global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
				mesh.MarkDynamic();
				s_Pool.Push(mesh);
				bool flag = s_HashPool.Add(mesh.GetInstanceID());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public static global::UnityEngine.Mesh Rent()
		{
			global::UnityEngine.Mesh mesh;
			while (true)
			{
				if (s_Pool.Count > 0)
				{
					mesh = s_Pool.Pop();
					if (!mesh)
					{
						continue;
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MeshPool).TypeHandle);
					if (mesh is null)
					{
						throw new global::System.NullReferenceException();
					}
					bool flag = s_HashPool.Remove(mesh.GetInstanceID());
					break;
				}
				mesh = new global::UnityEngine.Mesh();
				mesh.MarkDynamic();
				break;
			}
			return mesh;
		}

		public static void Return(global::UnityEngine.Mesh mesh)
		{
			if ((bool)mesh)
			{
				int instanceID = mesh.GetInstanceID();
				if (!s_HashPool.Contains(instanceID))
				{
					mesh.Clear(keepVertexLayout: false);
					s_Pool.Push(mesh);
					s_HashPool.Add(instanceID);
				}
			}
		}
	}
}
