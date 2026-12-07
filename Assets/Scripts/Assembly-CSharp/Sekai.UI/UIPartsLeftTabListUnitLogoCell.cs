using System;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsLeftTabListUnitLogoCell : UIPartsLeftTabListTextCell
	{
		public class LogoViewData : TextViewData
		{
			public global::Sekai.UnitType UnitType { get; set; }

			public string ReleaseConditionSentence { get; set; }

			public LogoViewData(global::Sekai.UnitType unit, string text)
				: base(text)
			{
				UnitType = unit;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader logoLoader;

		[global::UnityEngine.SerializeField]
		private CustomButton _button;

		[global::UnityEngine.SerializeField]
		private TextButtonTapEffect _textButtonTapEffect;

		[global::UnityEngine.SerializeField]
		private CoverButtonTapEffect _coverButtonTapEffect;

		private global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase> OnClickLockedTabEvent { get; }

		private new LogoViewData ViewData
		{
			get
			{
				ViewData viewData = base.viewData;
				if (viewData != null)
				{
					if (!(viewData is LogoViewData))
					{
						return null;
					}
					return viewData as LogoViewData;
				}
				return null;
			}
		}

		protected override void SetView()
		{
			LogoViewData logoViewData = ViewData;
			if (logoViewData != null)
			{
				global::Sekai.UnitType unitType = logoViewData.UnitType;
				global::UnityEngine.GameObject gameObject;
				bool active;
				if (unitType != global::Sekai.UnitType.any && unitType != global::Sekai.UnitType.none)
				{
					_button.SetInteraction(_coverButtonTapEffect);
					logoLoader.Load(logoViewData.UnitType);
					SetActiveText(isActive: false);
					gameObject = logoLoader.gameObject;
					active = true;
				}
				else
				{
					_button.SetInteraction(_textButtonTapEffect);
					cellView.SetText(logoViewData.Text);
					SetActiveText(isActive: true);
					gameObject = logoLoader.gameObject;
					active = false;
				}
				gameObject.SetActive(active);
				base.SetView();
			}
		}

		protected override void OnClick()
		{
			if (viewData.IsLocked)
			{
				global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.ReleaseConditionsDialog>(global::Sekai.DialogType.ReleaseConditionsDialog, null).Setup(string.Empty, ViewData?.ReleaseConditionSentence);
			}
			else
			{
				base.OnClick();
			}
		}

		private void OnClickLockedTab()
		{
			OnClickLockedTabEvent?.Invoke(this);
		}
	}
}
