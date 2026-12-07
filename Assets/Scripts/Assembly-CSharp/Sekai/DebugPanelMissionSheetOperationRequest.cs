using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPanelMissionSheetOperationRequest
	{
		[global::MessagePack.KeyAttribute("panelMissionSheetId")]
		public int panelMissionSheetId;

		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;
	}
}
