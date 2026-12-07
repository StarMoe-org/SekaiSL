using CP;

namespace Sekai.Utility
{
	public static class EventItemUtility
	{
		public static global::Sekai.UserEventItem GetUserEventItemByEventIdAndCharacterId(int eventId, int? characterId)
		{
			global::Sekai.MasterEventItem masterEventItemByEventIdAndCharacterId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventItemByEventIdAndCharacterId(eventId, characterId);
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventItem(masterEventItemByEventIdAndCharacterId.id);
		}

		public static (global::Sekai.MasterEventItem, int?) GetMasterEventItem(int eventId)
		{
			global::Sekai.MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			(global::Sekai.MasterEventItem, int?) result;
			if (masterEvent != null)
			{
				result = GetMasterEventItem(masterEvent);
			}
			else
			{
				result = default;
				result = (null, null);
			}
			return result;
		}

		public static (global::Sekai.MasterEventItem, int?) GetMasterEventItem(global::Sekai.MasterEvent masterEvent)
		{
			int? num;
			if (!masterEvent.IsWorldBloomEvent())
			{
				num = null;
			}
			else {
				
				num = null;
				
			}
			global::Sekai.MasterEventItem masterEventItemByEventIdAndCharacterId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventItemByEventIdAndCharacterId(masterEvent.id, num);
			(global::Sekai.MasterEventItem, int?) tuple = default;
			return (masterEventItemByEventIdAndCharacterId, num);
		}
	}
}
