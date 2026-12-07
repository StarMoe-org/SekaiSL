using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveWaitingRoomLogRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveLobbyAccessType")]
		public string virtualLiveLobbyAccessType;

		[global::MessagePack.KeyAttribute("userVirtualLiveLobbyAction")]
		public UserVirtualLiveLobbyAction userVirtualLiveLobbyAction;

		[global::MessagePack.KeyAttribute("virtualLiveTransactionId")]
		public string virtualLiveTransactionId;

		[global::MessagePack.KeyAttribute("virtualLiveRoomId")]
		public string virtualLiveRoomId;

		[global::MessagePack.KeyAttribute("virtualLivePlatformName")]
		public string virtualLivePlatformName;

		[global::MessagePack.KeyAttribute("isPrivate")]
		public bool isPrivate;
	}
}
