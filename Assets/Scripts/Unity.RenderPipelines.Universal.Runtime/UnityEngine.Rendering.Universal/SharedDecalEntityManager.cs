using System;

namespace UnityEngine.Rendering.Universal
{
	internal class SharedDecalEntityManager : global::System.IDisposable
	{
		private DecalEntityManager m_DecalEntityManager;

		private int m_ReferenceCounter;

		public DecalEntityManager Get()
		{
			DecalEntityManager decalEntityManager = m_DecalEntityManager;
			if (decalEntityManager == null)
			{
				m_DecalEntityManager = new DecalEntityManager();
				DecalProjector[] array = global::UnityEngine.Object.FindObjectsOfType<DecalProjector>();
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						DecalProjector decalProjector = array[(nint)num];
						if (decalProjector.isActiveAndEnabled && !m_DecalEntityManager.IsValid(decalProjector.decalEntity))
						{
							decalProjector.decalEntity = m_DecalEntityManager.CreateDecalEntity(decalProjector);
						}
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				DecalProjector.onDecalAdd += OnDecalAdd;
				DecalProjector.onDecalRemove += OnDecalRemove;
				DecalProjector.onDecalPropertyChange += OnDecalPropertyChange;
				DecalProjector.onDecalMaterialChange += OnDecalMaterialChange;
				DecalProjector.onAllDecalPropertyChange += OnAllDecalPropertyChange;
				decalEntityManager = m_DecalEntityManager;
			}
			m_ReferenceCounter++;
			return decalEntityManager;
		}

		public void Release(DecalEntityManager decalEntityManager)
		{
			int referenceCounter = m_ReferenceCounter;
			if (referenceCounter != 0)
			{
				m_ReferenceCounter = referenceCounter + -1;
				if (referenceCounter == 1)
				{
					Dispose();
				}
			}
		}

		public void Dispose()
		{
			m_DecalEntityManager.Dispose();
			m_DecalEntityManager = null;
			m_ReferenceCounter = 0;
			DecalProjector.onDecalAdd -= OnDecalAdd;
			DecalProjector.onDecalRemove -= OnDecalRemove;
			DecalProjector.onDecalPropertyChange -= OnDecalPropertyChange;
			DecalProjector.onDecalMaterialChange -= OnDecalMaterialChange;
			DecalProjector.onAllDecalPropertyChange -= OnAllDecalPropertyChange;
		}

		private void OnDecalAdd(DecalProjector decalProjector)
		{
			if (!m_DecalEntityManager.IsValid(decalProjector.decalEntity))
			{
				decalProjector.decalEntity = m_DecalEntityManager.CreateDecalEntity(decalProjector);
			}
		}

		private void OnDecalRemove(DecalProjector decalProjector)
		{
			m_DecalEntityManager.DestroyDecalEntity(decalProjector.decalEntity);
		}

		private void OnDecalPropertyChange(DecalProjector decalProjector)
		{
			if (m_DecalEntityManager.IsValid(decalProjector.decalEntity))
			{
				m_DecalEntityManager.UpdateDecalEntityData(decalProjector.decalEntity, decalProjector);
			}
		}

		private void OnAllDecalPropertyChange()
		{
			m_DecalEntityManager.UpdateAllDecalEntitiesData();
		}

		private void OnDecalMaterialChange(DecalProjector decalProjector)
		{
			OnDecalRemove(decalProjector);
			OnDecalAdd(decalProjector);
		}
	}
}
