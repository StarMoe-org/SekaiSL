using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPanelMissionAchievedElement
	{
		[global::MessagePack.KeyAttribute("panelMissionId")]
		public int panelMissionId;

		[global::MessagePack.KeyAttribute("achievedId")]
		public long achievedId;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;
	}
}
