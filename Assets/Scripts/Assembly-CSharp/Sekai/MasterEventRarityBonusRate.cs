using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventRarityBonusRate : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType;

		[global::MessagePack.KeyAttribute("masterRank")]
		public int masterRank;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public float bonusRate;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType CardRarity { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			cardRarityType = ((!string.IsNullOrEmpty(cardRarityType)) ? string.Intern(cardRarityType) : string.Empty);
			CardRarity = cardRarityType.TryGetEnum<CardRarityType>();
		}
	}
}
