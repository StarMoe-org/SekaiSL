using System;
using UnityEngine;

namespace Sekai
{
	public class ProfileTabListCell : UIPartsTabListTextCell
	{
		public class ProfileViewData : TextViewData
		{
			public bool IsSetting { get; set; }

			public ProfileViewData(int id, string text, bool isSetting)
				: base(id, text)
			{
				IsSetting = isSetting;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject settingObj;

		public override void Setup(ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			base.Setup(data, onSelect);
			settingObj.SetActive((data as ProfileViewData).IsSetting);
		}
	}
}
