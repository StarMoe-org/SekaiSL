using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSerialCodeProcessRequest
	{
		[global::MessagePack.KeyAttribute("serialCodeCampaignId")]
		public int serialCodeCampaignId;
	}
}
