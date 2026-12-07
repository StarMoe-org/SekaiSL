namespace Sekai.Rendering
{
	public static class SekaiShaderTag
	{
		private const string Default = "SRPDefaultUnlit";

		private const string OpaqueOutline = "SekaiOutline";

		private const string OpaqueReflection = "SekaiReflection";

		private const string TransparentBase = "SekaiTransparentBase";

		private const string TransparentOutline = "SekaiTransparentOutline";

		private const string TransparentReflection = "SekaiTransparentReflection";

		private const string MeshFlarePara = "SekaiMeshFlarePara";

		private const string Monitor = "SekaiMonitor";

		private const string Eyelash = "SekaiEyelash";

		public static string GetTag(SekaiShaderTagType shaderTagType)
		{
			if ((uint)(shaderTagType + -1) <= 7u)
			{
				return shaderTagType switch
				{
					SekaiShaderTagType.OpaqueOutline => "SekaiOutline", 
					SekaiShaderTagType.OpaqueReflection => "SekaiReflection", 
					SekaiShaderTagType.TransparentBase => "SekaiTransparentBase", 
					SekaiShaderTagType.TransparentOutline => "SekaiTransparentOutline", 
					SekaiShaderTagType.TransparentReflection => "SekaiTransparentReflection", 
					SekaiShaderTagType.MeshFlarePara => "SRPDefaultUnlit", 
					SekaiShaderTagType.Monitor => "SekaiMonitor", 
					_ => "SekaiEyelash", 
				};
			}
			return "SRPDefaultUnlit";
		}

		public static string GetBeforePostProcessTag(SekaiShaderTagType shaderTagType)
		{
			return (shaderTagType != SekaiShaderTagType.MeshFlarePara) ? "SRPDefaultUnlit" : "SekaiMeshFlarePara";
		}
	}
}
