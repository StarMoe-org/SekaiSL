using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserProfile
	{
		[global::MessagePack.KeyAttribute("word")]
		public string word;

		[global::MessagePack.KeyAttribute("twitterId")]
		public string twitterId;

		[global::MessagePack.KeyAttribute("profileImageType")]
		public string profileImageType;

		[global::MessagePack.KeyAttribute("profileImageId")]
		public int profileImageId;

		[global::MessagePack.IgnoreMemberAttribute]
		public ProfileImageType ProfileImageType => global::CP.TextUtility.StringToEnum(profileImageType, ProfileImageType.leader);
	}
}
