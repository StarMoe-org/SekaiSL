using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsBondRankBadge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh number;

		[global::UnityEngine.SerializeField]
		private TweenScale animTween;

		public void Setup(int rank)
		{
			number.SetText(((int)rank).ToString());
		}

		public void Play()
		{
			animTween?.Play(TweenBase.PlayDirection.Forward);
		}

		public void Stop()
		{
			animTween.Stop();
			TweenScale tweenScale = animTween;
			tweenScale.TweenTarget.LocalScale = tweenScale.From;
		}
	}
}
