using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMasterLevel : global::UnityEngine.MonoBehaviour
	{
		public enum Size
		{
			S,
			L
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage lvImage;

		[global::UnityEngine.SerializeField]
		private TweenPosition effectTweenPosition;

		[global::UnityEngine.SerializeField]
		private TweenScale effectTweenScale;

		[global::UnityEngine.SerializeField]
		private TweenAlpha effectTweenAlpha;

		public bool IsShowZero { get; set; }

		public void SetReferenceTween(UIPartsMasterLevel master)
		{
			SetReferenceTween(master.effectTweenPosition);
			SetReferenceTween(master.effectTweenScale);
			SetReferenceTween(master.effectTweenAlpha);
		}

		private void SetReferenceTween(TweenPosition tween)
		{
			TweenPosition tweenPosition = effectTweenPosition;
			tweenPosition.ReferenceTween = tween;
			tweenPosition.Behaviour = TweenBase.BehaviourType.Reference;
		}

		private void SetReferenceTween(TweenScale tween)
		{
			TweenScale tweenScale = effectTweenScale;
			tweenScale.ReferenceTween = tween;
			tweenScale.Behaviour = TweenBase.BehaviourType.Reference;
		}

		private void SetReferenceTween(TweenAlpha tween)
		{
			TweenAlpha tweenAlpha = effectTweenAlpha;
			tweenAlpha.ReferenceTween = tween;
			tweenAlpha.Behaviour = TweenBase.BehaviourType.Reference;
		}

		public void Setup(Size size, int masterLv)
		{
			global::Sekai.UI.CustomImage customImage = lvImage;
			bool flag = IsShowZero;
			customImage.gameObject.SetActive(((flag ? 1 : 0) ^ 1) <= masterLv);
			if (((flag ? 1 : 0) ^ 1) <= masterLv)
			{
				global::Sekai.UI.CustomImage customImage2 = lvImage;
				object arg;
				string format;
				if (size != Size.S)
				{
					arg = masterLv;
					format = "masterRank_L_{0}";
				}
				else
				{
					arg = masterLv;
					format = "masterRank_S_{0}";
				}
				customImage2.SpriteName = string.Format(format, arg);
				SetupTween();
			}
		}

		public void SetupTween()
		{
			if (lvImage.gameObject.activeSelf)
			{
				global::UnityEngine.Rect rect = (lvImage.transform as global::UnityEngine.RectTransform).rect;
				(effectTweenPosition.transform as global::UnityEngine.RectTransform).sizeDelta = new global::UnityEngine.Vector2
				{
					y = rect.height / 3f
				};
				effectTweenPosition.From = default;
				effectTweenPosition.To = new global::UnityEngine.Vector3
				{
					y = rect.height
				};
				effectTweenAlpha.SetupTarget();
				effectTweenScale.SetupTarget();
				effectTweenPosition.SetupTarget();
				effectTweenAlpha.Play(TweenBase.PlayDirection.Forward);
				effectTweenScale.Play(TweenBase.PlayDirection.Forward);
				effectTweenPosition.Play(TweenBase.PlayDirection.Forward);
			}
		}

		public void OnEnable()
		{
			SetupTween();
		}
	}
}
