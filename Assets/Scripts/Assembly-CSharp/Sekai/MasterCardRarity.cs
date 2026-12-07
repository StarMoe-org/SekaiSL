using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardRarity
	{
		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("maxLevel")]
		public int maxLevel;

		[global::MessagePack.KeyAttribute("trainingMaxLevel")]
		public int trainingMaxLevel;

		[global::MessagePack.KeyAttribute("maxSkillLevel")]
		public int maxSkillLevel;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType Type => global::CP.TextUtility.StringToEnum(cardRarityType, CardRarityType.undefined);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ValidSpecialTraining => trainingMaxLevel > 0;
	}
}
