using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsThumbnailWithBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCommonBalloon balloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private CustomButton button;

		private global::Sekai.UserResource userResource;

		private global::Sekai.UIPartsThumbnail thumbnail;

		public global::Sekai.UIPartsThumbnail Thumbnail => thumbnail;

		public void Setup(global::Sekai.UserResource userResource, bool isForceShowInnerText = false)
		{
			this.userResource = userResource;
			balloon.Initialize();
			button.RemoveAllAndAddListener(OnClick);
			thumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, thumbnailRoot);
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = thumbnail;
			uIPartsThumbnail.VisibleInnerText = isForceShowInnerText || uIPartsThumbnail.VisibleInnerText;
		}

		public void Setup(global::Sekai.UserResource userResource, string assetBundleName, string fileName, bool isForceShowInnerText = false)
		{
			this.userResource = userResource;
			balloon.Initialize();
			button.RemoveAllAndAddListener(OnClick);
			thumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(assetBundleName, fileName, thumbnailRoot, global::Sekai.UIPartsThumbnail.Size.S);
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = thumbnail;
			uIPartsThumbnail.VisibleInnerText = isForceShowInnerText || uIPartsThumbnail.VisibleInnerText;
		}

		public void SetSizeDelta(global::UnityEngine.Vector2 size)
		{
			(transform as global::UnityEngine.RectTransform).sizeDelta = size;
			thumbnail.SetSizeDelta(size);
		}

		public void SetBaloonPosition(global::UnityEngine.Vector2 anchoredPosition)
		{
			(balloon.transform as global::UnityEngine.RectTransform).anchoredPosition = anchoredPosition;
		}

		public void SetupFontAsset()
		{
			balloon.SetupFontAsset();
		}

		private void OnClick()
		{
			string text;
			if (userResource.resourceType == "card")
			{
				global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userResource.resourceId);
				if (masterCard == null)
				{
					text = "";
				}
				else
				{
					global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
					if (masterGameCharacter == null)
					{
						balloon.Setup("");
						return;
					}
					text = masterCard.prefix + "\n" + masterGameCharacter.FullName;
				}
			}
			else if (userResource.resourceType == "challenge_slot")
			{
				text = global::Sekai.WordingManager.Get("WORD_CHALLENGE_LIVE_SLOT") + "+1";
			}
			else if (userResource.ResourceType == global::Sekai.Constants.ResourceType.music_vocal)
			{
				global::Sekai.MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(userResource.resourceId);
				text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicVocal.musicId).music.title;
			}
			else if (userResource.ResourceType == global::Sekai.Constants.ResourceType.mysekai_fixture)
			{
				string text2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtures()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixture fixture) =>
				{
					global::Sekai.UserResource userResource = this.userResource;
					return fixture.id == userResource.resourceId;
				})?.name;
				text = ((text2 != null) ? text2 : "");
			}
			else
			{
				text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
			}
			balloon.Setup(text);
		}
	}
}
