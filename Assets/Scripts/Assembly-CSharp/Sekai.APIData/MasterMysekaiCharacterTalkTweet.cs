using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkTweet
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("motionName")]
		public string motionName;

		[global::MessagePack.KeyAttribute("emoticonName")]
		public string emoticonName;

		[global::MessagePack.KeyAttribute("expressionEyeName")]
		public string expressionEyeName;

		[global::MessagePack.KeyAttribute("expressionMouthName")]
		public string expressionMouthName;

		[global::MessagePack.KeyAttribute("text")]
		public string text;
	}
}
