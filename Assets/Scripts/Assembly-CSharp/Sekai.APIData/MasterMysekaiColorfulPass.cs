using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiColorfulPass
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("expireDays")]
		public int expireDays;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureConvertMinutesDecreaseRate")]
		public float mysekaiConvertFixtureConvertMinutesDecreaseRate;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPresetSlotExpireDays")]
		public int mysekaiSiteHousingPresetSlotExpireDays;
	}
}
