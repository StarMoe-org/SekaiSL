using CP;
using Sekai.Extensions;
using Sekai.UI;

namespace Sekai
{
	public class StorySelectEventCell : StorySelectCell
	{
		public override void Setup(ViewData viewData, TweenRotation newIconMaster)
		{
			data = viewData;
			SetEpisodeNoLabel(viewData);
			releaseConditionsBalloon.Initialize();
			buttonLocked.RemoveAllAndAddListener(() =>
			{
				
				
			});
			if (data.IsVirtualLiveCell)
			{
				SetupAsVirtualLiveCell();
			}
			else
			{
				SetupAsEventStoryCell(null);
			}
			int characterId = data.Extension.CharacterId;
			global::Sekai.UI.CustomImage characterColorLineImage = _characterColorLineImage;
			bool active;
			if (characterId >= 1)
			{
				characterColorLineImage.color = ColorUtility.GetCharacterColor(characterId);
				characterColorLineImage = _characterColorLineImage;
				active = true;
			}
			else
			{
				active = false;
			}
			characterColorLineImage.SetActive(active);
		}

		protected override void SetEpisodeNoLabel(ViewData viewData)
		{
			if (viewData.IsVirtualLiveCell)
			{
				return;
			}
			if (viewData.Extension.IsWorldBloomCell)
			{
				
				
			}
			
			episodeNoLabel.enabled = true;
		}

		private void SetupAsEventStoryCell(TweenRotation newIconMaster)
		{
			
			
			ViewData viewData = data;
			
			global::Sekai.UI.UITextureLoader uITextureLoader = titleImage;
			string text = viewData.EpisodeImageBundleName;
			string assetbundleName;
			{
				text = AssetBundleNames.GetStoryEpisodeImageName(text);
				
			}
			
			
			bool activeSkipRibbon;
			{
				IsLock = false;
				IsNew = true;
				activeSkipRibbon = false;
			}
			SetActiveSkipRibbon(activeSkipRibbon);
		}

		private void SetupAsVirtualLiveCell()
		{
			MasterVirtualLive virtualLiveMaster = data.VirtualLiveMaster;
			titleText.text = virtualLiveMaster.name;
			MasterVirtualLive virtualLiveMaster2 = data.VirtualLiveMaster;
			titleImage.Load(AssetBundleNames.GetVirtualLiveBannerBundleName(virtualLiveMaster2.assetbundleName), data.VirtualLiveMaster.assetbundleName);
			IsLock = false;
			IsNew = false;
		}
	}
}
