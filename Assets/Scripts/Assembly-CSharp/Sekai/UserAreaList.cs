using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAreaList
	{
		[global::MessagePack.KeyAttribute("userAreas")]
		public UserArea[] userAreas;
	}
}
