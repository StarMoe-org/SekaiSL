using System;
using ReSekai.Decompiler;

namespace CP
{
	public static class CameraAspectUtility
	{
		public static float CalculateFOV(float verticalFOV, float targetAspect, float currentAspect)
		{
			float num = global::ReSekai.Decompiler.NativeImports.atanf(global::ReSekai.Decompiler.NativeImports.tanf(verticalFOV * 0.5f * ((float)3.141592653589793 / 180f)) * targetAspect);
			float num2 = global::ReSekai.Decompiler.NativeImports.atanf(global::ReSekai.Decompiler.NativeImports.tanf((num + num) * 57.29578f * 0.5f * ((float)3.141592653589793 / 180f)) / currentAspect);
			return (num2 + num2) * 57.29578f;
		}

		public static float CalculateVertical2HorizontalFOV(float verticalFOV, float aspect)
		{
			float num = global::ReSekai.Decompiler.NativeImports.atanf(global::ReSekai.Decompiler.NativeImports.tanf(verticalFOV * 0.5f * ((float)3.141592653589793 / 180f)) * aspect);
			return (num + num) * 57.29578f;
		}

		public static float CalculateHorizontal2VerticalFOV(float horizontalFOV, float aspect)
		{
			float num = global::ReSekai.Decompiler.NativeImports.atanf(global::ReSekai.Decompiler.NativeImports.tanf(horizontalFOV * 0.5f * ((float)3.141592653589793 / 180f)) / aspect);
			return (num + num) * 57.29578f;
		}

		public static float CalculateVerticalPositionOffset(float baseFov, float targetFov, float dist)
		{
			return -(global::ReSekai.Decompiler.NativeImports.tanf(targetFov * 0.5f * ((float)3.141592653589793 / 180f)) - global::ReSekai.Decompiler.NativeImports.tanf(baseFov * 0.5f * ((float)3.141592653589793 / 180f))) * dist;
		}
	}
}
