using System;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScreenScaleInOut : ScreenInOutAnimBase
	{
		private global::DG.Tweening.Tweener tweener;

		private global::UnityEngine.Vector3 from;

		private global::UnityEngine.Vector3 to;

		public ScreenScaleInOut()
		{
			tweener = null;
		}

		public override void Setup(global::UnityEngine.GameObject obj)
		{
			attachObject = obj;
			global::UnityEngine.CanvasGroup component = attachObject.GetComponent<global::UnityEngine.CanvasGroup>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			Destory();
		}

		public override void SetVector(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			from.x = start.x;
			from.y = start.y;
			global::UnityEngine.GameObject gameObject = attachObject;
			from.z = start.z;
			to = target;
			gameObject.transform.localScale = from;
		}

		public override void Play(global::System.Action callback)
		{
			base.callback = callback;
			this.tweener = attachObject.transform.DOScale(to, 0.2f);
			global::DG.Tweening.Tweener tweener = this.tweener.SetEase(global::DG.Tweening.Ease.InOutQuad);
			this.tweener.OnComplete(OnFinished);
		}

		public override void Destory()
		{
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
				this.tweener = null;
			}
		}
	}
}
