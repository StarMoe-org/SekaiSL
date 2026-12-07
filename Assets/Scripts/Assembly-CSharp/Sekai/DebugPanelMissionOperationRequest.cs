using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPanelMissionOperationRequest
	{
		[global::MessagePack.KeyAttribute("panelMissionSheetId")]
		public int panelMissionSheetId;

		[global::MessagePack.KeyAttribute("panelMissionSeq")]
		public int panelMissionSeq;

		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;
	}
}
