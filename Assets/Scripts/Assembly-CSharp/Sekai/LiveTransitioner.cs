using System;
using System.Collections;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;

using UnityEngine;

namespace Sekai
{
	public class LiveTransitioner : SubScreenStudio
	{
		public enum TransitionType
		{
			Live,
			VirtualArea,
			ForceWhite,
			White,
			MusicScoreMakerLoading
		}

		private const string TRANSITION_LAYER = "Transition";

		[global::UnityEngine.SerializeField]
		private ColorFader coverFader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject effectPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform effectEmitRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Canvas canvas;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject loadingContent;

		private static LiveTransitioner instance;

		private global::UnityEngine.ParticleSystem startParticle;

		private global::UnityEngine.Camera currentCamera;

		private global::System.Collections.IEnumerator destroyCoroutine;

		

		private global::System.Func<float, global::Cysharp.Threading.Tasks.UniTask> _onTransitionBGMStop;

		public static LiveTransitioner Instance => instance;

		public static bool Exists => instance != null;

		public global::UnityEngine.GameObject ContentObject => attachObject;

		protected override void Awake()
		{
			base.Awake();
			instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		public void Play(TransitionType type, global::System.Action onFinisehd, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0f, float delay = 1f, float duration = 1f)
		{
			if (Exists && (uint)type <= 4u)
			{
				switch (type)
				{
				case TransitionType.MusicScoreMakerLoading:
					PlayMusicScoreMakerLoadingTransition(onFinisehd, delay, duration);
					break;
				case TransitionType.White:
					PlayWhiteOut(onFinisehd, showsLoading, timeout, delay, duration);
					break;
				case TransitionType.ForceWhite:
					PlayForceWhite(onFinisehd, seName, showsLoading, timeout);
					break;
				default:
					Play(onFinisehd, seName, showsLoading, timeout);
					break;
				}
			}
		}

		private void PlayForceWhite(global::System.Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0f)
		{
			coverFader.gameObject.SetActive(value: true);
			coverFader.Set(ColorUtility.WHITE_ALPHA_1);
			startParticle = null;
			loadingContent.SetActive(showsLoading);
			onFinish?.Invoke();
			if (timeout != 0f)
			{
				destroyCoroutine = DestroyMySelf(timeout);
				StartCoroutine(destroyCoroutine);
			}
		}

		public void Play(global::System.Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0f)
		{
			if (Exists)
			{
				coverFader.gameObject.SetActive(value: true);
				coverFader.Set(ColorUtility.WHITE_ALPHA_0);
				startParticle = global::CP.GameObjectUtility.Instantiate(effectPrefab, effectEmitRoot).transform.GetChild(0).GetComponent<global::UnityEngine.ParticleSystem>();
				startParticle.Play(withChildren: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
				int num = coverFader.DOKill();
				coverFader.Play(ColorUtility.WHITE_ALPHA_1, 1f, 1f, () =>
				{
					startParticle.Pause(withChildren: true);
					onFinish?.Invoke();
					loadingContent.SetActive(showsLoading);
				});
				if (timeout != 0f)
				{
					destroyCoroutine = DestroyMySelf(timeout);
					StartCoroutine(destroyCoroutine);
				}
			}
		}

		public void PlayWhiteOut(global::System.Action onFinish, bool showsLoading = false, float timeout = 0f, float delay = 1f, float duration = 1f)
		{
			if (Exists)
			{
				coverFader.gameObject.SetActive(value: true);
				coverFader.Set(ColorUtility.WHITE_ALPHA_0);
				int num = coverFader.DOKill();
				coverFader.Play(ColorUtility.WHITE_ALPHA_1, delay, duration, () =>
				{
					onFinish?.Invoke();
					loadingContent.SetActive(showsLoading);
				});
				if (timeout != 0f)
				{
					destroyCoroutine = DestroyMySelf(timeout);
					StartCoroutine(destroyCoroutine);
				}
			}
		}

		private void PlayMusicScoreMakerLoadingTransition(global::System.Action onFinished, float delay, float duration)
		{
			coverFader.gameObject.SetActive(value: true);
			coverFader.Set(ColorUtility.WHITE_ALPHA_0);
			int num = coverFader.DOKill();
			coverFader.Play(ColorUtility.WHITE_ALPHA_1, delay, duration);
			string seCueName = "SE_OPEN_PLAYLIST";
			if (delay > 0f)
			{
				DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(delay, () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(seCueName);
				});
			}
			else
			{
				uint num2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(seCueName);
			}
			
			PlayMusicScoreMakerLoadingAnimationAsync(onFinished).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayMusicScoreMakerLoadingAnimationAsync(global::System.Action onFinished)
		{
			global::System.Threading.CancellationToken ct = this.GetCancellationTokenOnDestroy();
			
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.10000000149011612), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			{
				onFinished?.Invoke();
			}
		}

		public void PlayDummy()
		{
			if (Exists)
			{
				coverFader.gameObject.SetActive(value: true);
				coverFader.Set(ColorUtility.WHITE_ALPHA_1);
			}
		}

		public void PlayForVirtualLive(global::System.Action onFinish)
		{
			global::UnityEngine.Canvas canvas = contentRoot.GetComponent<global::UnityEngine.Canvas>();
			canvas.sortingOrder = 990;
			coverFader.gameObject.SetActive(value: true);
			coverFader.Set(ColorUtility.WHITE_ALPHA_0);
			startParticle = global::CP.GameObjectUtility.Instantiate(effectPrefab, effectEmitRoot).transform.GetChild(0).GetComponent<global::UnityEngine.ParticleSystem>();
			startParticle.Play(withChildren: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_TRANSITION_SEKAI");
			coverFader.Play(ColorUtility.WHITE_ALPHA_1, 1f, 1.5f, () =>
			{
			});
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				canvas.sortingOrder = 1000;
				startParticle.Pause(withChildren: true);
				onFinish?.Invoke();
			}, 4f);
		}

