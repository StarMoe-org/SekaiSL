#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double acos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float exp2f(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float sinf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float cosf(float value);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static double acos(double value) => global::System.Math.Acos(value);
        public static float exp2f(float value) => global::System.MathF.Pow(2, value);
        public static float sinf(float value) => global::System.MathF.Sin(value);
        public static float cosf(float value) => global::System.MathF.Cos(value);
    }
}
#endif
