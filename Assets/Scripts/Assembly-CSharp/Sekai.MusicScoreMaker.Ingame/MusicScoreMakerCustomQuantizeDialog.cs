using System;
using System.Collections.Generic;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame
{
	public class MusicScoreMakerCustomQuantizeDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _quantizeDivisionInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumericSelector _quantizeDivisionSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _resultText;

		private int _baseNoteDivision = 4;

		private int _splitCount = 4;

		private readonly global::System.Collections.Generic.List<global::Sekai.UI.CustomButton> _presetButtons = new global::System.Collections.Generic.List<global::Sekai.UI.CustomButton>();

		private int _maxDivision;

		private static readonly float[] VARIATION_VALUES;

		public void Setup(int currentDivision)
		{
			_maxDivision = 1920;
			_baseNoteDivision = 4;
			_splitCount = ((currentDivision >= 1921) ? 480 : ((currentDivision < 4) ? 1 : ((int)((uint)((currentDivision >= 0) ? currentDivision : (currentDivision + 3)) >> 2 << 2) >> 2)));
			if (_quantizeDivisionInputField != null)
			{
				_quantizeDivisionInputField.contentType = global::TMPro.TMP_InputField.ContentType.IntegerNumber;
				_quantizeDivisionInputField.characterLimit = 3;
				_quantizeDivisionInputField.text = _splitCount.ToString();
				_quantizeDivisionInputField.onValueChanged.AddListener(OnInputValueChanged);
				_quantizeDivisionInputField.onEndEdit.AddListener(OnQuantizeDivisionInputEndEdit);
			}
			if (_quantizeDivisionSelector != null)
			{
				int maxDivision = _maxDivision;
				int baseNoteDivision = _baseNoteDivision;
				global::Sekai.UIPartsNumericSelector quantizeDivisionSelector = _quantizeDivisionSelector;
				int splitCount = _splitCount;
				float[] vARIATION_VALUES = VARIATION_VALUES;
				string empty = string.Empty;
				global::System.Action onUpdateAction = OnSelectorValueChanged;
				if (quantizeDivisionSelector is null)
				{
					throw new global::System.NullReferenceException();
				}
				float value = splitCount;
				int num = maxDivision;
				int num2 = baseNoteDivision;
				int num3 = num;
				quantizeDivisionSelector.Setup(value, 1, num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				}, vARIATION_VALUES, empty, "0", onUpdateAction);
			}
			UpdateResultText();
		}

		private void CalculateBaseNoteAndSplit(int division)
		{
			_baseNoteDivision = 4;
			_splitCount = ((division <= 3) ? 1 : ((int)((uint)((division >= 0) ? division : (division + 3)) >> 2 << 2) >> 2));
		}

		private void OnInputValueChanged(string value)
		{
			if (!int.TryParse(value, out var result))
			{
				return;
			}
			int splitCount;
			if (result >= 1)
			{
				int maxDivision = _maxDivision;
				int baseNoteDivision = _baseNoteDivision;
				int num = result;
				int num2 = maxDivision;
				int num3 = baseNoteDivision;
				int num4 = num2;
				if (num > num3 switch
				{
					0 => 0, 
					-1 => -num4, 
					_ => num4 / num3, 
				})
				{
					int num5 = maxDivision;
					int num6 = baseNoteDivision;
					int num7 = num5;
					splitCount = num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					};
				}
				else if (_quantizeDivisionSelector != null)
				{
					float value2 = _quantizeDivisionSelector.Value;
					int num8;
					if (value2 == float.PositiveInfinity)
					{
						num8 = int.MinValue;
					}
					else
					{
						float num9 = value2;
						num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
					}
					if (num8 == result)
					{
						splitCount = result;
					}
					else
					{
						_quantizeDivisionSelector.UpdateValue((float)result);
						splitCount = result;
					}
				}
				else
				{
					splitCount = result;
				}
			}
			else
			{
				splitCount = 1;
			}
			UpdateSplitCount(splitCount);
		}

		private void OnQuantizeDivisionInputEndEdit(string value)
		{
			int maxDivision = _maxDivision;
			int baseNoteDivision = _baseNoteDivision;
			int splitCount;
			if (int.TryParse(value, out var result))
			{
				if (result >= 1)
				{
					int num = result;
					int num2 = num;
					int num3 = maxDivision;
					int num4 = baseNoteDivision;
					int num5 = num3;
					int num9;
					if (num2 > num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					})
					{
						int num6 = maxDivision;
						int num7 = baseNoteDivision;
						int num8 = num6;
						num9 = num7 switch
						{
							0 => 0, 
							-1 => -num8, 
							_ => num8 / num7, 
						};
					}
					else
					{
						num9 = num;
					}
					splitCount = num9;
				}
				else
				{
					splitCount = 1;
				}
			}
			else
			{
				int num = 1;
				int num10 = num;
				int num11 = maxDivision;
				int num12 = baseNoteDivision;
				int num13 = num11;
				int num17;
				if (num10 > num12 switch
				{
					0 => 0, 
					-1 => -num13, 
					_ => num13 / num12, 
				})
				{
					int num14 = maxDivision;
					int num15 = baseNoteDivision;
					int num16 = num14;
					num17 = num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					};
				}
				else
				{
					num17 = num;
				}
				splitCount = num17;
			}
			UpdateSplitCount(splitCount);
		}

		private void OnSelectorValueChanged()
		{
			if (_quantizeDivisionSelector != null)
			{
				float value = _quantizeDivisionSelector.Value;
				int splitCount;
				if (value == float.PositiveInfinity)
				{
					splitCount = int.MinValue;
				}
				else
				{
					float num = value;
					splitCount = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				UpdateSplitCount(splitCount);
			}
		}

		private void UpdateSplitCount(int splitCount)
		{
			if (splitCount >= 1)
			{
				int baseNoteDivision = _baseNoteDivision;
				int maxDivision = _maxDivision;
				_splitCount = splitCount;
				int splitCount2;
				if (baseNoteDivision * splitCount <= maxDivision)
				{
					splitCount2 = splitCount;
				}
				else
				{
					int num = maxDivision;
					int num2 = baseNoteDivision;
					int num3 = num;
					_splitCount = num2 switch
					{
						0 => 0, 
						-1 => -num3, 
						_ => num3 / num2, 
					};
					int num4 = maxDivision;
					int num5 = baseNoteDivision;
					int num6 = num4;
					splitCount2 = num5 switch
					{
						0 => 0, 
						-1 => -num6, 
						_ => num6 / num5, 
					};
				}
				SyncInputFields(splitCount2);
				UpdateResultText();
			}
		}

		private void SyncInputFields(int splitCount)
		{
			int num;
			if (!(_quantizeDivisionInputField != null))
			{
				num = splitCount;
			}
			else
			{
				global::Sekai.UI.CustomInputFieldTextMesh quantizeDivisionInputField = _quantizeDivisionInputField;
				num = splitCount;
				quantizeDivisionInputField.SetTextWithoutNotify(num.ToString());
			}
			if (_quantizeDivisionSelector != null)
			{
				float value = _quantizeDivisionSelector.Value;
				int num2;
				if (value == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = value;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				if (num2 != num)
				{
					_quantizeDivisionSelector.UpdateValue((float)num);
				}
			}
		}

		public int GetInputDivision()
		{
			if (_quantizeDivisionSelector != null)
			{
				float value = _quantizeDivisionSelector.Value;
				int baseNoteDivision = _baseNoteDivision;
				int maxDivision = _maxDivision;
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
				int result;
				if (num * baseNoteDivision > maxDivision)
				{
					result = maxDivision;
				}
				else
				{
					int num3;
					if (value == float.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						float num4 = value;
						num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
					result = num3 * baseNoteDivision;
				}
				return result;
			}
			int baseNoteDivision2;
			int num5;
			if (_quantizeDivisionInputField != null)
			{
				if (!int.TryParse(_quantizeDivisionInputField.text, out var result2))
				{
					baseNoteDivision2 = _baseNoteDivision;
					num5 = _splitCount;
				}
				else
				{
					baseNoteDivision2 = _baseNoteDivision;
					num5 = result2;
				}
			}
			else
			{
				baseNoteDivision2 = _baseNoteDivision;
				num5 = _splitCount;
			}
			int maxDivision2 = _maxDivision;
			return (num5 * baseNoteDivision2 <= maxDivision2) ? (num5 * baseNoteDivision2) : maxDivision2;
		}

		private void UpdateResultText()
		{
			if (!(_resultText == null))
			{
				global::Sekai.UI.CustomTextMesh resultText = _resultText;
				int baseNoteDivision = _baseNoteDivision;
				int splitCount = _splitCount;
				int maxDivision = _maxDivision;
				resultText.UseWordingKey = true;
				object[] array = new object[1];
				object obj = ((splitCount * baseNoteDivision <= maxDivision) ? (splitCount * baseNoteDivision) : maxDivision);
				if (obj != null)
				{
					array[0] = obj;
					resultText.SetWordingText("WORD_QUANTIZE_RESULT_FORMAT", array);
				}
				else
				{
					array[0] = obj;
					resultText.SetWordingText("WORD_QUANTIZE_RESULT_FORMAT", array);
				}
			}
		}

		private void OnDestroy()
		{
			if (_quantizeDivisionInputField != null)
			{
				_quantizeDivisionInputField.onValueChanged.RemoveAllListeners();
				_quantizeDivisionInputField.onEndEdit.RemoveAllListeners();
			}
			foreach (global::Sekai.UI.CustomButton presetButton in _presetButtons)
			{
				if (presetButton != null)
				{
					presetButton.onClick.RemoveAllListeners();
				}
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomButton> presetButtons = _presetButtons;
			int count = presetButtons.Count;
			presetButtons.Clear();
		}

		static MusicScoreMakerCustomQuantizeDialog()
		{
			float[] array = new float[2];
			int num = array.Length;
			array[0] = 10f;
			array[1] = 1f;
			VARIATION_VALUES = array;
		}
	}
}
