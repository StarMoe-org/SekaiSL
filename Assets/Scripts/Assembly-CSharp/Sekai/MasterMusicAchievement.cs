using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicAchievement : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicAchievementType")]
		public string musicAchievementType;

		[global::MessagePack.KeyAttribute("musicAchievementTypeValue")]
		public string musicAchievementTypeValue;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.IgnoreMemberAttribute]
		public MusicDifficulty MusicDifficulty => global::CP.TextUtility.StringToEnum(musicDifficultyType, MusicDifficulty.none);

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref musicAchievementType);
			global::CP.TextUtility.Intern(ref musicAchievementTypeValue);
			global::CP.TextUtility.Intern(ref musicDifficultyType);
		}
	}
}
