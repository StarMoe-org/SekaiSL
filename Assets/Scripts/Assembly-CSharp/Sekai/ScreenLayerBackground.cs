using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerBackground : ScreenLayer
	{
		public enum BackgroundType
		{
			Unknown,
			Common,
			RankLive,
			MusicSelect,
			NoteBorder,
			LiveLoading,
			GachaResult,
			MysekaiCommon,
			MusicScoreMaker
		}

		[global::UnityEngine.SerializeField]
		private CrossFader fader;

		[global::UnityEngine.SerializeField]
		private CommonBackground commonBackground;

		[global::UnityEngine.SerializeField]
		private CommonBackground mysekaiCommonBackground;

		[global::UnityEngine.SerializeField]
		private CommonBackground musicSelectBackground;

		[global::UnityEngine.SerializeField]
		private CommonBackground rankLiveBackground;

		[global::UnityEngine.SerializeField]
		private CommonBackground noteBorderBackground;

		[global::UnityEngine.SerializeField]
		private CommonBackground _liveLoadingBackground;

		[global::UnityEngine.SerializeField]
		private CommonBackground _gachaResultBackground;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup commonPartsParticlesCg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup frontPartsParticlesCg;

		private BackgroundType backgroundType;

		private global::System.Action<global::Sekai.CrossFader.FinishedStatus> onChangeBackgroundFinished;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
			fader.Initialize();
		}

		protected override void OnInitComponent()
		{
			transform.SetSiblingIndex(2);
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			commonPartsParticlesCg.DOFade(0f, 0.2f);
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private bool TryShowBackground(BackgroundType type, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			HideBackgroundAll();
			if ((uint)(type + -1) <= 6u)
			{
				CommonBackground commonBackground;
				float endValue;
				float endValue2;
				switch (type + -1)
				{
				case BackgroundType.GachaResult:
					commonBackground = mysekaiCommonBackground;
					endValue = 1f;
					endValue2 = 0f;
					break;
				case BackgroundType.LiveLoading:
					commonBackground = _gachaResultBackground;
					endValue = 0f;
					endValue2 = 1f;
					break;
				case BackgroundType.NoteBorder:
					commonBackground = _liveLoadingBackground;
					endValue = 1f;
					endValue2 = 0f;
					break;
				case BackgroundType.MusicSelect:
					commonBackground = noteBorderBackground;
					endValue = 1f;
					endValue2 = 0f;
					break;
				case BackgroundType.RankLive:
					commonBackground = musicSelectBackground;
					endValue = 1f;
					endValue2 = 0f;
					break;
				case BackgroundType.Common:
					commonBackground = rankLiveBackground;
					endValue = 0f;
					endValue2 = 1f;
					break;
				default:
					commonBackground = this.commonBackground;
					endValue = 1f;
					endValue2 = 0f;
					break;
				}
				commonBackground.Show(onFinished);
				global::DG.Tweening.Tweener tweener = commonPartsParticlesCg.DOFade(endValue, 0.2f);
				global::DG.Tweening.Tweener tweener2 = frontPartsParticlesCg.DOFade(endValue2, 0.2f);
				fader.Hide();
				return true;
			}
			global::DG.Tweening.Tweener tweener3 = commonPartsParticlesCg.DOFade(0f, 0.2f);
			global::DG.Tweening.Tweener tweener4 = frontPartsParticlesCg.DOFade(0f, 0.2f);
			return false;
		}

		private void HideBackgroundAll()
		{
			commonBackground.Hide();
			mysekaiCommonBackground.Hide();
			rankLiveBackground.Hide();
			musicSelectBackground.Hide();
			noteBorderBackground.Hide();
			_liveLoadingBackground.Hide();
			_gachaResultBackground.Hide();
		}

		public void ShowBackground(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			if (!TryShowBackground(backgroundType, onFinished))
			{
				fader.Show(onFinished);
				commonPartsParticlesCg.DOFade(1f, 0.2f);
			}
		}

		public void ShowBackground(BackgroundType type, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			backgroundType = type;
			if (TryShowBackground(type, onFinished))
			{
				return;
			}
			LoadBackground(type, (AssetManager.BundleElement element) =>
			{
				if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
				{
					fader.Show(element.GetLoadedResource<global::UnityEngine.Texture>(), onFinished);
				}
			});
		}

		public void ShowBackground(string bundleName, string fileName, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			backgroundType = BackgroundType.Unknown;
			if (TryShowBackground(BackgroundType.Unknown, onFinished))
			{
				return;
			}
			LoadBackground(bundleName, fileName, (AssetManager.BundleElement element) =>
			{
				if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
				{
					fader.Show(element.GetLoadedResource<global::UnityEngine.Texture>(), onFinished);
				}
			});
		}

		public void ShowBackgroundSync(string bundleName, string fileName, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null, BackgroundType backgroundType = BackgroundType.Unknown)
		{
			this.backgroundType = backgroundType;
			bool flag = TryShowBackground(backgroundType, onFinished);
			if (bundleName == null && fileName == null)
			{
				return;
			}
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
			if (assetBundleLoader != null)
			{
				global::UnityEngine.Texture texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture>(fileName);
				if (!(texture == null))
				{
					fader.Show(texture, onFinished);
					return;
				}
			}
			onFinished?.Invoke(CrossFader.FinishedStatus.Interrupted);
		}

		public void HideBackground(global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			BackgroundType backgroundType = this.backgroundType;
			if ((uint)(backgroundType + -1) <= 6u)
			{
				((backgroundType + -1) switch
				{
					BackgroundType.GachaResult => mysekaiCommonBackground, 
					BackgroundType.LiveLoading => _gachaResultBackground, 
					BackgroundType.NoteBorder => _liveLoadingBackground, 
					BackgroundType.MusicSelect => noteBorderBackground, 
					BackgroundType.RankLive => musicSelectBackground, 
					BackgroundType.Common => rankLiveBackground, 
					_ => commonBackground, 
				}).Hide(onFinished);
			}
			else
			{
				fader.Hide(onFinished);
			}
		}

		public void ChangeBackground(BackgroundType type, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			BackgroundType backgroundType = this.backgroundType;
			if (backgroundType == type && backgroundType != BackgroundType.Unknown)
			{
				global::CP.SystemUtility.SafeCallback(onChangeBackgroundFinished, CrossFader.FinishedStatus.Interrupted);
				onChangeBackgroundFinished = onFinished;
				return;
			}
			this.backgroundType = type;
			onChangeBackgroundFinished = onFinished;
			if (TryShowBackground(this.backgroundType, onFinished))
			{
				return;
			}
			LoadBackground(type, (AssetManager.BundleElement element) =>
			{
				if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
				{
					fader.Change(element.GetLoadedResource<global::UnityEngine.Texture>(), (CrossFader.FinishedStatus status) =>
					{
						global::CP.SystemUtility.SafeCallback(onFinished, status);
						onChangeBackgroundFinished = null;
					});
				}
			});
		}

		public void ChangeBackground(string bundleName, string fileName, global::System.Action<global::Sekai.CrossFader.FinishedStatus> onFinished = null)
		{
			backgroundType = BackgroundType.Unknown;
			onChangeBackgroundFinished = onFinished;
			if (TryShowBackground(backgroundType, onFinished))
			{
				return;
			}
			LoadBackground(bundleName, fileName, (AssetManager.BundleElement element) =>
			{
				if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
				{
					fader.Change(element.GetLoadedResource<global::UnityEngine.Texture>(), (CrossFader.FinishedStatus status) =>
					{
						global::CP.SystemUtility.SafeCallback(onFinished, status);
						onChangeBackgroundFinished = null;
					});
				}
			});
		}

		private void LoadBackground(BackgroundType type, global::System.Action<global::Sekai.AssetManager.BundleElement> onFinishLoadAssetBundle)
		{
			string text = "sbg" + ((int)type).ToString("D5");
			LoadBackground("screen_layer/ui_screen/" + text, text, onFinishLoadAssetBundle);
		}

		private void LoadBackground(string bundleName, string fileName, global::System.Action<global::Sekai.AssetManager.BundleElement> onFinishLoadAssetBundle)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAndDownload(bundleName, fileName, doCache: true, showDLIndicator: true, onFinishLoadAssetBundle);
		}

		public BackgroundType GetCurrentBackgroundType()
		{
			return backgroundType;
		}

		private void SetActiveCommonParticle(bool active)
		{
			commonPartsParticlesCg.DOFade((!active) ? 0f : 1f, 0.2f);
		}

		public void ShowCommonParticle()
		{
			commonPartsParticlesCg.gameObject.SetActive(value: true);
		}

		public void HideCommonParticle()
		{
			commonPartsParticlesCg.gameObject.SetActive(value: false);
		}

		private void SetActiveFrontParticle(bool active)
		{
			frontPartsParticlesCg.DOFade((!active) ? 0f : 1f, 0.2f);
		}

		public void ShowFrontParticle()
		{
			frontPartsParticlesCg.gameObject.SetActive(value: true);
		}

		public void HideFrontParticle()
		{
			frontPartsParticlesCg.gameObject.SetActive(value: false);
		}
	}
}
