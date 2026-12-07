using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCardThumbnailXL : UIPartsCardThumbnail
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage cardImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject gachaBonusContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterBonusRoot;

		private UIPartsItemThumbnail _characterBonusItemThumbnail;

		private global::UnityEngine.GameObject _characterBonusItemEffect;

		private global::UnityEngine.Animator _characterBonusItemThumbnailAnimator;

		private string fileName = string.Empty;

		private string assetBundleName = string.Empty;

		public bool VisibleGachaBonus
		{
			get
			{
				return gachaBonusContent.activeSelf;
			}
			set
			{
				gachaBonusContent.SetActive(value);
			}
		}

		public global::UnityEngine.GameObject GachaBonusContent => gachaBonusContent;

		public void SetupCharacterBonus(UserResource userResource, bool skipAnimation)
		{
			if (characterBonusRoot != null)
			{
				characterBonusRoot.SetActive(value: true);
			}
			if (_characterBonusItemEffect == null)
			{
				global::UnityEngine.GameObject gameObject = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.GameObject>("gacha/favorite_character_gacha/animation", "item");
				if (gameObject == null)
				{
					global::CP.LogUtility.LogError("推しキャラボーナスアニメーション用プレハブのロードに失敗しました");
					return;
				}
				_characterBonusItemEffect = global::CP.GameObjectUtility.Instantiate(gameObject, characterBonusRoot.transform);
			}
			if (_characterBonusItemEffect != null && _characterBonusItemThumbnail == null)
			{
				_characterBonusItemThumbnail = _characterBonusItemEffect.GetComponent<UIPartsItemThumbnail>();
				_characterBonusItemThumbnailAnimator = _characterBonusItemEffect.GetComponent<global::UnityEngine.Animator>();
			}
			if (_characterBonusItemThumbnail != null)
			{
				_characterBonusItemThumbnail.Setup(userResource);
				_characterBonusItemThumbnail.SetupInnerTextFontAsset();
				if (skipAnimation)
				{
					SkipToLoopAnimation();
				}
				else
				{
					HideCharacterBonus();
				}
			}
		}

		public void HideCharacterBonus()
		{
			if (characterBonusRoot != null)
			{
				characterBonusRoot.SetActive(value: false);
			}
		}

		public override void Setup(CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress = null)
		{
			viewData = data;
			onClickEvent = onClick;
			onLongPressEvent = onLongPress;
			fileName = data.FileSuffixName;
			MasterCard masterCard = viewData.MasterCard;
			if (masterCard != null)
			{
				assetBundleName = AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName);
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(assetBundleName, OnFinishLoadAssetBundle);
				SetupParamaters();
				RefreshRarity(data.ShouldShowAfterTrainingView);
				return;
			}
			object[] array = new object[1];
			object obj = viewData.CardId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
		}

		public void PlayAnimation()
		{
			if (HasCharacterBonusAnimation())
			{
				characterBonusRoot.SetActive(value: true);
				_characterBonusItemThumbnailAnimator.Play("ac_favoriteChrGacha_item");
			}
		}

		public void SkipToLoopAnimation()
		{
			if (HasCharacterBonusAnimation())
			{
				characterBonusRoot.SetActive(value: true);
				_characterBonusItemThumbnailAnimator.PlaySkip("ac_favoriteChrGacha_item_loop");
			}
		}

		private bool HasCharacterBonusAnimation()
		{
			if (characterBonusRoot != null)
			{
				return _characterBonusItemThumbnailAnimator != null;
			}
			return false;
		}

		private void OnFinishLoadAssetBundle(AssetBundleLoader loader)
		{
			if (loader != null)
			{
				cardImage.texture = loader.LoadResource<global::UnityEngine.Texture2D>("card" + fileName);
			}
		}

		public override void Unload()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleName, unloadLoadedAssets: true);
			if (_characterBonusItemThumbnail != null)
			{
				UnityEngine.Object.Destroy(_characterBonusItemThumbnail.gameObject);
				_characterBonusItemThumbnail = null;
			}
			if (_characterBonusItemEffect != null)
			{
				UnityEngine.Object.Destroy(_characterBonusItemEffect);
				_characterBonusItemEffect = null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("gacha/favorite_character_gacha/animation");
		}
	}
}
