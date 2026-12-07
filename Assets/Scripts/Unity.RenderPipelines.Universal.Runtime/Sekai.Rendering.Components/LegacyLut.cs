using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/LUT")]
	public class LegacyLut : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.TextureParameter frontTex = new global::UnityEngine.Rendering.TextureParameter(null);

		public global::UnityEngine.Rendering.TextureParameter backTex = new global::UnityEngine.Rendering.TextureParameter(null);

		public global::UnityEngine.Rendering.FloatParameter frontBlend = new global::UnityEngine.Rendering.FloatParameter(0f);

		public global::UnityEngine.Rendering.FloatParameter backBlend = new global::UnityEngine.Rendering.FloatParameter(0f);

		public global::UnityEngine.Rendering.Vector2Parameter frontPoint = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public global::UnityEngine.Rendering.Vector2Parameter frontNonPoint = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public global::UnityEngine.Rendering.Vector2Parameter backPoint = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public global::UnityEngine.Rendering.Vector2Parameter backNonPoint = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public override bool IsActive()
		{
			return isActive = (frontTex.value != null && frontBlend.value > 0f) || (backTex.value != null && backBlend.value > 0f);
		}
	}
}
