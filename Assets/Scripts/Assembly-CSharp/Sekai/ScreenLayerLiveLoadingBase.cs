using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerLiveLoadingBase : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject transitionerPrefab;

		[global::UnityEngine.SerializeField]
		protected SekaiBG background;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.CanvasGroup frontGroup;

		protected LiveTransitioner transitioner;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			background.Initialize();
			background.Show(OnShowUI, OnShowBackground);
			frontGroup.alpha = 0f;
			global::DG.Tweening.DOTween.To(() => frontGroup.alpha, (float x) =>
			{
				frontGroup.alpha = x;
			}, 1f, 0.2f).SetDelay(0.1f);
		}

		protected void OnShowUI()
		{
		}

		protected void OnShowBackground()
		{
		}

		public void StartTransition(global::System.Action onFinished)
		{
			background.Transition();
			transitioner = global::CP.GameObjectUtility.Instantiate<LiveTransitioner>(transitionerPrefab, null);
			transitioner.Play(onFinished);
		}

		protected void StartDummyTransitioner()
		{
			transitioner = global::CP.GameObjectUtility.Instantiate<LiveTransitioner>(transitionerPrefab, null);
			transitioner.PlayDummy();
		}

		public void ReturnScreen(global::System.Action onFinished)
		{
			frontGroup.alpha = 0f;
			background.Hidden(() =>
			{
				ScreenManager.Instance.RemoveScreen(screenData.ScreenType);
				onFinished?.Invoke();
			});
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
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}
	}
}
