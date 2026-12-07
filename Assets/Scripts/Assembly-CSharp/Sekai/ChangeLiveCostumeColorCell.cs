using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.Constants;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ChangeLiveCostumeColorCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public MasterCostume3DDataModel MasterData { get; set; }

			public UserCostume3DStatus UserData { get; set; }

			public bool IsSelected { get; set; }

			public bool IsLocked { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle radioButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText colorNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText balloonText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage balloonBack;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		private ViewData viewData;

		private int pageSize = 1;

		private int currentPageIndex;

		private int onePagesize = 9;

		private float iconWidth = 94f;

		private int characterInstanceSize;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> characterIcons;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject unreleaseObject;

		public ViewData Data
		{
			get
			{
				return viewData;
			}
			set
			{
				viewData = value;
			}
		}

		public global::System.Action<global::Sekai.ChangeLiveCostumeColorCell> OnClick { get; set; }

		public bool IsOn
		{
			get
			{
				return radioButton.isOn;
			}
			set
			{
				radioButton.isOn = value;
			}
		}

		public bool IsSelected
		{
			get
			{
				return selectedObject.activeSelf;
			}
			set
			{
				selectedObject.SetActive(value);
			}
		}

		public bool IsUnrelease
		{
			get
			{
				return unreleaseObject.activeSelf;
			}
			set
			{
				unreleaseObject.SetActive(value);
			}
		}

		

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickInnerCell()
		{
			ViewData viewData = this.viewData;
			if (viewData.IsLocked)
			{
				bool flag = string.IsNullOrEmpty(viewData.MasterData.HowToObtain);
				ViewData viewData2 = this.viewData;
				MasterCostume3DDataModel masterData = viewData2.MasterData;
				string messageBodyText = ((!flag) ? masterData.HowToObtain : CostumeUtility.GetReleaseConditionText(masterData, viewData2.UserData));
				ScreenManager instance = ScreenManager.Instance;
				string empty = string.Empty;
				instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_RELEASE_CONDITION", empty, empty, null).SetMessageBodyText(messageBodyText);
			}
			global::CP.SystemUtility.SafeCallback(OnClick, this);
		}
	}
}
