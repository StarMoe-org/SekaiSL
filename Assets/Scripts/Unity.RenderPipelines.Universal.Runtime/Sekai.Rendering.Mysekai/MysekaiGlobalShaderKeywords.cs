using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaiGlobalShaderKeywords
	{
		public static readonly global::UnityEngine.Rendering.GlobalKeyword USE_MYSEKAI_SHADER_DEBUG;

		static MysekaiGlobalShaderKeywords()
		{
			global::UnityEngine.Rendering.GlobalKeyword globalKeyword = default;
			USE_MYSEKAI_SHADER_DEBUG = new global::UnityEngine.Rendering.GlobalKeyword("_USE_MYSEKAI_SHADER_DEBUG");
		}
	}
}
