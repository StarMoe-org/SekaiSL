using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OptionCommunicationSetting : global::UnityEngine.MonoBehaviour
	{
		private const int STORY_FAVORITE_TOGGLE_ON_INDEX = 0;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup friendRequestToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup displayStoryFavoriteToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton blockListButton;

		

		private bool initialized;

		public global::System.Action OnPushedListManagementButton { get; set; }

		public void Setup(ApplicationLocalSettings settings, bool enabledBlockListButton)
		{
			scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			UserConfig userConfig = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserConfig;
			
			bool flag;
			if (userConfig != null)
			{
				
				
				
				
			}
			else
			{
				
				flag = false;
			}
			friendRequestToggle.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int _) =>
			{
				toggle.enabled = true;
			});
			displayStoryFavoriteToggle.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int _) =>
			{
				toggle.enabled = true;
			});
			
			friendRequestToggle.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int _) =>
			{
				toggle.enabled = enabledBlockListButton;
			});
			blockListButton.enabled = enabledBlockListButton;
			if (blockListButton != null)
			{
				blockListButton.enabled = enabledBlockListButton;
				blockListButton.onClick.RemoveAllListeners();
				blockListButton.onClick.AddListener(OnPushedBlockListButton);
			}
			initialized = true;
		}

		public void UpdateLocalData(ApplicationLocalSettings settings)
		{
			if (initialized)
			{
				settings.HideStoryFavoriteComment = displayStoryFavoriteToggle.SelectedIndex != 0;
			}
		}

		

		private void OnPushedBlockListButton()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.BlockList);
			OnPushedListManagementButton?.Invoke();
		}

		
	}
}
