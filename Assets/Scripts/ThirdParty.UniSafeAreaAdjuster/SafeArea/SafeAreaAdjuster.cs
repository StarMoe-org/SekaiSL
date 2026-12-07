#define UNITY_ANDROID
using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Device;

namespace SafeArea
{
	public class SafeAreaAdjuster : global::UnityEngine.MonoBehaviour
	{
		private static readonly global::UnityEngine.Vector2 DefaultMinAdjustmentRate = new global::UnityEngine.Vector2
		{
			x = 1.25f,
			y = 0.65f
		};

		private static readonly global::UnityEngine.Vector2 DefaultMaxAdjustmentRate = new global::UnityEngine.Vector2
		{
			x = 0.985f,
			y = 1f
		};

		private global::UnityEngine.RectTransform panelRectTrans;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("スケールを自動調整する")]
		private bool isAutoScale;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("セーフエリアを無視して横を画面一杯まで伸ばすか")]
		private bool isStretchX;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("横に伸ばす時ノッチ方向の制限を維持するか")]
		private bool isSafeNochArea;

		[global::UnityEngine.HeaderAttribute("iOSのセーフエリア規定値を無視するか")]
		[global::UnityEngine.SerializeField]
		private bool isIgnoreDefaultAdjustmentRate;

		[global::UnityEngine.HeaderAttribute("セーフエリアを無視して縦を画面一杯まで伸ばすか")]
		[global::UnityEngine.SerializeField]
		private bool isStretchY;

		private global::UnityEngine.Rect safeArea;

		private global::UnityEngine.Vector2Int screenSize;

		public global::UnityEngine.RectTransform PanelRectTrans
		{
			get
			{
				if (panelRectTrans == null)
				{
					panelRectTrans = GetComponent<global::UnityEngine.RectTransform>();
				}
				return panelRectTrans;
			}
		}

		private void Awake()
		{
			if (IsNotchScreen())
			{
				Setup();
				Apply();
			}
			else
			{
				ApplyAndroid();
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_IOS")]
		public void Setup()
		{
			int width = UnityEngine.Device.Screen.width;
			screenSize = new global::UnityEngine.Vector2Int(width, UnityEngine.Device.Screen.height);
			global::UnityEngine.Rect rect = UnityEngine.Device.Screen.safeArea;
			global::UnityEngine.Rect rect2 = rect;
			rect2.x = ((!(rect.x > (float)width - (rect.x + rect.width))) ? ((float)width - (rect.x + rect.width)) : rect.x);
			rect2.width = (float)width - (((!(rect.x > (float)width - (rect.x + rect.width))) ? ((float)width - (rect.x + rect.width)) : rect.x) + ((!(rect.x > (float)width - (rect.x + rect.width))) ? ((float)width - (rect.x + rect.width)) : rect.x));
			safeArea = rect2;
		}

		public void ApplyAndroid()
		{
			if (UnityEngine.Screen.width >= (UnityEngine.Screen.height & 0x7FFFFFFF) << 1)
			{
				screenSize = new global::UnityEngine.Vector2Int(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height);
				int num = UnityEngine.Device.Screen.width - ((UnityEngine.Device.Screen.height & 0x7FFFFFFF) << 1);
				int num2 = num + 1;
				int width = UnityEngine.Device.Screen.width;
				int height = UnityEngine.Device.Screen.height;
				int x = ((global::UnityEngine.Vector2Int)screenSize).x;
				int y = ((global::UnityEngine.Vector2Int)screenSize).y;
				bool flag = isStretchX;
				bool flag2 = isStretchY;
				safeArea = new global::UnityEngine.Rect((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1, 0f, width - (int)((uint)((num < 0) ? num2 : num) >> 1 << 1), height);
				float x2;
				float x3;
				if (!flag)
				{
					float num3 = (flag ? 0f : ((float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) / (float)x));
					x2 = (flag ? 1f : (((float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) + (float)(width - (int)((uint)((num < 0) ? num2 : num) >> 1 << 1))) / (float)x));
					x3 = num3;
				}
				else if (!isSafeNochArea)
				{
					float num4 = (flag ? 0f : ((float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) / (float)x));
					x2 = (flag ? 1f : (((float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) + (float)(width - (int)((uint)((num < 0) ? num2 : num) >> 1 << 1))) / (float)x));
					x3 = num4;
				}
				else if (UnityEngine.Device.Screen.orientation == global::UnityEngine.ScreenOrientation.LandscapeRight)
				{
					float num5 = (float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) / (float)x * 0.5f + 0f;
					x2 = ((float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) + (float)(width - (int)((uint)((num < 0) ? num2 : num) >> 1 << 1))) / (float)x;
					x3 = num5;
				}
				else
				{
					float num6 = (float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) / (float)x;
					x2 = (((float)((int)((uint)((num < 0) ? num2 : num) >> 1 << 1) >> 1) + (float)(width - (int)((uint)((num < 0) ? num2 : num) >> 1 << 1))) / (float)x + -1f) * 0.5f + 1f;
					x3 = num6;
				}
				PanelRectTrans.anchorMin = new global::UnityEngine.Vector2
				{
					x = x3,
					y = (flag2 ? 0f : (0f / (float)y))
				};
				PanelRectTrans.anchorMax = new global::UnityEngine.Vector2
				{
					x = x2,
					y = (flag2 ? 1f : ((float)height / (float)y))
				};
			}
		}

		public void DebugSq()
		{
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_IOS")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public void Apply()
		{
			float x = ((global::UnityEngine.Rect)safeArea).x;
			float y = ((global::UnityEngine.Rect)safeArea).y;
			float width = ((global::UnityEngine.Rect)safeArea).width;
			float height = ((global::UnityEngine.Rect)safeArea).height;
			int x2 = ((global::UnityEngine.Vector2Int)screenSize).x;
			int y2 = ((global::UnityEngine.Vector2Int)screenSize).y;
			float num;
			float num2;
			float num3;
			float num4;
			if (width == (float)x2)
			{
				num = y / (float)y2;
				num2 = (y + height) / (float)y2;
				num3 = x / (float)x2;
				num4 = (x + width) / (float)x2;
			}
			else if (height == (float)y2)
			{
				num = y / (float)y2;
				num2 = (y + height) / (float)y2;
				num3 = x / (float)x2;
				num4 = (x + width) / (float)x2;
			}
			else if (isIgnoreDefaultAdjustmentRate)
			{
				num = y / (float)y2;
				num2 = (y + height) / (float)y2;
				num3 = x / (float)x2;
				num4 = (x + width) / (float)x2;
			}
			else
			{
				float x3 = DefaultMinAdjustmentRate.x;
				float y3 = DefaultMinAdjustmentRate.y;
				float x4 = DefaultMaxAdjustmentRate.x;
				float y4 = DefaultMaxAdjustmentRate.y;
				num = y / (float)y2 * y3;
				num2 = (y + height) / (float)y2 * y4;
				num3 = x / (float)x2 * x3;
				num4 = (x + width) / (float)x2 * x4;
			}
			bool flag = isStretchX;
			bool flag2 = isStretchY;
			if (!flag)
			{
				float num5 = (flag ? 0f : num3);
				num4 = (flag ? 1f : num4);
				num3 = num5;
			}
			else if (!isSafeNochArea)
			{
				float num6 = (flag ? 0f : num3);
				num4 = (flag ? 1f : num4);
				num3 = num6;
			}
			else if (UnityEngine.Device.Screen.orientation == global::UnityEngine.ScreenOrientation.LandscapeRight)
			{
				num3 = num3 * 0.5f + 0f;
			}
			else
			{
				num4 = (num4 + -1f) * 0.5f + 1f;
			}
			PanelRectTrans.anchorMin = new global::UnityEngine.Vector2
			{
				x = num3,
				y = (flag2 ? 0f : num)
			};
			PanelRectTrans.anchorMax = new global::UnityEngine.Vector2
			{
				x = num4,
				y = (flag2 ? 1f : num2)
			};
			if (isAutoScale)
			{
				global::UnityEngine.Rect rect = PanelRectTrans.rect;
				AdjustScale();
				int y5 = ((global::UnityEngine.Vector2Int)screenSize).y;
				float height2 = ((global::UnityEngine.Rect)safeArea).height;
				global::UnityEngine.Rect rect2 = PanelRectTrans.rect;
				global::UnityEngine.Rect rect3 = PanelRectTrans.rect;
				global::UnityEngine.Rect rect4 = PanelRectTrans.rect;
				global::UnityEngine.Rect rect5 = PanelRectTrans.rect;
				global::UnityEngine.RectTransform rectTransform = PanelRectTrans;
				global::UnityEngine.Vector2 sizeDelta = default;
				float width2 = rect.width;
				float num12;
				if (!(height2 / (float)y5 < 0f))
				{
					float num7 = height2 / (float)y5;
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				sizeDelta.x = width2 - num12 * rect4.width;
				float height3 = rect.height;
				float num18;
				if (!(height2 / (float)y5 < 0f))
				{
					float num13 = height2 / (float)y5;
					float num14 = 1f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0f;
				}
				sizeDelta.y = height3 - num18 * rect5.height;
				rectTransform.sizeDelta = sizeDelta;
			}
		}

		private float GetHeightRate()
		{
			int y = ((global::UnityEngine.Vector2Int)screenSize).y;
			float height = ((global::UnityEngine.Rect)safeArea).height;
			float result;
			if (!(height / (float)y < 0f))
			{
				float num = height / (float)y;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				result = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		private void AdjustScale()
		{
			int y = ((global::UnityEngine.Vector2Int)screenSize).y;
			float height = ((global::UnityEngine.Rect)safeArea).height;
			global::UnityEngine.RectTransform rectTransform = PanelRectTrans;
			global::UnityEngine.Vector3 localScale = default;
			float x;
			if (!(height / (float)y < 0f))
			{
				float num = height / (float)y;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				x = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				x = 0f;
			}
			localScale.x = x;
			float y2;
			if (!(height / (float)y < 0f))
			{
				float num6 = height / (float)y;
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				y2 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				y2 = 0f;
			}
			localScale.y = y2;
			localScale.z = 1f;
			rectTransform.localScale = localScale;
		}

		private bool IsNotchScreen()
		{
			global::UnityEngine.Rect rect = UnityEngine.Device.Screen.safeArea;
			int width = UnityEngine.Device.Screen.width;
			int height = UnityEngine.Device.Screen.height;
			if (rect.width == (float)width && rect.height == (float)height)
			{
				return false;
			}
			return true;
		}
	}
}
