using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PlatformInheritResponse
	{
		[global::MessagePack.KeyAttribute("beforeUserGamedata")]
		public UserGamedata beforeUserGamedata;

		[global::MessagePack.KeyAttribute("afterUserGamedata")]
		public UserGamedata afterUserGamedata;

		[global::MessagePack.KeyAttribute("credential")]
		public string credential;

		[global::MessagePack.KeyAttribute("userEventDeviceTransferRestrict")]
		public UserRestrictInfo userEventDeviceTransferRestrict;
	}
}
