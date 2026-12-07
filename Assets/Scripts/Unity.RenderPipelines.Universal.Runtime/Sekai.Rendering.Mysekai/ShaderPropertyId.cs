using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	internal static class ShaderPropertyId
	{
		public static readonly int DirectionalLightVector = global::UnityEngine.Shader.PropertyToID("_GlobalDirectionalLightVector");

		public static readonly int CharacterDirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_GlobalCharacterDirectionalLightColor");

		public static readonly int CharacterShadeColor = global::UnityEngine.Shader.PropertyToID("_GlobalCharacterShadeColor");

		public static readonly int PhenomenaDirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_GlobalPhenomenaDirectionalLightColor");

		public static readonly int PhenomenaShadeColor = global::UnityEngine.Shader.PropertyToID("_GlobalPhenomenaShadeColor");

		public static readonly int DropShadowColor1 = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowColor1");

		public static readonly int DropShadowColor2 = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowColor2");

		public static readonly int DropShadowEdgeSmoothness = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowEdgeSmoothness");

		public static readonly int CameraDepthTexture = global::UnityEngine.Shader.PropertyToID("_CameraDepthTexture");

		public static readonly int CameraColorTexture = global::UnityEngine.Shader.PropertyToID("_CameraColorTexture");

		public static readonly int GodRayColorBuffer = global::UnityEngine.Shader.PropertyToID("_GodRayColorBuffer");
	}
}
