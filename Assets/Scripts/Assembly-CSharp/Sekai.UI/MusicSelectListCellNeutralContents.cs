using System;
using System.Runtime.CompilerServices;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicSelectListCellNeutralContents : MusicSelectListCellContentsBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsThumbnail jacketThumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] lockObjects;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject mysekaiBGMSettingObj;

		private global::Sekai.MusicViewDataBase latestMusicModel;

		public bool ShowJacket { get; set; }

		public override void Setup(MusicSelectCellBase.ViewData viewData, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode = global::Sekai.MusicSelect.CellViewMode.Live)
		{
			base.Setup(viewData, difficulty, cellViewMode);
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = jacketThumbnail;
			bool flag = ShowJacket;
			global::UnityEngine.GameObject gameObject = uIPartsThumbnail.gameObject;
			if (flag)
			{
				if (!gameObject.activeSelf)
				{
					jacketThumbnail.gameObject.SetActive(value: true);
				}
				LoadJacket();
			}
			else
			{
				gameObject.SetActive(value: false);
			}
			Lock(!isReleased, ShouldShowVocalLockObject(cellViewMode));
			SetMysekaiSettingBGM();
		}

		public void UpdateViewData(MusicSelectCellBase.ViewData viewData)
		{
			cellViewData = viewData;
			latestMusicModel = cellViewData.musicData;
			global::Sekai.MusicViewDataBase musicData = cellViewData.musicData;
			if (musicData != null)
			{
				{
					LoadMusicJacket(latestMusicModel.MasterMusicAll);
					return;
				}
				
				{
					LoadMusicJacket(latestMusicModel.MasterMusicAll);
				}
			}
			else
			{
				LoadMusicJacket(latestMusicModel.MasterMusicAll);
			}
		}

		public void LoadJacket()
		{
			MusicSelectCellBase.ViewData viewData = cellViewData;
			if (viewData == null)
			{
				return;
			}
			global::Sekai.MusicViewDataBase musicViewDataBase = latestMusicModel;
			global::Sekai.MusicViewDataBase musicData = viewData.musicData;
			if (musicViewDataBase != musicData)
			{
				latestMusicModel = musicData;
				global::Sekai.MusicViewDataBase musicData2 = cellViewData.musicData;
				{
					LoadMusicJacket(latestMusicModel.MasterMusicAll);
				}
			}
		}

		private void Lock(bool isLock, bool isVocalLock = false)
		{
			CustomTextMesh customTextMesh = title;
			if (customTextMesh is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Color fONT_COLOR_DISABLE_MUSIC_SELECT = global::Sekai.ColorUtility.FONT_COLOR_DISABLE_MUSIC_SELECT;
			global::UnityEngine.Color wHITE_ALPHA_ = global::Sekai.ColorUtility.WHITE_ALPHA_1;
			customTextMesh.color = ((!isLock && !isVocalLock) ? wHITE_ALPHA_ : fONT_COLOR_DISABLE_MUSIC_SELECT);
			global::UnityEngine.GameObject[] array = lockObjects;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].SetActive(isLock || isVocalLock);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				lockObject.SetActive(isLock);
			}
			else
			{
				lockObject.SetActive(isLock);
			}
		}

		protected new virtual global::UnityEngine.Vector2 GetCheckBoxOffSetMax()
		{
			return new global::UnityEngine.Vector2
			{
				x = -88f
			};
		}

		private void OnEnable()
		{
			LoadJacket();
		}

		private void OnDisable()
		{
			latestMusicModel = null;
			if (jacketThumbnail.LruCacheState != global::Sekai.LruAssetCacheLoadingState.Loading)
			{
				jacketThumbnail.Unload();
			}
		}

		private void LoadMusicJacket(global::Sekai.MasterMusicAllModel musicAllModel)
		{
			(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(musicAllModel);
			LoadMusicJacket(jacketResourceInfo.Item1, jacketResourceInfo.Item2);
		}

		private void LoadMusicJacket(string assetBundleName, string fileName)
		{
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = jacketThumbnail;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			uIPartsThumbnail.Load(assetBundleName, fileName, null, null, global::Sekai.LruAssetCache.MusicJacket);
		}

		

		public void SetMysekaiSettingBGM()
		{
			if (!(mysekaiBGMSettingObj == null))
			{
				global::Sekai.MusicViewDataBase musicData = cellViewData.musicData;
				global::UnityEngine.GameObject gameObject;
				bool active;
				{
					gameObject = mysekaiBGMSettingObj;
					active = false;
				}
				gameObject.SetActive(active);
			}
		}
	}
}
