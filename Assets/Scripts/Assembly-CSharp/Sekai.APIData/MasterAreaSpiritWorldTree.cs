using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAreaSpiritWorldTree
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("worldTreeType")]
		public string worldTreeType;

		[global::MessagePack.KeyAttribute("displayAssetbundleName")]
		public string displayAssetbundleName;

		[global::MessagePack.KeyAttribute("releaseConditionId1")]
		public int releaseConditionId1;

		[global::MessagePack.KeyAttribute("releaseConditionId2")]
		public int releaseConditionId2;

		[global::MessagePack.KeyAttribute("areaSpiritWorldTreeReactionLotteries")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery> areaSpiritWorldTreeReactionLotteries;
	}
}
