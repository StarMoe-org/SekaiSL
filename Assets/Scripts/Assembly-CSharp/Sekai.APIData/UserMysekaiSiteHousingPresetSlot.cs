using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingPresetSlot
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPresetGroupId")]
		public int mysekaiSiteHousingPresetGroupId;

		[global::MessagePack.KeyAttribute("slotNo")]
		public int slotNo;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingLayouts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSurfaceAppearances")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinId")]
		public int mysekaiGateSkinId;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath;
	}
}
