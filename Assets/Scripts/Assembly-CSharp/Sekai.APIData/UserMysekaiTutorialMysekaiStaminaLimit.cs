using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiTutorialMysekaiStaminaLimit
	{
		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiStaminaLimitId")]
		public int mysekaiTutorialMysekaiStaminaLimitId;

		[global::MessagePack.KeyAttribute("usedStamina")]
		public int usedStamina;
	}
}
