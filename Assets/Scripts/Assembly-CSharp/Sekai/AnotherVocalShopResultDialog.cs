using CP;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AnotherVocalShopResultDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage itemImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon balloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform charaIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject charaIconPrefab;

		private string musicTitle;

		public void SetupMusic(global::Sekai.UI.AnotherVocalShopCell cellData)
		{
			balloon.Initialize();
			itemImage.texture = cellData.ImageTexture;
			musicTitle = cellData.Data.MusicAll.Music.Title;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_BUY_2");
			button.RemoveAllAndAddListener(OnClick);
			foreach (MasterMusicVocalCharacterModel character in cellData.Data.MusicVocal.Characters)
			{
				global::CP.GameObjectUtility.Instantiate<UIPartsCharacterIcon>(charaIconPrefab, charaIconRoot).Setup(character.CharacterId, UIPartsCharacterIcon.Size.WorldMap);
			}
		}

		private void OnClick()
		{
			balloon.Setup(musicTitle.ChangeNonBreakingSpace());
		}

		private void OnFinishLoadTexture(AssetManager.BundleElement element)
		{
			if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
			{
				global::Sekai.UI.CustomRawImage customRawImage = itemImage;
				global::UnityEngine.Object loadedResource = element.LoadedResource;
				customRawImage.texture = ((loadedResource is null) ? null : (loadedResource as global::UnityEngine.Texture2D));
			}
		}
	}
}
