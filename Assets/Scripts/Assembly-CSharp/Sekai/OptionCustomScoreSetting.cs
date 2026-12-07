using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;

using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class OptionCustomScoreSetting : global::UnityEngine.MonoBehaviour
	{
		private const int SECONDS_PER_MINUTE = 60;

		private static readonly int[] AUTO_SAVE_INTERVAL_OPTIONS = new int[6] { 60, 300, 600, 1800, 3600, 0 };

		private const string WORDING_KEY_EVERY_MINUTES_FORMAT = "WORD_EVERY_MINUTES_FORMAT";

		private const string WORD_NOT_SAVE = "WORD_NOT_SAVE";

		private static readonly float ZOOM_STEP_FLOAT_MIN = 0.01f;

		private static readonly float ZOOM_STEP_FLOAT_MAX = 0.2f;

		private const int ZOOM_STEP_INT_MIN = 1;

		private const int ZOOM_STEP_INT_MAX = 100;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _autoSaveToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _playMusicSECheckBox;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _zoomTimelineStepSelectCost;

		private bool initialized;

		public void Setup()
		{
			if (_scrollRect != null)
			{
				_scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			}
			SetupAutoSaveToggle();
			SetupPlayMusicSECheckBox();
			SetupZoomTimelineStep();
			initialized = true;
		}

		private void SetupAutoSaveToggle()
		{
			if (_autoSaveToggle == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> indexToggles = _autoSaveToggle.IndexToggles;
			if (indexToggles.Count >= 1)
			{
				long num = 0L;
				int num2 = 0;
				int autoSaveSelectedIndex;
				while (true)
				{
					if (num >= AUTO_SAVE_INTERVAL_OPTIONS.Length)
					{
						autoSaveSelectedIndex = GetAutoSaveSelectedIndex();
						_autoSaveToggle.InitializeSelectIndex(autoSaveSelectedIndex);
						return;
					}
					int num3 = AUTO_SAVE_INTERVAL_OPTIONS[(nint)num];
					string captionText;
					if (num3 != 0)
					{
						uint num4 = (uint)((int)((ulong)(num3 * -2004318071L) >> 32) + num3);
						captionText = WordingManager.GetFormat("WORD_EVERY_MINUTES_FORMAT", ((int)(num4 >> 5 << 5) >> 5) + (int)(num4 >> 31));
					}
					else
					{
						captionText = WordingManager.Get("WORD_NOT_SAVE");
					}
					indexToggles[num2].SetCaptionText(captionText);
					if (num + 1L >= indexToggles.Count)
					{
						break;
					}
					num++;
					num2++;
				}
				autoSaveSelectedIndex = GetAutoSaveSelectedIndex();
				_autoSaveToggle.InitializeSelectIndex(autoSaveSelectedIndex);
			}
			else
			{
				int autoSaveSelectedIndex = GetAutoSaveSelectedIndex();
				_autoSaveToggle.InitializeSelectIndex(autoSaveSelectedIndex);
			}
		}

		private int GetAutoSaveSelectedIndex()
		{
			int num;
			{
				num = AUTO_SAVE_INTERVAL_OPTIONS.Length + -1;
			}
			return num;
		}

		private void SetupPlayMusicSECheckBox()
		{
			if (!(_playMusicSECheckBox == null))
			{
				
			}
		}

		private void SetupZoomTimelineStep()
		{
			if (!(_zoomTimelineStepSelectCost == null))
			{
				
				
			}
		}

		private static int ZoomStepFloatToInt(float floatValue)
		{
			float zOOM_STEP_FLOAT_MIN = ZOOM_STEP_FLOAT_MIN;
			float zOOM_STEP_FLOAT_MAX = ZOOM_STEP_FLOAT_MAX;
			double num3;
			if (!((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f >= 0f))
			{
				if ((((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) != global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f)) ? ((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) - global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f)) : (((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) == 0.0) ? ((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f)) : ((!((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) + num) : global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) + -0.5);
				}
			}
			else if ((((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) != global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f)) ? ((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) - global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f)) : (((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) == 0.0) ? ((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f)) : ((!((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) + num) : global::System.Math.Truncate((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)((floatValue - zOOM_STEP_FLOAT_MIN) / (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN) * 99f + 1f) + 0.5);
			}
			int num5;
			if (num3 == double.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				double num6 = num3;
				num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
			}
			int num7;
			if (num5 < 100)
			{
				if (num3 == double.PositiveInfinity)
				{
					num7 = int.MinValue;
				}
				else
				{
					double num8 = num3;
					num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
				}
			}
			else
			{
				num7 = 100;
			}
			int result;
			if (num7 > 1)
			{
				int num9;
				if (num3 == double.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					double num10 = num3;
					num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
				}
				if (num9 < 100)
				{
					if (num3 == double.PositiveInfinity)
					{
						result = int.MinValue;
					}
					else
					{
						double num11 = num3;
						result = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
					}
				}
				else
				{
					result = 100;
				}
			}
			else
			{
				result = 1;
			}
			return result;
		}

		private static float ZoomStepIntToFloat(int intValue)
		{
			float zOOM_STEP_FLOAT_MIN = ZOOM_STEP_FLOAT_MIN;
			float zOOM_STEP_FLOAT_MAX = ZOOM_STEP_FLOAT_MAX;
			return zOOM_STEP_FLOAT_MIN + (float)(intValue + -1) / 99f * (zOOM_STEP_FLOAT_MAX - zOOM_STEP_FLOAT_MIN);
		}

		public void UpdateLocalData()
		{
			if (!initialized)
			{
				return;
			}
			if (_autoSaveToggle != null)
			{
				int selectedIndex = _autoSaveToggle.SelectedIndex;
				int num = AUTO_SAVE_INTERVAL_OPTIONS.Length;
				
				if (selectedIndex == num + -1)
				{
					
				}
				else
				{
					
					
				}
			}
			if (_playMusicSECheckBox != null)
			{
				
			}
			if (_zoomTimelineStepSelectCost != null)
			{
				
			}
			
		}
	}
}
