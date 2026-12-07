using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterWorldBloomSupportDeckSkillLevelBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("skillLevel")]
		public int skillLevel;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public float bonusRate;
	}
}
