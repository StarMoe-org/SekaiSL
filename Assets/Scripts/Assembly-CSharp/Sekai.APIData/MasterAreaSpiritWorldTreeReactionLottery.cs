using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAreaSpiritWorldTreeReactionLottery
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("areaSpiritWorldTreeId")]
		public int areaSpiritWorldTreeId;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("weight")]
		public int weight;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("cueName")]
		public string cueName;
	}
}
