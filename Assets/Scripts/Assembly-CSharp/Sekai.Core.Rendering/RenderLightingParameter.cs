using UnityEngine;

namespace Sekai.Core.Rendering
{
	public class RenderLightingParameter
	{
		public float GlobalScreenFade { get; set; }

		public global::UnityEngine.Color GlobalScreenFadeColor { get; set; }

		public float GlobalIntensity { get; set; }

		public global::UnityEngine.Vector2 FogFactor { get; set; }

		public global::UnityEngine.Color FogColor { get; set; }

		public global::UnityEngine.Vector2 HeightFogFactor { get; set; }

		public global::UnityEngine.Color HeightFogColor { get; set; }

		public global::UnityEngine.Vector3 DirectionalLightVector { get; set; }

		public global::UnityEngine.Color AmbientLightColor { get; set; }

		public float AmbientLightIntensity { get; set; }

		public global::UnityEngine.Vector4[] StagePointLightColorArray { get; } = new global::UnityEngine.Vector4[3];

		public global::UnityEngine.Vector4[] StagePointLightPositionArray { get; } = new global::UnityEngine.Vector4[3];

		public global::UnityEngine.Vector4[] StagePointLightNearFarArray { get; } = new global::UnityEngine.Vector4[3];

		public global::UnityEngine.Vector4[] CharacterAmbientLightColorArray { get; } = new global::UnityEngine.Vector4[10];

		public float[] CharacterAmbientLightIntensityArray { get; } = new float[10];

		public float[] CharacterAmbientLightBrightnessArray { get; } = new float[10];

		public global::UnityEngine.Color CharacterRimColor { get; set; }

		public global::UnityEngine.Vector3 CharacterRimVector { get; set; }

		public float CharacterRimIntensity { get; set; }

		public float CharacterRimBrightness { get; set; }

		public global::UnityEngine.Vector3 FlareLightPosition { get; set; }

		public global::UnityEngine.Color FlareLightColor { get; set; }

		public float FlareLightSize { get; set; }

		public global::UnityEngine.Texture3D Lut3DTexture { get; set; }

		public float LutBlend { get; set; }

		public global::UnityEngine.Vector2 LutPoint { get; set; }

		public global::UnityEngine.Vector2 NonLutPoint { get; set; }

		public bool EnableChromaticAberration { get; set; }

		public int ChromaticAberrationMode { get; set; }

		public global::UnityEngine.Vector2 ChromaticAberrationOffsetR { get; set; }

		public global::UnityEngine.Vector2 ChromaticAberrationOffsetG { get; set; }

		public global::UnityEngine.Vector2 ChromaticAberrationOffsetB { get; set; }

		public float ChromaticAberrationScaleR { get; set; }

		public float ChromaticAberrationScaleG { get; set; }

		public float ChromaticAberrationScaleB { get; set; }

		public bool UseCharacterHsvc { get; set; }

		public float CharacterHue { get; set; }

		public float CharacterSaturation { get; set; }

		public float CharacterValue { get; set; }

		public float CharacterContrast { get; set; }

		public bool UseStageHsvc { get; set; }

		public float StageHue { get; set; }

		public float StageSaturation { get; set; }

		public float StageValue { get; set; }

		public float StageContrast { get; set; }
	}
}
