using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingExhibitionEntryResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingExhibitionId")]
		public int mysekaiHousingExhibitionId;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingLayouts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> userMysekaiSiteHousingLayouts;

		[global::MessagePack.KeyAttribute("mysekaiHousingExhibitionMysekaiGate")]
		public MysekaiHousingExhibitionMysekaiGate mysekaiHousingExhibitionMysekaiGate;

		[global::MessagePack.KeyAttribute("userMysekaiMusicPlayFixtureSettings")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> userMysekaiMusicPlayFixtureSettings;

		[global::MessagePack.KeyAttribute("mysekaiRank")]
		public int mysekaiRank;

		[global::MessagePack.KeyAttribute("displayUserName")]
		public string displayUserName;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
