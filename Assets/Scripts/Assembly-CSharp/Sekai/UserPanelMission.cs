using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPanelMission
	{
		[global::MessagePack.KeyAttribute("panelMissionId")]
		public int panelMissionId;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("userPanelMissionAchievedElements")]
		public UserPanelMissionAchievedElement[] userPanelMissionAchievedElements;

		[global::MessagePack.KeyAttribute("isRecievedReward")]
		public bool isRecievedReward;
	}
}
