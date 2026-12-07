using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGoogleAchievement
	{
		[global::MessagePack.KeyAttribute("id")]
		public string id;

		[global::MessagePack.KeyAttribute("googleAchievementType")]
		public string googleAchievementType;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;
	}
}
