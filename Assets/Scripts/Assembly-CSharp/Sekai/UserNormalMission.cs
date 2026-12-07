using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserNormalMission
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("normalMissionType")]
		public string normalMissionType;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("achievedMissionIds")]
		public int[] achievedMissionIds;
	}
}
