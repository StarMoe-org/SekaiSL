using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAdRewardPutRequest
	{
		[global::MessagePack.KeyAttribute("shopItemId")]
		public int shopItemId;
	}
}
