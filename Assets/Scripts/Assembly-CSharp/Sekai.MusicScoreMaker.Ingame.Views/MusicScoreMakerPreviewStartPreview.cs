using System;
using System.Collections.Generic;
using Sekai.MusicScoreMaker.Ingame.Input;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerPreviewStartPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler _toolInputHandler;

		[global::UnityEngine.SerializeField]
		private NotesPreview _notesPreview;

		[global::UnityEngine.SerializeField]
		private BarLinePreview _barLinePreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _focusTickLine;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider _scrollSlider;

		[global::UnityEngine.TooltipAttribute("プレビューのスケール係数。transformのスケールとGetCurrentMusicScoreScale()に乗算されます。")]
		[global::UnityEngine.SerializeField]
		private float _previewScaleMultiplier = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ドラッグ感度。値が大きいほど速くスクロールします。")]
		private float _dragSensitivity = 10f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("表示する小節数")]
		private int _displayBars = 8;

		[global::UnityEngine.TooltipAttribute("ノーツのスケール乗数。localScaleに乗算し、sizeDeltaを逆数で補正します。")]
		[global::UnityEngine.SerializeField]
		private float _noteScaleMultiplier = 1f;

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData _tempMusicScoreMakerData;

		private long _displayStartTicks;

		private long _displayEndTicks;

		private bool _isInitialized;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> _emptyEventList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();

		private int _currentBar = 1;

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData _musicScoreMakerData;

		private global::System.Action<int> _onBarChanged;

		private int _maxBar = 999;

		private bool _isAutoMode;

		private int _feverStartBar = 1;

		private bool _isSliderDragging;

		private long _currentFocusTicks;

		private long _cachedDisplayTicksRange;

		private float _cachedFocusRate;

		private long _cachedMaxTicks;

		private void Awake()
		{
			Setup();
		}

		public void Setup()
		{
			if (!_isInitialized)
			{
				if (_notesPreview != null)
				{
					_notesPreview.Setup();
					_notesPreview.SetInteractive(isInteractive: false);
					_notesPreview.SetNoteScaleMultiplier(_noteScaleMultiplier);
				}
				if (_barLinePreview != null)
				{
					_barLinePreview.Setup();
				}
				if (_toolInputHandler != null)
				{
					_toolInputHandler.RemoveAllAndAddListener(null, null, OnDrag);
				}
				SetupScrollSlider();
				UpdateCache();
				_isInitialized = true;
			}
		}

		private void UpdateCache()
		{
			_cachedDisplayTicksRange = _displayBars * 1920L;
			float showFocusTicksRate = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
			int maxBar = _maxBar;
			_cachedFocusRate = showFocusTicksRate;
			_cachedMaxTicks = (maxBar + -1) * 1920L;
		}

		private void UpdateCachedMaxTicks()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _musicScoreMakerData;
			long cachedMaxTicks;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				cachedMaxTicks = ((musicScoreEventDataList != null) ? ((musicScoreEventDataList.Count != 0) ? global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(_maxBar + -1, 0f, musicScoreEventDataList) : ((_maxBar + -1) * 1920L)) : ((_maxBar + -1) * 1920L));
			}
			else
			{
				cachedMaxTicks = (_maxBar + -1) * 1920L;
			}
			_cachedMaxTicks = cachedMaxTicks;
		}

		private void SetupScrollSlider()
		{
			if (!(_scrollSlider == null))
			{
				_scrollSlider.wholeNumbers = true;
				_scrollSlider.minValue = 1f;
				_scrollSlider.maxValue = _maxBar;
				_scrollSlider.SetValueWithoutNotify(1f);
				_scrollSlider.RemoveAllAndAddListener(OnScrollSliderValueChanged);
			}
		}

		public void Initialize(global::System.Action<int> onBarChanged)
		{
			_onBarChanged = onBarChanged;
		}

		public void SetMaxBar(int maxBar)
		{
			bool isInitialized = _isInitialized;
			_maxBar = ((maxBar <= 1) ? 1 : maxBar);
			if (isInitialized)
			{
				UpdateCache();
			}
			if (_scrollSlider != null)
			{
				_scrollSlider.maxValue = _maxBar;
			}
		}

		public void SetAutoMode(bool isAutoMode)
		{
			_isAutoMode = isAutoMode;
		}

		public void SetFeverStartBar(int feverStartBar)
		{
			_feverStartBar = ((feverStartBar <= 1) ? 1 : feverStartBar);
		}

		public void UpdatePreviewFromBar(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData, int bar)
		{
			long barStartTicks = GetBarStartTicks(bar);
			long cachedDisplayTicksRange = _cachedDisplayTicksRange;
			float cachedFocusRate = _cachedFocusRate;
			long num;
			if ((ulong)barStartTicks >> 63 << 63 == 0L)
			{
				long cachedMaxTicks = _cachedMaxTicks;
				num = ((barStartTicks <= cachedMaxTicks) ? barStartTicks : cachedMaxTicks);
			}
			else
			{
				num = 0L;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = _musicScoreMakerData;
			int num5;
			if (musicScoreMakerData2 != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData2.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					long num2 = num;
					long num3;
					if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
					{
						num3 = long.MinValue;
					}
					else
					{
						float num4 = cachedFocusRate * (float)cachedDisplayTicksRange;
						num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
					}
					num5 = (int)((((num2 - num3 >= 0L || num != 0L) ? num : 0L) / 1920L) & 0xFFFFFFFFL);
				}
				else if (musicScoreEventDataList.Count == 0)
				{
					long num6 = num;
					long num7;
					if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
					{
						num7 = long.MinValue;
					}
					else
					{
						float num8 = cachedFocusRate * (float)cachedDisplayTicksRange;
						num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372E+18f)) ? long.MaxValue : ((num8 > -9.223372E+18f) ? ((long)num8) : long.MinValue)));
					}
					num5 = (int)((((num6 - num7 >= 0L || num != 0L) ? num : 0L) / 1920L) & 0xFFFFFFFFL);
				}
				else
				{
					long num9 = num;
					long num10;
					if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
					{
						num10 = long.MinValue;
					}
					else
					{
						float num11 = cachedFocusRate * (float)cachedDisplayTicksRange;
						num10 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372E+18f)) ? long.MaxValue : ((num11 > -9.223372E+18f) ? ((long)num11) : long.MinValue)));
					}
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks((num9 - num10 >= 0L || num != 0L) ? num : 0L, out var bar2, out var _, musicScoreMakerData2);
					num5 = bar2;
				}
			}
			else
			{
				long num12 = num;
				long num13;
				if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
				{
					num13 = long.MinValue;
				}
				else
				{
					float num14 = cachedFocusRate * (float)cachedDisplayTicksRange;
					num13 = ((num14 != num14) ? 0L : ((!(num14 < 9.223372E+18f)) ? long.MaxValue : ((num14 > -9.223372E+18f) ? ((long)num14) : long.MinValue)));
				}
				num5 = (int)((((num12 - num13 >= 0L || num != 0L) ? num : 0L) / 1920L) & 0xFFFFFFFFL);
			}
			long num15 = num;
			long num16;
			if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
			{
				num16 = long.MinValue;
			}
			else
			{
				float num17 = cachedFocusRate * (float)cachedDisplayTicksRange;
				num16 = ((num17 != num17) ? 0L : ((!(num17 < 9.223372E+18f)) ? long.MaxValue : ((num17 > -9.223372E+18f) ? ((long)num17) : long.MinValue)));
			}
			long startTicks = num15 - num16;
			long num18 = num;
			long num19;
			if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
			{
				num19 = long.MinValue;
			}
			else
			{
				float num20 = cachedFocusRate * (float)cachedDisplayTicksRange;
				num19 = ((num20 != num20) ? 0L : ((!(num20 < 9.223372E+18f)) ? long.MaxValue : ((num20 > -9.223372E+18f) ? ((long)num20) : long.MinValue)));
			}
			long endTicks = num18 - num19 + cachedDisplayTicksRange;
			int bar3 = ((num5 + 1 <= 1) ? 1 : (num5 + 1));
			long num21 = num;
			long num22;
			if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
			{
				num22 = long.MinValue;
			}
			else
			{
				float num23 = cachedFocusRate * (float)cachedDisplayTicksRange;
				num22 = ((num23 != num23) ? 0L : ((!(num23 < 9.223372E+18f)) ? long.MaxValue : ((num23 > -9.223372E+18f) ? ((long)num23) : long.MinValue)));
			}
			UpdatePreview(musicScoreMakerData, startTicks, endTicks, bar3, (num21 - num22 >= 0L || num != 0L) ? num : 0L);
		}

		private float GetEffectivePreviewScale()
		{
			global::UnityEngine.Vector3 localScale = _notesPreview.transform.localScale;
			return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale() * _previewScaleMultiplier / localScale.y;
		}

		private long GetBarStartTicks(int bar)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _musicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					return (bar + -1) * 1920L;
				}
				if (musicScoreEventDataList.Count == 0)
				{
					return (bar + -1) * 1920L;
				}
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(bar + -1, 0f, musicScoreEventDataList);
			}
			return (bar + -1) * 1920L;
		}

		private long GetFocusPositionTicks(long startTicks, long endTicks)
		{
			float cachedFocusRate = _cachedFocusRate;
			long num;
			if (cachedFocusRate * (float)(endTicks - startTicks) == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = cachedFocusRate * (float)(endTicks - startTicks);
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			return num + startTicks;
		}

		private long CalculateActualFocusTicks(long targetFocusTicks, long startTicks, long endTicks)
		{
			if (targetFocusTicks == 0L && (ulong)startTicks >> 63 << 63 != 0L)
			{
				return 0L;
			}
			float cachedFocusRate = _cachedFocusRate;
			long num;
			if (cachedFocusRate * (float)(endTicks - startTicks) == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = cachedFocusRate * (float)(endTicks - startTicks);
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			return num + startTicks;
		}

		private void UpdatePreviewFromFocusTicks(long targetFocusTicks, bool shouldInvokeBarChanged)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _musicScoreMakerData;
			if (musicScoreMakerData == null)
			{
				return;
			}
			long num;
			if ((ulong)targetFocusTicks >> 63 << 63 == 0L)
			{
				long cachedMaxTicks = _cachedMaxTicks;
				num = ((cachedMaxTicks >= targetFocusTicks) ? targetFocusTicks : cachedMaxTicks);
			}
			else
			{
				num = 0L;
			}
			long cachedDisplayTicksRange = _cachedDisplayTicksRange;
			float cachedFocusRate = _cachedFocusRate;
			int currentBar = _currentBar;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
			int num5;
			if (musicScoreEventDataList != null)
			{
				if (musicScoreEventDataList.Count == 0)
				{
					long num2 = num;
					long num3;
					if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
					{
						num3 = long.MinValue;
					}
					else
					{
						float num4 = cachedFocusRate * (float)cachedDisplayTicksRange;
						num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
					}
					num5 = (int)((((num2 - num3 <= -1L && num == 0L) ? 0L : num) / 1920L) & 0xFFFFFFFFL);
				}
				else
				{
					long num6 = num;
					long num7;
					if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
					{
						num7 = long.MinValue;
					}
					else
					{
						float num8 = cachedFocusRate * (float)cachedDisplayTicksRange;
						num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372E+18f)) ? long.MaxValue : ((num8 > -9.223372E+18f) ? ((long)num8) : long.MinValue)));
					}
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks((num6 - num7 <= -1L && num == 0L) ? 0L : num, out var bar, out var _, musicScoreMakerData);
					musicScoreMakerData = _musicScoreMakerData;
					num5 = bar;
				}
			}
			else
			{
				long num9 = num;
				long num10;
				if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
				{
					num10 = long.MinValue;
				}
				else
				{
					float num11 = cachedFocusRate * (float)cachedDisplayTicksRange;
					num10 = ((num11 != num11) ? 0L : ((!(num11 < 9.223372E+18f)) ? long.MaxValue : ((num11 > -9.223372E+18f) ? ((long)num11) : long.MinValue)));
				}
				num5 = (int)((((num9 - num10 <= -1L && num == 0L) ? 0L : num) / 1920L) & 0xFFFFFFFFL);
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = musicScoreMakerData;
			long num12 = num;
			long num13;
			if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
			{
				num13 = long.MinValue;
			}
			else
			{
				float num14 = cachedFocusRate * (float)cachedDisplayTicksRange;
				num13 = ((num14 != num14) ? 0L : ((!(num14 < 9.223372E+18f)) ? long.MaxValue : ((num14 > -9.223372E+18f) ? ((long)num14) : long.MinValue)));
			}
			long startTicks = num12 - num13;
			long num15 = num;
			long num16;
			if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
			{
				num16 = long.MinValue;
			}
			else
			{
				float num17 = cachedFocusRate * (float)cachedDisplayTicksRange;
				num16 = ((num17 != num17) ? 0L : ((!(num17 < 9.223372E+18f)) ? long.MaxValue : ((num17 > -9.223372E+18f) ? ((long)num17) : long.MinValue)));
			}
			long endTicks = num15 - num16 + cachedDisplayTicksRange;
			int bar2 = ((num5 + 1 <= 1) ? 1 : (num5 + 1));
			long num18 = num;
			long num19;
			if (cachedFocusRate * (float)cachedDisplayTicksRange == float.PositiveInfinity)
			{
				num19 = long.MinValue;
			}
			else
			{
				float num20 = cachedFocusRate * (float)cachedDisplayTicksRange;
				num19 = ((num20 != num20) ? 0L : ((!(num20 < 9.223372E+18f)) ? long.MaxValue : ((num20 > -9.223372E+18f) ? ((long)num20) : long.MinValue)));
			}
			UpdatePreview(musicScoreMakerData2, startTicks, endTicks, bar2, (num18 - num19 <= -1L && num == 0L) ? 0L : num);
			if (((num5 + 1 <= 1) ? 1 : (num5 + 1)) != currentBar && shouldInvokeBarChanged)
			{
				_onBarChanged?.Invoke((num5 + 1 <= 1) ? 1 : (num5 + 1));
			}
		}

		private void UpdatePreview(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData, long startTicks, long endTicks, int bar)
		{
			float cachedFocusRate = _cachedFocusRate;
			long num;
			if (cachedFocusRate * (float)(endTicks - startTicks) == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = cachedFocusRate * (float)(endTicks - startTicks);
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			UpdatePreview(musicScoreMakerData, startTicks, endTicks, bar, num + startTicks);
		}

		private void UpdatePreview(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData, long startTicks, long endTicks, int bar, long focusTicks)
		{
			if (_isInitialized)
			{
				if (musicScoreMakerData == null)
				{
					goto IL_0061;
				}
			}
			else
			{
				Setup();
				if (musicScoreMakerData == null)
				{
					goto IL_0061;
				}
			}
			_musicScoreMakerData = musicScoreMakerData;
			_displayStartTicks = startTicks;
			_displayEndTicks = endTicks;
			_currentBar = bar;
			_currentFocusTicks = focusTicks;
			UpdateCachedMaxTicks();
			CreateTempMusicScoreMakerData(musicScoreMakerData);
			float effectivePreviewScale = GetEffectivePreviewScale();
			if (_notesPreview != null)
			{
				NotesPreview notesPreview = _notesPreview;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData = _tempMusicScoreMakerData;
				long displayStartTicks = _displayStartTicks;
				long displayEndTicks = _displayEndTicks;
				float? num = null;
				notesPreview.UpdateView(tempMusicScoreMakerData, displayStartTicks, displayEndTicks, effectivePreviewScale);
				_notesPreview.SetInteractive(isInteractive: false);
			}
			if (_barLinePreview != null)
			{
				long displayStartTicks2 = _displayStartTicks;
				long displayEndTicks2 = _displayEndTicks;
				float scale = ((displayEndTicks2 > displayStartTicks2) ? ((float)(displayEndTicks2 - displayStartTicks2) / 1920f) : 1f);
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData2 = _tempMusicScoreMakerData;
				_barLinePreview.UpdateView(scale, displayStartTicks2, displayEndTicks2, tempMusicScoreMakerData2.MusicScoreEventDataList, showQuantizeLines: false);
			}
			UpdateFocusTickLine();
			UpdateScrollSliderValue();
			return;
			IL_0061:
			ClearPreview();
		}

		private void UpdateScrollSliderValue()
		{
			if (!(_scrollSlider == null) && !_isSliderDragging)
			{
				_scrollSlider.SetValueWithoutNotify(_currentBar);
			}
		}

		private void UpdateFocusTickLine()
		{
			if (_focusTickLine == null || _rectTransform == null)
			{
				return;
			}
			long num = ((!_isAutoMode) ? _currentFocusTicks : GetBarStartTicks(_feverStartBar));
			if (num >= _displayStartTicks)
			{
				if (num > _displayEndTicks)
				{
					_focusTickLine.gameObject.SetActive(value: false);
					return;
				}
				_focusTickLine.gameObject.SetActive(value: true);
				global::UnityEngine.Rect rect = _rectTransform.rect;
				long displayStartTicks = _displayStartTicks;
				long displayEndTicks = _displayEndTicks;
				if (displayEndTicks - displayStartTicks >= 1L)
				{
					global::UnityEngine.RectTransform focusTickLine = _focusTickLine;
					global::UnityEngine.Vector2 anchoredPosition = focusTickLine.anchoredPosition;
					focusTickLine.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = rect.height * ((float)(num - displayStartTicks) / (float)(displayEndTicks - displayStartTicks))
					};
				}
			}
			else
			{
				_focusTickLine.gameObject.SetActive(value: false);
			}
		}

		private void CreateTempMusicScoreMakerData(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData sourceData)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData = _tempMusicScoreMakerData;
			if (tempMusicScoreMakerData == null)
			{
				_tempMusicScoreMakerData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData();
				tempMusicScoreMakerData = _tempMusicScoreMakerData;
			}
			tempMusicScoreMakerData.ClearNoteList();
			_tempMusicScoreMakerData.AddNoteRange(sourceData.NoteList);
			_tempMusicScoreMakerData.ClearEventList();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = sourceData.MusicScoreEventDataList;
			if (musicScoreEventDataList != null)
			{
				_tempMusicScoreMakerData.AddEventRange(musicScoreEventDataList);
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData2 = _tempMusicScoreMakerData;
			tempMusicScoreMakerData2.SelectedNoteIdList.Clear();
			tempMusicScoreMakerData2.SelectedTemporaryNoteIdList.Clear();
		}

		private float CalculateScale()
		{
			long displayStartTicks = _displayStartTicks;
			long displayEndTicks = _displayEndTicks;
			if (displayEndTicks <= displayStartTicks)
			{
				return 1f;
			}
			return (float)(displayEndTicks - displayStartTicks) / 1920f;
		}

		public void ClearPreview()
		{
			if (_notesPreview != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData = _tempMusicScoreMakerData;
				if (tempMusicScoreMakerData != null)
				{
					tempMusicScoreMakerData.ClearNoteList();
					_tempMusicScoreMakerData.ClearEventList();
					_notesPreview.UpdateView(_tempMusicScoreMakerData, 0L, 0L);
				}
			}
			if (_barLinePreview != null)
			{
				_barLinePreview.UpdateView(1f, 0L, 0L, _emptyEventList, showQuantizeLines: false, showBarNumbers: false);
			}
		}

		private void OnDestroy()
		{
			if (_toolInputHandler != null)
			{
				_toolInputHandler.RemoveAllListeners();
			}
			if (_scrollSlider != null)
			{
				_scrollSlider.RemoveAllListeners();
			}
			if (_notesPreview != null)
			{
				_notesPreview.Dispose();
			}
			_tempMusicScoreMakerData = null;
			_musicScoreMakerData = null;
			_onBarChanged = null;
		}

		private void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (_musicScoreMakerData == null)
			{
				return;
			}
			float y = eventData.delta.y;
			float num = ((!(_rectTransform != null)) ? 100f : _rectTransform.rect.height);
			if (num <= 0f)
			{
				return;
			}
			long displayStartTicks = _displayStartTicks;
			long displayEndTicks = _displayEndTicks;
			if (displayEndTicks - displayStartTicks >= 1L)
			{
				float dragSensitivity = _dragSensitivity;
				long currentFocusTicks = _currentFocusTicks;
				long num2 = currentFocusTicks;
				long num3;
				if (y * ((float)(displayEndTicks - displayStartTicks) / num * dragSensitivity) == float.PositiveInfinity)
				{
					num3 = long.MinValue;
				}
				else
				{
					float num4 = y * ((float)(displayEndTicks - displayStartTicks) / num * dragSensitivity);
					num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
				}
				UpdatePreviewFromFocusTicks(num2 - num3, shouldInvokeBarChanged: true);
			}
		}

		private void OnScrollSliderValueChanged(float value)
		{
			_isSliderDragging = true;
			int currentBar = _currentBar;
			int num;
			if (value == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				num = ((value == value) ? ((!(value < 2.1474836E+09f)) ? int.MaxValue : ((value > -2.1474836E+09f) ? ((int)value) : int.MinValue)) : 0);
			}
			int bar;
			if (num > 1)
			{
				if (value == float.PositiveInfinity)
				{
					bar = int.MinValue;
				}
				else
				{
					bar = ((value == value) ? ((!(value < 2.1474836E+09f)) ? int.MaxValue : ((value > -2.1474836E+09f) ? ((int)value) : int.MinValue)) : 0);
				}
			}
			else
			{
				bar = 1;
			}
			UpdatePreviewFromFocusTicks(GetBarStartTicks(bar), shouldInvokeBarChanged: false);
			int currentBar2 = _currentBar;
			_isSliderDragging = false;
			if (currentBar2 != currentBar)
			{
				_onBarChanged?.Invoke(currentBar2);
			}
		}
	}
}
