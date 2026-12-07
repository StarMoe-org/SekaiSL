using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomProfileResourceUsages
	{
		[global::MessagePack.KeyAttribute("customProfileId")]
		public int customProfileId;

		[global::MessagePack.KeyAttribute("customProfileResourceId")]
		public int customProfileResourceId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
