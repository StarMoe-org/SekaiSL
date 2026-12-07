using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class IngameLotterySkill
	{
		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("relationCardId")]
		public int? relationCardId;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterId")]
		public int ingameCutinCharacterId;
	}
}
