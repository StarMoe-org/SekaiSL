using System;

namespace UnityEngine.Rendering
{
	public static class HDROutputUtils
	{
		[global::System.FlagsAttribute]
		public enum Operation
		{
			None = 0,
			ColorConversion = 1,
			ColorEncoding = 2
		}

		public struct HDRDisplayInformation
		{
			public int maxFullFrameToneMapLuminance;

			public int maxToneMapLuminance;

			public int minToneMapLuminance;

			public float paperWhiteNits;

			public HDRDisplayInformation(int maxFullFrameToneMapLuminance, int maxToneMapLuminance, int minToneMapLuminance, float hdrPaperWhiteNits)
			{
				this.maxFullFrameToneMapLuminance = maxFullFrameToneMapLuminance;
				this.maxToneMapLuminance = maxToneMapLuminance;
				this.minToneMapLuminance = minToneMapLuminance;
				this.paperWhiteNits = hdrPaperWhiteNits;
			}
		}

		public static class ShaderKeywords
		{
			public const string HDR_COLORSPACE_CONVERSION = "HDR_COLORSPACE_CONVERSION";

			public const string HDR_ENCODING = "HDR_ENCODING";

			public const string HDR_COLORSPACE_CONVERSION_AND_ENCODING = "HDR_COLORSPACE_CONVERSION_AND_ENCODING";

			public const string HDR_INPUT = "HDR_INPUT";

			internal static readonly ShaderKeyword HDRColorSpaceConversion;

			internal static readonly ShaderKeyword HDREncoding;

			internal static readonly ShaderKeyword HDRColorSpaceConversionAndEncoding;

			internal static readonly ShaderKeyword HDRInput;

			static ShaderKeywords()
			{
				ShaderKeyword shaderKeyword = default;
				HDRColorSpaceConversion = new ShaderKeyword("HDR_COLORSPACE_CONVERSION");
				ShaderKeyword shaderKeyword2 = default;
				HDREncoding = new ShaderKeyword("HDR_ENCODING");
				ShaderKeyword shaderKeyword3 = default;
				HDRColorSpaceConversionAndEncoding = new ShaderKeyword("HDR_COLORSPACE_CONVERSION_AND_ENCODING");
				ShaderKeyword shaderKeyword4 = default;
				HDRInput = new ShaderKeyword("HDR_INPUT");
			}
		}

		private static class ShaderPropertyId
		{
			public static readonly int hdrColorSpace = global::UnityEngine.Shader.PropertyToID("_HDRColorspace");

			public static readonly int hdrEncoding = global::UnityEngine.Shader.PropertyToID("_HDREncoding");
		}

		public static bool GetColorSpaceForGamut(global::UnityEngine.ColorGamut gamut, out int colorspace)
		{
			if (global::UnityEngine.ColorGamutUtility.GetWhitePoint(gamut) != global::UnityEngine.WhitePoint.D65)
			{
				object[] array = new object[1];
				string text = gamut.ToString();
				string format;
				if (text != null)
				{
					array[0] = text;
					format = "{0} white point is currently unsupported for outputting to HDR.";
				}
				else
				{
					array[0] = text;
					format = "{0} white point is currently unsupported for outputting to HDR.";
				}
				global::UnityEngine.Debug.LogWarningFormat(format, array);
				colorspace = -1;
				return false;
			}
			global::UnityEngine.ColorPrimaries colorPrimaries = global::UnityEngine.ColorGamutUtility.GetColorPrimaries(gamut);
			switch (colorPrimaries)
			{
			case global::UnityEngine.ColorPrimaries.Rec709:
				colorspace = 0;
				return true;
			default:
			{
				object[] array = new object[1];
				string text2 = gamut.ToString();
				if (text2 != null)
				{
					array[0] = text2;
					global::UnityEngine.Debug.LogWarningFormat("{0} color space is currently unsupported for outputting to HDR.", array);
					colorspace = -1;
					return false;
				}
				array[0] = text2;
				global::UnityEngine.Debug.LogWarningFormat("{0} color space is currently unsupported for outputting to HDR.", array);
				colorspace = -1;
				return false;
			}
			case global::UnityEngine.ColorPrimaries.Rec2020:
				colorspace = (int)colorPrimaries;
				return (byte)(colorPrimaries & (global::UnityEngine.ColorPrimaries)0xFF) != 0;
			case global::UnityEngine.ColorPrimaries.P3:
				colorspace = 2;
				return true;
			}
		}

		public static bool GetColorEncodingForGamut(global::UnityEngine.ColorGamut gamut, out int encoding)
		{
			global::UnityEngine.TransferFunction transferFunction = global::UnityEngine.ColorGamutUtility.GetTransferFunction(gamut);
			if ((uint)transferFunction <= 4u)
			{
				switch (transferFunction)
				{
				case global::UnityEngine.TransferFunction.Gamma22:
					encoding = 4;
					return true;
				case global::UnityEngine.TransferFunction.Linear:
					encoding = 3;
					return true;
				case global::UnityEngine.TransferFunction.PQ:
					encoding = 2;
					return true;
				default:
					encoding = 0;
					return true;
				case global::UnityEngine.TransferFunction.BT1886:
					break;
				}
			}
			object[] array = new object[1];
			string text = gamut.ToString();
			if (text != null)
			{
				array[0] = text;
				global::UnityEngine.Debug.LogWarningFormat("{0} color encoding is currently unsupported for outputting to HDR.", array);
				encoding = -1;
				return false;
			}
			array[0] = text;
			global::UnityEngine.Debug.LogWarningFormat("{0} color encoding is currently unsupported for outputting to HDR.", array);
			encoding = -1;
			return false;
		}

