namespace UnityEngine.Rendering
{
	internal static class ColorSpaceUtils
	{
		public static readonly global::UnityEngine.Matrix4x4 Rec709ToRec2020Mat;

		public static readonly global::UnityEngine.Matrix4x4 Rec709ToP3D65Mat;

		public static readonly global::UnityEngine.Matrix4x4 Rec2020ToRec709Mat;

		public static readonly global::UnityEngine.Matrix4x4 Rec2020ToP3D65Mat;

		public static readonly global::UnityEngine.Matrix4x4 P3D65ToRec2020Mat;

		static ColorSpaceUtils()
		{
			global::UnityEngine.Matrix4x4 rec709ToRec2020Mat = default;
			rec709ToRec2020Mat = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
			{
				x = 0.627402f,
				y = 0.069095f,
				z = 0.016394f
			}, new global::UnityEngine.Vector4
			{
				x = 0.329292f,
				y = 0.919544f,
				z = 0.088028f
			}, new global::UnityEngine.Vector4
			{
				x = 0.043306f,
				y = 0.01136f,
				z = 0.895578f
			}, default);
			Rec709ToRec2020Mat = rec709ToRec2020Mat;
			global::UnityEngine.Matrix4x4 rec709ToP3D65Mat = default;
			rec709ToP3D65Mat = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
			{
				x = 0.822462f,
				y = 0.033194f,
				z = 0.017083f
			}, new global::UnityEngine.Vector4
			{
				x = 0.177538f,
				y = 0.966806f,
				z = 0.072397f
			}, new global::UnityEngine.Vector4
			{
				z = 0.91052f
			}, default);
			Rec709ToP3D65Mat = rec709ToP3D65Mat;
			global::UnityEngine.Matrix4x4 rec2020ToRec709Mat = default;
			rec2020ToRec709Mat = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
			{
				x = 1.660496f,
				y = -0.124547f,
				z = -0.018154f
			}, new global::UnityEngine.Vector4
			{
				x = -0.587656f,
				y = 1.132895f,
				z = -0.100597f
			}, new global::UnityEngine.Vector4
			{
				x = -0.07284f,
				y = -0.008348f,
				z = 1.118751f
			}, default);
			Rec2020ToRec709Mat = rec2020ToRec709Mat;
			global::UnityEngine.Matrix4x4 rec2020ToP3D65Mat = default;
			rec2020ToP3D65Mat = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
			{
				x = 1.343578f,
				y = -0.065298f,
				z = 0.002822f
			}, new global::UnityEngine.Vector4
			{
				x = -0.28218f,
				y = 1.075788f,
				z = -0.019599f
			}, new global::UnityEngine.Vector4
			{
				x = -0.0613986f,
				y = -0.010491f,
				z = 1.016777f
			}, default);
			Rec2020ToP3D65Mat = rec2020ToP3D65Mat;
			global::UnityEngine.Matrix4x4 p3D65ToRec2020Mat = default;
			p3D65ToRec2020Mat = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
			{
				x = 0.753833f,
				y = 0.045744f,
				z = -0.00121f
			}, new global::UnityEngine.Vector4
			{
				x = 0.198597f,
				y = 0.941777f,
				z = 0.017602f
			}, new global::UnityEngine.Vector4
			{
				x = 0.04757f,
				y = 0.012479f,
				z = 0.983609f
			}, default);
			P3D65ToRec2020Mat = p3D65ToRec2020Mat;
		}
	}
}
