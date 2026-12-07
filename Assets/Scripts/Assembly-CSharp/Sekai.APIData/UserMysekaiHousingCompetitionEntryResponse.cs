using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionEntryResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionSearchId")]
		public string mysekaiHousingCompetitionSearchId;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingLayouts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> userMysekaiSiteHousingLayouts;

		[global::MessagePack.KeyAttribute("userMysekaiPhotos")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> userMysekaiPhotos;

		[global::MessagePack.KeyAttribute("userHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userHonors;

		[global::MessagePack.KeyAttribute("userLiveMasterHonorMissions")]
		public global::System.Collections.Generic.List<global::Sekai.UserHonorMission> userLiveMasterHonorMissions;

		[global::MessagePack.KeyAttribute("userBondsHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userBondsHonors;

		[global::MessagePack.KeyAttribute("userMysekaiMusicPlayFixtureSettings")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> userMysekaiMusicPlayFixtureSettings;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionMysekaiGate")]
		public UserMysekaiHousingCompetitionMysekaiGate userMysekaiHousingCompetitionMysekaiGate;

		[global::MessagePack.KeyAttribute("mysekaiRank")]
		public int mysekaiRank;

		[global::MessagePack.KeyAttribute("mysekaiSiteIds")]
		public global::System.Collections.Generic.List<int> mysekaiSiteIds;

		[global::MessagePack.KeyAttribute("userName")]
		public string userName;

		[global::MessagePack.KeyAttribute("isReviewed")]
		public bool isReviewed;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
