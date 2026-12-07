using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkFixtureTimeline
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkActionPointId")]
		public int mysekaiCharacterTalkActionPointId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;
	}
}
