using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomProfile
	{
		[global::MessagePack.KeyAttribute("customProfileId")]
		public int customProfileId;

		[global::MessagePack.KeyAttribute("name")]
		public string name = string.Empty;
	}
}
