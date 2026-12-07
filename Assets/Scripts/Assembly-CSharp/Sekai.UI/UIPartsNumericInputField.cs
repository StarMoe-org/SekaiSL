using System;
using Beebyte.Obfuscator;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class UIPartsNumericInputField : global::TMPro.TMP_InputField
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inputFieldRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Button _guardButton;

		private int _maxValue;

		private int _minValue;

		private global::System.Action<int> _onValueChanged;

		private int _inputValue;

		public void Initialize(int max, int min, global::System.Action<int> onValueChanged)
		{
			SetEnable(enable: false);
			_maxValue = max;
			_minValue = min;
			_onValueChanged = onValueChanged;
			onSubmit.RemoveAllListeners();
			onEndEdit.RemoveAllListeners();
			_guardButton.onClick.RemoveAllListeners();
			onSubmit.AddListener(OnEndEdit);
			onEndEdit.AddListener(OnEndEdit);
			_guardButton.onClick.AddListener(() =>
			{
				SetEnable(enable: true);
			});
		}

		public void SetNumber(int value)
		{
			int maxValue = _maxValue;
			int minValue = _minValue;
			text = ((minValue > value) ? minValue : ((maxValue >= value) ? value : maxValue)).ToString();
			_inputValue = value;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnEndEdit(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				_onValueChanged?.Invoke(_inputValue);
				return;
			}
			int num;
			if (int.TryParse(str, out _inputValue))
			{
				int inputValue = _inputValue;
				num = _minValue;
				if (inputValue >= num)
				{
					int maxValue = _maxValue;
					num = ((inputValue <= maxValue) ? inputValue : maxValue);
				}
			}
			else
			{
				num = _maxValue;
			}
			global::System.Action<int> action = _onValueChanged;
			_inputValue = num;
			action?.Invoke(num);
			SetEnable(enable: false);
		}

		public void SetActive(bool active)
		{
			_inputFieldRoot.SetActive(active);
			gameObject.SetActive(active);
		}

		private void SetEnable(bool enable)
		{
			_guardButton.gameObject.SetActive(!enable);
			if (enable)
			{
				ActivateInputField();
			}
		}
	}
}
