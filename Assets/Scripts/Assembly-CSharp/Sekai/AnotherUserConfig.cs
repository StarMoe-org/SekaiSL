using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AnotherUserConfig
	{
		[global::MessagePack.KeyAttribute("friendRequestScope")]
		public string friendRequestScope;

		
	}
}
