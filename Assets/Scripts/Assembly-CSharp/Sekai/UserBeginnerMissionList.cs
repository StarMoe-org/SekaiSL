using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBeginnerMissionList
	{
		[global::MessagePack.KeyAttribute("userBeginnerMissions")]
		public UserBeginnerMission[] userBeginnerMissions;
	}
}
