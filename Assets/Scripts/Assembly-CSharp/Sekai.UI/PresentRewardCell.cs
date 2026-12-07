using System;
using CP;
using Sekai.Constants;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class PresentRewardCell : ListViewItem
	{
		private const float CAUTION_NAME_FONT_SIZE_MIN = 12f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject icon;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh cautionText;

		private bool enable;

		private float? nameTextDefaultOffsetMinY;

		private float? nameTextDefaultOffsetMaxY;

		private float? nameTextDefaultFontSizeMin;

		public bool Enable
		{
			get
			{
				return enable;
			}
			private set
			{
				enable = value;
			}
		}

		public virtual void Initialize()
		{
		}

		public void Setup(global::Sekai.UserPresentData userPresent)
		{
			Setup(userPresent.UserResource, null);
		}

		public void Setup(global::Sekai.UserResource userResource)
		{
			Setup(userResource, null);
		}

		public void Setup(global::Sekai.UserResource userResource, string cautionText)
		{
			enable = false;
			CreateThumbnail(userResource).Stretch();
			int quantity = userResource.quantity;
			string value = string.Concat(str2: (quantity <= 1) ? "" : $"x {quantity}", str0: GetResourceName(userResource), str1: " ");
			nameText.SetText(value);
			SetupCautionText(cautionText);
			enable = true;
		}

		private void SetupCautionText(string caution)
		{
			if (!(cautionText == null))
			{
				if (!((float?)nameTextDefaultOffsetMinY).HasValue)
				{
					global::UnityEngine.Vector2 offsetMin = nameText.rectTransform.offsetMin;
					float? num = null;
					nameTextDefaultOffsetMinY = offsetMin.y;
				}
				if (!((float?)nameTextDefaultOffsetMaxY).HasValue)
				{
					global::UnityEngine.Vector2 offsetMax = nameText.rectTransform.offsetMax;
					float? num2 = null;
					nameTextDefaultOffsetMaxY = offsetMax.y;
				}
				if (!((float?)nameTextDefaultFontSizeMin).HasValue)
				{
					float fontSizeMin = nameText.fontSizeMin;
					float? num3 = null;
					nameTextDefaultFontSizeMin = fontSizeMin;
				}
				bool flag = string.IsNullOrEmpty(caution);
				cautionText.gameObject.SetActive(!flag);
				ApplyNameTextLayout(!flag);
				if (!flag)
				{
					cautionText.SetText(caution);
					cautionText.color = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
				}
			}
		}

		private void ApplyNameTextLayout(bool showCaution)
		{
			global::UnityEngine.RectTransform rectTransform = nameText.rectTransform;
			float num;
			if (!showCaution)
			{
				num = 0f;
			}
			else
			{
				global::UnityEngine.Vector2 offsetMax = cautionText.rectTransform.offsetMax;
				float value = nameTextDefaultOffsetMinY.Value;
				float num2 = offsetMax.y - value;
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
			}
			global::UnityEngine.Vector2 offsetMin = rectTransform.offsetMin;
			float value2 = nameTextDefaultOffsetMinY.Value;
			rectTransform.offsetMin = new global::UnityEngine.Vector2
			{
				x = offsetMin.x,
				y = num + value2
			};
			global::UnityEngine.Vector2 offsetMax2 = rectTransform.offsetMax;
			float value3 = nameTextDefaultOffsetMaxY.Value;
			rectTransform.offsetMax = new global::UnityEngine.Vector2
			{
				x = offsetMax2.x,
				y = value3 - num
			};
			nameText.fontSizeMin = ((!showCaution) ? nameTextDefaultFontSizeMin.Value : 12f);
		}

		private global::Sekai.UIPartsThumbnail CreateThumbnail(global::Sekai.UserResource userResource)
		{
			if (userResource.ResourceType == global::Sekai.Constants.ResourceType.music_vocal)
			{
				global::Sekai.MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(userResource.resourceId);
				if (masterMusicVocal == null)
				{
					return global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, icon.transform, global::Sekai.UIPartsThumbnail.Size.Manual);
				}
				global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicVocal.musicId);
				if (masterMusicAll != null)
				{
					return global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(fileName: GetMusicVocalJacketFileName(masterMusicAll, null), assetBundleName: global::Sekai.AssetBundleNames.GetMusicJacketThumbnailName(), transform: icon.transform, thumbnailSize: global::Sekai.UIPartsThumbnail.Size.S);
				}
				return global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, icon.transform, global::Sekai.UIPartsThumbnail.Size.Manual);
			}
			return global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, icon.transform, global::Sekai.UIPartsThumbnail.Size.Manual);
		}

		private static string GetMusicVocalJacketFileName(global::Sekai.MasterMusicAll musicAll, global::Sekai.MasterMusicVocal vocal)
		{
			global::Sekai.MasterMusicVocal[] musicVocals = musicAll.musicVocals;
			if (musicVocals != null)
			{
				global::Sekai.MasterMusicVocal masterMusicVocal = musicVocals.FirstOrDefault((global::Sekai.MasterMusicVocal v) => v.MusicVocalType == global::Sekai.MusicVocalType.sekai);
				global::Sekai.MasterMusicAssetVariant masterMusicAssetVariant;
				if (masterMusicVocal != null)
				{
					masterMusicAssetVariant = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(masterMusicVocal.id, global::Sekai.MusicAssetType.jacket);
					if (masterMusicAssetVariant != null)
					{
						return masterMusicAssetVariant.assetbundleName;
					}
				}
				global::Sekai.MasterMusicVocal[] musicVocals2 = musicAll.musicVocals;
				if (musicVocals2 == null)
				{
					return musicAll.music.assetbundleName;
				}
				global::Sekai.MasterMusicVocal masterMusicVocal2 = musicVocals2.FirstOrDefault((global::Sekai.MasterMusicVocal v) => v.MusicVocalType == global::Sekai.MusicVocalType.virtual_singer);
				if (masterMusicVocal2 == null)
				{
					return musicAll.music.assetbundleName;
				}
				masterMusicAssetVariant = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(masterMusicVocal2.id, global::Sekai.MusicAssetType.jacket);
				if (masterMusicAssetVariant != null)
				{
					return masterMusicAssetVariant.assetbundleName;
				}
				return musicAll.music.assetbundleName;
			}
			return musicAll.music.assetbundleName;
		}

		private static string GetResourceName(global::Sekai.UserResource userResource)
		{
			if (userResource.ResourceType == global::Sekai.Constants.ResourceType.music_vocal)
			{
				global::Sekai.MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(userResource.resourceId);
				if (masterMusicVocal == null)
				{
					return global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
				}
				global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicVocal.musicId);
				if (masterMusicAll == null)
				{
					return global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
				}
				return masterMusicAll.music.title + " " + masterMusicVocal.caption;
			}
			return global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
		}
	}
}
