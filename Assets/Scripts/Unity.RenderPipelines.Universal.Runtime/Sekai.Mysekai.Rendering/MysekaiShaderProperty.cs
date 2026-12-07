using UnityEngine;

namespace Sekai.Mysekai.Rendering
{
	public static class MysekaiShaderProperty
	{
		public static int CreateProperty(string name)
		{
			return global::UnityEngine.Shader.PropertyToID(name);
		}

		public static bool TryGetPropertyName(int nameId, out string name)
		{
			name = "";
			return false;
		}
	}
}
