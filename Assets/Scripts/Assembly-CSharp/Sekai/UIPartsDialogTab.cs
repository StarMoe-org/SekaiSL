using System;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomToggle))]
	public class UIPartsDialogTab : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage backgroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject badge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lineObj;

		private bool isOn;

		private global::Sekai.UI.CustomToggle toggle;

		private global::System.Action onValueChanged;

		public bool IsOn
		{
			get
			{
				return isOn;
			}
			set
			{
				isOn = value;
				if (value)
				{
					On();
				}
				else
				{
					Off();
				}
			}
		}

		public bool IsShowBadge
		{
			get
			{
				return badge.gameObject.activeSelf;
			}
			set
			{
				badge.gameObject.SetActive(value);
			}
		}

		protected void Awake()
		{
			toggle = GetComponent<global::Sekai.UI.CustomToggle>();
			if (toggle != null)
			{
				IsOn = toggle.isOn;
				toggle.onValueChanged.RemoveListener(Change);
				toggle.onValueChanged.AddListener(Change);
			}
		}

		protected void OnEnable()
		{
			toggle.enabled = true;
		}

		protected void OnDisable()
		{
			toggle.enabled = false;
		}

		private void On()
		{
			backgroundImage.enabled = true;
			text.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_dbl);
		}

		private void Off()
		{
			backgroundImage.enabled = false;
			text.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_wh);
		}

		public void Setup(global::System.Action onValueChanged)
		{
			this.onValueChanged = onValueChanged;
		}

		private void Change(bool isOn)
		{
			IsOn = isOn;
			onValueChanged?.Invoke();
		}

		public void ShowLine()
		{
			if (lineObj != null)
			{
				lineObj.SetActive(value: true);
			}
		}

		public void HideLine()
		{
			if (lineObj != null)
			{
				lineObj.SetActive(value: false);
			}
		}
	}
}
