using System;
using ReSekai.Decompiler;

namespace CP.Easing
{
	public static class Sign
	{
		private static readonly float HalfPI;

		private static readonly EaseFunc easeIn;

		private static readonly EaseFunc easeOut;

		private static readonly EaseFunc easeInOut;

		static Sign()
		{
			HalfPI = (float)3.141592653589793 / 2f;
			easeIn = EaseIn;
			easeOut = EaseOut;
			easeInOut = EaseInOut;
		}

		public static EaseFunc Get(EasingMode mode)
		{
			return mode switch
			{
				EasingMode.EaseIn => easeIn, 
				EasingMode.EaseOut => easeOut, 
				_ => easeInOut, 
			};
		}

		public static float EaseIn(float t)
		{
			return 1f - global::ReSekai.Decompiler.NativeImports.cosf(HalfPI * t);
		}

		public static float EaseOut(float t)
		{
			return global::ReSekai.Decompiler.NativeImports.sinf(HalfPI * t);
		}

		public static float EaseInOut(float t)
		{
			return (1f - global::ReSekai.Decompiler.NativeImports.cosf(t * (float)3.141592653589793)) * 0.5f;
		}
	}
}
