using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiChatLogRequest
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("userMysekaiChatMessages")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiChatMessage> userMysekaiChatMessages;
	}
}
