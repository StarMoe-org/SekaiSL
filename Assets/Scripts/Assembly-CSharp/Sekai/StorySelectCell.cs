using System;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StorySelectCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData 
		{
			public class StoryExtension
			{
				public bool IsMultipleConditions => (uint)AndReleaseConditionId > 1u;

				public int AndReleaseConditionId { get; set; }

				public string EpisodeNoLabel { get; set; } = string.Empty;

				public MasterReleaseCondition MasterReleaseConditionData => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(AndReleaseConditionId);

				

				public string StoryTitle { get; set; } = string.Empty;

				public string StoryBannerName { get; set; } = string.Empty;

				public bool ContainsUnreadStory { get; set; }

				public string ScreenBundleName { get; set; }

				public int CharacterId { get; set; }

				public int? ChapterNo { get; set; }

				public bool IsWorldBloomCell { get; set; }
			}

			public MasterVirtualLive VirtualLiveMaster;

			public bool IsVirtualLiveCell;

			

			

			

			public string EpisodeImageBundleName { get; set; }

			public string ScenarioBundleName { get; set; }

			public string ScenarioVoiceBundleName { get; set; }

			public StoryExtension Extension { get; set; } = new StoryExtension();
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader titleImage;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh episodeNoLabel;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.GameObject newObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton infoButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject skipObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton buttonLocked;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsReleaseConditionsBalloon releaseConditionsBalloon;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage _characterColorLineImage;

		protected ViewData data;

		public bool IsLock
		{
			get
			{
				return lockObject.activeSelf;
			}
			set
			{
				lockObject.SetActive(value);
			}
		}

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

		public global::System.Action<global::Sekai.StorySelectCell.ViewData> OnClickCell { get; set; }

		public ViewData Data => data;

		private void Awake()
		{
			button.onClick.AddListener(OnClick);
			infoButton.onClick.AddListener(OnClickInformation);
		}

		public virtual void Setup(ViewData viewData, TweenRotation newIconMaster)
		{
			ViewData viewData2 = viewData;
			if (viewData2 != null)
			{
				data = viewData2;
				
				
				SetEpisodeNoLabel(viewData);
				releaseConditionsBalloon.Initialize();
				buttonLocked.RemoveAllAndAddListener(() =>
				{
					
					
				});
				ViewData viewData3 = data;
				
				global::Sekai.UI.UITextureLoader uITextureLoader = titleImage;
				string text = viewData3.EpisodeImageBundleName;
				string assetbundleName;
				{
					text = AssetBundleNames.GetStoryEpisodeImageName(text);
					
				}
				
				
				ViewData.StoryExtension extension = viewData.Extension;
				if ((uint)extension.AndReleaseConditionId >= 2u)
				{
					bool flag2 = ReleaseConditionUtility.IsClear(extension.MasterReleaseConditionData);
					
				}
				
				
				
				bool activeSelf = newObject.activeSelf;
				bool activeSelf2 = lockObject.activeSelf;
				global::UnityEngine.GameObject gameObject = newObject;
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(activeSelf && !activeSelf2);
				bool activeSelf3 = newObject.activeSelf;
				StorySelectCell storySelectCell;
				bool activeSkipRibbon;
				if (activeSelf3)
				{
					storySelectCell = this;
					activeSkipRibbon = false;
				}
				else
				{
					bool activeSelf4 = lockObject.activeSelf;
					if (activeSelf4)
					{
						storySelectCell = this;
						activeSkipRibbon = false;
					}
					else
					{
						
						StorySelectCell obj = ((!activeSelf4 && !activeSelf3) ? this : null);
						
						storySelectCell = obj;
					}
				}
				
			}
			else
			{
				base.gameObject.SetActive(value: false);
			}
		}

		protected virtual void SetEpisodeNoLabel(ViewData viewData)
		{
			ViewData.StoryExtension extension = viewData.Extension;
			episodeNoLabel.SetText(extension.EpisodeNoLabel);
			string value = viewData.Extension.EpisodeNoLabel;
			episodeNoLabel.enabled = !value.IsNullOrEmpty();
		}

		private void OnClick()
		{
			global::CP.SystemUtility.SafeCallback(OnClickCell, data);
		}

		private void OnClickInformation()
		{
			
		}

		protected void SetActiveSkipRibbon(bool showsSkipRibbon)
		{
			bool masterConfigToBoolean = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToBoolean("display_story_read_status");
			if (skipObject != null)
			{
				global::UnityEngine.GameObject gameObject = skipObject;
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(masterConfigToBoolean && showsSkipRibbon);
			}
		}
	}
}
