using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserEventBreakTimeUpdateRequest
	{
		[global::MessagePack.KeyAttribute("currentPoint")]
		public int currentPoint;
	}
}
