using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.Utility
{
	public static class ScreenUtility
	{
		public static void ToMusicShop(int targetMusicId = 0)
		{
			
			if (!global::Sekai.ScreenManager.Instance.IsInstantiatedScreen(global::Sekai.MenuScreenType.MusicShop))
			{
				global::Sekai.ScreenManager.Instance.PreloadUIScreen(global::Sekai.MenuScreenType.MusicShop);
			}
			
			
			
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap != null)
			{
				global::Sekai.MasterShop masterShop = masterShopMap.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterShop> x) => x.Value).FirstOrDefault((global::Sekai.MasterShop x) => x.shopType == "music");
				if (masterShop != null)
				{
					
				}
			}
		}

		public static void ToAnotherVocalShop(int targetMusicId = 0, int targetMusicVocalId = 0)
		{
			
			
			
			
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap != null)
			{
				global::Sekai.MasterShop masterShop = masterShopMap.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterShop> x) => x.Value).FirstOrDefault((global::Sekai.MasterShop x) => x.shopType == "music_vocal");
				if (masterShop != null)
				{
					
				}
			}
		}

		public static void ToCostumeShop()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap != null)
			{
				global::Sekai.MasterShop masterShop = masterShopMap.Select((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterShop> x) => x.Value).FirstOrDefault((global::Sekai.MasterShop x) => x.shopType == "live_costume");
				if (masterShop == null)
				{
					global::CP.LogUtility.LogError("shop is not found.");
				}
				else
				{
					global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.Home);
					
				}
			}
			else
			{
				global::CP.LogUtility.LogError("shop is not found.");
			}
		}
	}
}
