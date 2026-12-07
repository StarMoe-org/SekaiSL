#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float sinf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float exp2f(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float cosf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float powf(float value, float power);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static float sinf(float value) => global::System.MathF.Sin(value);
        public static float exp2f(float value) => global::System.MathF.Pow(2, value);
        public static float cosf(float value) => global::System.MathF.Cos(value);
        public static float fmodf(float value, float divisor) => value % divisor;
        public static float powf(float value, float power) => global::System.MathF.Pow(value, power);
    }
}
#endif
