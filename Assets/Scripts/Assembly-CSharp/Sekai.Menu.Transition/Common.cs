using CP;
using Cysharp.Threading.Tasks;
using Sekai.Menu.Transtion;
using UnityEngine;

namespace Sekai.Menu.Transition
{
	public class Common : global::Sekai.Menu.Transtion.IMenuTransition
	{
		public async global::Cysharp.Threading.Tasks.UniTask Transtion(global::UnityEngine.Object ownerObject, global::Sekai.MenuSettingData.MenuTransitionType type, global::Sekai.MenuSettingData.Setting.Argument argument)
		{
			if ((uint)(type + -1) <= 15u)
			{
				switch (type + -1)
				{
				case global::Sekai.MenuSettingData.MenuTransitionType.Title:
					if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.Home))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.Home);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Notation:
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.Title);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Support:
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.NotationDialog>(global::Sekai.DialogType.NotationDialog, OnFinishDialog);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Migration:
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.SupportDialog>(global::Sekai.DialogType.SupportDialog, OnFinishDialog).Setup(isFromTitle: false, null);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Option:
					
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.WaitingRoom:
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.OptionDialog>(global::Sekai.DialogType.OptionDialog, OnFinishDialog).Setup(0, canAssetSetting: true, canBlockListSetting: true);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Inventory:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.WaitingRoom))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.WaitingRoom);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.StampSetting:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.Inventory))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.Inventory);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.VirtualLiveSetting:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.StampSetting))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.StampSetting);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.CharacterArchive:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.VirtualLiveSetting))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.VirtualLiveSetting);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Information:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.CharacterArchiveCharacterSelect) || IsCheckActiveScreen(global::Sekai.MenuScreenType.CharacterArchive))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CharacterArchiveCharacterSelect);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.MyList:
					
					ShowNewsDialog(0);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Honor:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.MyList))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MyList);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Exchange:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.CustomProfileTop))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CustomProfileTop);
					break;
				case global::Sekai.MenuSettingData.MenuTransitionType.Shop:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.ExchangeShopTop))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.ExchangeShopTop);
					break;
				default:
					if (IsCheckActiveScreen(global::Sekai.MenuScreenType.CrystalShop))
					{
						return;
					}
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
					break;
				}
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private bool IsCheckActiveScreen(global::Sekai.MenuScreenType type)
		{
			return global::Sekai.ScreenManager.Instance.IsActiveScreen(type);
		}

		private void OnFinishDialog()
		{
		}

		private void OnClickPlayStoryButton((int lastOpenedSpecialStoryCellViewDataId, int specialStoryId) result)
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header).RefreshUnreadNewsNoti();
			global::Sekai.MasterSpecialStoryEpisode publishingMasterSpecialStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetPublishingMasterSpecialStoryEpisode(result.specialStoryId);
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			if (publishingMasterSpecialStoryEpisode != null)
			{
				
				return;
			}
			instance.ShowOutOfPeriodPlayLoginStoryDialog(() =>
			{
				ShowNewsDialog(result.lastOpenedSpecialStoryCellViewDataId);
			});
		}

		private void ShowNewsDialog(int startNewsId)
		{
			
			
			
		}
	}
}
