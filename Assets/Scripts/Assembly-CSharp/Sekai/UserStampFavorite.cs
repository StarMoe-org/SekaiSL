using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampFavorite
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("stampId")]
		public int stampId;

		[global::MessagePack.KeyAttribute("tabNum")]
		public int TabNum;

		[global::MessagePack.KeyAttribute("num")]
		public int num;
	}
}
