using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class DeckTabListCell : UIPartsTabListTextCell
	{
		public class DeckViewData : TextViewData
		{
			public bool IsMain { get; set; }

			public DeckViewData(int id, string text, bool isMain)
				: base(id, text)
			{
				IsMain = isMain;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject mainSettingObj;

		public override void Setup(ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			base.Setup(data, onSelect);
			UpdateMainSettingDisplay();
		}

		public void UpdateMainSettingDisplay()
		{
			ViewData viewData = base.viewData;
			if (viewData != null)
			{
				if (!(viewData is DeckViewData))
				{
					global::CP.LogUtility.LogError("DeckViewDataではない");
					return;
				}
				DeckViewData deckViewData = viewData as DeckViewData;
				bool activeSelf = mainSettingObj.activeSelf;
				bool isMain = deckViewData.IsMain;
				if (activeSelf != isMain)
				{
					mainSettingObj.SetActive(isMain);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("DeckViewDataではない");
			}
		}
	}
}
