using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class JacketContent : global::UnityEngine.MonoBehaviour
	{
		public enum PositionIndex
		{
			MusicSelect,
			MusicShuffle
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage musicJacket;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage emptyJacket;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh collaborationText;

		[global::UnityEngine.SerializeField]
		private UIPartsBlurMusicJacket blurJacket;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject collaborationRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform jacketRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] positions;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject fullRangeRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _shuffleCanvasGroup;

		private LruAssetCacheHandle<global::UnityEngine.Object> jacketCacheHandle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _linkOriginButton;

		private LiveType _liveType;

		public void InitializeLiveType(LiveType liveType)
		{
			_liveType = liveType;
		}

		public void SetupMusicSelect(MasterMusicAllModel musicAll, LiveType liveType = LiveType.none)
		{
			_liveType = liveType;
			ReleaseContent();
			SetEnabledJacket(enabled: true);
			HideShuffleView();
			SetMusicDataAsync(musicAll).Forget();
			if ((uint)(liveType + -1) <= 1u)
			{
				MoveToJacketPosition(PositionIndex.MusicSelect);
			}
			SetupLinkOriginButton(musicAll);
		}

		private void SetupLinkOriginButton(MasterMusicAllModel musicAll)
		{
			global::Sekai.UI.CustomButton linkOriginButton;
			bool active;
			if (musicAll != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicOriginalByMusicId(musicAll.Id) == null)
				{
					linkOriginButton = _linkOriginButton;
					active = false;
				}
				else
				{
					LiveType liveType = _liveType;
					if ((uint)liveType > 5u)
					{
						linkOriginButton = _linkOriginButton;
						active = false;
					}
					else if ((((1 << (int)liveType) & 1) | (int)((((uint)(1 << (int)liveType) >> 3) & 1) << 3) | (int)((((uint)(1 << (int)liveType) >> 5) & 1) << 5)) == 0)
					{
						linkOriginButton = _linkOriginButton;
						active = false;
					}
					else
					{
						_linkOriginButton.RemoveAllAndAddListener(() =>
						{
							MusicDialogUtility.ShowLinkOriginDialog(musicAll.Id);
						});
						linkOriginButton = _linkOriginButton;
						active = true;
					}
				}
			}
			else
			{
				linkOriginButton = _linkOriginButton;
				active = false;
			}
			linkOriginButton.SetActive(active);
		}

		public void SetupMultiLiveMusicShuffle()
		{
			SetupEmpty();
			ShowShuffleView();
			MoveToJacketPosition(PositionIndex.MusicShuffle);
		}

		public void DecideMultiLiveMusicShuffle(MasterMusicAllModel all)
		{
			SetEnabledJacket(enabled: true);
			HideShuffleView();
			SetMusicDataAsync(all).Forget();
		}

		public void ShuffleDecideAnimation()
		{
		}

		public void ShowShuffleView()
		{
			_shuffleCanvasGroup.alpha = 1f;
		}

		public void HideShuffleView()
		{
			_shuffleCanvasGroup.alpha = 0f;
		}

		public void SetMusicData(MasterMusicAllModel musicAll)
		{
			SetMusicDataAsync(musicAll).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid SetMusicDataAsync(MasterMusicAllModel musicAll)
		{
			SetEnabledJacket(enabled: true);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
			(string, string) jacketResourceInfo = MusicUtility.GetJacketResourceInfo(musicAll);
			blurJacket.Initialize();
			blurJacket.Change(musicAll);
			jacketCacheHandle.Dispose();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			jacketCacheHandle = LruAssetCache.MusicJacket.GetHandle(jacketResourceInfo);
			LruAssetCacheHandle<global::UnityEngine.Object>.Result result = await jacketCacheHandle.GetResultAsync();
			if (!result.isError)
			{
				global::UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
				musicJacket.texture = ((loadedObjectWhenSucceeded is null) ? null : (loadedObjectWhenSucceeded as global::UnityEngine.Texture2D));
			}
			if (musicAll.Music.MusicCollaborationId != 0)
			{
				MasterMusicCollaboration masterMusicCollaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(musicAll.Music.MusicCollaborationId);
				collaborationText.text = masterMusicCollaboration.label;
				collaborationRoot.SetActive(value: true);
				global::UnityEngine.Transform transform = collaborationRoot.transform;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
				global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			}
			else
			{
				collaborationRoot.SetActive(value: false);
			}
			fullRangeRoot.SetActive(musicAll.Music.IsFullLength);
			SetupLinkOriginButton(musicAll);
		}

		private void SetEnabledJacket(bool enabled)
		{
			musicJacket.enabled = enabled;
			blurJacket.enabled = enabled;
			emptyJacket.enabled = !enabled;
		}

		public void SetupEmpty()
		{
			ReleaseContent();
			SetEnabledJacket(enabled: false);
			HideShuffleView();
			collaborationRoot.SetActive(value: false);
			fullRangeRoot.SetActive(value: false);
			_linkOriginButton.SetActive(isActive: false);
		}

		public void MoveToJacketPosition(PositionIndex positionIndex)
		{
			global::UnityEngine.Transform transform = positions[(int)positionIndex];
			global::UnityEngine.Transform target = jacketRoot;
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			global::UnityEngine.Vector3 localScale = positions[(int)positionIndex].localScale;
			global::DG.Tweening.Tweener tweener = target.DOLocalMove(localPosition, 0.2f).SetEase(global::DG.Tweening.Ease.OutQuad);
			target.DOScale(localScale, 0.2f).SetEase(global::DG.Tweening.Ease.OutQuad);
		}

		public void ReleaseContent()
		{
			musicJacket.texture = null;
			blurJacket.Release();
			jacketCacheHandle.Dispose();
		}
	}
}
