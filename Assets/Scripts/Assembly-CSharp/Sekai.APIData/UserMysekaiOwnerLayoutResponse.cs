using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiOwnerLayoutResponse
	{
		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingLayout")]
		public UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout;

		[global::MessagePack.KeyAttribute("userMysekaiPhotos")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> userMysekaiPhotos;

		[global::MessagePack.KeyAttribute("userHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userHonors;

		[global::MessagePack.KeyAttribute("userBondsHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserHonorForMysekai> userBondsHonors;
	}
}
