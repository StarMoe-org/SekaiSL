using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("fixedRarity4Point")]
		public int fixedRarity4Point;

		[global::MessagePack.KeyAttribute("pickupFixedPoint")]
		public int pickupFixedPoint;

		[global::MessagePack.KeyAttribute("switchFixedBonusWeight")]
		public bool switchFixedBonusWeight;
	}
}
