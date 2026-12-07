using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AnotherTotalPower
	{
		[global::MessagePack.KeyAttribute("totalPower")]
		public int totalPower;

		[global::MessagePack.KeyAttribute("originalTotalPower")]
		public int originalTotalPower;

		[global::MessagePack.KeyAttribute("basicCardTotalPower")]
		public int basicCardTotalPower;

		[global::MessagePack.KeyAttribute("areaItemBonus")]
		public int areaItemBonus;

		[global::MessagePack.KeyAttribute("characterRankBonus")]
		public int characterRankBonus;

		[global::MessagePack.KeyAttribute("honorBonus")]
		public int honorBonus;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterPerformanceBonus")]
		public int mysekaiFixtureGameCharacterPerformanceBonus;

		[global::MessagePack.KeyAttribute("mysekaiGateLevelBonus")]
		public int mysekaiGateLevelBonus;
	}
}
