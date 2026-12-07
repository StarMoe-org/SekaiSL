using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Menu
{
	public abstract class InventoryBaseView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh nothing;

		protected global::Sekai.UserCharacter _beforeCharacter;

		protected global::Sekai.Service.MaterialExchangeDataService _materialExchangeDataService = new global::Sekai.Service.MaterialExchangeDataService();

		protected global::Sekai.InventoryItemDetailDialog _inventoryItemDetailDialog;

		protected global::Sekai.UserCharacterMissionV2Status[] _prevStatusMissions;

		public abstract void Show();

		

		protected void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}
	}
}
