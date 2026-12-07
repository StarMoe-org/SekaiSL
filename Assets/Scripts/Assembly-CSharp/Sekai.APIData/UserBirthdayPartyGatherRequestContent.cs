using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBirthdayPartyGatherRequestContent
	{
		[global::MessagePack.KeyAttribute("birthdayPartyId")]
		public int birthdayPartyId;

		[global::MessagePack.KeyAttribute("gatheredCount")]
		public int gatheredCount;
	}
}
