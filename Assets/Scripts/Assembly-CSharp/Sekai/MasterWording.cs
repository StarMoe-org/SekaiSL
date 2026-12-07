using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterWording
	{
		[global::MessagePack.KeyAttribute("wordingKey")]
		public string wordingKey;

		[global::MessagePack.KeyAttribute("value")]
		public string value;
	}
}
