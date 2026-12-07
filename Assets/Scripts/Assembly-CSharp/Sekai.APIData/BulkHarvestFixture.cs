using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class BulkHarvestFixture
	{
		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureId")]
		public int mysekaiSiteHarvestFixtureId;
	}
}
