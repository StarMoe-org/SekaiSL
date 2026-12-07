using System;
using System.Linq;

namespace UnityEngine.Rendering.Universal
{
	internal static class CameraTypeUtility
	{
		private static string[] s_CameraTypeNames = global::System.Enum.GetNames(typeof(CameraRenderType)).ToArray();

		public static string GetName(this CameraRenderType type)
		{
			long num = (((uint)type >> 31 << 31 != 0) ? 0L : ((s_CameraTypeNames.Length <= (int)type) ? 0L : ((uint)type)));
			return s_CameraTypeNames[(nint)num];
		}
	}
}
