using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGateChangeSkinRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiGateSkinId")]
		public int mysekaiGateSkinId;
	}
}
