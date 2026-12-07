using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Color Lookup", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ColorLookup : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("A 2D Lookup Texture (LUT) to use for color grading.")]
		public global::UnityEngine.Rendering.TextureParameter texture = new global::UnityEngine.Rendering.TextureParameter(null);

		[global::UnityEngine.TooltipAttribute("How much of the lookup texture will contribute to the color grading effect.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter contribution = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public bool IsActive()
		{
			if (contribution.value > 0f)
			{
				return ValidateLUT();
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			return true;
		}

		public bool ValidateLUT()
		{
			UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
			if (!(asset == null) && !(texture.value == null))
			{
				global::UnityEngine.Rendering.TextureParameter textureParameter = texture;
				int colorGradingLutSize = asset.colorGradingLutSize;
				if (textureParameter.value.height == colorGradingLutSize)
				{
					global::UnityEngine.Texture value = texture.value;
					if (value is not null)
					{
						if (!(value is global::UnityEngine.Texture2D))
						{
							if (value is global::UnityEngine.RenderTexture && value is global::UnityEngine.RenderTexture { dimension: var dimension } renderTexture && dimension == global::UnityEngine.Rendering.TextureDimension.Tex2D && renderTexture.width == colorGradingLutSize * colorGradingLutSize)
							{
								return !renderTexture.sRGB;
							}
						}
						else
						{
							global::UnityEngine.Texture2D texture2D = value as global::UnityEngine.Texture2D;
							if (texture2D.width == colorGradingLutSize * colorGradingLutSize)
							{
								return !global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsSRGBFormat(texture2D.graphicsFormat);
							}
						}
					}
				}
			}
			return false;
		}
	}
}
