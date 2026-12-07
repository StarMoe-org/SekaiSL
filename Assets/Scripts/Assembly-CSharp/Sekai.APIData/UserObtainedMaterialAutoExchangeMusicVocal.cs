using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserObtainedMaterialAutoExchangeMusicVocal
	{
		[global::MessagePack.KeyAttribute("consumedUserMaterialId")]
		public int consumedUserMaterialId;

		[global::MessagePack.KeyAttribute("obtainedUserResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedUserResources;
	}
}
