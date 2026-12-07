using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.AddComponentMenu("Rendering/2D/Composite Shadow Caster 2D")]
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering.Universal")]
	[global::UnityEngine.ExecuteInEditMode]
	public class CompositeShadowCaster2D : ShadowCasterGroup2D
	{
		protected void OnEnable()
		{
			ShadowCasterGroup2DManager.AddGroup(this);
		}

		protected void OnDisable()
		{
			ShadowCasterGroup2DManager.RemoveGroup(this);
		}
	}
}
