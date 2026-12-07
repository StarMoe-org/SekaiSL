using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInherit
	{
		[global::MessagePack.KeyAttribute("inheritId")]
		public string inheritId;
	}
}
