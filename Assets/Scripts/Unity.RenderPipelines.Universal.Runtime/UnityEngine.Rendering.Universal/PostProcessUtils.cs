using System;

namespace UnityEngine.Rendering.Universal
{
	public static class PostProcessUtils
	{
		private static class ShaderConstants
		{
			public static readonly int _Grain_Texture = global::UnityEngine.Shader.PropertyToID("_Grain_Texture");

			public static readonly int _Grain_Params = global::UnityEngine.Shader.PropertyToID("_Grain_Params");

			public static readonly int _Grain_TilingParams = global::UnityEngine.Shader.PropertyToID("_Grain_TilingParams");

			public static readonly int _BlueNoise_Texture = global::UnityEngine.Shader.PropertyToID("_BlueNoise_Texture");

			public static readonly int _Dithering_Params = global::UnityEngine.Shader.PropertyToID("_Dithering_Params");

			public static readonly int _SourceSize = global::UnityEngine.Shader.PropertyToID("_SourceSize");
		}

		[global::System.ObsoleteAttribute("This method is obsolete. Use ConfigureDithering override that takes camera pixel width and height instead.")]
		public static int ConfigureDithering(PostProcessData data, int index, global::UnityEngine.Camera camera, global::UnityEngine.Material material)
		{
			return ConfigureDithering(data, index, camera.pixelWidth, camera.pixelHeight, material);
		}

		public static int ConfigureDithering(PostProcessData data, int index, int cameraPixelWidth, int cameraPixelHeight, global::UnityEngine.Material material)
		{
			global::UnityEngine.Texture2D[] blueNoise16LTex = data.textures.blueNoise16LTex;
			if (blueNoise16LTex != null)
			{
				int num = blueNoise16LTex.Length;
				if (num == 0)
				{
					return 0;
				}
				global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
				global::UnityEngine.Random.InitState(global::UnityEngine.Time.frameCount);
				float value = global::UnityEngine.Random.value;
				float value2 = global::UnityEngine.Random.value;
				global::UnityEngine.Random.state = state;
				global::UnityEngine.Texture2D texture2D = blueNoise16LTex[(index + 1 < num) ? (index + 1) : 0];
				material.SetTexture(ShaderConstants._BlueNoise_Texture, texture2D);
				int dithering_Params = ShaderConstants._Dithering_Params;
				int width = texture2D.width;
				int height = texture2D.height;
				material.SetVector(dithering_Params, new global::UnityEngine.Vector4
				{
					x = (float)cameraPixelWidth / (float)width,
					y = (float)cameraPixelHeight / (float)height,
					z = value,
					w = value2
				});
				return (index + 1 < num) ? (index + 1) : 0;
			}
			return 0;
		}

		[global::System.ObsoleteAttribute("This method is obsolete. Use ConfigureFilmGrain override that takes camera pixel width and height instead.")]
		public static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, global::UnityEngine.Camera camera, global::UnityEngine.Material material)
		{
			ConfigureFilmGrain(data, settings, camera.pixelWidth, camera.pixelHeight, material);
		}

		public static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, int cameraPixelWidth, int cameraPixelHeight, global::UnityEngine.Material material)
		{
			global::UnityEngine.Texture texture = settings.texture.value;
			if (settings.type.value != FilmGrainLookup.Custom)
			{
				PostProcessData.TextureResources textures = data.textures;
				FilmGrainLookupParameter type = settings.type;
				texture = textures.filmGrainTex[(int)type.value];
			}
			global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
			global::UnityEngine.Random.InitState(global::UnityEngine.Time.frameCount);
			float z = global::UnityEngine.Random.value;
			float w = global::UnityEngine.Random.value;
			global::UnityEngine.Random.state = state;
			float x;
			float y;
			if (texture == null)
			{
				x = global::UnityEngine.Vector4.zero.x;
				y = global::UnityEngine.Vector4.zero.y;
				z = global::UnityEngine.Vector4.zero.z;
				w = global::UnityEngine.Vector4.zero.w;
			}
			else
			{
				int width = texture.width;
				int height = texture.height;
				x = (float)cameraPixelWidth / (float)width;
				y = (float)cameraPixelHeight / (float)height;
			}
			material.SetTexture(ShaderConstants._Grain_Texture, texture);
			global::UnityEngine.Rendering.ClampedFloatParameter intensity = settings.intensity;
			int grain_Params = ShaderConstants._Grain_Params;
			float value = intensity.value;
			float value2 = settings.response.value;
			material.SetVector(grain_Params, new global::UnityEngine.Vector4
			{
				x = value * 4f,
				y = value2
			});
			material.SetVector(ShaderConstants._Grain_TilingParams, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			});
		}

		internal static void SetSourceSize(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor desc)
		{
			float num2;
			float num3;
			if (!((global::UnityEngine.RenderTextureDescriptor)desc).useDynamicScale)
			{
				float num = desc.width;
				num2 = desc.height;
				num3 = num;
			}
			else
			{
				float widthScaleFactor = global::UnityEngine.ScalableBufferManager.widthScaleFactor;
				float heightScaleFactor = global::UnityEngine.ScalableBufferManager.heightScaleFactor;
				float num4 = widthScaleFactor * (float)desc.width;
				num2 = heightScaleFactor * (float)desc.height;
				num3 = num4;
			}
			cmd.SetGlobalVector(ShaderConstants._SourceSize, new global::UnityEngine.Vector4
			{
				x = num3,
				y = num2,
				z = 1f / num3,
				w = 1f / num2
			});
		}
	}
}
