using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterWorldBloomSupportDeckUnitEventLimitedBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public float bonusRate;
	}
}
