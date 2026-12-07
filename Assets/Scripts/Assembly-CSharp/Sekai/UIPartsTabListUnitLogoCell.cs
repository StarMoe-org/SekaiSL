using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsTabListUnitLogoCell : UIPartsTabListCellBase
	{
		public class LogoViewData : ViewData
		{
			public UIPartsTabListUnitLogoCell cell;

			public UnitType UnitType { get; set; }

			public string Text { get; set; }

			public bool IsNew { get; set; }

			public LogoViewData(int id, UnitType unit, string text)
				: base(id)
			{
				Text = text;
				UnitType = unit;
			}
		}

		private const int FoldingThresholdTextLength = 6;

		[global::UnityEngine.SerializeField]
		private UnitLogoLoader logoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject pattern;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObj;

		private int releaseConditonId;

		public bool IsLock => lockObj.activeSelf;

		public override void Setup(ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			base.Setup(data, onSelect);
			LogoViewData logoViewData = (LogoViewData)viewData;
			UnitType unitType = logoViewData.UnitType;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (unitType != UnitType.none)
			{
				logoLoader.Load(unitType);
				this.text.gameObject.SetActive(value: false);
				gameObject = logoLoader.gameObject;
				active = true;
			}
			else
			{
				string text = logoViewData.Text;
				if (text.Length >= 7)
				{
					text = text.Insert(6, "\n");
				}
				this.text.text = text;
				this.text.gameObject.SetActive(value: true);
				gameObject = logoLoader.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
			logoViewData.cell = this;
			lockObj.SetActive(value: false);
			IsShowBadge = logoViewData.IsNew;
		}

		public override void ChangeSelectDisplay()
		{
			image.SpriteName = "tab_selected_yw";
			if (!pattern.activeSelf)
			{
				pattern.SetActive(value: true);
			}
			if (IsShowBadge)
			{
				IsShowBadge = false;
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

		public void ChangeTouchEnable(bool isEnable)
		{
			button.interactable = isEnable;
		}

		public void SetLock(int releaseConditionId)
		{
			releaseConditonId = releaseConditionId;
			bool flag = ReleaseConditionUtility.IsClear(releaseConditionId);
			lockObj.SetActive(!flag);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnClick()
		{
			if (lockObj.activeSelf)
			{
				ScreenManager.Instance.Show1ButtonDialog<ReleaseConditionsDialog>(DialogType.ReleaseConditionsDialog, null).Setup("", global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(releaseConditonId).sentence);
			}
			else
			{
				base.OnClick();
			}
		}
	}
}
