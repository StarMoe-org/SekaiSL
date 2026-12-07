using System;
using Sekai.Constants;
using Sekai.Menu.Data;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Menu
{
	public class InventoryImportantItemCell : InventoryCell
	{
		private const int NAME_LENGTH_BORDER_IMPORTANT = 28;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage zoomIcon;

		public void Setup(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data, global::System.Action<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> onClickAction)
		{
			Setup(data, onClickAction, 28);
			zoomIcon.SetActive(data.ResourceType == global::Sekai.Constants.ResourceType.virtual_live_pamphlet);
		}
	}
}
