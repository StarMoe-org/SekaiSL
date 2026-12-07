using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class AreaMobPool : ResourcePool<AreaObjectCharacter>
	{
		public AreaMobResourceContainer.MobType MobType { get; set; }

		public override void Clear()
		{
			foreach (AreaObjectCharacter resource in resources)
			{
				global::UnityEngine.Object.Destroy(resource.gameObject);
			}
			global::System.Collections.Generic.List<global::Sekai.AreaObjectCharacter> list = resources;
			int count = list.Count;
			list.Clear();
		}

		public override AreaObjectCharacter GetResource()
		{
			AreaObjectCharacter areaObjectCharacter = resources[pickIndex];
			if (areaObjectCharacter.ActionSetState == AreaObjectCharacter.ActionSetPlayState.Play)
			{
				areaObjectCharacter = null;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.AreaObjectCharacter> list = resources;
				int num = pickIndex;
				int count = list.Count;
				int num2 = num + 1;
				int num3 = num + 1;
				int num4 = count;
				int num5 = num3;
				pickIndex = num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * count;
			}
			return areaObjectCharacter;
		}
	}
}
