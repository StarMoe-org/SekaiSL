using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventShuffleUnitBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("unitCount")]
		public int unitCount;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public int bonusRate;
	}
}
