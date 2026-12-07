using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBoostItem
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("recoveryValue")]
		public int recoveryValue;

		[global::MessagePack.KeyAttribute("assetBundleName")]
		public string assetBundleName;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;
	}
}
