using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Color Curves", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ColorCurves : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Affects the luminance across the whole image.")]
		public global::UnityEngine.Rendering.TextureCurveParameter master;

		[global::UnityEngine.TooltipAttribute("Affects the red channel intensity across the whole image.")]
		public global::UnityEngine.Rendering.TextureCurveParameter red;

		[global::UnityEngine.TooltipAttribute("Affects the green channel intensity across the whole image.")]
		public global::UnityEngine.Rendering.TextureCurveParameter green;

		[global::UnityEngine.TooltipAttribute("Affects the blue channel intensity across the whole image.")]
		public global::UnityEngine.Rendering.TextureCurveParameter blue;

		[global::UnityEngine.TooltipAttribute("Shifts the input hue (x-axis) according to the output hue (y-axis).")]
		public global::UnityEngine.Rendering.TextureCurveParameter hueVsHue;

		[global::UnityEngine.TooltipAttribute("Adjusts saturation (y-axis) according to the input hue (x-axis).")]
		public global::UnityEngine.Rendering.TextureCurveParameter hueVsSat;

		[global::UnityEngine.TooltipAttribute("Adjusts saturation (y-axis) according to the input saturation (x-axis).")]
		public global::UnityEngine.Rendering.TextureCurveParameter satVsSat;

		[global::UnityEngine.TooltipAttribute("Adjusts saturation (y-axis) according to the input luminance (x-axis).")]
		public global::UnityEngine.Rendering.TextureCurveParameter lumVsSat;

		public bool IsActive()
		{
			return true;
		}

		public bool IsTileCompatible()
		{
			return true;
		}

		public ColorCurves()
		{
			global::UnityEngine.Keyframe[] array = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe = default;
			array[0] = new global::UnityEngine.Keyframe(0f, 0f, 1f, 1f);
			global::UnityEngine.Keyframe keyframe2 = default;
			keyframe2 = new global::UnityEngine.Keyframe(1f, 1f, 1f, 1f);
			int num = array.Length;
			array[1] = keyframe2;
			master = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(array, 0f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			global::UnityEngine.Keyframe[] array2 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe3 = default;
			array2[0] = new global::UnityEngine.Keyframe(0f, 0f, 1f, 1f);
			global::UnityEngine.Keyframe keyframe4 = default;
			keyframe4 = new global::UnityEngine.Keyframe(1f, 1f, 1f, 1f);
			int num2 = array2.Length;
			array2[1] = keyframe4;
			red = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(array2, 0f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			global::UnityEngine.Keyframe[] array3 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe5 = default;
			array3[0] = new global::UnityEngine.Keyframe(0f, 0f, 1f, 1f);
			global::UnityEngine.Keyframe keyframe6 = default;
			keyframe6 = new global::UnityEngine.Keyframe(1f, 1f, 1f, 1f);
			int num3 = array3.Length;
			array3[1] = keyframe6;
			green = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(array3, 0f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			global::UnityEngine.Keyframe[] array4 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe7 = default;
			array4[0] = new global::UnityEngine.Keyframe(0f, 0f, 1f, 1f);
			global::UnityEngine.Keyframe keyframe8 = default;
			keyframe8 = new global::UnityEngine.Keyframe(1f, 1f, 1f, 1f);
			int num4 = array4.Length;
			array4[1] = keyframe8;
			blue = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(array4, 0f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			hueVsHue = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(new global::UnityEngine.Keyframe[0], 0.5f, loop: true, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			hueVsSat = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(new global::UnityEngine.Keyframe[0], 0.5f, loop: true, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			satVsSat = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(new global::UnityEngine.Keyframe[0], 0.5f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
			lumVsSat = new global::UnityEngine.Rendering.TextureCurveParameter(new global::UnityEngine.Rendering.TextureCurve(new global::UnityEngine.Keyframe[0], 0.5f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			}));
		}
	}
}
