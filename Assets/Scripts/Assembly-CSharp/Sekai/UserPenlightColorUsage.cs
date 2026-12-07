using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPenlightColorUsage
	{
		[global::MessagePack.KeyAttribute("penlightColorId")]
		public int penlightColorId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
