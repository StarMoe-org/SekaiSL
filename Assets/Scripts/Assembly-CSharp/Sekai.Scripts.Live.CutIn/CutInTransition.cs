using UnityEngine;

namespace Sekai.Scripts.Live.CutIn
{
	public class CutInTransition
	{
		private static CutInTransition _cutInTransition;

		public global::UnityEngine.Color Color;

		public float Transition;

		public static CutInTransition Instance
		{
			get
			{
				CutInTransition cutInTransition = _cutInTransition;
				if (cutInTransition == null)
				{
					_cutInTransition = new CutInTransition();
					cutInTransition = _cutInTransition;
				}
				return cutInTransition;
			}
		}

		public void Initialize()
		{
			Transition = 0f;
			Color = new global::UnityEngine.Color
			{
				a = 1f
			};
		}

		public void ApplyMaterialProperty(global::UnityEngine.Material material)
		{
			material.SetColor(global::Sekai.ShaderPropertyID.CUTIN_TRANSITION_COLOR_ID, Color);
			material.SetFloat(global::Sekai.ShaderPropertyID.CUTIN_TRANSITION_ID, Transition);
		}
	}
}
