using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLoginBonus
	{
		public const string LOGINBONUS_TYPE_NORMAL = "normal";

		public const string LOGINBONUS_TYPE_BEGINNER = "beginner";

		public const string LOGINBONUS_TYPE_LIMITED = "limited";

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("loginBonusId")]
		public int loginBonusId;

		[global::MessagePack.KeyAttribute("loginBonusType")]
		public string loginBonusType;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("receivedAt")]
		public long receivedAt;

		[global::MessagePack.KeyAttribute("displayTexts")]
		public string[] displayTexts;
	}
}
