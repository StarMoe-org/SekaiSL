using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBoostPresent
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("recoveryValue")]
		public int recoveryValue;

		[global::MessagePack.KeyAttribute("boostPresentCostId")]
		public int boostPresentCostId;

		[global::MessagePack.KeyAttribute("presentLimit")]
		public int presentLimit;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("isUnlimitedReceive")]
		public bool isUnlimitedReceive;
	}
}
