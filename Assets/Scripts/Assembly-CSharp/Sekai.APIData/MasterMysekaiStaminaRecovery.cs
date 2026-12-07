using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiStaminaRecovery
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("boostQuantity")]
		public int boostQuantity;

		[global::MessagePack.KeyAttribute("recoveryBoostStamina")]
		public int recoveryBoostStamina;
	}
}
