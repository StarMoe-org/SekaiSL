using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMasterLesson
	{
		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType = string.Empty;

		[global::MessagePack.KeyAttribute("masterRank")]
		public int masterRank;

		[global::MessagePack.KeyAttribute("power1BonusFixed")]
		public int power1BonusFixed;

		[global::MessagePack.KeyAttribute("power2BonusFixed")]
		public int power2BonusFixed;

		[global::MessagePack.KeyAttribute("power3BonusFixed")]
		public int power3BonusFixed;

		[global::MessagePack.KeyAttribute("characterRankExp")]
		public int characterRankExp;

		[global::MessagePack.KeyAttribute("costs")]
		public MasterLessonCost[] costs;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType CardRarityType => global::CP.TextUtility.StringToEnum(cardRarityType, CardRarityType.undefined);
	}
}
