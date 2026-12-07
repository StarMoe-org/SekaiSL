using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomProfileCardOrder
	{
		[global::MessagePack.KeyAttribute("customProfileId")]
		public int customProfileId;

		[global::MessagePack.KeyAttribute("customProfileCardId")]
		public int customProfileCardId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		public UserCustomProfileCardOrder()
		{
			customProfileId = 0;
			customProfileCardId = 0;
			seq = 0;
		}

		public UserCustomProfileCardOrder(int customProfileId, int customProfileCardId, int seq)
		{
			this.customProfileId = customProfileId;
			this.customProfileCardId = customProfileCardId;
			this.seq = seq;
		}
	}
}
