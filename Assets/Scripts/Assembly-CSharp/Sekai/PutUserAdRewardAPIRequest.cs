using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserAdRewardAPIRequest
	{
		[global::MessagePack.KeyAttribute("shopItemId")]
		public int shopItemId;
	}
}
