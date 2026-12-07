using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserBirthdayPartySetDeliveryTotalPointRequest
	{
		[global::MessagePack.KeyAttribute("deliveryPoint")]
		public int deliveryPoint;
	}
}
