using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class CostumeShopSelectView : CostumeShopViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform costumeRoot;

		[global::UnityEngine.SerializeField]
		protected ListView listView;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh selectedCostumeText;

		[global::UnityEngine.SerializeField]
		private CostumeSelectInfoView infoView;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh emptyText;

		

		

		

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem> publishedMasterMap;

		

		private global::Sekai.ReadHistoryData readHistory;

		

		

		public void SetSelectedCellData(int id)
		{
			
		}

		

		

		public void SetContentPosition(global::UnityEngine.Vector2 pos)
		{
			listView.SetContentPosition(pos);
		}

		public override void OnStart()
		{
		}

		public override void OnExit()
		{
		}

		public void CreateItemListAll()
		{
			
			long currentAt = global::Sekai.TimeUtility.GetCurrentTimestamp();
			publishedMasterMap = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DShopItemMap()
				where global::Sekai.TimeUtility.IsWithinTime(currentAt, x.Value.startAt, x.Value.endAt)
				select x).ToDictionary((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterCostume3DShopItem> x) => x.Key, (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterCostume3DShopItem> x) => x.Value);
			string text = global::Sekai.AvailableUnitType.all.ToString();
			string text2 = selectUnitType.ToString();
			foreach (global::Sekai.MasterCostume3DShopItem item in from x in publishedMasterMap.Values
				orderby x.groupId, x.seq
				select x)
			{
				global::Sekai.MasterCostume3D costumeShopMainItem = global::Sekai.CostumeUtility.GetCostumeShopMainItem(item);
				global::Sekai.MasterGameCharacter masterGameCharacter = masterCharacter;
				if (costumeShopMainItem.characterId == masterGameCharacter.id)
				{
					{
						
					}
					
					global::Sekai.UserCostume3DShopItem costume3DShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCostume3DShopItem(item.id);
					global::Sekai.MasterCostume3DDataModel costume3DBody = new global::Sekai.MasterCostume3DDataModel(item.bodyCostume3dId);
					int headCostume3dId = item.headCostume3dId;
					global::Sekai.MasterCostume3DDataModel costume3DAccessory = ((headCostume3dId <= 0) ? null : new global::Sekai.MasterCostume3DDataModel(headCostume3dId));
					
					
					
					
					
					
					
					
				}
			}
		}

		

		private void OnInstantiateCell(ListViewItem item)
		{
			
			
			
			
		}

		private void OnSetupCell(ListViewItem item, int index)
		{
			
			
			
			
			if (index == 0)
			{
				
				
				UpdateSelectedCostumeInfo();
			}
		}

		

		

		public void SelectFirstCell()
		{
			
			
			
			int num = 0;
			while (true)
			{
				
				
				
				num++;
			}
			
			UpdateSelectedCostumeInfo();
		}

		public void UpdateSelectedCostumeInfo()
		{
			
			
		}

		public void UpdateSelectedCostumeInfo(string info)
		{
			selectedCostumeText.SetText(info);
		}

		

		private void LoadReadHistory()
		{
			readHistory = global::Sekai.ReadHistoryData.LoadFromStorage();
		}

		private void UpdateReadHistory()
		{
			
		}

		private void CheckReadHistory()
		{
			
		}

		public void SaveReadHistory()
		{
			if (readHistory != null)
			{
				UpdateReadHistory();
				global::Sekai.ReadHistoryData.SaveToStorage(readHistory);
			}
		}
	}
}
