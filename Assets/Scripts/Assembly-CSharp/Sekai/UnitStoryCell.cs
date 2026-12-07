using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UnitStoryCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public MasterUnitStory MasterUnitStory { get; set; }

			public MasterUnitStoryChapter MasterUnitStoryChapter { get; set; }

			public string AssetBundleName { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader normalImageLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newContent;

		[global::UnityEngine.SerializeField]
		private UnitInformationSetter unitInfo;

		private ViewData data;

		public ViewData Data => data;

		public global::System.Action<global::Sekai.UnitStoryCell> OnClickCell { get; set; }

		public void Setup(ViewData viewData)
		{
			data = viewData;
			ViewData viewData2 = data;
			viewData2.AssetBundleName = AssetBundleNames.GetStoryChapterImageName("chapter" + viewData2.MasterUnitStoryChapter.chapterNo);
			ViewData viewData3 = data;
			MasterUnitStoryChapter masterUnitStoryChapter = viewData3.MasterUnitStoryChapter;
			normalImageLoader.Load(viewData3.AssetBundleName, masterUnitStoryChapter.assetbundleName);
			int unitStoryEpisodeGroupId = data.MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId();
			UnitType unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(unitStoryEpisodeGroupId).UnitType;
			unitInfo.SetupCurrentStatus(unitType);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClick);
			try
			{
				ViewData viewData4 = data;
				newContent.SetActive(StoryUtility.HasNewEpisodeIn(viewData4.MasterUnitStoryChapter));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnClick()
		{
			global::CP.SystemUtility.SafeCallback(OnClickCell, this);
		}
	}
}
