using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCharacterTalk
	{
		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkId")]
		public int mysekaiCharacterTalkId;

		[global::MessagePack.KeyAttribute("isRead")]
		public bool isRead;
	}
}
