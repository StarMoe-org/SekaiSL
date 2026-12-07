using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaCardRarityRate
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType = string.Empty;

		[global::MessagePack.KeyAttribute("rate")]
		public float rate;

		[global::MessagePack.KeyAttribute("lotteryType")]
		public string lotteryType = string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType CardRarityType => global::CP.TextUtility.StringToEnum(cardRarityType, CardRarityType.undefined);

		
	}
}
