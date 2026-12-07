using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Constants;
using Sekai.Utility;

namespace Sekai.Menu.Data
{
	public class InventoryItemData : InventoryItemDataBase
	{
		public override global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> Create()
		{
			Settings = new global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting>();
			GetCoin();
			GetVirtualCoin();
			GetMaterial();
			GetPracticeTicket();
			GetSkillPracticeTicket();
			GetBoostItem();
			return Settings;
		}

		public global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> Create(global::System.Collections.Generic.List<global::Sekai.UserResource> resources)
		{
			Settings = new global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting>();
			resources.ForEach((global::Sekai.UserResource resource) =>
			{
				AddData(resource, resource.ResourceType, resource.quantity, global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource), global::Sekai.Utility.ResourceBoxUtility.GetResourceDescription(resource));
			});
			return Settings;
		}

		private void GetCoin()
		{
			int coin = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.coin;
			if (coin != 0)
			{
				AddData(new global::Sekai.UserResource(1, global::Sekai.Constants.ResourceType.coin, 1, 1), global::Sekai.Constants.ResourceType.coin, coin, global::Sekai.WordingManager.Get("WORD_COIN"), global::Sekai.WordingManager.Get("MSG_COIN_DESCRIPTION"));
			}
		}

		private void GetVirtualCoin()
		{
			int virtualCoin = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.virtualCoin;
			if (virtualCoin != 0)
			{
				AddData(new global::Sekai.UserResource(1, global::Sekai.Constants.ResourceType.virtual_coin, 1, 1), global::Sekai.Constants.ResourceType.virtual_coin, virtualCoin, global::Sekai.WordingManager.Get("WORD_VIRTUAL_COIN"), global::Sekai.WordingManager.Get("MSG_VIRTUAL_COIN_DESCRIPTION"));
			}
		}

		private void GetMaterial()
		{
			global::Sekai.UserMaterial[] array = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MaterialList.OrderBy((global::Sekai.UserMaterial x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(x.materialId)?.seq ?? int.MaxValue).ToArray();
			long currentTimestamp = global::Sekai.TimeUtility.GetCurrentTimestamp();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (array[(nint)num].quantity != 0)
				{
					global::Sekai.MasterMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(array[(nint)num].materialId);
					global::Sekai.MaterialType materialType = masterMaterial.MaterialType;
					if ((uint)materialType > 11u || (((((uint)(1 << (int)materialType) >> 7) & 1) << 7) | ((((uint)(1 << (int)materialType) >> 10) & 3) << 10)) == 0)
					{
						AddData(new global::Sekai.UserResource(array[(nint)num].materialId, global::Sekai.Constants.ResourceType.material, 1, 1), global::Sekai.Constants.ResourceType.material, array[(nint)num].quantity, masterMaterial.name, masterMaterial.flavorText, null, currentTimestamp);
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private bool IsHideMaterial(global::Sekai.MaterialType materialType)
		{
			if (materialType == global::Sekai.MaterialType.card_ticket)
			{
				return true;
			}
			return (uint)materialType >> 1 << 1 == 10;
		}

		private void GetPracticeTicket()
		{
			global::Sekai.UserPracticeTicket[] userPracticeTickets = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.PracticeTicketList.userPracticeTickets;
			if (userPracticeTickets.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (userPracticeTickets[(nint)num].quantity != 0)
				{
					global::Sekai.MasterPracticeTicket masterPracticeTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPracticeTicket(userPracticeTickets[(nint)num].practiceTicketId);
					AddData(new global::Sekai.UserResource(userPracticeTickets[(nint)num].practiceTicketId, global::Sekai.Constants.ResourceType.practice_ticket, 1, 1), extensionSetting: CreateExtensionSetting(masterPracticeTicket.flavorText, isEffect: true), amount: userPracticeTickets[(nint)num].quantity, itemName: masterPracticeTicket.name, description: masterPracticeTicket.flavorText, resourceType: global::Sekai.Constants.ResourceType.practice_ticket);
				}
				if (num2 + 1 >= userPracticeTickets.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void GetSkillPracticeTicket()
		{
			global::Sekai.UserSkillPracticeTicket[] userSkillPracticeTickets = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.SkillPracticeTicketList.userSkillPracticeTickets;
			if (userSkillPracticeTickets.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (userSkillPracticeTickets[(nint)num].quantity != 0)
				{
					global::Sekai.MasterSkillPracticeTicket masterSkillPracticeTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkillPracticeTicket(userSkillPracticeTickets[(nint)num].skillPracticeTicketId);
					AddData(new global::Sekai.UserResource(userSkillPracticeTickets[(nint)num].skillPracticeTicketId, global::Sekai.Constants.ResourceType.skill_practice_ticket, 1, 1), extensionSetting: CreateExtensionSetting(masterSkillPracticeTicket.flavorText, isEffect: true), amount: userSkillPracticeTickets[(nint)num].quantity, itemName: masterSkillPracticeTicket.name, description: masterSkillPracticeTicket.flavorText, resourceType: global::Sekai.Constants.ResourceType.skill_practice_ticket);
				}
				if (num2 + 1 >= userSkillPracticeTickets.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void GetBoostItem()
		{
			global::Sekai.UserBoostItem[] boostItemList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BoostItemList;
			if (boostItemList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (boostItemList[(nint)num].quantity != 0)
				{
					global::Sekai.MasterBoostItem masterBoostItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(boostItemList[(nint)num].boostItemId);
					AddData(new global::Sekai.UserResource(boostItemList[(nint)num].boostItemId, global::Sekai.Constants.ResourceType.boost_item, 1, 1), extensionSetting: CreateExtensionSetting(masterBoostItem.flavorText, isEffect: true), amount: boostItemList[(nint)num].quantity, itemName: masterBoostItem.name, description: masterBoostItem.flavorText, resourceType: global::Sekai.Constants.ResourceType.boost_item);
				}
				if (num2 + 1 >= boostItemList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
