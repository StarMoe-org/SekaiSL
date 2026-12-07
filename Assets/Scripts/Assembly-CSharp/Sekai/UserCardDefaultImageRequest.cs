using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardDefaultImageRequest
	{
		[global::MessagePack.KeyAttribute("defaultImage")]
		public string defaultImage;
	}
}
