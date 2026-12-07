using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFixCostumeRequest
	{
		[global::MessagePack.KeyAttribute("unit")]
		public string unit;
	}
}
