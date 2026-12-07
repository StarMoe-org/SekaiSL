using System;
using Sekai.Extensions;
using Sekai.Menu.Data;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Menu
{
	public class InventoryCell : global::Sekai.UI.ListViewItem
	{
		private const int NAME_SIZE_LARGE = 32;

		private const int NAME_SIZE_SMALL = 22;

		private const int NAME_LENGTH_BORDER_NOMAL = 20;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _usableIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh num;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		public global::System.Action<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> OnClickEvent;

		private global::Sekai.Menu.Data.InventoryItemDataBase.Setting setting;

		public void Initialize()
		{
		}

		public void Setup(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data, global::System.Action<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> onClickAction, int lengthBorder = 20)
		{
			OnClickEvent = onClickAction;
			setting = data;
			button.RemoveAllAndAddListener(OnClickButton);
			icon.Setup(data.Resource, global::Sekai.UIPartsIcon.IconSetting.InventoryItemSetting);
			string text = data.ItemName;
			itemName.FontSize = ((text.Length <= lengthBorder) ? 32f : 22f);
			itemName.SetText(data.ItemName);
			bool canUse = data.CanUse;
			_usableIcon.SetActive(canUse && data.IsRelease);
			int amount = data.Amount;
			num.SetText(amount.ToString());
			global::Sekai.Menu.Data.InventoryItemDataBase.Setting.ExtensionSetting extensions = data.Extensions;
			button.enabled = extensions.IsClick;
		}

		public void OnClickButton()
		{
			OnClickEvent?.Invoke(setting);
		}
	}
}
