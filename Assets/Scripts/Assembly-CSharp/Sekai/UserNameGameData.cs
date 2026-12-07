using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserNameGameData
	{
		[global::MessagePack.KeyAttribute("name")]
		public string name;
	}
}
