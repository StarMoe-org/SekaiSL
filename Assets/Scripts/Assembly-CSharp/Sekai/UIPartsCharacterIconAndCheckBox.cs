using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCharacterIconAndCheckBox : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon Icon;

		[global::UnityEngine.SerializeField]
		private UIPartsCircleCharacterSDIcon _sdIcon;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox CheckBox;

		[global::UnityEngine.SerializeField]
		private int characterId;

		[global::UnityEngine.SerializeField]
		private bool check;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage characterBg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject grayMaskObject;

		public bool Check
		{
			get
			{
				return check;
			}
			set
			{
				CheckBox.Check = value;
				check = value;
			}
		}

		public bool IsCheckBoxEnabled
		{
			get
			{
				if (CheckBox != null)
				{
					if (!(CheckBox.Toggle != null))
					{
						return false;
					}
					return CheckBox.Toggle.enabled;
				}
				return false;
			}
		}

		public int CharacterId
		{
			get
			{
				return characterId;
			}
			set
			{
				if (Icon != null)
				{
					Icon.CharacterId = value;
				}
				if (_sdIcon != null)
				{
					_sdIcon.Setup(value);
				}
				characterId = value;
			}
		}

		public global::System.Action OnPointerClickAction
		{
			get
			{
				return CheckBox.Toggle.onPointerClickAction;
			}
			set
			{
				CheckBox.Toggle.onPointerClickAction = value;
			}
		}

		private void Awake()
		{
			CheckBox.OnCheckValueChanged = OnCheckValue;
		}

		public void ApplySerializeFieldSetting()
		{
			if (Icon != null)
			{
				Icon.ApplySerializeFieldIconSettings();
			}
			if (_sdIcon != null)
			{
				_sdIcon.RefreshIcon();
			}
		}

		private void Setup(int charaId, UIPartsCharacterIcon.Size iconSize = UIPartsCharacterIcon.Size.M, bool defaultCheck = false)
		{
			Check = defaultCheck;
			if (Icon != null)
			{
				Icon.Setup(charaId, iconSize);
			}
		}

		private void OnCheckValue(bool isOn)
		{
			if (grayMaskObject != null)
			{
				if (!grayMaskObject.activeSelf)
				{
					SetCheck(isOn);
				}
			}
			else
			{
				SetCheck(isOn);
			}
		}

		private void SetCheck(bool isOn)
		{
			check = isOn;
			if (characterBg != null)
			{
				characterBg.gameObject.SetActive(isOn);
			}
		}

		public void SetGrayFilter(bool interactable)
		{
			if (!(grayMaskObject == null))
			{
				grayMaskObject.SetActive(interactable);
			}
		}

		public void SetIconGrayMask(bool flag)
		{
			if (Icon != null)
			{
				Icon.SetGrayMask(flag);
			}
		}

		public void SetEnableCheckBox(bool enabled)
		{
			CheckBox.Toggle.enabled = enabled;
		}

		public void SetCheckValueByToggleEnabled()
		{
			CheckBox.SetCheckValueByToggleEnabled();
		}
	}
}
