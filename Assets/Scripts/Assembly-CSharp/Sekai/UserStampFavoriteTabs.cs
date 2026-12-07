using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampFavoriteTabs
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("tabNum")]
		public int TabNum;

		[global::MessagePack.KeyAttribute("tabName")]
		public string TabName;
	}
}
