using System;
using Beebyte.Obfuscator;
using CP;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom InputField TextMesh")]
	public class CustomInputFieldTextMesh : global::TMPro.TMP_InputField
	{
		[global::UnityEngine.SerializeField]
		protected SeType se;

		[global::UnityEngine.SerializeField]
		private global::Sekai.InputManager.IntervalUseType interval = global::Sekai.InputManager.IntervalUseType.Use;

		[global::UnityEngine.SerializeField]
		protected bool checkEmoji = true;

		[global::UnityEngine.SerializeField]
		protected bool allowEmpty;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("NGワードが含まれていたら弾くか")]
		private bool _rejectIfContainsNgWord;

		private global::Sekai.InputManager.ControlState controlState;

		public global::System.Action OnEndEditErrorDialogOnClickOK;

		public global::System.Action<string> OnEndEditSuccess;

		private global::System.Action OnSelectCallback;

		private string _validatedText = string.Empty;

		protected override void Awake()
		{
			base.Awake();
			CustomSelectableDefine.SetDefalutValue(this);
			global::System.Delegate obj = global::System.Delegate.Combine(onValidateInput, new global::TMPro.TMP_InputField.OnValidateInput(ValidateInput));
			if (obj is not null && !(obj is global::TMPro.TMP_InputField.OnValidateInput))
			{
				throw new global::System.InvalidCastException();
			}
			onValidateInput = obj as global::TMPro.TMP_InputField.OnValidateInput;
			onValueChanged.AddListener(OnValueChangedInternal);
			_validatedText = m_Text;
		}

		public override void OnSelect(global::UnityEngine.EventSystems.BaseEventData eventData)
		{
			base.OnSelect(eventData);
			OnSelectCallback?.Invoke();
		}

		public void SetOnSelect(global::System.Action OnSelect)
		{
			OnSelectCallback = OnSelect;
		}

		protected char ValidateInput(string text, int charIndex, char addedChar)
		{
			char c = addedChar;
			if (!(c.ToString() == global::System.Environment.NewLine))
			{
				if (!checkEmoji)
				{
					return c;
				}
				if (!char.IsSurrogate(c))
				{
					return c;
				}
				c = '\0';
			}
			return c;
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnEndEdit(string str)
		{
			int num = characterLimit;
			if (num >= 1 && str.Length > num)
			{
				return;
			}
			if (_rejectIfContainsNgWord && global::Sekai.NGWordChecker.CheckNGWords(str))
			{
				SetTextWithoutNotify(_validatedText);
				global::Sekai.NGWordChecker.ShowNGWordSubWindow();
			}
			else if (str == string.Empty)
			{
				if (allowEmpty)
				{
					global::CP.SystemUtility.SafeCallback(OnEndEditSuccess, str);
					return;
				}
				string messageBody = global::Sekai.WordingManager.Get("MSG_INPUT_FIELD_ERROR_EMPTY");
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody, OnEndEditErrorDialogOnClickOK);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(OnEndEditSuccess, str);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.ClickCheck && global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
				if (CustomSelectableDefine.CheckPointerClickAction(this, interval, se))
				{
					base.OnPointerClick(eventData);
				}
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount())
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable)
				{
					controlState = global::Sekai.InputManager.ControlState.NoControl;
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.RegisterTouchControl(this, eventData);
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.StartControlSelectable(this, OnFinishedControlSelectable);
				global::TMPro.TMP_Text tMP_Text = m_TextComponent;
				controlState = global::Sekai.InputManager.ControlState.Press;
				if (tMP_Text.IsActive())
				{
					base.OnPointerDown(eventData);
				}
				base.OnPointerDown(eventData);
				OnSelectCallback?.Invoke();
			}
			else
			{
				controlState = global::Sekai.InputManager.ControlState.NoControl;
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press && global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
				controlState = global::Sekai.InputManager.ControlState.ClickCheck;
			}
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (controlState == global::Sekai.InputManager.ControlState.Press && global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
			}
		}

		private void OnFinishedControlSelectable()
		{
			controlState = global::Sekai.InputManager.ControlState.NoControl;
		}

		protected override void OnDestroy()
		{
			global::System.Delegate obj = global::System.Delegate.Remove(onValidateInput, new global::TMPro.TMP_InputField.OnValidateInput(ValidateInput));
			if (obj is not null && !(obj is global::TMPro.TMP_InputField.OnValidateInput))
			{
				throw new global::System.InvalidCastException();
			}
			onValidateInput = obj as global::TMPro.TMP_InputField.OnValidateInput;
			onValueChanged.RemoveListener(OnValueChangedInternal);
		}

		public void SetAllowEmpty(bool isAllow)
		{
			allowEmpty = isAllow;
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		private void OnValueChangedInternal(string currentText)
		{
			ApplyValidatedTextIfValid(currentText);
		}

		private void ApplyValidatedTextIfValid(string target)
		{
			if (_rejectIfContainsNgWord && global::Sekai.NGWordChecker.CheckNGWords(target))
			{
				return;
			}
			if (!allowEmpty)
			{
				if (!(target == string.Empty))
				{
					_validatedText = target;
				}
			}
			else
			{
				_validatedText = target;
			}
		}
	}
}
