namespace UnityEngine.Rendering.Universal
{
	internal class DecalUpdateCulledSystem
	{
		private DecalEntityManager m_EntityManager;

		private global::UnityEngine.Rendering.ProfilingSampler m_Sampler;

		public DecalUpdateCulledSystem(DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_Sampler = new global::UnityEngine.Rendering.ProfilingSampler("DecalUpdateCulledSystem.Execute");
		}

		public void Execute()
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_Sampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, sampler))
			{
				DecalEntityManager entityManager = m_EntityManager;
				for (int num = 0; num < entityManager.chunkCount; num++)
				{
					DecalCulledChunk culledChunk = entityManager.culledChunks[num];
					DecalCulledChunk decalCulledChunk = m_EntityManager.culledChunks[num];
					this.Execute(culledChunk, decalCulledChunk.count);
					entityManager = m_EntityManager;
				}
			}
		}

		private void Execute(DecalCulledChunk culledChunk, int count)
		{
			if (count != 0)
			{
				culledChunk.currentJobHandle.Complete();
				culledChunk.visibleDecalCount = culledChunk.cullingGroups.QueryIndices(visible: true, culledChunk.visibleDecalIndexArray, 0);
				int[] visibleDecalIndexArray = culledChunk.visibleDecalIndexArray;
				culledChunk.visibleDecalIndices.CopyFrom(visibleDecalIndexArray);
			}
		}
	}
}
