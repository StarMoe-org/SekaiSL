using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiNormalMissionSelectSheetRequest
	{
		[global::MessagePack.KeyAttribute("missionSheetId")]
		public int missionSheetId;
	}
}
