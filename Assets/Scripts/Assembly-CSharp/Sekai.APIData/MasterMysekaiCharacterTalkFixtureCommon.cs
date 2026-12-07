using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkFixtureCommon
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonType")]
		public string mysekaiCharacterTalkFixtureCommonType;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId")]
		public int mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureCommonTweetGroupId")]
		public int mysekaiCharacterTalkFixtureCommonTweetGroupId;
	}
}
