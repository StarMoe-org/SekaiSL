using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserConfig
	{
		[global::MessagePack.KeyAttribute("defaultMusicType")]
		public string defaultMusicType;

		[global::MessagePack.KeyAttribute("isDisplayLoginStatus")]
		public bool isDisplayLoginStatus;

		[global::MessagePack.KeyAttribute("friendRequestScope")]
		public string friendRequestScope;

		
	}
}
