namespace Sekai
{
	public class HeaderUtility
	{
		public static void SetDisplayHeader(ScreenLayerData data)
		{
			if (data.DisplayHeader == HeaderDisplay.Unrelated)
			{
				return;
			}
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent == null)
			{
				return;
			}
			HeaderDisplay displayHeader = data.DisplayHeader;
			if ((uint)(displayHeader + -1) <= 5u)
			{
				switch (displayHeader + -1)
				{
				case HeaderDisplay.SwapWithAnimation:
					layerComponent.ShowScreenImmediate();
					goto IL_018b;
				case HeaderDisplay.Hide:
					layerComponent.HideScreen();
					break;
				case HeaderDisplay.ShowWithAnimation:
					layerComponent.HideScreen(isAnim: false);
					break;
				case HeaderDisplay.Show:
					layerComponent.ShowScreen();
					goto IL_018b;
				default:
					layerComponent.ShowScreen(isAnim: false);
					goto IL_018b;
				case HeaderDisplay.HideWithAnimation:
					break;
					IL_018b:
					if (data.DisplayPlayerInfo != HeaderDisplay.SwapWithAnimation)
					{
						layerComponent.SetActivePlayerInfoHeader(data.DisplayCategory);
					}
					break;
				}
			}
			HeaderDisplay displayPlayerInfo = data.DisplayPlayerInfo;
			if ((uint)(displayPlayerInfo + -1) <= 4u)
			{
				switch (displayPlayerInfo + -1)
				{
				case HeaderDisplay.HideWithAnimation:
					layerComponent.HeaderSwap(data.DisplayCategory);
					break;
				case HeaderDisplay.Hide:
					layerComponent.HidePlayerInfo();
					break;
				case HeaderDisplay.ShowWithAnimation:
					layerComponent.HidePlayerInfo(isAnim: false);
					break;
				case HeaderDisplay.Show:
					layerComponent.ShowCurrentHeaderType(data.DisplayCategory);
					break;
				default:
					layerComponent.ShowCurrentHeaderType(data.DisplayCategory, isShowAnim: false);
					break;
				}
			}
			HeaderDisplay displayBackUIScreen = data.DisplayBackUIScreen;
			if ((uint)(displayBackUIScreen + -1) <= 3u)
			{
				switch (displayBackUIScreen + -1)
				{
				case HeaderDisplay.Hide:
					layerComponent.HideBackUIScreen();
					break;
				case HeaderDisplay.ShowWithAnimation:
					layerComponent.HideBackUIScreen(isAnim: false);
					break;
				case HeaderDisplay.Show:
					layerComponent.ShowBackUIScreen();
					break;
				default:
					layerComponent.ShowBackUIScreen(isAnim: false);
					break;
				}
			}
			layerComponent.EnableBackUIScreen = data.EnableBackUIScreen;
			HeaderDisplay displayScreenName = data.DisplayScreenName;
			if ((uint)(displayScreenName + -1) <= 3u)
			{
				switch (displayScreenName + -1)
				{
				case HeaderDisplay.ShowWithAnimation:
					layerComponent.HideScreenName(isAnim: false);
					break;
				case HeaderDisplay.Hide:
					layerComponent.HideScreenName(isAnim: false);
					break;
				default:
					layerComponent.ShowScreenName(isAnim: false);
					break;
				case HeaderDisplay.Show:
					layerComponent.ShowScreenName(isAnim: false);
					break;
				}
			}
			if (data.ScreenName != string.Empty)
			{
				layerComponent.SetScreenName(data.ScreenName);
			}
			if (data.ScreenSubName != string.Empty)
			{
				layerComponent.SetScreenSubName(data.ScreenSubName);
			}
			layerComponent.DeactiveFriendButton();
			layerComponent.DetectiveCommunityReportButton();
			layerComponent.DeactiveBlockListButton();
			layerComponent.DeactiveIdCopyButton();
		}

		public static void ShowBackUIScreen(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.ShowBackUIScreen(isAnim);
			}
		}

		public static void HideBackUIScreen(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.HideBackUIScreen(isAnim);
			}
		}

		public static void SetScreenSubNameText(string screenName)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.SetScreenSubNameText(screenName);
			}
		}

		public static void ShowMenuButton(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.ShowMenuButton(isAnim);
			}
		}

		public static void HideMenuButton(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.HideMenuButton(isAnim);
			}
		}

		public static void HidePlayerInfo(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.HidePlayerInfo(isAnim);
			}
		}

		public static void ShowHeader(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.ShowScreen(isAnim);
			}
		}

		public static void HideHeader(bool isAnim = true)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.HideScreen(isAnim);
			}
		}

		public static void SetEnableHeader(bool enable)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (!(layerComponent == null))
			{
				layerComponent.EnableBackUIScreen = enable;
				layerComponent.EnableButton = enable;
			}
		}
	}
}
