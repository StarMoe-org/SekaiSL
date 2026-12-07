using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScreenSlideInOut : ScreenInOutAnimBase
	{
		private global::DG.Tweening.Tweener tweener;

		private global::UnityEngine.Vector3 from;

		private global::UnityEngine.Vector3 to;

		private global::UnityEngine.RectTransform rt;

		public ScreenSlideInOut()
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
			rt = attachObject.GetComponent<global::UnityEngine.RectTransform>();
			Destory();
		}

		public override void SetVector(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			from.x = start.x;
			from.y = start.y;
			global::UnityEngine.RectTransform rectTransform = rt;
			from.z = start.z;
			to = target;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = start.x,
				y = start.y
			};
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Play(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.Transform transform = attachObject.transform;
			global::UnityEngine.RectTransform target = ((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			float x = to.x;
			float y = to.y;
			tweener = target.DOAnchorPos(new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			}, 0.2f);
			await tweener.SetEase(global::DG.Tweening.Ease.OutQuart).ToAwaiter(ct);
		}

		public override void Play(global::System.Action callback)
		{
			base.callback = callback;
			global::UnityEngine.Transform transform = attachObject.transform;
			global::UnityEngine.RectTransform target = ((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			float x = to.x;
			float y = to.y;
			this.tweener = target.DOAnchorPos(new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			}, 0.2f);
			global::DG.Tweening.Tweener tweener = this.tweener.SetEase(global::DG.Tweening.Ease.OutQuart);
			this.tweener.OnComplete(OnFinished);
		}

		public void Complete()
		{
			tweener?.Complete();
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
