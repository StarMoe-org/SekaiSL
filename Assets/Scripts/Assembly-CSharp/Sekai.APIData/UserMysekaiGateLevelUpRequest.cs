using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGateLevelUpRequest
	{
		[global::MessagePack.KeyAttribute("toLevel")]
		public int toLevel;
	}
}
