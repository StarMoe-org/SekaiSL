using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserPlatforms
	{
		[global::MessagePack.KeyAttribute("provider")]
		public string provider;
	}
}
