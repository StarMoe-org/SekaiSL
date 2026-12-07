using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterWorldBloomSupportDeckBonus : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckCharacterBonuses")]
		public MasterWorldBloomSupportDeckCharacterBonus[] worldBloomSupportDeckCharacterBonuses;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckMasterRankBonuses")]
		public MasterWorldBloomSupportDeckMasterRankBonus[] worldBloomSupportDeckMasterRankBonuses;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckSkillLevelBonuses")]
		public MasterWorldBloomSupportDeckSkillLevelBonus[] worldBloomSupportDeckSkillLevelBonuses;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.CardRarityType CardRarityType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			CardRarityType = cardRarityType.TryGetEnum<global::Sekai.CardRarityType>();
		}
	}
}
