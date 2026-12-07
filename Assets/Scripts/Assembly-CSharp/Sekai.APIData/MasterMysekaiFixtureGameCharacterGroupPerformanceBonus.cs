using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureGameCharacterGroupPerformanceBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterGroupId")]
		public int mysekaiFixtureGameCharacterGroupId;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public int bonusRate;
	}
}
