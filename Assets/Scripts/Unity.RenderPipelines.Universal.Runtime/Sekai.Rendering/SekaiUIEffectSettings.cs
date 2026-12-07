using System.Collections.Generic;

namespace Sekai.Rendering
{
	public static class SekaiUIEffectSettings
	{
		private static global::System.Collections.Generic.List<global::Sekai.Rendering.SekaiUIEffectParameter> parameters = new global::System.Collections.Generic.List<global::Sekai.Rendering.SekaiUIEffectParameter>();

		public static readonly SekaiUIBlurParameter Blur = new SekaiUIBlurParameter();

		public static global::System.Collections.Generic.IReadOnlyList<global::Sekai.Rendering.SekaiUIEffectParameter> Parameters => parameters;

		public static void SetParameters(global::System.Collections.Generic.List<global::Sekai.Rendering.SekaiUIEffectParameter> parameters)
		{
			SekaiUIEffectSettings.parameters = parameters;
		}
	}
}
