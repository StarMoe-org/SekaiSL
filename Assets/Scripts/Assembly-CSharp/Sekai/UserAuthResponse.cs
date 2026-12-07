using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAuthResponse
	{
		[global::MessagePack.KeyAttribute("sessionToken")]
		public string sessionToken;

		[global::MessagePack.KeyAttribute("appVersion")]
		public string appVersion;

		[global::MessagePack.KeyAttribute("removeAssetVersion")]
		public string removeAssetVersion;

		[global::MessagePack.KeyAttribute("dataVersion")]
		public string dataVersion;

		[global::MessagePack.KeyAttribute("assetVersion")]
		public string assetVersion;

		[global::MessagePack.KeyAttribute("multiPlayVersion")]
		public string multiPlayVersion;

		[global::MessagePack.KeyAttribute("assetHash")]
		public string assetHash;

		[global::MessagePack.KeyAttribute("appVersionStatus")]
		public string appVersionStatus;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("isStreamingVirtualLiveForceOpenUser")]
		public bool isStreamingVirtualLiveForceOpenUser;

		[global::MessagePack.KeyAttribute("deviceId")]
		public string deviceId;

		[global::MessagePack.KeyAttribute("userBanInfo")]
		public UserBanInfo userBanInfo;

		[global::MessagePack.KeyAttribute("suiteMasterSplitPath")]
		public string[] suiteMasterSplitPath;

		[global::MessagePack.KeyAttribute("obtainedBondsRewardIds")]
		public int[] obtainedBondsRewardIds;
	}
}
