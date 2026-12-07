using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSNCParam
	{
		[global::MessagePack.KeyAttribute("param1")]
		public string param1;

		[global::MessagePack.KeyAttribute("param2")]
		public string param2;
	}
}
