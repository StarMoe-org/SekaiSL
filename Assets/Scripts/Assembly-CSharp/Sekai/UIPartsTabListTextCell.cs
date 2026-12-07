using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsTabListTextCell : UIPartsTabListCellBase
	{
		public class TextViewData : ViewData
		{
			public UIPartsTabListTextCell cell;

			public string Text { get; set; }

			public TextViewData(int id, string text, ViewData[] subTabListViewData = null)
				: base(id, subTabListViewData)
			{
				Text = text;
				SubTabListViewData = subTabListViewData;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText text;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject pattern;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage cover;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		public global::System.Action<global::Sekai.UIPartsTabListTextCell> OnClickLockedTabEvent { get; set; }

		public global::Sekai.UI.CustomText Text => text;

		public bool Lock
		{
			set
			{
				lockObject.SetActive(value);
				button.enabled = !value;
			}
		}

		public bool ButtonInteractable
		{
			get
			{
				return button.interactable;
			}
			set
			{
				button.interactable = value;
			}
		}

		public override void Setup(ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			base.Setup(data, onSelect);
			TextViewData textViewData = (TextViewData)viewData;
			text.text = textViewData.Text;
			textViewData.cell = this;
		}

		public override void ChangeSelectDisplay()
		{
			image.SpriteName = "tab_selected_yw";
			if (!pattern.activeSelf)
			{
				pattern.SetActive(value: true);
			}
		}

		public override void ChangeNotSelectedDisplay()
		{
			image.SpriteName = "tab_nomal_lgn";
			if (pattern.activeSelf)
			{
				pattern.SetActive(value: false);
			}
		}

		public UIPartsTabListTextCell GetInstance()
		{
			return this;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickLockedTab()
		{
			OnClickLockedTabEvent?.Invoke(this);
		}
	}
}
