using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkTweetGreeting : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetWithoutRelatedTalkId")]
		public int mysekaiCharacterTalkTweetWithoutRelatedTalkId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditionId")]
		public int mysekaiCharacterTalkTweetGreetingConditionId;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
