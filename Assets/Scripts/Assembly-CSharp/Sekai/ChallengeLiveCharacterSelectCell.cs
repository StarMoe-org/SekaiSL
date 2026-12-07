using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveCharacterSelectCell : CharacterSelectCellBase
	{
		[global::UnityEngine.SerializeField]
		private ChallengeLiveStageGauge stageGauge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage lockIcon;

		[global::UnityEngine.SerializeField]
		private TweenAlpha lockTween;

		[global::UnityEngine.SerializeField]
		private TweenColor unlockColorTween;

		[global::UnityEngine.SerializeField]
		private TweenAlpha unlockAlphaTween;

		[global::UnityEngine.SerializeField]
		private TweenScale unlockScaleTween;

		private global::System.Collections.IEnumerator effectCoroutine;

		public bool IsLock { get; private set; }

		public override void Setup(MasterGameCharacter master, int index)
		{
			base.index = index;
			SetupCharacterInfo(master);
			stageGauge.Setup(master.id);
			MasterChallengeLiveCharacter masterChallengeLiveCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveCharacter(master.id);
			UserReleaseCondition releaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterChallengeLiveCharacter.releaseConditionId);
			UserReleaseCondition releaseCondition2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterChallengeLiveCharacter.orReleaseConditionId);
			global::UnityEngine.GameObject gameObject = lockObj;
			IsLock = releaseCondition == null && releaseCondition2 == null;
			gameObject.SetActive(releaseCondition == null && releaseCondition2 == null);
			if (IsLock)
			{
				InitializeTween();
			}
		}

		public void SetLockIcon(bool first)
		{
			lockIcon.SpriteName = ((!first) ? "icon_lock_wh" : "icon_lock_tap");
			lockIcon.SetNativeSize();
			if (!first)
			{
				lockIcon.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
			}
			characterImageLoader.RawImage.color = ColorUtility.CHARACTER_SELECT_CELL_DISABLE;
			lockTween.enabled = first;
		}

		public void SetupTween(TweenAlpha refenceTween)
		{
			lockTween.ReferenceTween = refenceTween;
		}

		public void PlayUnlock(global::System.Action onFinished)
		{
			global::System.Collections.IEnumerator enumerator = effectCoroutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
			}
			effectCoroutine = PlayUnlockCore(onFinished);
			StartCoroutine(effectCoroutine);
		}

		private global::System.Collections.IEnumerator PlayUnlockCore(global::System.Action onFinished)
		{
			ScreenManager.Instance.DisableTapScreen(this);
			InitializeTween();
			lockTween.enabled = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHALLENGE_UNLOCK");
			yield return new global::UnityEngine.WaitForSeconds(unlockColorTween.Delay);
			unlockColorTween.Play(TweenBase.PlayDirection.Forward);
			yield return new global::UnityEngine.WaitForSeconds(unlockColorTween.Duration);
			yield return new global::UnityEngine.WaitForSeconds(unlockAlphaTween.Delay);
			characterImageLoader.RawImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			unlockAlphaTween.Play(TweenBase.PlayDirection.Forward);
			unlockScaleTween.Play(TweenBase.PlayDirection.Forward);
			yield return new global::UnityEngine.WaitForSeconds(unlockAlphaTween.Duration);
			global::UnityEngine.GameObject gameObject = lockObj;
			IsLock = false;
			gameObject.SetActive(value: false);
			InitializeTween();
			ScreenManager.Instance.EnableTapScreen(this);
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		private void InitializeTween()
		{
			lockTween.enabled = true;
			TweenAlpha tweenAlpha = lockTween;
			tweenAlpha.TweenTarget.Alpha = tweenAlpha.From;
			TweenColor tweenColor = unlockColorTween;
			tweenColor.TweenTarget.Color = tweenColor.From;
			TweenAlpha tweenAlpha2 = unlockAlphaTween;
			tweenAlpha2.TweenTarget.Alpha = tweenAlpha2.From;
			TweenScale tweenScale = unlockScaleTween;
			tweenScale.TweenTarget.LocalScale = tweenScale.From;
		}
	}
}
