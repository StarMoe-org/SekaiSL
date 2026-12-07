using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardExchangeResource
	{
		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType = string.Empty;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType CardRarityType => global::CP.TextUtility.StringToEnum(cardRarityType, CardRarityType.undefined);
	}
}
