using System.Runtime.CompilerServices;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicSelectListCellHighLightContents : MusicSelectListCellContentsBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsThumbnail jacketThumbnail;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh artist;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _vocalNameRectTransform;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh vocal;

		[global::UnityEngine.SerializeField]
		private UIPartsMarquee vocalMarquee;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon transitionBalloon;

		[global::UnityEngine.SerializeField]
		private CustomButton lockButton;

		[global::UnityEngine.SerializeField]
		private CustomButton vocalLockButton;

		[global::UnityEngine.SerializeField]
		protected bool isSelectOnly;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject mysekaiBGMSettingObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSpectrumAnalyzer spectrum;

		public override void Setup(MusicSelectCellBase.ViewData viewData, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode = global::Sekai.MusicSelect.CellViewMode.Live)
		{
			vocalMarquee.GetMarqueeTargetWidthHandler = GetMarqueeTargetWidthOverwrite;
			base.Setup(viewData, difficulty, cellViewMode);
			global::Sekai.MusicViewDataBase musicData = viewData.musicData;
			string text;
			
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(cellViewData.musicData.MusicId);
			if (masterMusicAll == null)
			{
				text = null;
			}
			else
			{
				text = masterMusicAll.ArtistName;
			}
			IL_019a:
			bool flag = text.IsNullOrEmpty();
			CustomTextMesh customTextMesh = artist;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (flag)
			{
				gameObject = customTextMesh.gameObject;
				active = false;
			}
			else
			{
				customTextMesh.text = text;
				gameObject = artist.gameObject;
				active = true;
			}
			gameObject.SetActive(active);
			SetupVocalName();
			lockObject.gameObject.SetActive(!isReleased);
			transitionBalloon.Initialize();
			lockButton.RemoveAllAndAddListener(OnClickLock);
			if (vocalLockButton != null)
			{
				vocalLockButton.RemoveAllAndAddListener(OnClickVocalLock);
			}
			SetMysekaiSettingBGM();
			return;
		}

		private void OnDisable()
		{
			if (!(jacketThumbnail == null) && jacketThumbnail.LruCacheState != global::Sekai.LruAssetCacheLoadingState.Loading)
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

		

		private void SetupVocalName()
		{
			_vocalNameRectTransform.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, IsEnabledCheckBox ? 522f : 620f);
			MusicSelectCellBase.ViewData viewData = cellViewData;
			global::Sekai.MusicViewDataBase musicData = viewData.musicData;
			
			global::Sekai.MusicViewDataBase musicData2 = viewData.musicData;
			vocal.text = global::Sekai.MusicUtility.GetVocalText(musicData2.MasterMusicVocal);
		}

		private void OnClickLock()
		{
			global::Sekai.MasterReleaseCondition masterReleaseCondition = cellViewData.musicData.GetMasterReleaseCondition();
			if (masterReleaseCondition != null)
			{
				UIPartsReleaseConditionsBalloon.ViewData viewData = ((!isSelectOnly) ? new UIPartsReleaseConditionsBalloon.ViewData(extraId: cellViewData.musicData.MusicId, releaseConditionId: masterReleaseCondition.id) : new UIPartsReleaseConditionsBalloon.ViewData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterReleaseCondition.id).sentence));
				transitionBalloon.Setup(viewData);
			}
			else
			{
				transitionBalloon.Hide();
			}
		}

		private void OnClickVocalLock()
		{
			if (global::Sekai.MusicUtility.TryGetRequiredAnotherVocalForMv(cellViewData.musicData.MasterMusicAll, out var requiredVocalId))
			{
				int musicId = cellViewData.musicData.MusicId;
				UIPartsReleaseConditionsBalloon.ViewData viewData = new UIPartsReleaseConditionsBalloon.ViewData(global::Sekai.MusicSelect.AnotherVocalShopTransitionDescription, () =>
				{
					global::Sekai.Utility.ScreenUtility.ToAnotherVocalShop(musicId, requiredVocalId);
				});
				transitionBalloon.Setup(viewData);
			}
			else
			{
				transitionBalloon.Hide();
			}
		}

		protected override global::UnityEngine.Vector2 GetCheckBoxOffSetMax()
		{
			return new global::UnityEngine.Vector2
			{
				x = -100f
			};
		}

		private float GetMarqueeTargetWidthOverwrite(global::UnityEngine.RectTransform marqueeTarget)
		{
			return vocal.preferredWidth;
		}

		public void SetMysekaiSettingBGM()
		{
			if (!(mysekaiBGMSettingObj == null))
			{
				spectrum.Show();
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

		public void LoadJacket()
		{
			global::Sekai.MusicViewDataBase musicData = cellViewData.musicData;
			{
				LoadMusicJacket(musicData.MasterMusicAll);
			}
		}
	}
}
