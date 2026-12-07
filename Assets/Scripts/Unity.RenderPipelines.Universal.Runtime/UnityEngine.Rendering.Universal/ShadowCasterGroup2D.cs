using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering.Universal")]
	public abstract class ShadowCasterGroup2D : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		internal int m_ShadowGroup;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> m_ShadowCasters;

		internal virtual void CacheValues()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> shadowCasters = m_ShadowCasters;
			if (shadowCasters != null)
			{
				for (int num = 0; num < shadowCasters.Count; num++)
				{
					shadowCasters[num].CacheValues();
					shadowCasters = m_ShadowCasters;
				}
			}
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> GetShadowCasters()
		{
			return m_ShadowCasters;
		}

		public int GetShadowGroup()
		{
			return m_ShadowGroup;
		}

		public void RegisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> shadowCasters = m_ShadowCasters;
			if (shadowCasters == null)
			{
				m_ShadowCasters = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D>();
				shadowCasters = m_ShadowCasters;
			}
			shadowCasters.Add(shadowCaster2D);
		}

		public void UnregisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
		{
			m_ShadowCasters?.Remove(shadowCaster2D);
		}
	}
}
