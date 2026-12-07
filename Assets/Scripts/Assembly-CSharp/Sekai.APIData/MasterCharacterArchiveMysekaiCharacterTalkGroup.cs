using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterArchiveMysekaiCharacterTalkGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("archiveDisplayType")]
		public string archiveDisplayType;

		[global::MessagePack.KeyAttribute("characterArchiveMysekaiCharacterTalkGroupTagId")]
		public int characterArchiveMysekaiCharacterTalkGroupTagId;
	}
}
