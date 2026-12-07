using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CharacterRankAchieveResource
	{
		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("characterRank")]
		public int characterRank;

		[global::MessagePack.KeyAttribute("resources")]
		public UserResource[] resources;
	}
}
