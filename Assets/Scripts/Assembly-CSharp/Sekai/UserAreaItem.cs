using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAreaItem
	{
		[global::MessagePack.KeyAttribute("areaItemId")]
		public int areaItemId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;
	}
}
