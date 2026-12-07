using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLiveResultCharacterRequest
	{
		[global::MessagePack.KeyAttribute("liveResultCharacterArchiveVoiceGroupId")]
		public int LiveResultCharacterArchiveVoiceGroupId;

		[global::MessagePack.KeyAttribute("liveType")]
		public string LiveType;

		[global::MessagePack.KeyAttribute("userLiveId")]
		public string UserLiveId;
	}
}
