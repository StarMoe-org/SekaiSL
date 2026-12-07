using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class TutorialSlideDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.PageChanger pageChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject pageCarousel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftAreaButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightAreaButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton allAreaCloseButton;

		private global::System.Collections.Generic.List<global::Sekai.TutorialSlideCell.SlideData> slideDataList = new global::System.Collections.Generic.List<global::Sekai.TutorialSlideCell.SlideData>();

		private global::System.Action callback;

		private string assetBundleName;

		public void Setup(string assetBundleName, global::System.Action callback)
		{
			this.callback = callback;
			this.assetBundleName = assetBundleName;
			onClickCancel = OnClickCancel;
			onClickOK = OnClickOK;
			leftAreaButton.RemoveAllAndAddListener(() =>
			{
				pageChanger.Prev();
			});
			rightAreaButton.RemoveAllAndAddListener(() =>
			{
				pageChanger.Next();
			});
			allAreaCloseButton.RemoveAllAndAddListener(OnClickClose);
			negativeButtonLabelMesh.SetWordingKey("WORD_BACK");
			positiveButtonLabelMesh.SetWordingKey("WORD_NEXT");
			StartCoroutine(Load());
		}

		private global::System.Collections.IEnumerator Load()
		{
			if (assetBundleName.Contains("tutorial/slide/"))
			{
				string assetName = assetBundleName.Replace("tutorial/slide/", "tutorial_slide/");
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Exists(assetName))
				{
					assetBundleName = assetName;
				}
			}
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			global::UnityEngine.AssetBundle aB = loader.AB;
			if (aB is not null)
			{
				global::UnityEngine.AssetBundleRequest assetBundleRequest = aB.LoadAllAssetsAsync();
				if (assetBundleRequest != null)
				{
					yield return assetBundleRequest;
					loader.AB.LoadAllAssets();
					TutorialSlideBuildData tutorialSlideBuildData = loader.LoadResource<TutorialSlideBuildData>("TutorialSlideBuildData.asset");
					if (tutorialSlideBuildData != null)
					{
						global::System.Collections.Generic.List<global::UnityEngine.Texture2D> imageList = tutorialSlideBuildData.ImageList;
						if (imageList != null && imageList.Count >= 1)
						{
							foreach (global::UnityEngine.Texture2D item in imageList)
							{
								slideDataList.Add(new TutorialSlideCell.SlideData(item));
							}
						}
					}
					pageChanger.OnCreateCell = OnCreateCell;
					global::System.Collections.Generic.List<global::Sekai.TutorialSlideCell.SlideData> list = slideDataList;
					pageChanger.Setup(list.Count);
					pageChanger.SetPage(0);
					EnableButtonsByPageCount();
					base.Open();
					yield break;
				}
			}
			callback?.Invoke();
		}

		private void OnCreateCell(global::Sekai.UI.PageChangerCell cell, int index)
		{
			(cell as TutorialSlideCell).Setup(slideDataList[index]);
			int count = slideDataList.Count;
			global::Sekai.UI.CustomButton customButton2;
			bool active2;
			if (count > 1)
			{
				global::Sekai.UI.CustomButton customButton;
				bool active;
				if (index != 0)
				{
					leftButton.SetActive(isActive: true);
					leftAreaButton.SetActive(isActive: true);
					customButton = rightAreaButton;
					active = ((count + -1 != index) ? true : false);
				}
				else
				{
					leftButton.SetActive(isActive: false);
					leftAreaButton.SetActive(isActive: false);
					customButton = rightAreaButton;
					active = true;
				}
				customButton.SetActive(active);
				customButton2 = allAreaCloseButton;
				active2 = false;
			}
			else
			{
				leftButton.SetActive(isActive: false);
				leftAreaButton.SetActive(isActive: false);
				rightAreaButton.SetActive(isActive: false);
				customButton2 = allAreaCloseButton;
				active2 = true;
			}
			customButton2.SetActive(active2);
			if (slideDataList == null)
			{
				throw new global::System.NullReferenceException();
			}
			positiveButtonLabelMesh.SetWordingKey((slideDataList.Count + -1 <= index) ? "WORD_CLOSE" : "WORD_NEXT");
			positiveButtonLabelMesh.UpdateWordingText();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		protected override void OnClickCancel()
		{
			pageChanger.Prev();
		}

		protected override void OnClickOK()
		{
			global::Sekai.UI.PageChanger pageChanger = this.pageChanger;
			int count = slideDataList.Count;
			if (pageChanger.PageIndex < count + -1)
			{
				pageChanger.Next();
			}
			else
			{
				OnClickClose();
			}
		}

		private void OnClickClose()
		{
			callback?.Invoke();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleName, unloadLoadedAssets: true);
			Close();
		}

		private void EnableButtonsByPageCount()
		{
			if (slideDataList.Count <= 1)
			{
				negativeButton.gameObject.SetActive(value: false);
				pageCarousel.SetActive(value: false);
				positiveButton.GetComponent<global::UnityEngine.RectTransform>().anchoredPosition = global::UnityEngine.Vector2.zero;
			}
		}

		protected override void OnHardwareBackKeyProcess()
		{
			global::Sekai.UI.PageChanger pageChanger = this.pageChanger;
			int count = slideDataList.Count;
			if (pageChanger.PageIndex == count + -1)
			{
				OnClickClose();
			}
			else
			{
				pageChanger.Next();
			}
		}

		protected override void OnCloseExternal()
		{
		}
	}
}
