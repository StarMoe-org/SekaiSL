#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double fmod(double value, double divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double log10(double value);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static double fmod(double value, double divisor) => value % divisor;
        public static double log10(double value) => global::System.Math.Log10(value);
    }
}
#endif
