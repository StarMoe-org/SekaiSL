using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveStartRequest
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("leader")]
		public int? leader;

		[global::MessagePack.KeyAttribute("support1")]
		public int? support1;

		[global::MessagePack.KeyAttribute("support2")]
		public int? support2;

		[global::MessagePack.KeyAttribute("support3")]
		public int? support3;

		[global::MessagePack.KeyAttribute("support4")]
		public int? support4;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName = string.Empty;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("isAuto")]
		public bool isAuto;

		public UserChallengeLiveStartRequest()
		{
			support4 = null;
			support2 = null;
			support3 = null;
			leader = null;
			support1 = null;
		}
	}
}
