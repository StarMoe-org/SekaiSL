using System;
using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Retina Scaler")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.CanvasScaler))]
	public class SRRetinaScaler : global::SRF.SRMonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private bool _disablePixelPerfect;

		[global::UnityEngine.SerializeField]
		private int _designDpi = 120;

		private float _lastDpi;

		private void Start()
		{
			ApplyScaling();
		}

		private void ApplyScaling()
		{
			float num = (_lastDpi = global::UnityEngine.Screen.dpi);
			if (num <= 0f)
			{
				return;
			}
			global::UnityEngine.UI.CanvasScaler component = GetComponent<global::UnityEngine.UI.CanvasScaler>();
			component.uiScaleMode = global::UnityEngine.UI.CanvasScaler.ScaleMode.ConstantPixelSize;
			int designDpi = _designDpi;
			float num4;
			if (!(num / (float)designDpi + num / (float)designDpi >= 0f))
			{
				if ((((double)(num / (float)designDpi + num / (float)designDpi) != global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi)) ? ((double)(num / (float)designDpi + num / (float)designDpi) - global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi)) : (((double)(num / (float)designDpi + num / (float)designDpi) == 0.0) ? ((double)(num / (float)designDpi + num / (float)designDpi)) : ((!((double)(num / (float)designDpi + num / (float)designDpi) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					float num2 = -1f;
					double num3 = global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi);
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi) + num2) : ((float)global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi)));
				}
				else
				{
					num4 = (float)global::System.Math.Ceiling(num / (float)designDpi + num / (float)designDpi + -0.5f);
				}
			}
			else if ((((double)(num / (float)designDpi + num / (float)designDpi) != global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi)) ? ((double)(num / (float)designDpi + num / (float)designDpi) - global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi)) : (((double)(num / (float)designDpi + num / (float)designDpi) == 0.0) ? ((double)(num / (float)designDpi + num / (float)designDpi)) : ((!((double)(num / (float)designDpi + num / (float)designDpi) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				float num2 = 1f;
				double num5 = global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi);
				num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi) + num2) : ((float)global::System.Math.Truncate(num / (float)designDpi + num / (float)designDpi)));
			}
			else
			{
				num4 = (float)global::System.Math.Floor(num / (float)designDpi + num / (float)designDpi + 0.5f);
			}
			float num6 = num4 / 3f;
			float num7 = 1f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			component.scaleFactor = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8))))));
			if (_disablePixelPerfect)
			{
				GetComponent<global::UnityEngine.Canvas>().pixelPerfect = false;
			}
		}

		private void Update()
		{
			if (global::UnityEngine.Screen.dpi != _lastDpi)
			{
				ApplyScaling();
			}
		}
	}
}
