using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiColorfulPass
	{
		[global::MessagePack.KeyAttribute("mysekaiColorfulPassId")]
		public int mysekaiColorfulPassId;

		[global::MessagePack.KeyAttribute("expiredAt")]
		public long expiredAt;
	}
}
