#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern void sincosf(float value, ref float sine, ref float cosine);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double acos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double asin(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double sin(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static float fmodf(float value, float divisor) => value % divisor;
        public static void sincosf(float value, ref float sine, ref float cosine) { sine = global::System.MathF.Sin(value); cosine = global::System.MathF.Cos(value); }
        public static double acos(double value) => global::System.Math.Acos(value);
        public static double asin(double value) => global::System.Math.Asin(value);
        public static double sin(double value) => global::System.Math.Sin(value);
        public static double cos(double value) => global::System.Math.Cos(value);
    }
}
#endif
