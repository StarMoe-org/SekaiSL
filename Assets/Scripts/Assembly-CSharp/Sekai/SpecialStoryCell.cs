using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SpecialStoryCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public MasterSpecialStory MasterSpecialStory { get; set; }

			public string AssetBundleName { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader imageLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newObject;

		private ViewData data;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> specialEpisodeStatusMap;

		public ViewData Data => data;

		public bool IsNew
		{
			get
			{
				return newObject.activeSelf;
			}
			set
			{
				newObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.SpecialStoryCell> OnClickCell { get; set; }

		public bool IsLock
		{
			get
			{
				return lockContent.activeSelf;
			}
			set
			{
				lockContent.SetActive(value);
				button.enabled = !value;
			}
		}

		public void Setup(ViewData viewData)
		{
			data = viewData;
			ViewData viewData2 = data;
			viewData2.AssetBundleName = AssetBundleNames.GetStoryChapterImageName(viewData2.MasterSpecialStory.assetbundleName);
			ViewData viewData3 = data;
			MasterSpecialStory masterSpecialStory = viewData3.MasterSpecialStory;
			imageLoader.Load(viewData3.AssetBundleName, masterSpecialStory.assetbundleName);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClick);
			IsLock = false;
			try
			{
				newObject.SetActive(value: false);
				specialEpisodeStatusMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetSpecialEpisodeStatusMap();
				
				foreach (UserEpisodeStatus value in specialEpisodeStatusMap.Values)
				{
					MasterSpecialStoryEpisode masterSpecialStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialStoryEpisode(value.episodeId);
					if (masterSpecialStoryEpisode != null)
					{
						MasterSpecialStory masterSpecialStory2 = data.MasterSpecialStory;
						
					}
				}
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
