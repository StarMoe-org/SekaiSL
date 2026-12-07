using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAreaDecoration
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("spawnPoint")]
		public string spawnPoint;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("releaseConditionId1")]
		public int releaseConditionId1;

		[global::MessagePack.KeyAttribute("releaseConditionId2")]
		public int releaseConditionId2;
	}
}
