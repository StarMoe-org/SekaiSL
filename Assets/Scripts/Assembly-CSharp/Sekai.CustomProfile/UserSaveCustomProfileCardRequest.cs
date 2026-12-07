using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSaveCustomProfileCardRequest
	{
		[global::MessagePack.KeyAttribute("thumbnail")]
		public string thumbnail = string.Empty;

		[global::MessagePack.KeyAttribute("customProfileCard")]
		public ProfileCardData customProfileCard;

		public UserSaveCustomProfileCardRequest()
		{
			thumbnail = string.Empty;
			customProfileCard = null;
		}

		public UserSaveCustomProfileCardRequest(string thumbnail, ProfileCardData customProfileCard)
		{
			this.thumbnail = thumbnail;
			this.customProfileCard = customProfileCard;
		}
	}
}
