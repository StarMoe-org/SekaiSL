#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static float fmodf(float value, float divisor) => value % divisor;
    }
}
#endif
