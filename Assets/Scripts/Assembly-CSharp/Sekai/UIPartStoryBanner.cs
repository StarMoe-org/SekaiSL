using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartStoryBanner : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public bool isUnitStory;

			public MasterEventStory EventStory;

			public MasterUnitStoryEpisodeGroup UnitStory;

			private global::System.Collections.Generic.List<int> charaList;

			public bool IsEmpty
			{
				get
				{
					if (UnitStory != null)
					{
						return false;
					}
					return EventStory == null;
				}
			}

			public ViewData(MasterEventStory eventStory)
			{
				EventStory = eventStory;
				isUnitStory = false;
			}

			public ViewData(MasterUnitStoryEpisodeGroup unitStory)
			{
				UnitStory = unitStory;
				isUnitStory = true;
			}

			public string GetStoryType()
			{
				return ((!isUnitStory) ? StoryType.event_story : StoryType.unit_story).ToString();
			}

			public int GetStoryId()
			{
				if (isUnitStory)
				{
					return UnitStory.id;
				}
				return EventStory.id;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader bannerLoader;

		private global::DG.Tweening.Sequence emphasizedSequence;

		private global::DG.Tweening.Sequence normalizeSequence;

		private string cachedBundleName;

		private const string eventStoryFileName = "banner_event_story";

		private const string unitStoryFileName = "banner_unit_story";

		public ViewData Data { get; private set; }

		public void Setup(StoryType storyType, int storyId)
		{
			ViewData viewData;
			if (storyType != StoryType.unit_story)
			{
				if ((uint)storyType >> 1 << 1 != 4)
				{
					return;
				}
				viewData = new ViewData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(storyId));
			}
			else
			{
				viewData = new ViewData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(storyId));
			}
			Setup(viewData);
		}

		public void Setup(ViewData viewData)
		{
			Data = viewData;
			ViewData viewData2 = Data;
			MasterEventStory eventStory = viewData2.EventStory;
			global::Sekai.UI.UITextureLoader uITextureLoader = bannerLoader;
			global::Sekai.UI.UITextureLoader uITextureLoader2;
			string assetBundleName;
			global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess;
			string fileName;
			if (eventStory != null)
			{
				uITextureLoader.RawImage.gameObject.SetActive(value: false);
				bannerLoader.gameObject.SetActive(value: true);
				if (cachedBundleName != Data.EventStory.assetbundleName)
				{
					cachedBundleName = Data.EventStory.assetbundleName;
					uITextureLoader2 = bannerLoader;
					assetBundleName = AssetBundleNames.GetEventStoryScreenImageName(cachedBundleName);
					onSuccess = (AssetManager.BundleElement _) =>
					{
						OnLoadSuccess();
					};
					fileName = "banner_event_story";
					goto IL_028c;
				}
			}
			else
			{
				if (viewData2.UnitStory == null)
				{
					uITextureLoader.gameObject.SetActive(value: false);
					return;
				}
				uITextureLoader.RawImage.gameObject.SetActive(value: false);
				bannerLoader.gameObject.SetActive(value: true);
				if (cachedBundleName != Data.UnitStory.assetbundleName)
				{
					cachedBundleName = Data.UnitStory.assetbundleName;
					uITextureLoader2 = bannerLoader;
					assetBundleName = AssetBundleNames.GetUnitStoryScreenImageName(cachedBundleName);
					onSuccess = (AssetManager.BundleElement _) =>
					{
						OnLoadSuccess();
					};
					fileName = "banner_unit_story";
					goto IL_028c;
				}
			}
			OnLoadSuccess();
			return;
			IL_028c:
			uITextureLoader2.Load(assetBundleName, fileName, onSuccess);
		}

		private void OnLoadSuccess()
		{
			if (!global::CP.GameObjectUtility.IsNull(bannerLoader))
			{
				bannerLoader.RawImage.gameObject.SetActive(value: true);
				bannerLoader.gameObject.SetActive(value: true);
			}
		}

		public void SetOnClickAction(global::System.Action<global::Sekai.UIPartStoryBanner> action)
		{
			button.RemoveAllAndAddListener(() =>
			{
				action(this);
			});
		}
	}
}
