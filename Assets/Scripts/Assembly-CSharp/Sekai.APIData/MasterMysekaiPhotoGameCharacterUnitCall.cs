using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiPhotoGameCharacterUnitCall
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("motionName")]
		public string motionName;

		[global::MessagePack.KeyAttribute("emoticonName")]
		public string emoticonName;

		[global::MessagePack.KeyAttribute("expressionEyeName")]
		public string expressionEyeName;

		[global::MessagePack.KeyAttribute("expressionMouthName")]
		public string expressionMouthName;
	}
}
