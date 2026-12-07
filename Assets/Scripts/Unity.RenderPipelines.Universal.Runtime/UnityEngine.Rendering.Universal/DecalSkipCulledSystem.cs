using System;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalSkipCulledSystem
	{
		private DecalEntityManager m_EntityManager;

		private global::UnityEngine.Rendering.ProfilingSampler m_Sampler;

		private global::UnityEngine.Camera m_Camera;

		public DecalSkipCulledSystem(DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_Sampler = new global::UnityEngine.Rendering.ProfilingSampler("DecalSkipCulledSystem.Execute");
		}

		public void Execute(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_Sampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(null, sampler);
			m_Camera = camera;
			try
			{
				DecalEntityManager entityManager = m_EntityManager;
				for (int num = 0; num < entityManager.chunkCount; num++)
				{
					Execute(entityManager.culledChunks[num], m_EntityManager.culledChunks[num].count);
					entityManager = m_EntityManager;
				}
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		private unsafe void Execute(DecalCulledChunk culledChunk, int count)
		{
			if (count == 0)
			{
				return;
			}
			culledChunk.currentJobHandle.Complete();
			if (count >= 1)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(culledChunk.visibleDecalIndices);
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num2;
					if ((uint)count == num + 1L)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			culledChunk.visibleDecalCount = count;
			culledChunk.cameraPosition = m_Camera.transform.position;
			culledChunk.cullingMask = m_Camera.cullingMask;
		}

		internal static ulong GetSceneCullingMaskFromCamera(global::UnityEngine.Camera camera)
		{
			return 0uL;
		}
	}
}
