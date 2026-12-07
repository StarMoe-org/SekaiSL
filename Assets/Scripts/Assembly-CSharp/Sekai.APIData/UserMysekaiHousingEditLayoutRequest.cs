using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingEditLayoutRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingLayout")]
		public UserMysekaiSiteHousingLayoutEdit userMysekaiSiteHousingLayout;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int? mysekaiPhenomenaId;
	}
}
