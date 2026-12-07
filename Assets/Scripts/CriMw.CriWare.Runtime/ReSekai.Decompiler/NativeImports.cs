#if UNITY_ANDROID && !UNITY_EDITOR
#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double fmod(double value, double divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float logf(float value);
	}
}

#endif
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static double fmod(double value, double divisor) => value % divisor;
        public static float logf(float value) => global::System.MathF.Log(value);
    }
}
#endif
