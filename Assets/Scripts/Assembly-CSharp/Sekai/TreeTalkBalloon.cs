using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class TreeTalkBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh textMesh;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter backGroundFitter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter textFitter;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _backGroundImage;

		private global::UnityEngine.CanvasGroup _canvasGroup;

		private global::UnityEngine.Transform _targetTrans;

		private global::UnityEngine.Vector2 _mouseOffset;

		private global::UnityEngine.Camera _mapCamera;

		private global::UnityEngine.Camera _uiCamera;

		private global::DG.Tweening.Tweener _tweener;

		private bool _isPlay;

		private global::UnityEngine.RectTransform _backGroundFitterRect;

		private global::DG.Tweening.Tweener _fadeTweener;

		public string TextBody
		{
			get
			{
				return textMesh.Text;
			}
			set
			{
				textMesh.SetText(value);
				textFitter.SetLayoutHorizontal();
				backGroundFitter.SetLayoutHorizontal();
				FadeInText(1f);
			}
		}

		public float TimeScale { get; set; }

		private void Awake()
		{
			transform.localScale = global::UnityEngine.Vector3.zero;
			gameObject.SetActive(value: false);
			_canvasGroup = GetComponent<global::UnityEngine.CanvasGroup>();
			global::UnityEngine.UI.ContentSizeFitter contentSizeFitter = backGroundFitter;
			TimeScale = 1f;
			_backGroundFitterRect = contentSizeFitter.GetComponent<global::UnityEngine.RectTransform>();
		}

		public void SetupHUD(global::UnityEngine.Transform target, global::UnityEngine.Vector2 mouseOffset, global::UnityEngine.Camera mapCamera, global::UnityEngine.Camera uiCamera)
		{
			_targetTrans = target;
			_mouseOffset = mouseOffset;
			_mapCamera = mapCamera;
			_uiCamera = uiCamera;
		}

		private void LateUpdate()
		{
			if (_isPlay)
			{
				ScreenManager instance = ScreenManager.Instance;
				if (_targetTrans == null)
				{
					FadeOut(0f);
					return;
				}
				global::UnityEngine.Vector3 position = _targetTrans.position;
				global::UnityEngine.Camera mapCamera = _mapCamera;
				float rootScale = instance.RootScale;
				float x = _mouseOffset.x;
				float y = _mouseOffset.y;
				global::UnityEngine.Vector3 position2 = mapCamera.WorldToScreenPoint(new global::UnityEngine.Vector3
				{
					x = position.x + rootScale * x,
					y = position.y + rootScale * y,
					z = position.z
				});
				global::UnityEngine.Vector3 position3 = _uiCamera.ScreenToWorldPoint(position2);
				transform.position = position3;
				global::UnityEngine.RectTransform rectTransform = _backGroundImage.rectTransform;
				global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
				global::UnityEngine.Vector2 sizeDelta2 = _backGroundFitterRect.sizeDelta;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x - (sizeDelta.x - sizeDelta2.x) * 0.2f,
					y = sizeDelta.y - (sizeDelta.y - sizeDelta2.y) * 0.2f
				};
			}
		}

		public void FadeOut(float duration)
		{
			if (!(duration <= 0f))
			{
				_tweener?.Kill();
				_tweener = _canvasGroup.DOFade(0f, duration).OnComplete(() =>
				{
					_isPlay = false;
				});
			}
			else
			{
				_canvasGroup.alpha = 0f;
			}
		}

		public void FadeIn(float duration)
		{
			if (!(duration <= 0f))
			{
				_tweener?.Kill();
				_tweener = _canvasGroup.DOFade(1f, duration);
				_isPlay = true;
			}
			else
			{
				_canvasGroup.alpha = 1f;
			}
		}

		private void FadeInText(float duration)
		{
			textMesh.alpha = 0f;
			global::DG.Tweening.Tweener fadeTweener = _fadeTweener;
			if (fadeTweener != null)
			{
				fadeTweener.Kill();
				_fadeTweener = null;
			}
			_fadeTweener = textMesh.DOFade(1f, duration);
		}
	}
}
