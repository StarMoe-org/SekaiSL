using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalEntityIndexer
	{
		public struct DecalEntityItem
		{
			public int chunkIndex;

			public int arrayIndex;

			public int version;
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityIndexer.DecalEntityItem> m_Entities = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityIndexer.DecalEntityItem>();

		private global::System.Collections.Generic.Queue<int> m_FreeIndices = new global::System.Collections.Generic.Queue<int>();

		public bool IsValid(DecalEntity decalEntity)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityIndexer.DecalEntityItem> entities = m_Entities;
			if (entities.Count > decalEntity.index)
			{
				return entities[decalEntity.index].version == decalEntity.version;
			}
			return false;
		}

		public DecalEntity CreateDecalEntity(int arrayIndex, int chunkIndex)
		{
			global::System.Collections.Generic.Queue<int> freeIndices = m_FreeIndices;
			int num;
			int num3;
			int num4;
			int num5;
			if (freeIndices.Count != 0)
			{
				num = freeIndices.Dequeue();
				DecalEntityItem decalEntityItem = m_Entities[num];
				m_Entities[num] = new DecalEntityItem
				{
					chunkIndex = chunkIndex,
					arrayIndex = arrayIndex,
					version = decalEntityItem.version + 1
				};
				int num2 = decalEntityItem.version + 1;
				num3 = 0;
				num4 = num2;
				num5 = 0;
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityIndexer.DecalEntityItem> entities = m_Entities;
				num5 = entities.Count;
				entities.Add(new DecalEntityItem
				{
					chunkIndex = chunkIndex,
					arrayIndex = arrayIndex,
					version = 1
				});
				num = 0;
				num4 = 0;
				num3 = 1;
			}
			return new DecalEntity
			{
				index = (num5 | num),
				version = (num4 | num3)
			};
		}

		public void DestroyDecalEntity(DecalEntity decalEntity)
		{
			m_FreeIndices.Enqueue(decalEntity.index);
			DecalEntityItem decalEntityItem = m_Entities[decalEntity.index];
			m_Entities[decalEntity.index] = new DecalEntityItem
			{
				chunkIndex = decalEntityItem.chunkIndex,
				arrayIndex = decalEntityItem.arrayIndex,
				version = decalEntityItem.version + 1
			};
		}

		public DecalEntityItem GetItem(DecalEntity decalEntity)
		{
			return m_Entities[decalEntity.index];
		}

		public void UpdateIndex(DecalEntity decalEntity, int newArrayIndex)
		{
			DecalEntityItem decalEntityItem = m_Entities[decalEntity.index];
			m_Entities[decalEntity.index] = new DecalEntityItem
			{
				chunkIndex = decalEntityItem.chunkIndex,
				arrayIndex = newArrayIndex,
				version = decalEntity.version
			};
		}

		public void RemapChunkIndices(global::System.Collections.Generic.List<int> remaper)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityIndexer.DecalEntityItem> entities = m_Entities;
			for (int num = 0; num < entities.Count; num++)
			{
				int chunkIndex = remaper[entities[num].chunkIndex];
				DecalEntityItem decalEntityItem = m_Entities[num];
				m_Entities[num] = new DecalEntityItem
				{
					chunkIndex = chunkIndex,
					arrayIndex = decalEntityItem.arrayIndex,
					version = decalEntityItem.version
				};
				entities = m_Entities;
			}
		}

		public void Clear()
		{
			m_Entities.Clear();
			m_FreeIndices.Clear();
		}
	}
}
