using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiVisitSettingRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiRoomAcceptUserType")]
		public string mysekaiRoomAcceptUserType;

		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("kickoutTargetUserIds")]
		public global::System.Collections.Generic.List<long> kickoutTargetUserIds;
	}
}
