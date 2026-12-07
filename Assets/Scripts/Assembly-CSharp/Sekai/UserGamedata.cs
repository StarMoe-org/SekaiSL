using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGamedata
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class PaidUnitPrice
		{
			[global::MessagePack.KeyAttribute("remaining")]
			public int remaining;

			[global::MessagePack.KeyAttribute("unitPrice")]
			public float unitPrice;
		}

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("deck")]
		public int deck;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;

		[global::MessagePack.KeyAttribute("totalExp")]
		public int totalExp;

		[global::MessagePack.KeyAttribute("coin")]
		public int coin;

		[global::MessagePack.KeyAttribute("virtualCoin")]
		public int virtualCoin;

		[global::MessagePack.KeyAttribute("lastLoginAt")]
		public long lastLoginAt;

		[global::MessagePack.KeyAttribute("customProfileId")]
		public int? customProfileId;

		public UserGamedata()
		{
			int? num = null;
			customProfileId = 0;
		}
	}
}
