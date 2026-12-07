using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCheckBox : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject checkObj;

		[global::UnityEngine.SerializeField]
		private bool check;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle toggle;

		public global::Sekai.UI.CustomToggle Toggle => toggle;

		public global::System.Action<bool> OnCheckValueChanged { get; set; }

		public global::System.Action OnPointerClickAction
		{
			get
			{
				return toggle.onPointerClickAction;
			}
			set
			{
				toggle.onPointerClickAction = value;
			}
		}

		public bool Check
		{
			get
			{
				return check;
			}
			set
			{
				checkObj?.SetActive(value);
				check = value;
				if (toggle != null)
				{
					toggle.isOn = check;
				}
			}
		}

		public bool CheckDefaultValue
		{
			get
			{
				return check;
			}
			set
			{
				checkObj?.SetActive(value);
				check = value;
				if (toggle != null)
				{
					toggle.SetIsOnWithoutNotify(check);
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnValueChanged(bool isOn)
		{
			Check = toggle.isOn;
			OnCheckValueChanged?.Invoke(check);
		}

		public void SetEnableToggle(bool enabled)
		{
			toggle.enabled = enabled;
		}

		public void SetCheckValueByToggleEnabled()
		{
			check = toggle.enabled;
		}
	}
}