		public static void ConfigureHDROutput(global::UnityEngine.Material material, global::UnityEngine.ColorGamut gamut, Operation operations)
		{
			if (GetColorSpaceForGamut(gamut, out var colorspace) && GetColorEncodingForGamut(gamut, out var encoding))
			{
				material.SetInteger(ShaderPropertyId.hdrColorSpace, colorspace);
				material.SetInteger(ShaderPropertyId.hdrEncoding, encoding);
				CoreUtils.SetKeyword(material, ShaderKeywords.HDRColorSpaceConversionAndEncoding.name, (operations & (Operation.ColorConversion | Operation.ColorEncoding)) == (Operation.ColorConversion | Operation.ColorEncoding));
				CoreUtils.SetKeyword(material, ShaderKeywords.HDREncoding.name, (operations & Operation.ColorConversion) == 0 && (((uint)operations >> 1) & 1) != 0);
				CoreUtils.SetKeyword(material, ShaderKeywords.HDRColorSpaceConversion.name, (operations & Operation.ColorConversion) != 0 && (((uint)operations >> 1) & 1) << 1 == 0);
				CoreUtils.SetKeyword(material, ShaderKeywords.HDRInput.name, operations == Operation.None);
			}
		}

		public static void ConfigureHDROutput(global::UnityEngine.MaterialPropertyBlock properties, global::UnityEngine.ColorGamut gamut)
		{
			if (GetColorSpaceForGamut(gamut, out var colorspace) && GetColorEncodingForGamut(gamut, out var encoding))
			{
				properties.SetInteger(ShaderPropertyId.hdrColorSpace, colorspace);
				properties.SetInteger(ShaderPropertyId.hdrEncoding, encoding);
			}
		}

		public static void ConfigureHDROutput(global::UnityEngine.Material material, Operation operations)
		{
			CoreUtils.SetKeyword(material, ShaderKeywords.HDRColorSpaceConversionAndEncoding.name, (operations & (Operation.ColorConversion | Operation.ColorEncoding)) == (Operation.ColorConversion | Operation.ColorEncoding));
			CoreUtils.SetKeyword(material, ShaderKeywords.HDREncoding.name, (operations & Operation.ColorConversion) == 0 && (((uint)operations >> 1) & 1) != 0);
			CoreUtils.SetKeyword(material, ShaderKeywords.HDRColorSpaceConversion.name, (operations & Operation.ColorConversion) != 0 && (((uint)operations >> 1) & 1) << 1 == 0);
			CoreUtils.SetKeyword(material, ShaderKeywords.HDRInput.name, operations == Operation.None);
		}

		public static void ConfigureHDROutput(global::UnityEngine.ComputeShader computeShader, global::UnityEngine.ColorGamut gamut, Operation operations)
		{
			if (GetColorSpaceForGamut(gamut, out var colorspace) && GetColorEncodingForGamut(gamut, out var encoding))
			{
				computeShader.SetInt(ShaderPropertyId.hdrColorSpace, colorspace);
				computeShader.SetInt(ShaderPropertyId.hdrEncoding, encoding);
				CoreUtils.SetKeyword(computeShader, ShaderKeywords.HDRColorSpaceConversionAndEncoding.name, (operations & (Operation.ColorConversion | Operation.ColorEncoding)) == (Operation.ColorConversion | Operation.ColorEncoding));
				CoreUtils.SetKeyword(computeShader, ShaderKeywords.HDREncoding.name, (operations & Operation.ColorConversion) == 0 && (((uint)operations >> 1) & 1) != 0);
				CoreUtils.SetKeyword(computeShader, ShaderKeywords.HDRColorSpaceConversion.name, (operations & Operation.ColorConversion) != 0 && (((uint)operations >> 1) & 1) << 1 == 0);
				CoreUtils.SetKeyword(computeShader, ShaderKeywords.HDRInput.name, operations == Operation.None);
			}
		}

		public static bool IsShaderVariantValid(ShaderKeywordSet shaderKeywordSet, bool isHDREnabled)
		{
			ShaderKeyword hDREncoding = ShaderKeywords.HDREncoding;
			ShaderKeywordSet shaderKeywordSet2 = shaderKeywordSet;
			return (((shaderKeywordSet2.IsEnabled(hDREncoding) || shaderKeywordSet2.IsEnabled(ShaderKeywords.HDRColorSpaceConversion) || shaderKeywordSet2.IsEnabled(ShaderKeywords.HDRColorSpaceConversionAndEncoding) || shaderKeywordSet2.IsEnabled(ShaderKeywords.HDRInput)) ? 1 : 0) & ~(isHDREnabled ? 1 : 0)) == 0;
		}
	}
}
