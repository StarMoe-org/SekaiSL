using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.UI
{
	public class CostumeSelectInfoView : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public ICostumeSelectInfoViewContentData ContentData;

			public global::System.Action OnClose;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform backPanelTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TouchController touchController;

		[global::UnityEngine.SerializeField]
		private float playDuration = 0.3f;

		[global::UnityEngine.SerializeField]
		private CostumeSelectColorContent selectColorContent;

		[global::UnityEngine.SerializeField]
		private CostumeSelectReleaseConditionsContent releaseConditionsContent;

		[global::UnityEngine.SerializeField]
		private CustomButton closeButton;

		private ViewData data;

		private global::DG.Tweening.Tweener tweener;

		private global::UnityEngine.Vector2 ShowPos => global::UnityEngine.Vector2.zero;

		private global::UnityEngine.Vector2 HidePos
		{
			get
			{
				global::UnityEngine.Rect rect = backPanelTransform.rect;
				return new global::UnityEngine.Vector2
				{
					y = -rect.height
				};
			}
		}

		private void Awake()
		{
			touchController.OnTouch = CheckClose;
			closeButton.onClick.RemoveAllListeners();
			closeButton.onClick.AddListener(Close);
			SetShow(show: false);
		}

		private void OnEnable()
		{
			SetBackPanel();
			(transform as global::UnityEngine.RectTransform).anchoredPosition = HidePos;
		}

		public void Setup(ViewData data)
		{
			this.data = data;
			SetShow(show: true);
			SetContent();
			Play(show: true);
		}

		private void SetContent()
		{
			selectColorContent.gameObject.SetActive(value: false);
			releaseConditionsContent.gameObject.SetActive(value: false);
			ICostumeSelectInfoViewContentData contentData = data.ContentData;
			if (contentData == null)
			{
				return;
			}
			global::UnityEngine.MonoBehaviour monoBehaviour;
			if (contentData is CostumeSelectColorContent.ViewData)
			{
				selectColorContent.Setup(contentData as CostumeSelectColorContent.ViewData);
				monoBehaviour = selectColorContent;
			}
			else
			{
				if (contentData is CostumeSelectReleaseConditionsContent.ViewData)
				{
					releaseConditionsContent.Setup(contentData as CostumeSelectReleaseConditionsContent.ViewData);
				}
				else
				{
					if (!(contentData is CostumeSelectReleaseConditionsContent.ShopViewData))
					{
						return;
					}
					releaseConditionsContent.Setup(contentData as CostumeSelectReleaseConditionsContent.ShopViewData);
				}
				monoBehaviour = releaseConditionsContent;
			}
			monoBehaviour.gameObject.SetActive(value: true);
		}

		private void Play(bool show)
		{
			Cancel();
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.RectTransform target = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			float x;
			float y;
			if (show)
			{
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			else
			{
				global::UnityEngine.Vector2 hidePos = HidePos;
				float x2 = hidePos.x;
				y = hidePos.y;
				x = x2;
			}
			tweener = global::DG.Tweening.ShortcutExtensions46.DOAnchorPos(duration: playDuration, target: target, endValue: new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			});
			tweener.SetEase(global::DG.Tweening.Ease.OutQuart);
		}

		private void SetShow(bool show)
		{
			closeButton.enabled = show;
			selectColorContent.gameObject.SetActive(show);
		}

		private void Cancel()
		{
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
				this.tweener = null;
			}
		}

		public void Close()
		{
			Play(show: false);
			data?.OnClose?.Invoke();
			tweener.OnComplete(() =>
			{
				SetShow(show: false);
			});
		}

		private void SetBackPanel()
		{
			global::UnityEngine.Vector2 vector = global::Sekai.ScreenManager.Instance.WorldToScreenPoint(contentTransform.position);
			global::UnityEngine.Vector2 vector2 = global::Sekai.ScreenManager.Instance.WorldToScreenPoint(backPanelTransform.position);
			global::UnityEngine.Vector2 sizeDelta = contentTransform.sizeDelta;
			global::UnityEngine.RectTransform rectTransform = contentTransform;
			global::UnityEngine.RectTransform rectTransform2 = backPanelTransform;
			global::UnityEngine.Rect rect = rectTransform.rect;
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = vector.y - vector2.y + sizeDelta.y
			};
			global::UnityEngine.RectTransform rectTransform3 = contentTransform;
			global::UnityEngine.RectTransform rectTransform4 = backPanelTransform;
			global::UnityEngine.Vector3 position = rectTransform3.position;
			global::UnityEngine.Vector3 position2 = backPanelTransform.position;
			global::UnityEngine.Vector3 position3 = backPanelTransform.position;
			rectTransform4.position = new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position2.y,
				z = position3.z
			};
		}

		private void CheckClose(global::UnityEngine.Vector2 touchPoint)
		{
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> list = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = new global::UnityEngine.EventSystems.PointerEventData(global::UnityEngine.EventSystems.EventSystem.current);
			pointerEventData.position = touchPoint;
			global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerEventData, list);
			if (!list.Any((global::UnityEngine.EventSystems.RaycastResult x) => backPanelTransform.gameObject.CompareTag(x.gameObject.tag)))
			{
				Close();
			}
		}
	}
}
