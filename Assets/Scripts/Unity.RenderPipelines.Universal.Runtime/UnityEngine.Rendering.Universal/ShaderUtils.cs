using System;
using System.Linq;

namespace UnityEngine.Rendering.Universal
{
	public static class ShaderUtils
	{
		private static readonly string[] s_ShaderPaths = new string[11]
		{
			"Universal Render Pipeline/Lit", "Universal Render Pipeline/Simple Lit", "Universal Render Pipeline/Unlit", "Universal Render Pipeline/Terrain/Lit", "Universal Render Pipeline/Particles/Lit", "Universal Render Pipeline/Particles/Simple Lit", "Universal Render Pipeline/Particles/Unlit", "Universal Render Pipeline/Baked Lit", "Universal Render Pipeline/Nature/SpeedTree7", "Universal Render Pipeline/Nature/SpeedTree7 Billboard",
			"Universal Render Pipeline/Nature/SpeedTree8_PBRLit"
		};

		public static string GetShaderPath(ShaderPathID id)
		{
			int num = s_ShaderPaths.Length;
			if (num > (int)id && num >= 1 && (uint)id >> 31 << 31 == 0)
			{
				return s_ShaderPaths[(int)id];
			}
			global::UnityEngine.Debug.LogError("Trying to access universal shader path out of bounds: (" + id.ToString() + ": " + (int)id + ")");
			return "";
		}

		public static ShaderPathID GetEnumFromPath(string path)
		{
			return (ShaderPathID)global::System.Array.FindIndex(s_ShaderPaths, (string m) => m == path);
		}

		public static bool IsLWShader(global::UnityEngine.Shader shader)
		{
			return s_ShaderPaths.Contains(shader.name);
		}
	}
}
