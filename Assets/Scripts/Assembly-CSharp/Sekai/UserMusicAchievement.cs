using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMusicAchievement
	{
		[global::MessagePack.KeyAttribute("musicAchievementId")]
		public int musicAchievementId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;
	}
}
