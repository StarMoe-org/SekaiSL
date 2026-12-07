using System;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalUpdateCullingGroupSystem
	{
		private float[] m_BoundingDistance = new float[1];

		private global::UnityEngine.Camera m_Camera;

		private DecalEntityManager m_EntityManager;

		private global::UnityEngine.Rendering.ProfilingSampler m_Sampler;

		public float boundingDistance
		{
			get
			{
				return m_BoundingDistance[0];
			}
			set
			{
				m_BoundingDistance[0] = value;
			}
		}

		public DecalUpdateCullingGroupSystem(DecalEntityManager entityManager, float drawDistance)
		{
			m_EntityManager = entityManager;
			m_BoundingDistance[0] = drawDistance;
			m_Sampler = new global::UnityEngine.Rendering.ProfilingSampler("DecalUpdateCullingGroupsSystem.Execute");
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
					Execute(entityManager.cachedChunks[num], m_EntityManager.culledChunks[num], m_EntityManager.culledChunks[num].count);
					entityManager = m_EntityManager;
				}
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		public void Execute(DecalCachedChunk cachedChunk, DecalCulledChunk culledChunk, int count)
		{
			cachedChunk.currentJobHandle.Complete();
			global::UnityEngine.CullingGroup cullingGroups = culledChunk.cullingGroups;
			cullingGroups.targetCamera = m_Camera;
			cullingGroups.SetDistanceReferencePoint(m_Camera.transform.position);
			cullingGroups.SetBoundingDistances(m_BoundingDistance);
			global::UnityEngine.BoundingSphere[] boundingSphereArray = cachedChunk.boundingSphereArray;
			cachedChunk.boundingSpheres.CopyTo(boundingSphereArray);
			cullingGroups.SetBoundingSpheres(cachedChunk.boundingSphereArray);
			cullingGroups.SetBoundingSphereCount(count);
			culledChunk.cameraPosition = m_Camera.transform.position;
			culledChunk.cullingMask = m_Camera.cullingMask;
		}

		internal static ulong GetSceneCullingMaskFromCamera(global::UnityEngine.Camera camera)
		{
			return 0uL;
		}
	}
}
