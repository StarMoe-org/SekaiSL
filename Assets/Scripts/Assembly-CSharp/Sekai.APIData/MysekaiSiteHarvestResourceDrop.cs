using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiSiteHarvestResourceDrop
	{
		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.KeyAttribute("hp")]
		public int hp;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
