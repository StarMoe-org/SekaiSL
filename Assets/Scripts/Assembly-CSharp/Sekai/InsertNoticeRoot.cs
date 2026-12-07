using Beebyte.Obfuscator;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class InsertNoticeRoot : global::UnityEngine.MonoBehaviour
	{
		public enum AnimeState
		{
			None,
			In,
			Move,
			Out
		}

		[global::UnityEngine.SerializeField]
		private TweenPosition inTweenPos;

		[global::UnityEngine.SerializeField]
		private TweenPosition outTweenPos;

		[global::UnityEngine.SerializeField]
		private TweenAlpha alphaTweener;

		[global::UnityEngine.SerializeField]
		private float moveAnimationSec = 0.2f;

		

		

		

		[global::UnityEngine.SerializeField]
		private LiveBonusNoticeCell liveBonusNotice;

		[global::UnityEngine.SerializeField]
		private OtherNoticeCountCell otherNoticeCountCell;

		

		

		

		public OtherNoticeCountCell OtherNoticeCountCell => otherNoticeCountCell;

		public LiveBonusNoticeCell LiveBonusNoticeCell => liveBonusNotice;

		public AnimeState LatestAnimeState { get; private set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh()
		{
			
			
			otherNoticeCountCell.gameObject.SetActive(value: false);
			liveBonusNotice.gameObject.SetActive(value: false);
			
			ResetTween();
		}

		public void ResetTween()
		{
			float x = inTweenPos.From.x;
			(transform as global::UnityEngine.RectTransform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x
			};
			TweenAlpha tweenAlpha = alphaTweener;
			tweenAlpha.TweenTarget.Alpha = tweenAlpha.From;
		}

		public async global::Cysharp.Threading.Tasks.UniTask MoveAnime(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to)
		{
			LatestAnimeState = AnimeState.Move;
			transform.position = from;
			transform.DOMove(to, moveAnimationSec);
			float num = moveAnimationSec;
			int millisecondsDelay;
			if (num * 1000f == float.PositiveInfinity)
			{
				millisecondsDelay = int.MinValue;
			}
			else
			{
				float num2 = num * 1000f;
				millisecondsDelay = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayInAnime()
		{
			LatestAnimeState = AnimeState.In;
			RefreshHorizontalTweener(ref inTweenPos);
			TweenAlpha tweenAlpha = alphaTweener;
			tweenAlpha.TweenTarget.Alpha = tweenAlpha.From;
			inTweenPos.Play(TweenBase.PlayDirection.Forward);
			alphaTweener.Play(TweenBase.PlayDirection.Forward);
			TweenPosition tweenPosition = inTweenPos;
			float duration = tweenPosition.Duration;
			float delay = tweenPosition.Delay;
			int millisecondsDelay;
			if ((delay + duration) * 1000f == float.PositiveInfinity)
			{
				millisecondsDelay = int.MinValue;
			}
			else
			{
				float num = (delay + duration) * 1000f;
				millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayOutAnime()
		{
			LatestAnimeState = AnimeState.Out;
			RefreshHorizontalTweener(ref outTweenPos);
			TweenAlpha tweenAlpha = alphaTweener;
			tweenAlpha.TweenTarget.Alpha = tweenAlpha.To;
			outTweenPos.Play(TweenBase.PlayDirection.Forward);
			alphaTweener.Play(TweenBase.PlayDirection.Back);
			TweenPosition tweenPosition = outTweenPos;
			float duration = tweenPosition.Duration;
			float delay = tweenPosition.Delay;
			int millisecondsDelay;
			if ((delay + duration) * 1000f == float.PositiveInfinity)
			{
				millisecondsDelay = int.MinValue;
			}
			else
			{
				float num = (delay + duration) * 1000f;
				millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay);
		}

		private void RefreshHorizontalTweener(ref TweenPosition tweener)
		{
			TweenPosition tweenPosition = tweener;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			tweenPosition.From = new global::UnityEngine.Vector3
			{
				x = anchoredPosition.x,
				y = anchoredPosition.y
			};
			global::UnityEngine.Vector2 anchoredPosition2 = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			TweenPosition tweenPosition2 = tweener;
			global::UnityEngine.Vector3 to = tweenPosition2.To;
			to.y = anchoredPosition2.y;
			tweenPosition2.To = to;
			global::UnityEngine.Vector3 to2 = tweenPosition2.To;
			to2.z = 0f;
			tweenPosition2.To = to2;
		}
	}
}
