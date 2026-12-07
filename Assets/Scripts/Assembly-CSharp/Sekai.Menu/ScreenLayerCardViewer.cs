using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Menu
{
	public class ScreenLayerCardViewer : global::Sekai.ScreenLayer
	{
		public class ViewData
		{
			public string assetBundleName;

			public string fileName;

			public string displayText;
		}

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureListener gestureListener;

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureHandler gestureHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage cardImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText displayText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup displayTextCanvasGroup;

		private global::UnityEngine.Vector2 doubleTouchCenter;

		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> inputLogs = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>>();

		private DG.Tweening.Tween mainTween;

		private PamphletBuildData buildData;

		private ViewData data;

		private global::UnityEngine.Vector2 imageSize;

		private const int CanPageMoveCount = 1;

		private float minScale = 0.85f;

		private bool showsUI { get; set; }

		public global::System.Action OnBackKey { get; set; }

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			ScreenBootDone();
			object bootArgObject = global::Sekai.ScreenManager.Instance.BootArgObject;
			if (bootArgObject != null)
			{
				if (!(bootArgObject is ViewData))
				{
					throw new global::System.InvalidCastException();
				}
				data = bootArgObject as ViewData;
			}
			else
			{
				data = null;
			}
			ViewData viewData = bootArgObject as ViewData;
		}

		protected override void OnInitComponent()
		{
			ViewData viewData = data;
			showsUI = true;
			StartCoroutine(Initialize(viewData.assetBundleName, viewData.fileName, viewData.displayText));
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
			if (!global::CP.GameObjectUtility.IsNull(gestureListener) && !global::CP.GameObjectUtility.IsNull(gestureHandler))
			{
				gestureListener.RemoveGestureHandler(gestureHandler);
			}
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private global::System.Collections.IEnumerator Initialize(string assetBundleName, string fileName, string displayText)
		{
			this.displayText.text = displayText;
			cardImage.texture = null;
			cardImage.rectTransform.localScale = global::UnityEngine.Vector3.one;
			cardImage.rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
			global::Sekai.AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			global::UnityEngine.AssetBundle aB = loader.AB;
			if (aB is null)
			{
				yield break;
			}
			global::UnityEngine.AssetBundleRequest assetBundleRequest = aB.LoadAllAssetsAsync();
			if (assetBundleRequest != null)
			{
				yield return assetBundleRequest;
				UnityEngine.Object obj = loader.AB.LoadAsset(fileName);
				global::UnityEngine.Texture2D texture2D = ((obj is not null) ? (obj as global::UnityEngine.Texture2D) : null);
				if (!(texture2D == null))
				{
					cardImage.texture = texture2D;
					cardImage.SetNativeSize();
					int width = texture2D.width;
					int height = texture2D.height;
					global::Sekai.EventSystemGestureHandler eventSystemGestureHandler = gestureHandler;
					imageSize = new global::UnityEngine.Vector2
					{
						x = width,
						y = height
					};
					eventSystemGestureHandler.OnClickEvent.RemoveAllListeners();
					gestureHandler.OnClickEvent.AddListener(OnPointerClick);
					gestureHandler.OnDragEvent.RemoveAllListeners();
					gestureHandler.OnDragEvent.AddListener(OnDrag);
					gestureHandler.OnEndDragEvent.RemoveAllListeners();
					gestureHandler.OnEndDragEvent.AddListener(OnEndDrag);
					gestureHandler.OnBeginDragEvent.RemoveAllListeners();
					gestureHandler.OnBeginDragEvent.AddListener(OnBeginDrag);
					gestureHandler.OnPointerDownEvent.RemoveAllListeners();
					gestureHandler.OnPointerDownEvent.AddListener(OnPointerDown);
					gestureHandler.OnPointerUpEvent.RemoveAllListeners();
					gestureHandler.OnPointerUpEvent.AddListener(OnPointerUp);
					gestureListener.AddGestureHandler(gestureHandler);
					gestureListener.OnPinchScale.RemoveAllListeners();
					gestureListener.OnPinchScale.AddListener(OnPinchScale);
					minScale = CalcMinScale();
					UIFadeIn();
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnPointerClick()
		{
			if (showsUI)
			{
				UIFadeOut();
			}
			else
			{
				UIFadeIn();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::UnityEngine.Input.touchCount == 2)
			{
				global::UnityEngine.Vector2 position = global::UnityEngine.Input.touches[0].position;
				global::UnityEngine.Touch[] touches = global::UnityEngine.Input.touches;
				int num = touches.Length;
				global::UnityEngine.Vector2 position2 = touches[1].position;
				doubleTouchCenter = new global::UnityEngine.Vector2
				{
					x = position.x + (position2.x - position.x) * 0.5f,
					y = position.y + (position2.y - position.y) * 0.5f
				};
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::UnityEngine.Input.touchCount <= 1)
			{
				doubleTouchCenter = global::UnityEngine.Vector2.zero;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			OnInputAction(eventData, isInputEnd: false);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			OnInputAction(eventData, isInputEnd: false);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CalcMoveValue(eventData, isInputEnd: true);
		}

		private void OnInputAction(global::UnityEngine.EventSystems.PointerEventData eventData, bool isInputEnd)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount())
			{
				OnMove(CalcMoveValue(eventData, isInputEnd));
			}
		}

		private global::UnityEngine.Vector2 CalcMoveValue(global::UnityEngine.EventSystems.PointerEventData eventData, bool isInputEnd)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> list = inputLogs;
			int num = 0;
			float y2;
			float x2;
			while (true)
			{
				if (num < list.Count)
				{
					global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2> item = list[num];
					if (item.Key != eventData)
					{
						list = inputLogs;
						num++;
						continue;
					}
					global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> list2 = inputLogs;
					float x = eventData.position.x;
					float y = eventData.position.y;
					bool flag = list2.Remove(item);
					if (isInputEnd)
					{
						float num2 = item.Value.x - x;
						y2 = item.Value.y - y;
						x2 = num2;
						break;
					}
					global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>> list3 = inputLogs;
					global::UnityEngine.Vector2 position = eventData.position;
					global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2> keyValuePair = default;
					list3.Add(new global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>(eventData, position));
					float num3 = item.Value.x - x;
					y2 = item.Value.y - y;
					x2 = num3;
					break;
				}
				if (!isInputEnd)
				{
					global::UnityEngine.Vector2 position2 = eventData.position;
					global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2> keyValuePair2 = default;
					list.Add(new global::System.Collections.Generic.KeyValuePair<global::UnityEngine.EventSystems.PointerEventData, global::UnityEngine.Vector2>(eventData, position2));
				}
				x2 = global::UnityEngine.Vector2.zero.x;
				y2 = global::UnityEngine.Vector2.zero.y;
				break;
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
		}

		private void OnMove(global::UnityEngine.Vector2 move)
		{
			float x = global::UnityEngine.Vector2.zero.x;
			if (move.x == x)
			{
				float y = global::UnityEngine.Vector2.zero.y;
				if (move.y == y)
				{
					return;
				}
			}
			if (!(cardImage.rectTransform.localScale.x < 1.05f) || inputLogs.Count != 1)
			{
				global::UnityEngine.RectTransform rectTransform = cardImage.rectTransform;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x - move.x,
					y = anchoredPosition.y - move.y
				};
			}
			ClampCardPosition();
		}

		private void ClampCardPosition()
		{
			global::UnityEngine.Canvas rootCanvas = cardImage.canvas.rootCanvas;
			global::UnityEngine.Vector3 localScale = cardImage.rectTransform.localScale;
			global::UnityEngine.Rect rect = cardImage.rectTransform.rect;
			global::UnityEngine.Rect pixelRect = rootCanvas.pixelRect;
			float scaleFactor = rootCanvas.scaleFactor;
			global::UnityEngine.Rect pixelRect2 = rootCanvas.pixelRect;
			float scaleFactor2 = rootCanvas.scaleFactor;
			global::UnityEngine.RectTransform rectTransform = cardImage.rectTransform;
			if ((localScale.x + -1f) * rect.width * 0.5f + (rect.width - pixelRect.width / scaleFactor) * 0.5f < 0f)
			{
				global::UnityEngine.Vector2 anchoredPosition = cardImage.rectTransform.anchoredPosition;
				float y = anchoredPosition.y;
				float x = 0f;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
			else if (global::System.Math.Abs(rectTransform.anchoredPosition.x) > (localScale.x + -1f) * rect.width * 0.5f + (rect.width - pixelRect.width / scaleFactor) * 0.5f)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = cardImage.rectTransform.anchoredPosition;
				rectTransform = cardImage.rectTransform;
				global::UnityEngine.Vector2 anchoredPosition3 = cardImage.rectTransform.anchoredPosition;
				if (anchoredPosition2.x > 0f)
				{
					float num = (localScale.x + -1f) * rect.width * 0.5f + (rect.width - pixelRect.width / scaleFactor) * 0.5f;
					float y = anchoredPosition3.y;
					float x = num;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
				else
				{
					float num2 = -((localScale.x + -1f) * rect.width * 0.5f + (rect.width - pixelRect.width / scaleFactor) * 0.5f);
					float y = anchoredPosition3.y;
					float x = num2;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
			}
			global::UnityEngine.RectTransform rectTransform2 = cardImage.rectTransform;
			float y2;
			float x3;
			if ((localScale.y + -1f) * rect.height * 0.5f + (rect.height - pixelRect2.height / scaleFactor2) * 0.5f < 0f)
			{
				float x2 = cardImage.rectTransform.anchoredPosition.x;
				y2 = 0f;
				x3 = x2;
			}
			else
			{
				if (!(global::System.Math.Abs(rectTransform2.anchoredPosition.y) > (localScale.y + -1f) * rect.height * 0.5f + (rect.height - pixelRect2.height / scaleFactor2) * 0.5f))
				{
					return;
				}
				global::UnityEngine.Vector2 anchoredPosition4 = cardImage.rectTransform.anchoredPosition;
				rectTransform2 = cardImage.rectTransform;
				global::UnityEngine.Vector2 anchoredPosition5 = cardImage.rectTransform.anchoredPosition;
				if (anchoredPosition4.y > 0f)
				{
					float x4 = anchoredPosition5.x;
					y2 = (localScale.y + -1f) * rect.height * 0.5f + (rect.height - pixelRect2.height / scaleFactor2) * 0.5f;
					x3 = x4;
				}
				else
				{
					float x5 = anchoredPosition5.x;
					y2 = -((localScale.y + -1f) * rect.height * 0.5f + (rect.height - pixelRect2.height / scaleFactor2) * 0.5f);
					x3 = x5;
				}
			}
			rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x3,
				y = y2
			};
		}

		private void OnPinchScale(global::Sekai.PointerGestureData data)
		{
			if (data.NormalizeDeltaScale == 0f)
			{
				return;
			}
			global::UnityEngine.Vector2 anchoredPosition = cardImage.rectTransform.anchoredPosition;
			global::UnityEngine.Vector3 localScale = cardImage.rectTransform.localScale;
			global::UnityEngine.RectTransform rectTransform = cardImage.rectTransform;
			global::UnityEngine.Vector3 localScale2 = rectTransform.localScale;
			float deltaScale = data.DeltaScale;
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = localScale2.x + deltaScale * 0.001f,
				y = localScale2.y + deltaScale * 0.001f,
				z = localScale2.z + 0f
			};
			global::Sekai.UI.CustomRawImage customRawImage = cardImage;
			float num = minScale;
			global::UnityEngine.Vector3 localScale3 = customRawImage.rectTransform.localScale;
			global::UnityEngine.RectTransform rectTransform2 = cardImage.rectTransform;
			if (num > localScale3.x)
			{
				float num2 = minScale;
				float y = num2;
				rectTransform2.localScale = new global::UnityEngine.Vector3
				{
					x = num2,
					y = y,
					z = 1f
				};
			}
			else
			{
				global::UnityEngine.Vector3 localScale4 = rectTransform2.localScale;
				float cardViewPinchOutMaxScale = global::Sekai.ClientConfig.Archive.CardViewPinchOutMaxScale;
				if (localScale4.x > cardViewPinchOutMaxScale)
				{
					rectTransform2 = cardImage.rectTransform;
					float num2 = global::Sekai.ClientConfig.Archive.CardViewPinchOutMaxScale;
					float y = global::Sekai.ClientConfig.Archive.CardViewPinchOutMaxScale;
					rectTransform2.localScale = new global::UnityEngine.Vector3
					{
						x = num2,
						y = y,
						z = 1f
					};
				}
			}
			OnMoveCasePinchInOut(anchoredPosition, new global::UnityEngine.Vector2
			{
				x = localScale.x,
				y = localScale.y
			}, null);
			ClampCardPosition();
		}

		private float CalcMinScale()
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::Sekai.UI.CustomRawImage customRawImage = cardImage;
			float x = instance.ContentSize.x;
			float y = instance.ContentSize.y;
			global::UnityEngine.Vector2 sizeDelta = customRawImage.rectTransform.sizeDelta;
			global::UnityEngine.Vector2 sizeDelta2 = cardImage.rectTransform.sizeDelta;
			return (!(x / sizeDelta.x < y / sizeDelta2.y)) ? (y / sizeDelta2.y) : (x / sizeDelta.x);
		}

		private void OnMoveCasePinchInOut(global::UnityEngine.Vector2 prevPos, global::UnityEngine.Vector2 prevScale, global::Sekai.PointerGestureData gestureData)
		{
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: cardImage.GetComponentInParent<global::UnityEngine.Canvas>().worldCamera, rect: cardImage.GetComponent<global::UnityEngine.RectTransform>(), screenPoint: doubleTouchCenter, localPoint: out var localPoint);
			global::UnityEngine.Vector3 localScale = cardImage.rectTransform.localScale;
			cardImage.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = prevPos.x - (localScale.x - prevScale.x) * localPoint.x,
				y = prevPos.y - (localScale.y - prevScale.y) * localPoint.y
			};
		}

		private void UIFadeOut()
		{
			DG.Tweening.Tween tween = mainTween;
			showsUI = false;
			tween?.Kill();
			global::Sekai.HeaderUtility.HideBackUIScreen();
			HideUI(isAnim: false);
		}

		private void UIFadeIn()
		{
			showsUI = true;
			global::Sekai.HeaderUtility.ShowBackUIScreen();
			mainTween?.Kill();
			mainTween = global::DG.Tweening.DOVirtual.DelayedCall(2f, UIFadeOut);
			ShowUI(isAnim: false);
		}

		public void TweenKill()
		{
			mainTween?.Kill();
			global::Sekai.HeaderUtility.ShowBackUIScreen();
		}

		private void ShowUI(bool isAnim = true)
		{
			displayTextCanvasGroup.gameObject.SetActive(value: true);
			AlphaCanvasGroup(displayTextCanvasGroup, 1f, () =>
			{
				displayTextCanvasGroup.interactable = true;
			});
		}

		private void HideUI(bool isAnim = true)
		{
			AlphaCanvasGroup(displayTextCanvasGroup, 0f, () =>
			{
				displayTextCanvasGroup.gameObject.SetActive(value: false);
			});
		}

		private void KillAlphaCanvasGroupAnimation(global::UnityEngine.CanvasGroup canvasGroup, bool callCompleteCallback)
		{
			global::DG.Tweening.DOTween.Kill(name + canvasGroup.name, callCompleteCallback);
		}

		private void AlphaCanvasGroup(global::UnityEngine.CanvasGroup canvasGroup, float endValue, global::DG.Tweening.TweenCallback onComplete = null)
		{
			string id = name + canvasGroup.name;
			KillAlphaCanvasGroupAnimation(canvasGroup, callCompleteCallback: false);
			float alpha = canvasGroup.alpha;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => alpha, (float a) =>
			{
				global::UnityEngine.CanvasGroup canvasGroup2 = canvasGroup;
				alpha = a;
				canvasGroup2.alpha = a;
			}, endValue, 0.2f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)id);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			((global::DG.Tweening.Tweener)t).OnComplete(onComplete);
		}

		private void Update()
		{
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Escape))
			{
				OnBackKey?.Invoke();
			}
		}
	}
}
