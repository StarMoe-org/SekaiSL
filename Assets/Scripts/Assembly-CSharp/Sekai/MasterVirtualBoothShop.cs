using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualBoothShop
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualBoothShopType")]
		public string virtualBoothShopType = string.Empty;

		[global::MessagePack.KeyAttribute("targetId")]
		public int targetId;

		
	}
}
