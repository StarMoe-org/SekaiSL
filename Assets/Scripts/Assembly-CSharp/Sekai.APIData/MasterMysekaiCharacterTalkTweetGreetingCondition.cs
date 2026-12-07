using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkTweetGreetingCondition
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditionType")]
		public string mysekaiCharacterTalkTweetGreetingConditionType;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditionValue1")]
		public int mysekaiCharacterTalkTweetGreetingConditionValue1;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditionValue2")]
		public int mysekaiCharacterTalkTweetGreetingConditionValue2;
	}
}
