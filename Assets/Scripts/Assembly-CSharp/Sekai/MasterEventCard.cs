using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventCard
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public float bonusRate;

		[global::MessagePack.KeyAttribute("leaderBonusRate")]
		public float leaderBonusRate;

		[global::MessagePack.KeyAttribute("isDisplayCardStory")]
		public bool isDisplayCardStory;
	}
}
