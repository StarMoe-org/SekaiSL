using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkPreAction 
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkId")]
		public int mysekaiCharacterTalkId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetId")]
		public int mysekaiCharacterTalkTweetId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureTimelineGroupId")]
		public int mysekaiCharacterTalkFixtureTimelineGroupId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFreeTimelineGroupId")]
		public int mysekaiCharacterTalkFreeTimelineGroupId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureTogetherCommunicationId")]
		public int mysekaiCharacterTalkFixtureTogetherCommunicationId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public int MysekaiCharacterTalkId => mysekaiCharacterTalkId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int MysekaiCharacterTalkTweetId => mysekaiCharacterTalkTweetId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int MysekaiCharacterTalkFixtureTimelineGroupId => mysekaiCharacterTalkFixtureTimelineGroupId;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsWaitWithCommunication => mysekaiCharacterTalkFixtureTogetherCommunicationId > 0;
	}
}
