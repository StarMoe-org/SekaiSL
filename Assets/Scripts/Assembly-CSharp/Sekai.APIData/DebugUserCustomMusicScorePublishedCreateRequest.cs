using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserCustomMusicScorePublishedCreateRequest
	{
		[global::MessagePack.KeyAttribute("createCount")]
		public int createCount;
	}
}
