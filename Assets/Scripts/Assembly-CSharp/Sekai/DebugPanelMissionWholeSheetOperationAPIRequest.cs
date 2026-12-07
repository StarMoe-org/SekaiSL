using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPanelMissionWholeSheetOperationAPIRequest
	{
		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;
	}
}
