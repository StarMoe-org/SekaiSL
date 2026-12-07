using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugReadAllEventStoriesRequest
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;
	}
}
