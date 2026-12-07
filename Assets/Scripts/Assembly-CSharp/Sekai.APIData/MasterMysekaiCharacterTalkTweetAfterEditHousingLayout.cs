using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkTweetAfterEditHousingLayout
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetWithoutRelatedTalkId")]
		public int mysekaiCharacterTalkTweetWithoutRelatedTalkId;
	}
}
