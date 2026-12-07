#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double acos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float atan2f(float y, float x);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern void sincosf(float value, ref float sine, ref float cosine);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float ldexpf(float value, int exponent);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float powf(float value, float power);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double sin(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double asin(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double atan2(double y, double x);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern void sincos(double value, ref double sine, ref double cosine);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double tan(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float acosf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float exp2f(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float cosf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float tanf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float expf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double atan(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float atanf(float value);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static double acos(double value) => global::System.Math.Acos(value);
        public static float atan2f(float y, float x) => global::System.MathF.Atan2(y, x);
        public static void sincosf(float value, ref float sine, ref float cosine) { sine = global::System.MathF.Sin(value); cosine = global::System.MathF.Cos(value); }
        public static float ldexpf(float value, int exponent) => (float)(value * global::System.Math.Pow(2, global::System.Math.Max(-512, global::System.Math.Min(512, exponent))));
        public static float powf(float value, float power) => global::System.MathF.Pow(value, power);
        public static double cos(double value) => global::System.Math.Cos(value);
        public static double sin(double value) => global::System.Math.Sin(value);
        public static double asin(double value) => global::System.Math.Asin(value);
        public static double atan2(double y, double x) => global::System.Math.Atan2(y, x);
        public static void sincos(double value, ref double sine, ref double cosine) { sine = global::System.Math.Sin(value); cosine = global::System.Math.Cos(value); }
        public static double tan(double value) => global::System.Math.Tan(value);
        public static float acosf(float value) => global::System.MathF.Acos(value);
        public static float exp2f(float value) => global::System.MathF.Pow(2, value);
        public static float cosf(float value) => global::System.MathF.Cos(value);
        public static float tanf(float value) => global::System.MathF.Tan(value);
        public static float expf(float value) => global::System.MathF.Exp(value);
        public static double atan(double value) => global::System.Math.Atan(value);
        public static float atanf(float value) => global::System.MathF.Atan(value);
    }
}
#endif
