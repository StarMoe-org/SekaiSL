using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingLayoutEdit
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHousingLayouts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSurfaceAppearances")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances;
	}
}
