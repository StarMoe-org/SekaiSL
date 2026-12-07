using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPenlight
	{
		[global::MessagePack.KeyAttribute("penlightId")]
		public int penlightId;

		[global::MessagePack.KeyAttribute("favoriteFlg")]
		public bool favoriteFlg;
	}
}
