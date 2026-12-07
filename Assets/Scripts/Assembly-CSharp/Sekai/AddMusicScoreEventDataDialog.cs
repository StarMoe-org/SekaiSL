using System;
using System.Collections.Generic;
using System.Globalization;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public class AddMusicScoreEventDataDialog : Common2ButtonDialog
	{
		private struct BpmValueParseResult
		{
			public int DotIndex;

			public bool HasDecimal;

			public int IntegerLength;

			public int DecimalLength;
		}

		private const int MAX_BPM_INTEGER_DIGITS = 3;

		private const int MAX_BPM_DECIMAL_DIGITS = 3;

		private const int MIN_BPM_VALUE = 1;

		private const string MIN_BPM_VALUE_STRING = "1";

		private const int MAX_BPM_VALUE = 999;

		private const string MAX_BPM_VALUE_STRING = "999";

		private const string DECIMAL_POINT = ".";

		private const int MAX_BPM_CHARACTER_LIMIT = 7;

		private const string DEFAULT_BPM_VALUE = "120";

		private const string DEFAULT_HIGH_SPEED_VALUE = "1.0";

		private const string DEFAULT_TIME_SIGNATURE_VALUE = "4";

		private const int MIN_TIME_SIGNATURE_NUMERATOR = 1;

		private const int MAX_TIME_SIGNATURE_NUMERATOR = 99;

		private const int TIME_SIGNATURE_NUMERATOR_CHARACTER_LIMIT = 2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsNumericInputField _inputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _slashText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _dropdown;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _deleteButton;

		private global::System.Action _onClickDelete;

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType _currentEventType;

		public string InputFieldText => _inputField.text;

		public string DropdownText => _dropdown.options[_dropdown.value].text;

		public void ShowDeleteButton(global::System.Action onClickDelete)
		{
			_onClickDelete = onClickDelete;
			_deleteButton.RemoveAllAndAddListener(OnClickDelete);
		}

		public void HideDeleteButton()
		{
			if (_deleteButton != null)
			{
				_deleteButton.gameObject.SetActive(value: false);
			}
			_onClickDelete = null;
		}

		private void OnClickDelete()
		{
			_onClickDelete?.Invoke();
			_onClickDelete = null;
			Close();
		}

		private static string FormatBpmForInput(decimal bpm)
		{
			string text;
			if (bpm <= 1m)
			{
				text = "1";
			}
			else
			{
				decimal num = 0m;
				if (bpm >= 999m)
				{
					text = "999";
				}
				else
				{
					string text2 = decimal.Round(bpm, 3, global::System.MidpointRounding.AwayFromZero).ToString("G", global::System.Globalization.CultureInfo.InvariantCulture);
					int num2 = text2.IndexOf((!string.IsNullOrEmpty(".")) ? "."[0] : '.');
					if ((uint)num2 >> 31 << 31 != 0)
					{
						text = ((text2.Length >= 4) ? text2.Substring(0, 3) : text2);
					}
					else
					{
						text = text2.Substring(0, num2);
						if (text.Length >= 4)
						{
							text = text.Substring(0, 3);
						}
						string text3 = text2.Substring(num2 + 1);
						if (text3.Length >= 4)
						{
							text3 = text3.Substring(0, 3);
						}
						string text4 = text3.TrimEnd('0');
						if (!string.IsNullOrEmpty(text4))
						{
							text = text + "." + text4;
						}
					}
				}
			}
			return text;
		}

		private static int TimeSignatureDenominatorToDropdownIndex(int denominator)
		{
			if (denominator > 8)
			{
				switch (denominator)
				{
				case 64:
					return 5;
				case 32:
					return 4;
				case 16:
					return 3;
				}
			}
			else if ((uint)(denominator + -2) < 7u)
			{
				return (denominator + -2 != 0) ? ((denominator + -2 == 1) ? 1 : ((denominator + -2 == 2) ? 1 : ((denominator + -2 == 3) ? 1 : ((denominator + -2 == 4) ? 1 : ((denominator + -2 == 5) ? 1 : 2))))) : 0;
			}
			return 1;
		}

		public void Setup(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType musicScoreEventType, decimal? initialBpm = null, float? initialHighSpeed = null, (int numerator, int denominator)? initialTimeSignature = null)
		{
			global::Sekai.UI.UIPartsNumericInputField inputField = _inputField;
			_currentEventType = musicScoreEventType;
			inputField.onValueChanged.RemoveAllListeners();
			_inputField.onEndEdit.RemoveAllListeners();
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (musicScoreEventType != global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
			{
				switch (musicScoreEventType)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM:
					messageBodyTextMesh.text = WordingManager.Get("MSG_CHANGE_BPM_AT_TIMING");
					_inputField.text = ((!initialBpm.HasValue) ? "120" : FormatBpmForInput(((decimal?)initialBpm).Value));
					_inputField.contentType = global::TMPro.TMP_InputField.ContentType.DecimalNumber;
					_inputField.characterLimit = 7;
					_inputField.onValueChanged.AddListener(ValidateBpmInput);
					_inputField.onEndEdit.AddListener(OnBpmInputEndEdit);
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed:
					messageBodyTextMesh.text = WordingManager.Get("MSG_CHANGE_NOTE_SPEED_AT_TIMING");
					_inputField.text = ((!initialHighSpeed.HasValue) ? "1.0" : FormatHighSpeedForInput(((float?)initialHighSpeed).Value));
					_inputField.contentType = global::TMPro.TMP_InputField.ContentType.DecimalNumber;
					break;
				}
				_inputField.gameObject.SetActive(value: true);
				_slashText.gameObject.SetActive(value: false);
				gameObject = _dropdown.gameObject;
				active = false;
			}
			else
			{
				messageBodyTextMesh.text = WordingManager.Get("MSG_CHANGE_TIME_SIGNATURE_AT_TIMING");
				int item2;
				int num;
				if (initialTimeSignature.HasValue)
				{
					int item = initialTimeSignature.GetValueOrDefault().numerator;
					item2 = initialTimeSignature.GetValueOrDefault().denominator;
					num = item;
				}
				else
				{
					(int, int) tuple = default;
					tuple = (4, 4);
					int item3 = tuple.Item1;
					item2 = tuple.Item2;
					num = item3;
				}
				_inputField.text = ((((num >= 99) ? 99 : num) <= 1) ? 1 : ((num >= 99) ? 99 : num)).ToString();
				_inputField.contentType = global::TMPro.TMP_InputField.ContentType.Custom;
				_inputField.lineType = global::TMPro.TMP_InputField.LineType.SingleLine;
				_inputField.inputType = global::TMPro.TMP_InputField.InputType.Standard;
				_inputField.keyboardType = global::UnityEngine.TouchScreenKeyboardType.NumbersAndPunctuation;
				_inputField.characterValidation = global::TMPro.TMP_InputField.CharacterValidation.Integer;
				_inputField.characterLimit = 2;
				_inputField.onValueChanged.AddListener(ValidateTimeSignatureNumeratorInput);
				_inputField.onEndEdit.AddListener(OnTimeSignatureNumeratorInputEndEdit);
				_inputField.gameObject.SetActive(value: true);
				_slashText.gameObject.SetActive(value: true);
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				list.Add("2");
				list.Add("4");
				list.Add("8");
				list.Add("16");
				list.Add("32");
				list.Add("64");
				int index;
				if (item2 > 8)
				{
					if (item2 != 16)
					{
						if (item2 != 32)
						{
							if (item2 != 64)
							{
								index = 1;
								goto IL_07a7;
							}
							index = 5;
						}
						else
						{
							index = 4;
						}
					}
					else
					{
						index = 3;
					}
				}
				else
				{
					if ((uint)(item2 + -2) >= 7u)
					{
						index = 1;
						goto IL_07a7;
					}
					index = ((item2 + -2 != 0) ? ((item2 + -2 == 1) ? 1 : ((item2 + -2 == 2) ? 1 : ((item2 + -2 == 3) ? 1 : ((item2 + -2 == 4) ? 1 : ((item2 + -2 == 5) ? 1 : 2))))) : 0);
				}
				IL_07a7:
				_dropdown.Setup(list, index, null);
				gameObject = _dropdown.gameObject;
				active = true;
			}
			gameObject.SetActive(active);
			return;
		}

		private static string FormatHighSpeedForInput(float value)
		{
			return ((float)value).ToString("G9");
		}

		private void OnBpmInputEndEdit(string value)
		{
			decimal num = ((!decimal.TryParse(value, global::System.Globalization.NumberStyles.Number, global::System.Globalization.CultureInfo.InvariantCulture, out var result)) ? 1m : result);
			decimal num2 = 1m;
			decimal num3 = 0m;
			decimal d = 999m;
			decimal d2 = num;
			decimal num4 = global::System.Math.Min(d, d2);
			decimal d3 = num2;
			decimal d4 = num4;
			decimal bpm = global::System.Math.Max(d3, d4);
			_inputField.SetTextWithoutNotify(FormatBpmForInput(bpm));
		}

		private void ValidateTimeSignatureNumeratorInput(string value)
		{
			if (!int.TryParse(value, out var result))
			{
				return;
			}
			if (result > 0)
			{
				if (result >= 100)
				{
					_inputField.SetTextWithoutNotify(99.ToString());
				}
			}
			else
			{
				_inputField.SetTextWithoutNotify(1.ToString());
			}
		}

		private void OnTimeSignatureNumeratorInputEndEdit(string value)
		{
			int num = ((!int.TryParse(value, out var result) || result < 1) ? 1 : ((result >= 99) ? 99 : result));
			_inputField.SetTextWithoutNotify(num.ToString());
		}

		private void ValidateBpmInput(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				BpmValueParseResult parseResult = ParseBpmValue(value);
				ValidateBpmIntegerPart(value, parseResult.IntegerLength, out var needsUpdate, out var use);
				if (needsUpdate || parseResult.DecimalLength >= 4)
				{
					string textWithoutNotify = BuildValidatedBpmValue(value, parseResult, use, parseResult.DecimalLength > 3);
					_inputField.SetTextWithoutNotify(textWithoutNotify);
				}
			}
		}

		private BpmValueParseResult ParseBpmValue(string value)
		{
			int num = value.IndexOf("."[0]);
			int length = value.Length;
			return new BpmValueParseResult
			{
				DotIndex = num,
				HasDecimal = ((uint)num >> 31 == 0),
				IntegerLength = ((num < 0) ? length : num),
				DecimalLength = ((length + ~num) & ~((int)((uint)num >> 31 << 31) >> 31))
			};
		}

		private void ValidateBpmIntegerPart(string value, int integerLength, out bool needsUpdate, out bool use999)
		{
			needsUpdate = false;
			use999 = false;
			if (integerLength < 4)
			{
				if (integerLength >= 1 && ParseIntegerValue(value, integerLength) >= 1000)
				{
					needsUpdate = true;
					use999 = true;
				}
			}
			else
			{
				needsUpdate = true;
				use999 = ParseIntegerValue(value, 3) > 999;
			}
		}

		private int ParseIntegerValue(string value, int length)
		{
			int num2;
			if (length >= 1)
			{
				int num = 0;
				num2 = 0;
				while (num < value.Length)
				{
					char c = value[num];
					int num3 = num2 * 10 + c + -48;
					if (length != num + 1)
					{
						int num4 = num + 1;
						num2 = (((uint)(ushort)(c + (ushort)65488) <= 9u) ? num3 : num2);
						num = num4;
						continue;
					}
					num2 = (((uint)(ushort)(c + (ushort)65488) <= 9u) ? num3 : num2);
					break;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		private bool ShouldTruncateDecimalPart(int decimalLength)
		{
			return decimalLength > 3;
		}

		private string BuildValidatedBpmValue(string value, BpmValueParseResult parseResult, bool use999, bool truncateDecimal)
		{
			string text = (use999 ? "999" : ((parseResult.IntegerLength >= 4) ? value.Substring(0, 3) : (((ulong)(byte)((parseResult.HasDecimal ? 1 : 0) & 1) << 32 != 0L) ? value.Substring(0, parseResult.DotIndex) : value)));
			if ((ulong)(byte)((parseResult.HasDecimal ? 1 : 0) & 1) << 32 != 0L && parseResult.DecimalLength >= 1)
			{
				return string.Concat(text + ".", value.Substring(parseResult.DotIndex + 1, (!truncateDecimal) ? parseResult.DecimalLength : 3));
			}
			return text;
		}
	}
}
