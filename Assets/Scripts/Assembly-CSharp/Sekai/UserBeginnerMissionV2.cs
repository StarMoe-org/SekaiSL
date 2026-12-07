using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBeginnerMissionV2
	{
		[global::MessagePack.KeyAttribute("beginnerMissionV2Id")]
		public int beginnerMissionV2Id;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("isNewAchieved")]
		public bool isNewAchieved;
	}
}
