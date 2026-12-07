using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterArchiveVoiceTag
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceTagType")]
		public string characterArchiveVoiceTagType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;
	}
}
