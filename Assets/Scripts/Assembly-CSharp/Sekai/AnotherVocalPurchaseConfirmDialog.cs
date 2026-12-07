using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AnotherVocalPurchaseConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage itemImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh artistNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh vocalText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform costThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject resetTargetContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] pages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh composer;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh lyricist;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh arranger;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject costPrefab;

		private string soundBundleName = string.Empty;

		private string soundFileName = string.Empty;

		private global::Sekai.UI.UITextureLoader texLoader;

		private global::Sekai.UI.AnotherVocalShopCellViewData data;

		private MasterMusicAllModel musicAllData;

		public void Setup(global::Sekai.UI.AnotherVocalShopCellViewData viewData, bool isLongTap = false)
		{
			data = viewData;
			musicAllData = viewData.MusicAll;
			UpdateItemInfo();
			soundBundleName = AssetBundleNames.GetMusicShortName(viewData.MusicVocal.AssetBundleName);
			soundFileName = AssetBundleNames.GetMusicShortFileName(viewData.MusicVocal.AssetBundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleAsync(soundBundleName, OnFinishedLoadBGM);
			texLoader = GetComponent<global::Sekai.UI.UITextureLoader>();
			if (texLoader != null)
			{
				global::Sekai.UI.AnotherVocalShopCellViewData anotherVocalShopCellViewData = data;
				MasterMusicAllModel musicAll = anotherVocalShopCellViewData.MusicAll;
				(string, string) tuple = MusicUtility.GetJacketVariableResourceInfo(musicAll.MasterMusicAll, anotherVocalShopCellViewData.MusicVocal.Id);
				texLoader.Load(tuple.Item1, tuple.Item2);
			}
			global::CP.GameObjectUtility.DestroyInTransform(costThumbnailRoot);
			positiveButton.enabled = true;
			MasterShopItemCost[] costs = data.MasterShopItem.costs;
			int num = costs.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.RectTransform rectTransform = costThumbnailRoot;
					if (rectTransform is null)
					{
						throw new global::System.NullReferenceException();
					}
					MasterShopItemCost masterShopItemCost = costs[(nint)num3];
					UserResourcePriceCell component = global::CP.GameObjectUtility.Instantiate(costPrefab, rectTransform.transform).GetComponent<UserResourcePriceCell>();
					UserResource cost = masterShopItemCost.cost;
					component.Setup(new UserResource(cost.resourceId, cost.resourceType, cost.resourceLevel, cost.quantity));
					if (!component.IsValid)
					{
						positiveButton.enabled = false;
					}
					num = costs.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			toggle.OnSelectedIndexChanged = OnChangeTab;
			toggle.SelectedIndex = (isLongTap ? 1 : 0);
			OnChangeTab(toggle.SelectedIndex);
			MasterMusicAllModel musicAll2 = viewData.MusicAll;
			composer.SetText(musicAll2.Music.Composer);
			MasterMusicAllModel musicAll3 = viewData.MusicAll;
			lyricist.SetText(musicAll3.Music.Lyricist);
			MasterMusicAllModel musicAll4 = viewData.MusicAll;
			arranger.SetText(musicAll4.Music.Arranger);
		}

		private void OnChangeTab(int tabIndex)
		{
			if (pages.Count() < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				pages[(nint)num].SetActive(tabIndex == num2);
				if (num2 + 1 >= pages.Count())
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void OnFinishedLoadBGM(bool isSuccess)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM(soundFileName);
		}

		private void UpdateItemInfo()
		{
			global::Sekai.UI.AnotherVocalShopCellViewData anotherVocalShopCellViewData = data;
			global::Sekai.UI.CustomTextMesh customTextMesh = itemNameText;
			string value;
			if (anotherVocalShopCellViewData != null)
			{
				MasterMusicAllModel musicAll = anotherVocalShopCellViewData.MusicAll;
				if (musicAll == null)
				{
					value = string.Empty;
				}
				else
				{
					MasterMusicModel music = musicAll.Music;
					if (music != null)
					{
						if (music.AssetBundleName == null)
						{
							customTextMesh = ((anotherVocalShopCellViewData != null) ? customTextMesh : null);
							value = string.Empty;
						}
						else
						{
							value = data.MusicAll.Music.Title;
							customTextMesh = ((anotherVocalShopCellViewData != null) ? customTextMesh : null);
						}
					}
					else
					{
						customTextMesh = ((anotherVocalShopCellViewData != null) ? customTextMesh : null);
						value = string.Empty;
					}
				}
			}
			else
			{
				value = string.Empty;
			}
			customTextMesh.SetText(value);
			if (string.IsNullOrEmpty(itemNameText.text))
			{
				global::UnityEngine.Debug.Log("data not found");
				return;
			}
			global::Sekai.UI.AnotherVocalShopCellViewData anotherVocalShopCellViewData2 = data;
			global::Sekai.UI.CustomTextMesh customTextMesh2 = artistNameText;
			string text;
			if (anotherVocalShopCellViewData2 != null)
			{
				MasterMusicAllModel musicAll2 = anotherVocalShopCellViewData2.MusicAll;
				if (musicAll2 == null)
				{
					text = string.Empty;
				}
				else
				{
					text = musicAll2.ArtistName;
					if (text == null)
					{
						customTextMesh2 = ((anotherVocalShopCellViewData2 != null) ? customTextMesh2 : null);
						text = string.Empty;
					}
					else
					{
						customTextMesh2 = ((anotherVocalShopCellViewData2 != null) ? customTextMesh2 : null);
					}
				}
			}
			else
			{
				text = string.Empty;
			}
			customTextMesh2.SetText(text);
			global::Sekai.UI.AnotherVocalShopCellViewData anotherVocalShopCellViewData3 = data;
			string value2 = string.Empty;
			if (anotherVocalShopCellViewData3 != null)
			{
				MasterMusicVocalModel musicVocal = anotherVocalShopCellViewData3.MusicVocal;
				if (musicVocal == null)
				{
					vocalText.SetText(value2);
					return;
				}
				value2 = MusicUtility.GetVocalOrHyphenText(musicVocal);
			}
			vocalText.SetText(value2);
		}

		private void OnFinishedPostUserShopAPI(APICore<UserShopRequest, UserShopResponse> apiCore)
		{
			if (apiCore.CurrentState == APIState.SuccessComplete)
			{
				base.OnClickOK();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			base.Close();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(soundBundleName, 0.25f);
			uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PopBGM();
			OutGameController.Instance.SetupBeatSync();
		}

		protected override void OnClickOK()
		{
			global::Sekai.UI.AnotherVocalShopCellViewData anotherVocalShopCellViewData = data;
			
			
		}
	}
}
