using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventDeckBonus : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("cardAttr")]
		public string cardAttr;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public float bonusRate;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardAttributeType AttributeType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int CharacterId => CharacterUtility.ParseGameCharacterUnitIdOf(gameCharacterUnitId).gameCharacterId;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType Unit => CharacterUtility.ParseGameCharacterUnitIdOf(gameCharacterUnitId).unitType;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			cardAttr = ((!string.IsNullOrEmpty(cardAttr)) ? string.Intern(cardAttr) : string.Empty);
			AttributeType = cardAttr.TryGetEnum(CardAttributeType.undefined);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
