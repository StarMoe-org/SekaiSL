using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserObtainedMaterialAutoExchangeMusicVocal
	{
		[global::MessagePack.KeyAttribute("consumedUserMaterialId")]
		public int consumedUserMaterialId;

		[global::MessagePack.KeyAttribute("obtainedUserResources")]
		public UserResource[] obtainedUserResources;
	}
}
