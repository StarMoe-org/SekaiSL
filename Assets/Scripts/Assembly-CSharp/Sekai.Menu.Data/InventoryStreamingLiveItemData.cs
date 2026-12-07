using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Constants;

namespace Sekai.Menu.Data
{
	public sealed class InventoryStreamingLiveItemData : InventoryItemDataBase
	{
		public override global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> Create()
		{
			Settings = new global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting>();
			GetStreamingLiveTicketItem();
			GetAutoExchangeTicket();
			GetStreamingLivePamphletItem();
			GetSerialCodeItem();
			GetVirtualLiveTransitionItem();
			return Settings;
		}

		private void GetStreamingLiveTicketItem()
		{
			global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> streamingLiveTickets = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.StreamingLiveTickets;
			if (streamingLiveTickets.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::Sekai.MasterStreamingLiveTicket streamingLiveTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetStreamingLiveTicket(streamingLiveTickets[num].streamingLiveTicketeId);
				AddData(streamingLiveTickets[num].CreateUserResourceFromThis(), global::Sekai.Constants.ResourceType.virtual_live_ticket, streamingLiveTickets[num].quantity, streamingLiveTicket.name, streamingLiveTicket.flavorText);
				if (num + 1 >= streamingLiveTickets.Count)
				{
					break;
				}
				num++;
			}
		}

		private void GetAutoExchangeTicket()
		{
			global::Sekai.UserMaterial[] array = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MaterialList.Where((global::Sekai.UserMaterial x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(x.materialId).MaterialType == global::Sekai.MaterialType.auto_exchange_music_vocal_ticket).ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.UserMaterial userMaterial = array[(nint)num];
				global::Sekai.MasterMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(userMaterial.materialId);
				AddData(new global::Sekai.UserResource(userMaterial.materialId, global::Sekai.Constants.ResourceType.material, 1, userMaterial.quantity), global::Sekai.Constants.ResourceType.virtual_live_ticket, userMaterial.quantity, masterMaterial.name, masterMaterial.flavorText);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void GetStreamingLivePamphletItem()
		{
			global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> virtualLivePamphlets = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.VirtualLivePamphlets;
			if (virtualLivePamphlets.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::Sekai.MasterVirtualLivePamphlet masterVirtualLivePamphlet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLivePamphlet(virtualLivePamphlets[num].virtualLivePamphletId);
				global::Sekai.UserResource userResource = virtualLivePamphlets[num].CreateUserResourceFromThis();
				global::Sekai.UserVirtualLivePamphlet userVirtualLivePamphlet = virtualLivePamphlets[num];
				string name = masterVirtualLivePamphlet.name;
				string flavorText = masterVirtualLivePamphlet.flavorText;
				AddData(userResource, global::Sekai.Constants.ResourceType.virtual_live_pamphlet, userVirtualLivePamphlet.quantity, name, flavorText, this.CreateExtensionSetting(flavorText, false, true));
				if (num + 1 >= virtualLivePamphlets.Count)
				{
					break;
				}
				num++;
			}
		}

		private void GetSerialCodeItem()
		{
			foreach (global::Sekai.ApiData.UserSerialCodeItem item in (global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserSerialCodeItem>)(global::Sekai.ApiData.UserSerialCodeItem[])global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserSerialCodeItems())
			{
				global::Sekai.ApiData.MasterSerialCodeItem serialCodeItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSerialCodeItem(item.serialCodeItemId);
				if (serialCodeItem != null)
				{
					AddData(new global::Sekai.UserResource(serialCodeItem.id, global::Sekai.Constants.ResourceType.serial_code_item, 1, 1), global::Sekai.Constants.ResourceType.serial_code_item, 1, serialCodeItem.name, serialCodeItem.description);
				}
			}
		}

		private void GetVirtualLiveTransitionItem()
		{
			foreach (global::Sekai.ApiData.UserVirtualLiveTransitionItem item in (global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserVirtualLiveTransitionItem>)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance._userVirtualLiveTransitionItems)
			{
				global::Sekai.ApiData.MasterVirtualLiveTransitionItem masterVirtualLiveTransitionItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLiveTransitionItem(item.virtualLiveTransitionItemId);
				if (masterVirtualLiveTransitionItem != null)
				{
					AddData(new global::Sekai.UserResource(masterVirtualLiveTransitionItem.id, global::Sekai.Constants.ResourceType.virtual_live_transition_item, 1, 1), global::Sekai.Constants.ResourceType.virtual_live_transition_item, 1, masterVirtualLiveTransitionItem.name, masterVirtualLiveTransitionItem.flavorText);
				}
			}
		}
	}
}
