using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaPickup
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public const string GACHA_PICKUP_TYPE_NORMAL = "normal";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("gachaPickupType")]
		public string gachaPickupType;
	}
}
