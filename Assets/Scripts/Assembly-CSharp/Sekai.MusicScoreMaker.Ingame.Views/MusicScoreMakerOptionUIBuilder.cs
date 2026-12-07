using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerOptionUIBuilder
	{
		private readonly global::Sekai.UI.CustomSlider _sliderPrefab;

		private readonly global::Sekai.UI.CustomToggle _checkBoxPrefab;

		private readonly global::Sekai.UI.CustomButton _buttonPrefab;

		private readonly global::Sekai.UI.CustomTextMesh _textPrefab;

		private readonly global::Sekai.UI.CustomToggle _togglePrefab;

		private readonly global::UnityEngine.Transform _toggleParentPrefab;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.GameObject> _generatedUIElements;

		private readonly global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> _sliders;

		private readonly global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> _checkBoxes;

		private readonly global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>> _toggleGroups;

		private readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> _toggleParents;

		private int _selectedLayoutPatternIndexPortrait;

		private int _selectedLayoutPatternIndexLandscape;

		private int _sectionCreationCount;

		private MusicScoreMakerOptionDialog _parentDialog;

		public MusicScoreMakerOptionUIBuilder(global::Sekai.UI.CustomSlider sliderPrefab, global::Sekai.UI.CustomToggle checkBoxPrefab, global::Sekai.UI.CustomButton buttonPrefab, global::Sekai.UI.CustomTextMesh textPrefab, global::Sekai.UI.CustomToggle togglePrefab, global::UnityEngine.Transform toggleParentPrefab, global::System.Collections.Generic.List<global::UnityEngine.GameObject> generatedUIElements, global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> sliders, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> checkBoxes, global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>> toggleGroups, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> toggleParents, int selectedLayoutPatternIndexPortrait, int selectedLayoutPatternIndexLandscape)
		{
			_sliderPrefab = sliderPrefab;
			_checkBoxPrefab = checkBoxPrefab;
			_buttonPrefab = buttonPrefab;
			_textPrefab = textPrefab;
			_togglePrefab = togglePrefab;
			_toggleParentPrefab = toggleParentPrefab;
			_generatedUIElements = generatedUIElements;
			_sliders = sliders;
			_checkBoxes = checkBoxes;
			_toggleGroups = toggleGroups;
			_toggleParents = toggleParents;
			_selectedLayoutPatternIndexPortrait = selectedLayoutPatternIndexPortrait;
			_selectedLayoutPatternIndexLandscape = selectedLayoutPatternIndexLandscape;
		}

		public void CreateUIElement(IUIElementInfo item, int index, global::UnityEngine.Transform parent)
		{
			UIElementType elementType = item.ElementType;
			if ((uint)elementType > 5u)
			{
				return;
			}
			switch (elementType)
			{
			case UIElementType.Toggle:
				if (!(item is ToggleElementInfo))
				{
					throw new global::System.InvalidCastException();
				}
				CreateToggleElement(item as ToggleElementInfo);
				break;
			case UIElementType.ToggleParent:
				if (!(item is ToggleParentElementInfo))
				{
					throw new global::System.InvalidCastException();
				}
				CreateToggleParentElement(item as ToggleParentElementInfo, parent);
				break;
			case UIElementType.Text:
				if (!(item is TextElementInfo))
				{
					throw new global::System.InvalidCastException();
				}
				CreateTextElement(item as TextElementInfo, parent);
				break;
			case UIElementType.Button:
				if (!(item is ButtonElementInfo))
				{
					throw new global::System.InvalidCastException();
				}
				CreateButtonElement(item as ButtonElementInfo, parent);
				break;
			case UIElementType.CheckBox:
				if (!(item is CheckBoxElementInfo))
				{
					throw new global::System.InvalidCastException();
				}
				CreateCheckBoxElement(item as CheckBoxElementInfo, parent);
				break;
			default:
				if (!(item is SliderElementInfo))
				{
					throw new global::System.InvalidCastException();
				}
				CreateSliderElement(item as SliderElementInfo, index, parent);
				break;
			}
		}

		private void CreateSliderElement(SliderElementInfo item, int index, global::UnityEngine.Transform parent)
		{
			global::Sekai.UI.CustomSlider slider;
			global::Sekai.UI.CustomSlider item2 = (slider = UnityEngine.Object.Instantiate(_sliderPrefab, parent));
			_sliders.Add(item2);
			global::Sekai.UI.CustomSlider customSlider = slider;
			_generatedUIElements.Add(customSlider.gameObject);
			global::Sekai.UI.CustomTextMesh[] labels = slider.GetComponentsInChildren<global::Sekai.UI.CustomTextMesh>();
			global::Sekai.UI.CustomTextMesh[] array = labels;
			int num = array.Length;
			if (num != 0)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				SliderElementInfo sliderElementInfo = item;
				if (sliderElementInfo == null)
				{
					throw new global::System.NullReferenceException();
				}
				array[0].text = sliderElementInfo.DisplayName;
			}
			SliderElementInfo sliderElementInfo2 = item;
			slider.minValue = sliderElementInfo2.MinValue;
			SliderElementInfo sliderElementInfo3 = item;
			slider.maxValue = sliderElementInfo3.MaxValue;
			SliderElementInfo sliderElementInfo4 = item;
			slider.wholeNumbers = sliderElementInfo4.ValueType == SliderValueType.Integer;
			global::System.Func<float> getFloatValue = item.GetFloatValue;
			slider.value = getFloatValue();
			global::Sekai.UI.CustomTextMesh[] array2 = labels;
			if (array2.Length >= 2)
			{
				UpdateSliderValueDisplay(slider, item, array2[1]);
			}
			slider.onValueChanged.AddListener((float value) =>
			{
				item.SetFloatValue(value);
				global::Sekai.UI.CustomTextMesh[] array3 = labels;
				if (array3.Length >= 2)
				{
					this.UpdateSliderValueDisplay(slider, item, array3[1]);
				}
			});
		}

		private void CreateCheckBoxElement(CheckBoxElementInfo item, global::UnityEngine.Transform parent)
		{
			object[] args;
			string formatMessage;
			if (_checkBoxPrefab == null)
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "_checkBoxPrefab is null! Please assign the prefab in the inspector.";
			}
			else
			{
				global::Sekai.UI.CustomToggle customToggle = UnityEngine.Object.Instantiate(_checkBoxPrefab, parent);
				if (!(customToggle == null))
				{
					_checkBoxes.Add(customToggle);
					_generatedUIElements.Add(customToggle.gameObject);
					global::Sekai.UI.CustomTextMesh componentInChildren = customToggle.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>();
					if (componentInChildren != null)
					{
						componentInChildren.text = item.DisplayName;
					}
					customToggle.group = null;
					CheckBoxElementInfo checkBoxElementInfo = item;
					global::System.Func<bool> getBoolValue = checkBoxElementInfo.GetBoolValue;
					if (getBoolValue != null)
					{
						customToggle.isOn = getBoolValue();
					}
					else
					{
						global::CP.LogUtility.LogError("getBoolValue is null for " + checkBoxElementInfo.DisplayName);
					}
					customToggle.onValueChanged.AddListener((bool isOn) =>
					{
						CheckBoxElementInfo checkBoxElementInfo2 = item;
						global::System.Action<bool> setBoolValue = checkBoxElementInfo2.SetBoolValue;
						if (setBoolValue != null)
						{
							setBoolValue(isOn);
							if (!(item.DisplayName == "小節線表示"))
							{
								if (item.DisplayName == "拍線表示")
								{
									global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent());
								}
								else if (item.DisplayName == "分解能補助線表示")
								{
									global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent());
								}
							}
							else
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent());
							}
						}
						else
						{
							global::CP.LogUtility.LogError("setBoolValue is null for " + checkBoxElementInfo2.DisplayName);
						}
					});
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "Failed to instantiate checkBox!";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void CreateButtonElement(ButtonElementInfo item, global::UnityEngine.Transform parent)
		{
			global::Sekai.UI.CustomButton customButton = UnityEngine.Object.Instantiate(_buttonPrefab, parent);
			_generatedUIElements.Add(customButton.gameObject);
			global::Sekai.UI.CustomTextMesh componentInChildren = customButton.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>();
			if (componentInChildren != null)
			{
				componentInChildren.text = item.DisplayName;
			}
			customButton.RemoveAllAndAddListener(() =>
			{
				item.ButtonAction?.Invoke();
			});
		}

		private void CreateTextElement(TextElementInfo item, global::UnityEngine.Transform parent)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = UnityEngine.Object.Instantiate(_textPrefab, parent);
			_generatedUIElements.Add(customTextMesh.gameObject);
			customTextMesh.text = item.DisplayName;
		}

		private void CreateToggleParentElement(ToggleParentElementInfo item, global::UnityEngine.Transform parent)
		{
			if (!_toggleParents.ContainsKey(item.ToggleGroupId))
			{
				global::UnityEngine.Transform transform = UnityEngine.Object.Instantiate(_toggleParentPrefab, parent);
				global::Sekai.UI.CustomTextMesh componentInChildren = transform.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>();
				if (componentInChildren != null)
				{
					componentInChildren.text = item.DisplayName;
				}
				_toggleParents[item.ToggleGroupId] = transform;
				_toggleGroups[item.ToggleGroupId] = new global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle>();
				_generatedUIElements.Add(transform.gameObject);
			}
		}

		private void CreateToggleElement(ToggleElementInfo item)
		{
			ToggleElementInfo toggleElementInfo = item;
			global::Sekai.UI.CustomToggle toggle = UnityEngine.Object.Instantiate(_togglePrefab, _toggleParents[toggleElementInfo.ToggleGroupId]);
			global::Sekai.UI.CustomToggle customToggle = toggle;
			_generatedUIElements.Add(customToggle.gameObject);
			if (item.ToggleGroupId == "layoutPatternPortrait")
			{
				ToggleElementInfo toggleElementInfo2 = item;
				global::Sekai.UI.CustomToggle customToggle2 = toggle;
				int selectedLayoutPatternIndexPortrait = _selectedLayoutPatternIndexPortrait;
				customToggle2.isOn = toggleElementInfo2.LayoutPatternIndex == selectedLayoutPatternIndexPortrait;
			}
			else if (item.ToggleGroupId == "layoutPatternLandscape")
			{
				ToggleElementInfo toggleElementInfo2 = item;
				global::Sekai.UI.CustomToggle customToggle2 = toggle;
				int selectedLayoutPatternIndexPortrait = _selectedLayoutPatternIndexLandscape;
				customToggle2.isOn = toggleElementInfo2.LayoutPatternIndex == selectedLayoutPatternIndexPortrait;
			}
			int layoutPatternIndex = item.LayoutPatternIndex;
			global::Sekai.UI.CustomToggle customToggle3 = toggle;
			int patternIndex = layoutPatternIndex;
			customToggle3.onValueChanged.AddListener((bool isOn) =>
			{
				if (isOn)
				{
					MusicScoreMakerOptionUIBuilder musicScoreMakerOptionUIBuilder;
					if (item.ToggleGroupId == "layoutPatternPortrait")
					{
						musicScoreMakerOptionUIBuilder = this;
						musicScoreMakerOptionUIBuilder._selectedLayoutPatternIndexPortrait = patternIndex;
					}
					else
					{
						bool flag = item.ToggleGroupId == "layoutPatternLandscape";
						musicScoreMakerOptionUIBuilder = this;
						if (flag)
						{
							musicScoreMakerOptionUIBuilder._selectedLayoutPatternIndexLandscape = patternIndex;
						}
					}
					ToggleElementInfo toggleElementInfo4 = item;
					{
						foreach (global::Sekai.UI.CustomToggle item2 in musicScoreMakerOptionUIBuilder._toggleGroups[toggleElementInfo4.ToggleGroupId])
						{
							if (item2 != toggle)
							{
								item2.SetIsOnWithoutNotify(value: false);
							}
						}
						return;
					}
				}
				toggle.SetIsOnWithoutNotify(value: true);
			});
			global::Sekai.UI.CustomTextMesh componentInChildren = toggle.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>();
			if (componentInChildren != null)
			{
				componentInChildren.text = item.DisplayName;
			}
			ToggleElementInfo toggleElementInfo3 = item;
			_toggleGroups[toggleElementInfo3.ToggleGroupId].Add(toggle);
		}

		private void UpdateSliderValueDisplay(global::Sekai.UI.CustomSlider slider, SliderElementInfo item, global::Sekai.UI.CustomTextMesh valueLabel)
		{
			SliderValueType valueType = item.ValueType;
			float value = slider.value;
			string text;
			if (valueType == SliderValueType.Integer)
			{
				string format = item.Format;
				int num;
				if (value == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = value;
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				text = ((int)num).ToString(format);
			}
			else
			{
				text = value.ToString(item.Format);
			}
			valueLabel.text = text;
		}

		public int GetSelectedLayoutPatternIndexPortrait()
		{
			return _selectedLayoutPatternIndexPortrait;
		}

		public int GetSelectedLayoutPatternIndexLandscape()
		{
			return _selectedLayoutPatternIndexLandscape;
		}

		public void CleanupClockMenuPreview()
		{
			_sectionCreationCount = 0;
		}

		public void SetParentDialog(MusicScoreMakerOptionDialog parentDialog)
		{
			_parentDialog = parentDialog;
		}

		private void OnSectionOrderChanged()
		{
			_parentDialog?.RebuildUI();
		}

		public void ClearElements()
		{
			foreach (global::UnityEngine.GameObject generatedUIElement in _generatedUIElements)
			{
				if (generatedUIElement != null)
				{
					UnityEngine.Object.DestroyImmediate(generatedUIElement);
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> generatedUIElements = _generatedUIElements;
			int count = generatedUIElements.Count;
			generatedUIElements.Clear();
			global::System.Collections.Generic.List<global::Sekai.UI.CustomSlider> sliders = _sliders;
			int count2 = sliders.Count;
			sliders.Clear();
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> checkBoxes = _checkBoxes;
			int count3 = checkBoxes.Count;
			checkBoxes.Clear();
			foreach (global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> value in _toggleGroups.Values)
			{
				if (value != null)
				{
					int count4 = value.Count;
					value.Clear();
				}
			}
			_toggleGroups.Clear();
			_toggleParents.Clear();
			_sectionCreationCount = 0;
		}
	}
}
