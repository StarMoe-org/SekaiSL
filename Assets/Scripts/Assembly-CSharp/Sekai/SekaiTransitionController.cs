using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class SekaiTransitionController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem sekaiEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform markRoot;

		[global::UnityEngine.SerializeField]
		private ColorFader coverFader;

		private global::System.Action onFinished;

		private SekaiAreaTransitionPlayMark playMarkTransition;

		private void Awake()
		{
		}

		public void FadeOut(float duration, bool enablePlayMark, global::System.Action onFinished)
		{
			this.onFinished = onFinished;
			coverFader.Set(ColorUtility.WHITE_ALPHA_0);
			coverFader.Play(ColorUtility.WHITE_ALPHA_1, 0.5f, duration, () =>
			{
				global::CP.SystemUtility.DelayCall(ScreenManager.Instance, onFinished, 0.25f);
			});
			if (playMarkTransition == null)
			{
				playMarkTransition = global::CP.GameObjectUtility.Instantiate<SekaiAreaTransitionPlayMark>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Area/Prefabs/SekaiTransition/SekaiAreaTransitionPlayMark"), markRoot);
			}
			playMarkTransition.Setup();
			SekaiAreaTransitionPlayMark sekaiAreaTransitionPlayMark = playMarkTransition;
			sekaiAreaTransitionPlayMark.playMode = (enablePlayMark ? SekaiAreaTransitionPlayMark.Mode.StandBy : SekaiAreaTransitionPlayMark.Mode.NoMarkStandBy);
			global::Cysharp.Threading.Tasks.UniTask uniTask = sekaiAreaTransitionPlayMark.StandByCore(null, enablePlayMark);
			sekaiEffect.Play();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_TRANSITION_SEKAI");
		}

		private void OnPlayMarkFinished()
		{
			playMarkTransition = null;
		}

		public void FadeOutSimple(float duration, global::System.Action onFinished)
		{
			coverFader.Set(ColorUtility.WHITE_ALPHA_0);
			coverFader.Play(ColorUtility.WHITE_ALPHA_1, 0.5f, duration, () =>
			{
				global::CP.SystemUtility.DelayCall(ScreenManager.Instance, onFinished, 0.25f);
			});
			sekaiEffect.Play();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_TRANSITION_SEKAI");
		}

		public void FadeInSimple(float duration, global::System.Action onFinished)
		{
			coverFader.Play(ColorUtility.WHITE_ALPHA_0, 0f, duration, onFinished);
		}

		public void FadeIn(float duration, global::System.Action onFinished)
		{
			coverFader.Play(ColorUtility.WHITE_ALPHA_0, 0f, duration, () =>
			{
				global::CP.SystemUtility.DelayCall(ScreenManager.Instance, onFinished, 0.5f);
			});
		}
	}
}
