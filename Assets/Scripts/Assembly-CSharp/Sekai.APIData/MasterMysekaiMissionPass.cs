using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiMissionPass
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("liveMissionPeriodId")]
		public int liveMissionPeriodId;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardGameCharacterGroupId")]
		public int mysekaiLiveMissionRewardGameCharacterGroupId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;
	}
}
