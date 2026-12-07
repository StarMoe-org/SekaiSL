namespace Sekai
{
	public static class OfficialStoreLinkValidator
	{
		public static bool ShouldShowOfficialStoreLink()
		{
			return ClientConfig.Shop.IsValidOfficialStoreLinkForAndroid;
		}

		public static bool ShouldShowOfficialStoreLinkForHomeBanner()
		{
			return ClientConfig.Shop.IsValidOfficialStoreLinkForHomeBannerAndroid;
		}
	}
}
