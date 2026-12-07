using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SekaiGlobalSettings : global::UnityEngine.MonoBehaviour
	{
		public enum GraphicsQuality
		{
			High = 500,
			Middle = 300,
			Low = 100
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color fogColor = default;

		[global::UnityEngine.SerializeField]
		private float fogStart;

		[global::UnityEngine.SerializeField]
		private float fogEnd;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private float intensity = 1f;

		[global::UnityEngine.SerializeField]
		private GraphicsQuality quality = GraphicsQuality.Middle;

		public global::UnityEngine.Color FogColor
		{
			get
			{
				return fogColor;
			}
			set
			{
				fogColor = value;
			}
		}

		public float FogStart
		{
			get
			{
				return fogStart;
			}
			set
			{
				fogStart = value;
			}
		}

		public float FogEnd
		{
			get
			{
				return fogEnd;
			}
			set
			{
				fogEnd = value;
			}
		}

		public float Intensity
		{
			get
			{
				return intensity;
			}
			set
			{
				intensity = value;
			}
		}

		public GraphicsQuality Quality
		{
			get
			{
				return quality;
			}
			set
			{
				quality = value;
			}
		}

		private void Update()
		{
			global::UnityEngine.Shader.globalMaximumLOD = (int)quality;
			float num = fogStart;
			float num2 = fogEnd;
			int sEKAI_FOG_FACTOR_ID = global::Sekai.ShaderPropertyID.SEKAI_FOG_FACTOR_ID;
			float x;
			float y;
			if (num < num2)
			{
				float num3 = fogStart;
				float num4 = fogEnd;
				x = num4 / (num4 - num3);
				y = 1f / (num4 - num3);
			}
			else
			{
				x = 1f;
				y = 0f;
			}
			global::UnityEngine.Shader.SetGlobalVector(sEKAI_FOG_FACTOR_ID, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			global::UnityEngine.Shader.SetGlobalColor(global::Sekai.ShaderPropertyID.SEKAI_FOG_COLOR_ID, fogColor);
			global::UnityEngine.Shader.SetGlobalFloat(global::Sekai.ShaderPropertyID.SEKAI_ALL_LIGHT_INTENSITY_ID, intensity);
		}

		public void ResetFog()
		{
			fogColor = default;
			fogStart = 0f;
			fogEnd = 0f;
		}
	}
}