		public static void SafeFinish(global::System.Action onFinish = null, global::System.Action onFinishFadeBGM = null)
		{
			if (!(instance == null))
			{
				instance.Finish(onFinish, onFinishFadeBGM);
			}
		}

		public void Finish(global::System.Action onFinish = null, global::System.Action onFinishFadeBGM = null)
		{
			if (!Exists)
			{
				return;
			}
			
			int num = coverFader.DOKill();
			loadingContent.SetActive(value: false);
			coverFader.Play(ColorUtility.WHITE_ALPHA_0, 1f, 1f, onFinish);
			if (startParticle != null && startParticle.isPaused && startParticle.IsAlive(withChildren: true))
			{
				startParticle.Play(withChildren: true);
			}
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				Destroy();
			}, 5f);
		}

		private async global::Cysharp.Threading.Tasks.UniTask DisposeMusicScoreMakerLoadingAsync(global::System.Action onFinish, global::System.Action onFinishFadeBGM)
		{
			
			global::System.Func<float, global::Cysharp.Threading.Tasks.UniTask> onTransitionBGMStop = _onTransitionBGMStop;
			if (onTransitionBGMStop != null)
			{
				await onTransitionBGMStop(0.5f);
				onFinishFadeBGM?.Invoke();
			}
			global::System.Threading.CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
			
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.15000000596046448), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationTokenOnDestroy);
			coverFader.DOKill();
			coverFader.Play(ColorUtility.WHITE_ALPHA_0, 0f, 0.5f, onFinish);
			global::CP.SystemUtility.DelayCall(this, Destroy, 5f);
		}

		private void DisposeMusicScoreMakerLoading()
		{
			DestroyMusicScoreMakerLoading();
			_onTransitionBGMStop(0f).Forget();
			int num = coverFader.DOKill();
			coverFader.Play(ColorUtility.WHITE_ALPHA_0, 0f, 0f);
			global::CP.SystemUtility.DelayCall(this, Destroy, 0f);
		}

		private void DestroyMusicScoreMakerLoading()
		{
			{
				
				
			}
		}

		public static void SafeForceFinish(global::System.Action onFinish = null)
		{
			if (!(instance == null))
			{
				instance.ForceFinish(onFinish);
			}
		}

		public void ForceFinish(global::System.Action onFinish = null)
		{
			if (Exists)
			{
				
				int num = coverFader.DOKill();
				loadingContent.SetActive(value: false);
				coverFader.Set(ColorUtility.WHITE_ALPHA_0);
				if (startParticle != null && startParticle.isPaused && startParticle.IsAlive(withChildren: true))
				{
					startParticle.Play(withChildren: true);
				}
				Destroy();
				onFinish?.Invoke();
			}
		}

		private global::System.Collections.IEnumerator DestroyMySelf(float delay)
		{
			yield return StartCoroutine(global::CP.SystemUtility.WaitForSeconds(delay));
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			destroyCoroutine = null;
		}

		public void SetOnTransitionBGMStop(global::System.Func<float, global::Cysharp.Threading.Tasks.UniTask> onTransitionBGMStop)
		{
			_onTransitionBGMStop = onTransitionBGMStop;
		}

		public new void Destroy()
		{
			if (!(instance == null))
			{
				instance = null;
				global::CP.SystemUtility.StopCoroutine(this, destroyCoroutine);
				global::CP.GameObjectUtility.Destroy(gameObject);
			}
		}

		private void SetCameraLayer(global::UnityEngine.Camera targetCamera)
		{
			int cullingMask = targetCamera.cullingMask;
			targetCamera.cullingMask = (1 << global::UnityEngine.LayerMask.NameToLayer("Transition")) | cullingMask;
		}
	}
}
