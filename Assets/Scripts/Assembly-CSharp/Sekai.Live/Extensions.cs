using UnityEngine;

namespace Sekai.Live
{
	public static class Extensions
	{
		public static global::UnityEngine.Transform FindDeep(this global::UnityEngine.Transform self, string name, bool includeInactive = false)
		{
			global::UnityEngine.Transform transform;
			if (self.name == name)
			{
				transform = self;
			}
			else if (self.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					transform = self.GetChild(num).FindDeep(name, includeInactive);
					if (transform != null)
					{
						break;
					}
					if (num + 1 < self.childCount)
					{
						num++;
						continue;
					}
					transform = null;
					break;
				}
			}
			else
			{
				transform = null;
			}
			return transform;
		}
	}
}
