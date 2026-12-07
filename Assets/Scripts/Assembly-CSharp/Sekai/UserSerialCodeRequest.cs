using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSerialCodeRequest
	{
		[global::MessagePack.KeyAttribute("serialCodeCampaignId")]
		public int serialCodeCampaignId;
	}
}
