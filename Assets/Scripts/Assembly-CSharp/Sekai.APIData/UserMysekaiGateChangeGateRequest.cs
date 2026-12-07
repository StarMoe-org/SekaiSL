using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGateChangeGateRequest
	{
		[global::MessagePack.KeyAttribute("afterMysekaiGateId")]
		public int afterMysekaiGateId;
	}
}
