using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserOfflineEventEntry
	{
		[global::MessagePack.KeyAttribute("offlineEventId")]
		public int offlineEventId;

		[global::MessagePack.KeyAttribute("entryId")]
		public string entryId;
	}
}
