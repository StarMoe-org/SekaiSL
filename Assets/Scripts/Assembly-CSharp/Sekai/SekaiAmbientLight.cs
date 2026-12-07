using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SekaiAmbientLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color ambientColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float intensity = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private float glowIntensity = 1f;

		public global::UnityEngine.Color AmbientColor
		{
			get
			{
				return ambientColor;
			}
			set
			{
				ambientColor = value;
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

		public float GlowIntensity
		{
			get
			{
				return glowIntensity;
			}
			set
			{
				glowIntensity = value;
			}
		}

		public void Reset()
		{
			intensity = 1f;
			glowIntensity = 1f;
			ambientColor = new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
		}

		private void Update()
		{
			global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyID.SEKAI_AMBIENT_LIGHT_COLOR_ID, ambientColor);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyID.SEKAI_LIGHT_INTENSITY_ID, intensity);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyID.SEKAI_GLOW_LIGHT_INTENSITY_ID, glowIntensity);
		}
	}
}
