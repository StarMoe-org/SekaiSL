using System;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SekaiAreaTransitionPlayMark : global::UnityEngine.MonoBehaviour
	{
		public enum Mode
		{
			None,
			StandBy,
			NoMarkStandBy,
			Play,
			NoMarkPlay
		}

		[global::UnityEngine.SerializeField]
		private UIPartsSpectrumAnalyzer spectrum;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage playMark;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform playContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		internal Mode playMode;

		private global::System.Action onFinished;

		public global::System.Action OnAllFinished { get; set; }

		public void Setup()
		{
			UIPartsSpectrumAnalyzer uIPartsSpectrumAnalyzer = spectrum;
			playMode = Mode.None;
			uIPartsSpectrumAnalyzer.gameObject.SetActive(value: false);
			playMark.gameObject.SetActive(value: false);
			canvasGroup.alpha = 1f;
		}

		public void Play(Mode mode, global::System.Action onFinished)
		{
			playMode = mode;
			if ((uint)(mode + -1) <= 3u)
			{
				switch (mode + -1)
				{
				case Mode.Play:
					PlayCore(onFinished, enablePlayMark: false);
					break;
				case Mode.NoMarkStandBy:
					PlayCore(onFinished, enablePlayMark: true);
					break;
				case Mode.StandBy:
					StandByCore(onFinished, enablePlayMark: false);
					break;
				default:
					StandByCore(onFinished, enablePlayMark: true);
					break;
				}
			}
		}

		internal async global::Cysharp.Threading.Tasks.UniTask StandByCore(global::System.Action onFinished, bool enablePlayMark)
		{
			this.onFinished = onFinished;
			spectrum.gameObject.SetActive(value: false);
			playMark.gameObject.SetActive(enablePlayMark);
			playContent.localScale = global::UnityEngine.Vector3.zero;
			TweenScale component = playContent.GetComponent<TweenScale>();
			component.Play(TweenBase.PlayDirection.Forward);
			component.SetCallback(OnFinishedPlayMarkStandBy);
		}

		private void OnFinishedPlayMarkStandBy(TweenBase ts)
		{
			onFinished?.Invoke();
			
			
			
			
			
			
			
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCore(global::System.Action onFinished, bool enablePlayMark)
		{
			spectrum.gameObject.SetActive(value: false);
			playMark.gameObject.SetActive(enablePlayMark);
			playContent.DOScale(1.25f, 1f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(250);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(250);
			onFinished?.Invoke();
			canvasGroup.alpha = 0.75f;
			global::DG.Tweening.Core.DOGetter<float> getter = () => canvasGroup.alpha;
			global::DG.Tweening.Core.DOSetter<float> setter = (float x) =>
			{
				canvasGroup.alpha = x;
			};
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			global::DG.Tweening.DOTween.To(getter, setter, 0f, 0.75f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(750);
			OnAllFinished?.Invoke();
		}

		public void Destroy()
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
