using System;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScreenAlphaInOut : ScreenInOutAnimBase
	{
		private global::UnityEngine.CanvasGroup canvasGruop;

		private float targetValue;

		private global::DG.Tweening.Tweener alphaTweener;

		private bool includeChild;

		private global::UnityEngine.CanvasGroup[] childCanvasGruops;

		public bool IncludeChild
		{
			get
			{
				return includeChild;
			}
			set
			{
				includeChild = value;
				if (value)
				{
					childCanvasGruops = attachObject.GetComponentsInChildren<global::UnityEngine.CanvasGroup>(includeInactive: true);
				}
			}
		}

		public override void Setup(global::UnityEngine.GameObject obj)
		{
			attachObject = obj;
			canvasGruop = attachObject.GetComponent<global::UnityEngine.CanvasGroup>();
			if (canvasGruop == null)
			{
				canvasGruop = attachObject.AddComponent<global::UnityEngine.CanvasGroup>();
			}
		}

		public override void SetValue(float start, float target)
		{
			canvasGruop.alpha = start;
			targetValue = target;
		}

		public override void Play(global::System.Action callback)
		{
			base.callback = callback;
			alphaTweener = global::DG.Tweening.DOTween.To(() => canvasGruop.alpha, (float alpha) =>
			{
				if (includeChild)
				{
					global::UnityEngine.CanvasGroup[] array = childCanvasGruops;
					if (array.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							array[(nint)num].alpha = alpha;
							if (num2 + 1 >= array.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				else
				{
					canvasGruop.alpha = alpha;
				}
			}, targetValue, 0.2f);
			global::DG.Tweening.Tweener tweener = alphaTweener.SetEase(global::DG.Tweening.Ease.Linear);
			alphaTweener.OnComplete(OnFinished);
		}

		public override void Destory()
		{
			global::DG.Tweening.Tweener tweener = alphaTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
				alphaTweener = null;
			}
		}
	}
}
