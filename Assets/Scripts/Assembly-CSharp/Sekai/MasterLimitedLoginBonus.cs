using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLimitedLoginBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("closeAt")]
		public long closeAt;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("additionalAssetbundleName")]
		public string additionalAssetbundleName;

		
	}
}
