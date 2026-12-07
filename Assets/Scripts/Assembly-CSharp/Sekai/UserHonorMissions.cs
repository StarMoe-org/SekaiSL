using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHonorMissions
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("achievedMissionIds")]
		public int[] achievedMissionIds;
	}
}
