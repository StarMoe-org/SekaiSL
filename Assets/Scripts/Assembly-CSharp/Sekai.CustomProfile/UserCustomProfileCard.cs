using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomProfileCard
	{
		[global::MessagePack.KeyAttribute("customProfileId")]
		public int customProfileId;

		[global::MessagePack.KeyAttribute("customProfileCardId")]
		public int customProfileCardId;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath = string.Empty;

		[global::MessagePack.KeyAttribute("customProfileCard")]
		public ProfileCardData customProfileCard;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;
	}
}
