using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBeginnerMissionV2List
	{
		[global::MessagePack.KeyAttribute("userBeginnerMissionV2s")]
		public UserBeginnerMissionV2[] userBeginnerMissions;
	}
}
