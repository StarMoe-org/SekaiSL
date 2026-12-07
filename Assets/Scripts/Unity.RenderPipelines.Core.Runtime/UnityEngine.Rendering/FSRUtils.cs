using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	public static class FSRUtils
	{
		private static class ShaderConstants
		{
			public static readonly int _FsrEasuConstants0 = global::UnityEngine.Shader.PropertyToID("_FsrEasuConstants0");

			public static readonly int _FsrEasuConstants1 = global::UnityEngine.Shader.PropertyToID("_FsrEasuConstants1");

			public static readonly int _FsrEasuConstants2 = global::UnityEngine.Shader.PropertyToID("_FsrEasuConstants2");

			public static readonly int _FsrEasuConstants3 = global::UnityEngine.Shader.PropertyToID("_FsrEasuConstants3");

			public static readonly int _FsrRcasConstants = global::UnityEngine.Shader.PropertyToID("_FsrRcasConstants");
		}

		internal const float kMaxSharpnessStops = 2.5f;

		public const float kDefaultSharpnessStops = 0.2f;

		public const float kDefaultSharpnessLinear = 0.92f;

		public static void SetEasuConstants(CommandBuffer cmd, global::UnityEngine.Vector2 inputViewportSizeInPixels, global::UnityEngine.Vector2 inputImageSizeInPixels, global::UnityEngine.Vector2 outputImageSizeInPixels)
		{
			cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants0, new global::UnityEngine.Vector4
			{
				x = inputViewportSizeInPixels.x / outputImageSizeInPixels.x,
				y = inputViewportSizeInPixels.y / outputImageSizeInPixels.y,
				z = inputViewportSizeInPixels.x * 0.5f / outputImageSizeInPixels.x + -0.5f,
				w = inputViewportSizeInPixels.y * 0.5f / outputImageSizeInPixels.y + -0.5f
			});
			cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants1, new global::UnityEngine.Vector4
			{
				x = 1f / inputImageSizeInPixels.x,
				y = 1f / inputImageSizeInPixels.y,
				z = 1f / inputImageSizeInPixels.x,
				w = -1f / inputImageSizeInPixels.y
			});
			cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants2, new global::UnityEngine.Vector4
			{
				x = -1f / inputImageSizeInPixels.x,
				y = 2f / inputImageSizeInPixels.y,
				z = 1f / inputImageSizeInPixels.x,
				w = 2f / inputImageSizeInPixels.y
			});
			cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants3, new global::UnityEngine.Vector4
			{
				x = 0f / inputImageSizeInPixels.x,
				y = 4f / inputImageSizeInPixels.y
			});
		}

		public static void SetRcasConstants(CommandBuffer cmd, float sharpnessStops = 0.2f)
		{
			float num = global::ReSekai.Decompiler.NativeImports.exp2f(-sharpnessStops);
			ushort num2 = global::UnityEngine.Mathf.FloatToHalf(num);
			cmd.SetGlobalVector(ShaderConstants._FsrRcasConstants, new global::UnityEngine.Vector4
			{
				x = num,
				y = global::System.BitConverter.Int32BitsToSingle(num2 | (num2 << 16))
			});
		}

		public static void SetRcasConstantsLinear(CommandBuffer cmd, float sharpnessLinear = 0.92f)
		{
			SetRcasConstants(cmd, (1f - sharpnessLinear) * 2.5f);
		}

		public static bool IsSupported()
		{
			return global::UnityEngine.SystemInfo.graphicsShaderLevel > 44;
		}
	}
}
