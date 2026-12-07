using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLiveCharacterArchiveVoiceLiveResultRequest
	{
		[global::MessagePack.KeyAttribute("liveResultCharacterArchiveVoiceGroupId")]
		public int liveResultCharacterArchiveVoiceGroupId;

		[global::MessagePack.KeyAttribute("liveType")]
		public string liveType;

		[global::MessagePack.KeyAttribute("userLiveId")]
		public string userLiveId;
	}
}
