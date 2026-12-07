using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class ShadowCasterGroup2DManager
	{
		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> s_ShadowCasterGroups;

		public static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> shadowCasterGroups => s_ShadowCasterGroups;

		public static void CacheValues()
		{
			if (s_ShadowCasterGroups == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> list = s_ShadowCasterGroups;
				if (num >= list.Count)
				{
					break;
				}
				if (list[num] != null)
				{
					s_ShadowCasterGroups[num].CacheValues();
				}
				num++;
			}
		}

		public static void AddShadowCasterGroupToList(ShadowCasterGroup2D shadowCaster, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> list)
		{
			int num;
			if (list.Count >= 1)
			{
				num = 0;
				while (shadowCaster.m_ShadowGroup != list[num].m_ShadowGroup)
				{
					if (num + 1 < list.Count)
					{
						num++;
						continue;
					}
					num++;
					break;
				}
			}
			else
			{
				num = 0;
			}
			list.Insert(num, shadowCaster);
		}

		public static void RemoveShadowCasterGroupFromList(ShadowCasterGroup2D shadowCaster, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> list)
		{
			list.Remove(shadowCaster);
		}

		private static CompositeShadowCaster2D FindTopMostCompositeShadowCaster(ShadowCaster2D shadowCaster)
		{
			global::UnityEngine.Transform parent = shadowCaster.transform.parent;
			CompositeShadowCaster2D compositeShadowCaster2D = null;
			while (parent != null)
			{
				bool flag = parent.TryGetComponent<CompositeShadowCaster2D>(out var component);
				parent = parent.parent;
				compositeShadowCaster2D = ((!flag) ? compositeShadowCaster2D : component);
			}
			return compositeShadowCaster2D;
		}

		public static bool AddToShadowCasterGroup(ShadowCaster2D shadowCaster, ref ShadowCasterGroup2D shadowCasterGroup)
		{
			CompositeShadowCaster2D compositeShadowCaster2D = FindTopMostCompositeShadowCaster(shadowCaster);
			ShadowCasterGroup2D shadowCasterGroup2D;
			ShadowCasterGroup2D shadowCasterGroup2D2;
			if (!(compositeShadowCaster2D == null))
			{
				shadowCasterGroup2D = compositeShadowCaster2D;
				shadowCasterGroup2D2 = compositeShadowCaster2D;
			}
			else
			{
				bool flag = shadowCaster.TryGetComponent<ShadowCasterGroup2D>(out var component);
				shadowCasterGroup2D = component;
				shadowCasterGroup2D2 = component;
			}
			if (shadowCasterGroup2D != null)
			{
				if (!(shadowCasterGroup != shadowCasterGroup2D2))
				{
					return false;
				}
				shadowCasterGroup2D2.RegisterShadowCaster2D(shadowCaster);
				shadowCasterGroup = shadowCasterGroup2D2;
				return true;
			}
			return false;
		}

		public static void RemoveFromShadowCasterGroup(ShadowCaster2D shadowCaster, ShadowCasterGroup2D shadowCasterGroup)
		{
			if (shadowCasterGroup != null)
			{
				shadowCasterGroup.UnregisterShadowCaster2D(shadowCaster);
			}
			if (shadowCasterGroup == shadowCaster)
			{
				RemoveGroup(shadowCasterGroup);
			}
		}

		public static void AddGroup(ShadowCasterGroup2D group)
		{
			if (!(group == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> list = s_ShadowCasterGroups;
				if (list == null)
				{
					s_ShadowCasterGroups = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D>();
					list = s_ShadowCasterGroups;
				}
				AddShadowCasterGroupToList(group, list);
			}
		}

		public static void RemoveGroup(ShadowCasterGroup2D group)
		{
			if (group != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> list = s_ShadowCasterGroups;
				if (list != null)
				{
					RemoveShadowCasterGroupFromList(group, list);
				}
			}
		}
	}
}
