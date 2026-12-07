using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHomeBanner
	{
		[global::MessagePack.KeyAttribute("homeBannerId")]
		public int homeBannerId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("homeBannerType")]
		public string homeBannerType;

		[global::MessagePack.KeyAttribute("transitionDestinationType")]
		public string transitionDestinationType;

		[global::MessagePack.KeyAttribute("transitionDestinationId")]
		public int transitionDestinationId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("fromUserRank")]
		public int fromUserRank;

		[global::MessagePack.KeyAttribute("toUserRank")]
		public int toUserRank;

		[global::MessagePack.KeyAttribute("url")]
		public string url;

		[global::MessagePack.IgnoreMemberAttribute]
		public TransitionDestinationType TransitionDestinationType => global::CP.TextUtility.StringToEnum(transitionDestinationType, TransitionDestinationType.gacha);

		[global::MessagePack.IgnoreMemberAttribute]
		public HomeBannerType HomeBannerType => global::CP.TextUtility.StringToEnum(homeBannerType, HomeBannerType.all);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsValid
		{
			get
			{
				if (homeBannerId == ClientConfig.Shop.OfficialStoreHomeBannerId)
				{
					return OfficialStoreLinkValidator.ShouldShowOfficialStoreLinkForHomeBanner();
				}
				return true;
			}
		}
	}
}
