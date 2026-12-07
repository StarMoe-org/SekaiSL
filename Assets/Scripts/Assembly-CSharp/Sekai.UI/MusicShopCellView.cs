using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicShopCellView : ButtonViewInteractionCellView
	{
		public class ViewData
		{
			public string AssetBundleName { get; set; }

			public string FileName { get; set; }

			public global::Sekai.MasterMusicAllModel MusicAll { get; set; }

			public bool OnSale { get; set; }

			public bool SoldOut { get; set; }

			public bool IsLocked { get; set; }

			public bool IsNew { get; set; }

			public global::Sekai.TweenRotation MasterBadgeTween { get; set; }

			public global::Sekai.MasterMusicDifficultyModel MusicDifficulty { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private CustomRawImage itemImage;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private CustomButton button;

		[global::UnityEngine.SerializeField]
		private UIPartsIconInfoView iconInfoView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenRotation refTween;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMVIconGroup mvIconGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyPlayLevel difficultyInfo;

		private UITextureLoader texLoader;

		private ViewData latestViewData;

		public global::UnityEngine.Texture2D ImageTexture
		{
			get
			{
				global::UnityEngine.Texture texture = itemImage.texture;
				if (texture is not null)
				{
					return texture as global::UnityEngine.Texture2D;
				}
				return null;
			}
		}

		public CustomButton Button => button;

		private void Awake()
		{
			texLoader = GetComponent<UITextureLoader>();
		}

		public void Setup(ViewData viewData)
		{
			latestViewData = viewData;
			if (refTween != null)
			{
				refTween.ReferenceTween = viewData.MasterBadgeTween;
			}
			if (texLoader != null)
			{
				UITextureLoader uITextureLoader = texLoader;
				string assetBundleName = viewData.AssetBundleName;
				string fileName = viewData.FileName;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
				if (uITextureLoader is null)
				{
					throw new global::System.NullReferenceException();
				}
				uITextureLoader.Load(assetBundleName, fileName, null, null, global::Sekai.LruAssetCache.MusicJacket);
			}
			global::Sekai.MasterMusicAllModel musicAll = viewData.MusicAll;
			itemNameText.SetText(musicAll.Music.Title);
			mvIconGroup.Setup(viewData.MusicAll);
			button.enabled = viewData.OnSale;
			SetInfoView(viewData);
			newObject.SetActive(viewData.IsNew);
			SetDifficultyInfo(viewData.MusicDifficulty);
		}

		private void SetInfoView(ViewData viewData)
		{
			if (viewData.OnSale && !viewData.IsLocked)
			{
				iconInfoView.Hide();
				return;
			}
			UIPartsIconInfoView.ViewData viewData2 = new UIPartsIconInfoView.ViewData();
			viewData2.InfoTextKey = ((!viewData.OnSale) ? "WORD_SOLDOUT" : string.Empty);
			viewData2.IsLocked = viewData.IsLocked;
			iconInfoView.Setup(viewData2);
			iconInfoView.Show();
		}

		private void SetDifficultyInfo(global::Sekai.MasterMusicDifficultyModel musicDifficulty)
		{
			global::Sekai.UIPartsMusicDifficultyPlayLevel uIPartsMusicDifficultyPlayLevel = difficultyInfo;
			if (musicDifficulty != null)
			{
				uIPartsMusicDifficultyPlayLevel.Setup(musicDifficulty);
				difficultyInfo.Show();
			}
			else
			{
				uIPartsMusicDifficultyPlayLevel.Hide();
			}
		}

		private void OnEnable()
		{
			ViewData viewData = latestViewData;
			if (viewData != null)
			{
				UITextureLoader uITextureLoader = texLoader;
				string assetBundleName = viewData.AssetBundleName;
				string fileName = viewData.FileName;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
				if (uITextureLoader is null)
				{
					throw new global::System.NullReferenceException();
				}
				uITextureLoader.Load(assetBundleName, fileName, null, null, global::Sekai.LruAssetCache.MusicJacket);
			}
		}

		private void OnDisable()
		{
			texLoader.Unload();
		}

		private void OnDestroy()
		{
			latestViewData = null;
		}
	}
}
