using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventHonorBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("leaderGameCharacterId")]
		public int leaderGameCharacterId;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public int bonusRate;
	}
}
