using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserProfileRequest
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("word")]
		public string word;

		[global::MessagePack.KeyAttribute("honorId1")]
		public int? honorId1;

		[global::MessagePack.KeyAttribute("honorId2")]
		public int? honorId2;

		[global::MessagePack.KeyAttribute("honorId3")]
		public int? honorId3;

		[global::MessagePack.KeyAttribute("twitterId")]
		public string twitterId;

		[global::MessagePack.KeyAttribute("profileImageType")]
		public string profileImageType;

		[global::MessagePack.KeyAttribute("profileImageId")]
		public int? profileImageId;
	}
}
