using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class WorldMapAreaDataContoller : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.WorldMapAreaContainer> containers;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.WorldMapAreaContainer> containerMap;

		public global::System.Collections.Generic.List<global::Sekai.WorldMapAreaContainer> Containers => containers;

		private void Awake()
		{
			containerMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.WorldMapAreaContainer>();
			global::System.Collections.Generic.List<global::Sekai.WorldMapAreaContainer> list = containers;
			if (list == null)
			{
				return;
			}
			foreach (WorldMapAreaContainer item in list)
			{
				if (!containerMap.ContainsKey(item.AreaId))
				{
					containerMap.Add(item.AreaId, item);
				}
			}
		}

		public WorldMapAreaContainer GetAreaContainer(int areaId)
		{
			if (containerMap.ContainsKey(areaId))
			{
				return containerMap[areaId];
			}
			return null;
		}

		public void DisableContainer()
		{
			foreach (WorldMapAreaContainer container in containers)
			{
				container.DisableCollider();
			}
		}

		public void EnableContainer()
		{
			foreach (WorldMapAreaContainer container in containers)
			{
				container.EnableCollider();
			}
		}
	}
}
