using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaiLightSettings
	{
		public static global::UnityEngine.Vector3 DirectionalLightVector = new global::UnityEngine.Vector3
		{
			y = 1f
		};

		public static global::UnityEngine.Color CharacterDirectionalLightColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static global::UnityEngine.Color PhenomenaDirectionalLightColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static global::UnityEngine.Color CharacterSkinShadeColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		public static global::UnityEngine.Color CharacterBodyShadeColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		public static global::UnityEngine.Color PhenomenaShadeColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		public static global::UnityEngine.Color DropShadowColor1 = new global::UnityEngine.Color
		{
			a = 0.3f
		};

		public static global::UnityEngine.Color DropShadowColor2 = new global::UnityEngine.Color
		{
			a = 0.3f
		};

		public static float DropShadowEdgeSmoothness = 1f;

		public static global::UnityEngine.Color Object3DPreviewLightColor { get; set; }

		public static global::UnityEngine.Color Object3DPreviewShadeColor { get; set; }

		public static global::UnityEngine.Vector3 Object3DPreviewLightDirection { get; set; }
	}
}
