using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserOfflineEventResponse
	{
		[global::MessagePack.KeyAttribute("offlineEventInfo")]
		public global::System.Collections.Generic.List<global::Sekai.UserOfflineEvent> offlineEventInfo;
	}
}
