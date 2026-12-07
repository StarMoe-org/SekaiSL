using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCharacter
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("characterRank")]
		public int characterRank;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;

		[global::MessagePack.KeyAttribute("totalExp")]
		public int totalExp;
	}
}
