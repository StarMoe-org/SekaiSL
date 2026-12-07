using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class PostStoreAccountInheritAPIResponse
	{
		[global::MessagePack.KeyAttribute("afterUserGamedata")]
		public UserGamedata afterUserGamedata;

		[global::MessagePack.KeyAttribute("credential")]
		public string credential;

		[global::MessagePack.KeyAttribute("userEventDeviceTransferRestrict")]
		public UserRestrictInfo userEventDeviceTransferRestrict;
	}
}
