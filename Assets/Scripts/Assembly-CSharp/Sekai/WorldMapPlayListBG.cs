using System;
using Beebyte.Obfuscator;
using CP;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai
{
	public class WorldMapPlayListBG : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			None,
			Showing,
			Show,
			Closing
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite startMaskImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite endMaskImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteMask mask;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform emitTransform;

		[global::UnityEngine.SerializeField]
		private AreaSpriteRenderer background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector director;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem triParticle;

		private WorldMapCamera camera;

		private global::System.Action onFinishShow;

		private global::System.Action onShowUI;

		private global::System.Action onFinisHidden;

		private Status status;

		private AssetBundleLoader loader;

		public bool IsActive => status != Status.None;

		public bool IsDuringTransition
		{
			get
			{
				Status status = this.status;
				if (status == Status.Showing)
				{
					return true;
				}
				return status == Status.Closing;
			}
		}

		public void Initialize(WorldMapCamera cam, global::UnityEngine.Transform emitTrans, global::UnityEngine.Camera uiCamera)
		{
			camera = cam;
			transform.localPosition = camera.transform.localPosition;
			global::UnityEngine.Vector3 position = uiCamera.WorldToScreenPoint(emitTrans.position);
			global::UnityEngine.Camera viewCamera = cam.ViewCamera;
			emitTransform.position = viewCamera.ScreenToWorldPoint(position);
			if (background.Sprite.sprite == null)
			{
				string worldMapAssetBundleLabel = AssetBundleNames.GetWorldMapAssetBundleLabel();
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetWorldMapBackgroundName(worldMapAssetBundleLabel));
				AreaSpriteRenderer areaSpriteRenderer = background;
				AssetBundleLoader assetBundleLoader = loader;
				areaSpriteRenderer.Sprite.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("bg_sekai");
			}
			global::UnityEngine.ParticleSystem.EmissionModule emission = triParticle.emission;
			global::UnityEngine.ParticleSystem.MinMaxCurve minMaxCurve = default;
			emission.rateOverTime = new global::UnityEngine.ParticleSystem.MinMaxCurve(1f, 2f);
			global::UnityEngine.ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = triParticle.velocityOverLifetime;
			global::UnityEngine.ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			velocityOverLifetime.x = new global::UnityEngine.ParticleSystem.MinMaxCurve(-0.05f);
			global::UnityEngine.ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			velocityOverLifetime.y = new global::UnityEngine.ParticleSystem.MinMaxCurve(0.05f);
			gameObject.SetActive(value: false);
			status = Status.None;
		}

		public void UnloadResource()
		{
			if (loader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(loader.AssetName, unloadLoadedAssets: true);
			}
			background.Sprite.sprite = null;
		}

		public void Transition()
		{
		}

		public void Destroy()
		{
		}

		private void OnFinishedLoadBG(AssetBundleLoader loader)
		{
			if (loader.AssetBundleLoadState == AssetLoader.LoadState.Done)
			{
				background.Sprite.sprite = loader.LoadResource<global::UnityEngine.Sprite>("bg_sekai");
			}
		}

		public void Show(global::System.Action onFinished, global::System.Action onShowUI, bool skipAnimation = false)
		{
			global::UnityEngine.SpriteMask spriteMask = mask;
			status = Status.Showing;
			spriteMask.sprite = startMaskImage;
			transform.localPosition = camera.transform.localPosition;
			onFinishShow = onFinished;
			this.onShowUI = onShowUI;
			gameObject.SetActive(value: true);
			director.time = ((!skipAnimation) ? 0.0 : 0.49000000953674316);
			director.Play();
			if (onShowUI != null && skipAnimation)
			{
				onShowUI();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnShowUI()
		{
			onShowUI?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFinishShow()
		{
			global::UnityEngine.Playables.PlayableDirector playableDirector = director;
			status = Status.Show;
			playableDirector.Pause();
			onFinishShow?.Invoke();
		}

		public void Hidden(global::System.Action onFinished)
		{
			status = Status.Closing;
			transform.localPosition = camera.transform.localPosition;
			onFinisHidden = onFinished;
			mask.sprite = endMaskImage;
			director.time = 2.0;
			director.Play();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFinishHidden()
		{
			global::UnityEngine.Playables.PlayableDirector playableDirector = director;
			status = Status.None;
			playableDirector.Stop();
			gameObject.SetActive(value: false);
			onFinisHidden?.Invoke();
		}
	}
}
