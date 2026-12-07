using UnityEngine;

namespace Sekai.Core
{
	public static class ReflectionColorBlendShaderPropertyId
	{
		public static readonly int StencilPassOperationId = global::UnityEngine.Shader.PropertyToID("_StencilPassOperation");

		public static readonly int ReflectionCasterSrcBlendId = global::UnityEngine.Shader.PropertyToID("_ReflectionCasterSrcBlend");

		public static readonly int ReflectionCasterDstBlendId = global::UnityEngine.Shader.PropertyToID("_ReflectionCasterDstBlend");

		public static readonly int BlendModeId = global::UnityEngine.Shader.PropertyToID("_BlendMode");

		public static readonly int ReflectionBlendColorId = global::UnityEngine.Shader.PropertyToID("_ReflectionBlendColor");
	}
}
