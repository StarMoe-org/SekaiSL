using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiRecoveryStaminaRequest
	{
		[global::MessagePack.KeyAttribute("staminaType")]
		public string staminaType;

		[global::MessagePack.KeyAttribute("debugQuantityOperationType")]
		public string debugQuantityOperationType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
