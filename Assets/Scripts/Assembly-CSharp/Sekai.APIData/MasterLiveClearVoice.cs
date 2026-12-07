using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLiveClearVoice
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("isNextGrade")]
		public bool isNextGrade;

		[global::MessagePack.KeyAttribute("liveClearVoiceType")]
		public string liveClearVoiceType;

		[global::MessagePack.KeyAttribute("voiceFileName")]
		public string voiceFileName;
	}
}
