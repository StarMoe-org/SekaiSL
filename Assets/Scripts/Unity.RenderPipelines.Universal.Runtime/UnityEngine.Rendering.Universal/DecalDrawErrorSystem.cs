namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawErrorSystem : DecalDrawSystem
	{
		private DecalTechnique m_Technique;

		public DecalDrawErrorSystem(DecalEntityManager entityManager, DecalTechnique technique)
			: base("DecalDrawErrorSystem.Execute", entityManager)
		{
			m_Technique = technique;
		}

		protected override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			switch (m_Technique)
			{
			case DecalTechnique.DBuffer:
				if (decalCachedChunk.passIndexDBuffer != -1)
				{
					return -1;
				}
				return (decalCachedChunk.passIndexEmissive != -1) ? (-1) : 0;
			default:
				return 0;
			case DecalTechnique.ScreenSpace:
				return (decalCachedChunk.passIndexScreenSpace != -1) ? (-1) : 0;
			case DecalTechnique.GBuffer:
				return (decalCachedChunk.passIndexGBuffer != -1) ? (-1) : 0;
			}
		}

		protected override global::UnityEngine.Material GetMaterial(DecalEntityChunk decalEntityChunk)
		{
			return m_EntityManager.errorMaterial;
		}
	}
}
