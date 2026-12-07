using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampFavoriteTab
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("tabNum")]
		public int tabNum;

		[global::MessagePack.KeyAttribute("tabName")]
		public string tabName;
	}
}
