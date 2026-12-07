using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHomeRefreshRequest
	{
		[global::MessagePack.KeyAttribute("refreshableTypes")]
		public string[] refreshableTypes;
	}
}
