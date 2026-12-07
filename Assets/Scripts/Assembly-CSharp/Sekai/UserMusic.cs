using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMusic
	{
		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;
	}
}
