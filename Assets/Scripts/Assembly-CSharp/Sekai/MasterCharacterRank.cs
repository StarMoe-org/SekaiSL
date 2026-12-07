using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterRank
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("characterRank")]
		public int characterRank;

		[global::MessagePack.KeyAttribute("power1BonusRate")]
		public float power1BonusRate;

		[global::MessagePack.KeyAttribute("power2BonusRate")]
		public float power2BonusRate;

		[global::MessagePack.KeyAttribute("power3BonusRate")]
		public float power3BonusRate;

		[global::MessagePack.KeyAttribute("rewardResourceBoxIds")]
		public int[] rewardResourceBoxIds;

		[global::MessagePack.KeyAttribute("characterRankAchieveResources")]
		public CharacterRankAchieveResource[] characterRankAchieveResources;
	}
}
