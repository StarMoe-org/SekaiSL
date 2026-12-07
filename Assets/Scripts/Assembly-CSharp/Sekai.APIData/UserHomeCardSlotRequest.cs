using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHomeCardSlotRequest
	{
		[global::MessagePack.KeyAttribute("slotNo")]
		public int slotNo;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("specialTrainingStatus")]
		public string specialTrainingStatus;

		[global::MessagePack.KeyAttribute("isAnimated")]
		public bool isAnimated;
	}
}
