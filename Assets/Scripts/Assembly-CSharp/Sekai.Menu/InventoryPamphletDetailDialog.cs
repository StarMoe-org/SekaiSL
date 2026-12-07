using System.Collections;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.UI;
using Sekai.UI.Book;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Menu
{
	public class InventoryPamphletDetailDialog : global::Sekai.DialogBase
	{
		[global::UnityEngine.SerializeField]
		private BookPageChanger pageChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton arrowLeftButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton arrowRightButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider customSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh pageText;

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureListener gestureListener;

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureHandler gestureHandler;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup uiCanvasGroup;

		private DG.Tweening.Tween mainTween;

		private PamphletBuildData buildData;

		private bool showsUI { get; set; }

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			Close();
		}

		public global::System.Collections.IEnumerator Initialize(string assetBundleName)
		{
			Initialize();
			global::Sekai.AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			global::UnityEngine.AssetBundle aB = loader.AB;
			if (aB is null)
			{
				yield break;
			}
			global::UnityEngine.AssetBundleRequest assetBundleRequest = aB.LoadAllAssetsAsync();
			if (assetBundleRequest == null)
			{
				yield break;
			}
			yield return assetBundleRequest;
			loader.AB.LoadAllAssets();
			buildData = loader.LoadResource<PamphletBuildData>("PamphletBuildData.asset");
			if (buildData == null)
			{
				yield break;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Texture> imageList = buildData.ImageList;
			if (imageList == null || imageList.Count == 0)
			{
				yield break;
			}
			OnOpen += () =>
			{
				uiCanvasGroup.gameObject.SetActive(value: true);
				showsUI = true;
			};
			customSlider.IsSEPlaying = false;
			pageChanger.OnSetCurrentPage = OnSetCurrentPage;
			pageChanger.OnChangePageCell = (float index) =>
			{
				customSlider.SetValueWithoutNotify(index);
				SetArrows(index);
			};
			pageChanger.OnClick = () =>
			{
				if (showsUI)
				{
					UIFadeOut();
				}
				else
				{
					UIFadeIn();
				}
			};
			pageChanger.Setup(buildData);
			customSlider.onValueChanged.RemoveAllListeners();
			customSlider.onValueChanged.AddListener((float v) =>
			{
				pageChanger.SetPageAnim(v);
				DG.Tweening.Tween tween = mainTween;
				showsUI = true;
				tween?.Kill(complete: true);
				uiCanvasGroup.alpha = 1f;
				uiCanvasGroup.gameObject.SetActive(value: true);
				mainTween = global::DG.Tweening.DOVirtual.DelayedCall(2f, UIFadeOut);
			});
			arrowRightButton.onClick.RemoveAllListeners();
			arrowRightButton.onClick.AddListener(() =>
			{
				DG.Tweening.Tween tween = mainTween;
				showsUI = true;
				tween?.Kill(complete: true);
				uiCanvasGroup.gameObject.SetActive(value: true);
				uiCanvasGroup.alpha = 1f;
				mainTween = global::DG.Tweening.DOVirtual.DelayedCall(2f, UIFadeOut);
				pageChanger.Next();
			});
			arrowLeftButton.onClick.RemoveAllListeners();
			arrowLeftButton.onClick.AddListener(() =>
			{
				DG.Tweening.Tween tween = mainTween;
				showsUI = true;
				tween?.Kill(complete: true);
				uiCanvasGroup.gameObject.SetActive(value: true);
				uiCanvasGroup.alpha = 1f;
				mainTween = global::DG.Tweening.DOVirtual.DelayedCall(2f, UIFadeOut);
				pageChanger.Prev();
			});
			gestureHandler.OnDragEvent.RemoveAllListeners();
			gestureHandler.OnDragEvent.AddListener((global::UnityEngine.EventSystems.PointerEventData data) =>
			{
				if (gestureListener.TouchCount <= 1)
				{
					pageChanger.OnDrag(data);
				}
			});
			gestureHandler.OnEndDragEvent.RemoveAllListeners();
			gestureHandler.OnEndDragEvent.AddListener((global::UnityEngine.EventSystems.PointerEventData data) =>
			{
				if (gestureListener.TouchCount <= 1)
				{
					pageChanger.OnEndDrag(data);
				}
			});
			gestureHandler.OnBeginDragEvent.RemoveAllListeners();
			gestureHandler.OnBeginDragEvent.AddListener((global::UnityEngine.EventSystems.PointerEventData data) =>
			{
				if (gestureListener.TouchCount <= 1)
				{
					pageChanger.OnBeginDrag(data);
				}
			});
			gestureListener.AddGestureHandler(gestureHandler);
			gestureListener.OnPinchScale.RemoveAllListeners();
			gestureListener.OnPinchScale.AddListener(pageChanger.OnPinchScale);
			BookPageChanger bookPageChanger = pageChanger;
			customSlider.maxValue = bookPageChanger.ViewCount;
			customSlider.SetValueWithoutNotify(0f);
			SetArrows(0f);
			UIFadeIn();
		}

		private void UIFadeOut()
		{
			DG.Tweening.Tween tween = mainTween;
			showsUI = false;
			tween?.Kill();
			mainTween = uiCanvasGroup.DOFade(0f, 0.25f).OnComplete(() =>
			{
				uiCanvasGroup.gameObject.SetActive(value: false);
			});
		}

		private void UIFadeIn()
		{
			DG.Tweening.Tween tween = mainTween;
			showsUI = true;
			tween?.Kill();
			uiCanvasGroup.gameObject.SetActive(value: true);
			mainTween = uiCanvasGroup.DOFade(1f, 0.25f).OnComplete(() =>
			{
				mainTween = global::DG.Tweening.DOVirtual.DelayedCall(2f, UIFadeOut);
			});
		}

		private void OnSetCurrentPage(global::Sekai.UI.Book.BookView bookView, float index)
		{
			bookView.SetPageAnim(index);
		}

		private void SetArrows(float index)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = pageText;
			object[] array = new object[2];
			int num;
			if (index == float.PositiveInfinity)
			{
				num = -2147483647;
			}
			else
			{
				num = ((index == index) ? ((!(index < 2.1474836E+09f)) ? int.MaxValue : ((index > -2.1474836E+09f) ? ((int)index) : int.MinValue)) : 0) + 1;
			}
			array[0] = num;
			array[1] = pageChanger.ViewCount + 1;
			customTextMesh.SetWordingText("WORD_PAMPHLET_PAGE_NUM", array);
			global::UnityEngine.GameObject gameObject2;
			bool active;
			if (pageChanger.ViewCount > 1)
			{
				if (!(index <= 0f))
				{
					int viewCount = pageChanger.ViewCount;
					global::UnityEngine.GameObject gameObject = arrowLeftButton.gameObject;
					if (!((float)viewCount <= index))
					{
						gameObject.SetActive(value: true);
						gameObject2 = arrowRightButton.gameObject;
						active = true;
					}
					else
					{
						gameObject.SetActive(!buildData.IsHalf);
						gameObject2 = arrowRightButton.gameObject;
						active = buildData.IsHalf;
					}
				}
				else
				{
					arrowLeftButton.gameObject.SetActive(buildData.IsHalf);
					gameObject2 = arrowRightButton.gameObject;
					active = !buildData.IsHalf;
				}
			}
			else
			{
				arrowLeftButton.gameObject.SetActive(value: false);
				gameObject2 = arrowRightButton.gameObject;
				active = false;
			}
			gameObject2.SetActive(active);
		}
	}
}
