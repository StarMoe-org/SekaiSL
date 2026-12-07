using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventMission
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("eventMissionId")]
		public int eventMissionId;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("isNewAchieved")]
		public bool isNewAchieved;
	}
}
