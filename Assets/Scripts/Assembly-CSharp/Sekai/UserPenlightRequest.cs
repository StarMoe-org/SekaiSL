using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPenlightRequest
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("penlightId")]
		public int penlightId;

		[global::MessagePack.KeyAttribute("favoriteFlg")]
		public bool favoriteFlg;
	}
}
