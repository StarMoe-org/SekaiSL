using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterArchiveVoice
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceType")]
		public string characterArchiveVoiceType;

		[global::MessagePack.KeyAttribute("displayPhrase")]
		public string displayPhrase;

		[global::MessagePack.KeyAttribute("displayPhrase2")]
		public string displayPhrase2;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceTagId")]
		public int characterArchiveVoiceTagId;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.KeyAttribute("assetName")]
		public string assetName;

		[global::MessagePack.KeyAttribute("isNextGrade")]
		public bool isNextGrade;

		[global::MessagePack.KeyAttribute("displayStartAt")]
		public long displayStartAt;
	}
}
