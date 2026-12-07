using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPresentHistoriesResponse
	{
		[global::MessagePack.KeyAttribute("userPresentHistories")]
		public global::System.Collections.Generic.List<global::Sekai.UserPresentHistoryData> UserPresentHistories;
	}
}
