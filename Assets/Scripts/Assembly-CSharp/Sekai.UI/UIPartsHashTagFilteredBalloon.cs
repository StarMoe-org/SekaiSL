using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public sealed class UIPartsHashTagFilteredBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsHashTag _hashTag;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _multipleTagsText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.HeaderAttribute("フェードインするまでの時間(秒数)")]
		[global::UnityEngine.SerializeField]
		private float _timeToFadeIn = 0.5f;

		[global::UnityEngine.HeaderAttribute("フェードアウトを開始するまでの時間(秒数)")]
		[global::UnityEngine.SerializeField]
		private float _timeToStartFadeOut = 3f;

		[global::UnityEngine.HeaderAttribute("フェードアウトするまでの時間(秒数)")]
		[global::UnityEngine.SerializeField]
		private float _timeToFadeOut = 0.5f;

		public void Setup(int[] tagIds)
		{
			
			
			_multipleTagsText.SetActive(tagIds.Length > 1);
			if (tagIds.Length >= 2)
			{
				CustomTextMesh multipleTagsText = _multipleTagsText;
				string text = global::Sekai.WordingManager.Get("WORD_OTHER_COUNT");
				object[] array2 = new object[1];
				object obj = tagIds.Length + -1;
				if (obj != null)
				{
					array2[0] = obj;
					multipleTagsText.text = global::CP.TextUtility.FormatText(text, array2);
				}
				else
				{
					array2[0] = obj;
					multipleTagsText.text = global::CP.TextUtility.FormatText(text, array2);
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync()
		{
			Show();
			global::System.Threading.CancellationToken ct = this.GetCancellationTokenOnDestroy();
			await _canvasGroup.DOFade(1f, _timeToFadeIn).SetEase(global::DG.Tweening.Ease.Linear).ToAwaiter()
				.ToUniTask(ct)
				.SuppressCancellationThrow();
			float timeToStartFadeOut = _timeToStartFadeOut;
			global::System.Threading.CancellationToken cancellationToken = ct;
			int millisecondsDelay;
			if (timeToStartFadeOut * 1000f == float.PositiveInfinity)
			{
				millisecondsDelay = int.MinValue;
			}
			else
			{
				float num = timeToStartFadeOut * 1000f;
				millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
			await _canvasGroup.DOFade(0f, _timeToFadeOut).SetEase(global::DG.Tweening.Ease.Linear).ToAwaiter()
				.ToUniTask(ct)
				.SuppressCancellationThrow();
			Hide();
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.blocksRaycasts = true;
			_canvasGroup.interactable = true;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.blocksRaycasts = false;
			_canvasGroup.interactable = false;
		}
	}
}
