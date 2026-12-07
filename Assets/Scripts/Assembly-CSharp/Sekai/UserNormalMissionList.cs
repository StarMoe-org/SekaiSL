using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserNormalMissionList
	{
		[global::MessagePack.KeyAttribute("userNormalMissions")]
		public UserNormalMission[] userNormalMissions;
	}
}
