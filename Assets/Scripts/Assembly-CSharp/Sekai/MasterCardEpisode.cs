using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardEpisode
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("scenarioId")]
		public string scenarioId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("power1BonusFixed")]
		public int power1BonusFixed;

		[global::MessagePack.KeyAttribute("power2BonusFixed")]
		public int power2BonusFixed;

		[global::MessagePack.KeyAttribute("power3BonusFixed")]
		public int power3BonusFixed;

		[global::MessagePack.KeyAttribute("rewarewardResourceBoxIdsrds")]
		public int[] rewardResourceBoxIds;

		[global::MessagePack.KeyAttribute("costs")]
		public UserResource[] costs;

		[global::MessagePack.KeyAttribute("cardEpisodePartType")]
		public string cardEpisodePartType;

		
	}
}
