using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBirthdayPartyDeliveryRequest
	{
		[global::MessagePack.KeyAttribute("consumedDeliveryMaterialCount")]
		public int consumedDeliveryMaterialCount;
	}
}
