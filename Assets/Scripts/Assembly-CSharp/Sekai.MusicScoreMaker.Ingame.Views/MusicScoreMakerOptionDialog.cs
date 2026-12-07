using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerOptionDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _uiParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider _sliderPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _checkBoxPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _textPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _togglePrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _toggleParentPrefab;

		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> _generatedUIElements = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

		private global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> _sliders = new global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider>();

		private global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> _checkBoxes = new global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>();

		private int _selectedLayoutPatternIndexPortrait;

		private int _selectedLayoutPatternIndexLandscape;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>> _toggleGroups = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>>();

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> _toggleParents = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>();

		private MusicScoreMakerOptionUIBuilder _uiBuilder;

		private bool _isUIComponentsCreated;

		private IUIElementInfo[] _settingItems;

		public void Setup()
		{
			_selectedLayoutPatternIndexPortrait = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SelectedLayoutPatternIndexPortrait;
			int selectedLayoutPatternIndexLandscape = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SelectedLayoutPatternIndexLandscape;
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>> toggleGroups = _toggleGroups;
			_selectedLayoutPatternIndexLandscape = selectedLayoutPatternIndexLandscape;
			toggleGroups.Clear();
			_toggleParents.Clear();
			if (_uiBuilder == null)
			{
				_uiBuilder = new MusicScoreMakerOptionUIBuilder(_sliderPrefab, _checkBoxPrefab, togglePrefab: _togglePrefab, toggleParentPrefab: _toggleParentPrefab, generatedUIElements: _generatedUIElements, toggleGroups: _toggleGroups, toggleParents: _toggleParents, buttonPrefab: _buttonPrefab, textPrefab: _textPrefab, selectedLayoutPatternIndexPortrait: _selectedLayoutPatternIndexPortrait, selectedLayoutPatternIndexLandscape: _selectedLayoutPatternIndexLandscape, sliders: _sliders, checkBoxes: _checkBoxes);
				_uiBuilder.SetParentDialog(this);
			}
			if (!_isUIComponentsCreated)
			{
				CreateUIComponents();
				_isUIComponentsCreated = true;
			}
		}

		private void OnClearClipboardButtonClicked()
		{
			global::Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance.ClearAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent());
			Close();
		}

		private void OnDestroy()
		{
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> generatedUIElements = _generatedUIElements;
			if (generatedUIElements != null)
			{
				foreach (global::UnityEngine.GameObject item in generatedUIElements)
				{
					if (item != null)
					{
						ClearEventListeners(item);
						if (global::UnityEngine.Application.isPlaying)
						{
							UnityEngine.Object.Destroy(item);
						}
					}
				}
				global::System.Collections.Generic.List<global::UnityEngine.GameObject> generatedUIElements2 = _generatedUIElements;
				int count = generatedUIElements2.Count;
				generatedUIElements2.Clear();
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> sliders = _sliders;
			if (sliders != null)
			{
				foreach (global::Sekai.UI.CustomSlider item2 in sliders)
				{
					if (item2 != null)
					{
						item2.onValueChanged.RemoveAllListeners();
					}
				}
				global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> sliders2 = _sliders;
				int count2 = sliders2.Count;
				sliders2.Clear();
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> checkBoxes = _checkBoxes;
			if (checkBoxes != null)
			{
				foreach (global::Sekai.UI.CustomToggle item3 in checkBoxes)
				{
					if (item3 != null)
					{
						item3.onValueChanged.RemoveAllListeners();
					}
				}
				global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> checkBoxes2 = _checkBoxes;
				int count3 = checkBoxes2.Count;
				checkBoxes2.Clear();
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>> toggleGroups = _toggleGroups;
			if (toggleGroups != null)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>> item4 in toggleGroups)
				{
					foreach (global::Sekai.UI.CustomToggle item5 in item4.Value)
					{
						if (item5 != null)
						{
							item5.onValueChanged.RemoveAllListeners();
						}
					}
				}
				_toggleGroups.Clear();
			}
			_toggleParents.Clear();
			_settingItems = null;
			MusicScoreMakerOptionUIBuilder uiBuilder = _uiBuilder;
			_isUIComponentsCreated = false;
			uiBuilder?.CleanupClockMenuPreview();
		}

		private void ClearEventListeners(global::UnityEngine.GameObject gameObject)
		{
			if (!(gameObject == null))
			{
				global::Sekai.UI.CustomSlider component = gameObject.GetComponent<global::Sekai.UI.CustomSlider>();
				if (component != null)
				{
					component.onValueChanged.RemoveAllListeners();
				}
				global::Sekai.UI.CustomToggle component2 = gameObject.GetComponent<global::Sekai.UI.CustomToggle>();
				if (component2 != null)
				{
					component2.onValueChanged.RemoveAllListeners();
				}
				global::Sekai.UI.CustomButton component3 = gameObject.GetComponent<global::Sekai.UI.CustomButton>();
				if (component3 != null)
				{
					component3.RemoveAllListeners();
				}
			}
		}

		private void CreateUIComponents()
		{
			ClearChildObjects(_uiParent);
			global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> sliders = _sliders;
			int count = sliders.Count;
			sliders.Clear();
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> checkBoxes = _checkBoxes;
			int count2 = checkBoxes.Count;
			checkBoxes.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> generatedUIElements = _generatedUIElements;
			int count3 = generatedUIElements.Count;
			generatedUIElements.Clear();
			_toggleGroups.Clear();
			_toggleParents.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.IUIElementInfo> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.IUIElementInfo>();
			list.Add(UIElementInfoFactory.CreateText("表示設定"));
			list.Add(UIElementInfoFactory.CreateSlider("時間軸拡大縮小ステップ値", 0.01f, 0.2f, SliderValueType.Float, "F3", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep, (float v) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep = v;
			}));
			list.Add(UIElementInfoFactory.CreateSlider("時間軸拡大最大値", global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin, 100f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax, (float v) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax = v;
			}));
			list.Add(UIElementInfoFactory.CreateSlider("時間軸拡大最小値", 0.001f, global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax, SliderValueType.Float, "F3", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin, (float v) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin = v;
			}));
			list.Add(UIElementInfoFactory.CreateSlider("譜面表示スケール（横）", 0.1f, 2f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleHorizontal, (float v) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleHorizontal = v;
			}));
			list.Add(UIElementInfoFactory.CreateSlider("譜面表示スケール（縦）", 0.1f, 2f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleVertical, (float v) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleVertical = v;
			}));
			list.Add(UIElementInfoFactory.CreateSlider("ツールウィンドウ子要素のスケール", 0.5f, 2f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ToolWindowChildScale, (float v) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ToolWindowChildScale = v;
			}));
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LayoutPatternCount >= 1)
			{
				list.Add(UIElementInfoFactory.CreateText("縦画面 レイアウトパターン"));
				list.Add(UIElementInfoFactory.CreateToggleParent("縦画面 レイアウトパターン", "layoutPatternPortrait"));
				int num = 0;
				while (true)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
					if (num >= global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LayoutPatternCount)
					{
						break;
					}
					list.Add(UIElementInfoFactory.CreateToggle($"パターン {num + 1}", "layoutPatternPortrait", num));
					num++;
				}
				list.Add(UIElementInfoFactory.CreateText("横画面 レイアウトパターン"));
				list.Add(UIElementInfoFactory.CreateToggleParent("横画面 レイアウトパターン", "layoutPatternLandscape"));
				int num2 = 0;
				while (true)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
					if (num2 >= global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LayoutPatternCount)
					{
						break;
					}
					list.Add(UIElementInfoFactory.CreateToggle($"パターン {num2 + 1}", "layoutPatternLandscape", num2));
					num2++;
				}
			}
			list.AddRange(new IUIElementInfo[23]
			{
				UIElementInfoFactory.CreateText("操作設定"),
				UIElementInfoFactory.CreateSlider("Undo履歴の最大数", 1f, 1000f, SliderValueType.Integer, "N0", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.UndoStackLimit, (float v) =>
				{
					int undoStackLimit;
					if (v == float.PositiveInfinity)
					{
						undoStackLimit = int.MinValue;
					}
					else
					{
						undoStackLimit = ((v == v) ? ((!(v < 2.1474836E+09f)) ? int.MaxValue : ((v > -2.1474836E+09f) ? ((int)v) : int.MinValue)) : 0);
					}
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.UndoStackLimit = undoStackLimit;
				}),
				UIElementInfoFactory.CreateSlider("表示範囲内の選択Ticks位置割合", 0f, 1f, SliderValueType.Float, "F3", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate, (float v) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate = v;
				}),
				UIElementInfoFactory.CreateSlider("TICKS_PER_SCROLL_STEP", 0.01f, 1f, SliderValueType.Float, "F3", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.TicksPerScrollStep, (float v) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.TicksPerScrollStep = v;
				}),
				UIElementInfoFactory.CreateSlider("ノーツ端判定幅", 10f, 128f, SliderValueType.Integer, "N0", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteEdgeWidth, (float v) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteEdgeWidth = v;
				}),
				UIElementInfoFactory.CreateCheckBox("不正配置チェックを有効化", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck = isOn;
				}),
				UIElementInfoFactory.CreateCheckBox("スワイプスクロール有効", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll = isOn;
				}),
				UIElementInfoFactory.CreateCheckBox("範囲選択で部分一致を許可", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AreaSelectPartialOverlap, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AreaSelectPartialOverlap = isOn;
				}),
				UIElementInfoFactory.CreateSlider("ノーツYスケール縮小開始閾値", 0.1f, 10f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteYScaleStartThreshold, (float v) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteYScaleStartThreshold = v;
				}),
				UIElementInfoFactory.CreateSlider("ノーツYスケール縮小終了閾値", 0.3f, 10f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteYScaleEndThreshold, (float v) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteYScaleEndThreshold = v;
				}),
				UIElementInfoFactory.CreateSlider("ノーツYスケール最小値", 0.1f, 1f, SliderValueType.Float, "F2", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteYScaleMin, (float v) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.NoteYScaleMin = v;
				}),
				UIElementInfoFactory.CreateCheckBox("tick値が小さいノーツを奥に描画", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DrawSmallerTickToBack, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DrawSmallerTickToBack = isOn;
				}),
				UIElementInfoFactory.CreateSlider("クリップボードキャッシュ最大数", 1f, 100f, SliderValueType.Integer, "N0", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.MaxClipboardCacheCount, (float v) =>
				{
					int maxClipboardCacheCount;
					if (v == float.PositiveInfinity)
					{
						maxClipboardCacheCount = int.MinValue;
					}
					else
					{
						maxClipboardCacheCount = ((v == v) ? ((!(v < 2.1474836E+09f)) ? int.MaxValue : ((v > -2.1474836E+09f) ? ((int)v) : int.MinValue)) : 0);
					}
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.MaxClipboardCacheCount = maxClipboardCacheCount;
				}),
				UIElementInfoFactory.CreateText("自動保存設定"),
				UIElementInfoFactory.CreateCheckBox("自動保存ON/OFF", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled = isOn;
				}),
				UIElementInfoFactory.CreateSlider("自動保存間隔（秒）", 5f, 3600f, SliderValueType.Integer, "N0", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveInterval, (float v) =>
				{
					int autoSaveInterval;
					if (v == float.PositiveInfinity)
					{
						autoSaveInterval = int.MinValue;
					}
					else
					{
						autoSaveInterval = ((v == v) ? ((!(v < 2.1474836E+09f)) ? int.MaxValue : ((v > -2.1474836E+09f) ? ((int)v) : int.MinValue)) : 0);
					}
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveInterval = autoSaveInterval;
				}),
				UIElementInfoFactory.CreateText("表示線設定"),
				UIElementInfoFactory.CreateCheckBox("小節線表示", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines = isOn;
				}),
				UIElementInfoFactory.CreateCheckBox("拍線表示", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBeatLines, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBeatLines = isOn;
				}),
				UIElementInfoFactory.CreateCheckBox("分解能補助線表示", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines = isOn;
				}),
				UIElementInfoFactory.CreateText("音声設定"),
				UIElementInfoFactory.CreateCheckBox("楽曲再生時にSEを鳴らす", () => global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled, (bool isOn) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled = isOn;
				}),
				UIElementInfoFactory.CreateText("クロックメニュー設定")
			});
			list.AddRange(new IUIElementInfo[4]
			{
				UIElementInfoFactory.CreateText("システム"),
				UIElementInfoFactory.CreateButton("設定データをリセット", () =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ResetSettingData();
					_isUIComponentsCreated = false;
					Setup();
				}),
				UIElementInfoFactory.CreateButton("オプションダイアログ", () =>
				{
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.OptionDialog>(global::Sekai.DialogType.OptionDialog, null).Setup(0, canAssetSetting: true, canBlockListSetting: true, showCustomScoreTab: true, showCommunicationTab: false);
				}),
				UIElementInfoFactory.CreateButton("クリップボードをすべて削除", OnClearClipboardButtonClicked)
			});
			_settingItems = list.ToArray();
			IUIElementInfo[] settingItems = _settingItems;
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				int num5 = settingItems.Length;
				if (num3 >= num5)
				{
					return;
				}
				if ((uint)num3 >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MusicScoreMakerOptionUIBuilder uiBuilder = _uiBuilder;
				if (uiBuilder == null)
				{
					break;
				}
				uiBuilder.CreateUIElement(parent: _uiParent, item: settingItems[(nint)num3], index: num4);
				settingItems = _settingItems;
				num3++;
				num4++;
			}
			throw new global::System.NullReferenceException();
		}

		private void ClearChildObjects(global::UnityEngine.Transform parent)
		{
			if (parent == null)
			{
				return;
			}
			int childCount = parent.childCount;
			if (childCount + -1 < 0)
			{
				return;
			}
			int num = childCount + -1;
			while (true)
			{
				UnityEngine.Object.Destroy(parent.GetChild(num).gameObject);
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		protected override void OnClickOK()
		{
			ApplyData();
			Close();
		}

		private void ApplyData()
		{
			MusicScoreMakerOptionUIBuilder uiBuilder = _uiBuilder;
			int selectedLayoutPatternIndexPortrait;
			if (uiBuilder != null)
			{
				selectedLayoutPatternIndexPortrait = uiBuilder.GetSelectedLayoutPatternIndexPortrait();
				int selectedLayoutPatternIndexLandscape = uiBuilder.GetSelectedLayoutPatternIndexLandscape();
				_selectedLayoutPatternIndexPortrait = selectedLayoutPatternIndexPortrait;
				_selectedLayoutPatternIndexLandscape = selectedLayoutPatternIndexLandscape;
			}
			else
			{
				selectedLayoutPatternIndexPortrait = _selectedLayoutPatternIndexPortrait;
			}
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SelectedLayoutPatternIndexPortrait = selectedLayoutPatternIndexPortrait;
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SelectedLayoutPatternIndexLandscape = _selectedLayoutPatternIndexLandscape;
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshNoteDrawingOrderEvent());
		}

		public void RebuildUI()
		{
			_uiBuilder?.ClearElements();
			_isUIComponentsCreated = false;
			CreateUIComponents();
			_isUIComponentsCreated = true;
		}
	}
}
