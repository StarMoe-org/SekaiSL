using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiStaminaRecoveryConsumeResource
	{
		[global::MessagePack.KeyAttribute("resourceId")]
		public int? resourceId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
