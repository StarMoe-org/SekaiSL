using CP;

namespace Sekai
{
	public static class ColorfulPassUtility
	{
		public static bool HasColorfulPass()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userColorfulPassV2.HasColorfulPass;
		}

		public static ColorfulPassTier? GetCurrentTier()
		{
			ColorfulPassTier? colorfulPassTier;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userColorfulPassV2.HasColorfulPass)
			{
				int colorfulPassId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userColorfulPassV2.colorfulPassId;
				colorfulPassTier = null;
				colorfulPassTier = (ColorfulPassTier)colorfulPassId;
			}
			else
			{
				colorfulPassTier = null;
			}
			return colorfulPassTier;
		}

		public static MasterColorfulPassV2 GetColorfulPassByTier(ColorfulPassTier tier)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterColorfulPassV2((int)tier);
		}

		public static MasterColorfulPassV2 GetCurrentColorfulPass()
		{
			if (HasColorfulPass())
			{
				return GetColorfulPassByTier(GetCurrentTier().Value);
			}
			return null;
		}

		public static (int fromCost, int toCost) GetVirtualLiveCheerMessageCost(MasterVirtualLiveCheerMessage master)
		{
			MasterColorfulPassV2 colorfulPassByTier = GetColorfulPassByTier((ColorfulPassTier)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userColorfulPassV2.colorfulPassId);
			int item;
			int item2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetVirtualLiveCheerMessageRelationByGroupId(colorfulPassByTier.virtualLiveCheerMessageRelationGroupId).Any((MasterVirtualLiveCheerMessageRelation virtualLiveCheerMessageRelation) =>
			{
				MasterVirtualLiveCheerMessage masterVirtualLiveCheerMessage2 = master;
				return virtualLiveCheerMessageRelation.virtualLiveCheerMessageId == masterVirtualLiveCheerMessage2.id;
			}))
			{
				item = 0;
				item2 = 0;
			}
			else
			{
				MasterVirtualLiveCheerMessage masterVirtualLiveCheerMessage = master;
				item = masterVirtualLiveCheerMessage.fromCost;
				item2 = masterVirtualLiveCheerMessage.toCost;
			}
			(int, int) tuple = default;
			return (fromCost: item, toCost: item2);
		}
	}
}
