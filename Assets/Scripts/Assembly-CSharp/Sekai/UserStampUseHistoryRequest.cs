using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampUseHistoryRequest
	{
		[global::MessagePack.KeyAttribute("userStampUseHistories")]
		public global::System.Collections.Generic.List<global::Sekai.UserStampUseHistory> userStampUseHistories;
	}
}
