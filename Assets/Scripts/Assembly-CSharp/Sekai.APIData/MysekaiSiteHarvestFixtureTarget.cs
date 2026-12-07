using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiSiteHarvestFixtureTarget
	{
		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureId")]
		public int mysekaiSiteHarvestFixtureId;

		[global::MessagePack.KeyAttribute("hp")]
		public int hp;

		[global::MessagePack.KeyAttribute("isLastAttack")]
		public bool isLastAttack;
	}
}
