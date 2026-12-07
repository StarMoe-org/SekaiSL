using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureGameCharacterPerformanceBonusLimit
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("bonusRateLimit")]
		public int bonusRateLimit;
	}
}
