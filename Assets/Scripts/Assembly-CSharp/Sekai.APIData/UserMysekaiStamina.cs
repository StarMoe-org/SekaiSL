using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiStamina
	{
		[global::MessagePack.KeyAttribute("normalStamina")]
		public int normalStamina;

		[global::MessagePack.KeyAttribute("enhanceStamina")]
		public int enhanceStamina;

		[global::MessagePack.KeyAttribute("boostStamina")]
		public int boostStamina;
	}
}
