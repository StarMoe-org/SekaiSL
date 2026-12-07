using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiLiveMissionRewardGameCharacter
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("mysekaiLiveMissionRewardMysekaiFixtureGroupId")]
		public int mysekaiLiveMissionRewardMysekaiFixtureGroupId;
	}
}
