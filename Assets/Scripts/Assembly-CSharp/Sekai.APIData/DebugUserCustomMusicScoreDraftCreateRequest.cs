using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserCustomMusicScoreDraftCreateRequest
	{
		[global::MessagePack.KeyAttribute("createCount")]
		public int createCount;
	}
}
