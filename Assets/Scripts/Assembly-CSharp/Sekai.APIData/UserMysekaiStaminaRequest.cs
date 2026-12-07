using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiStaminaRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiBoostStaminaRecoveryType")]
		public string mysekaiBoostStaminaRecoveryType;

		[global::MessagePack.KeyAttribute("userMysekaiStaminaRecoveryConsumeResources")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource> userMysekaiStaminaRecoveryConsumeResources;
	}
}
