using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLivePlayStatus
	{
		[global::MessagePack.KeyAttribute("userChallengeLiveId")]
		public string userChallengeLiveId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("musicVoiceId")]
		public int musicVoiceId;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("liveStatus")]
		public string liveStatus;

		[global::MessagePack.KeyAttribute("playCount")]
		public int playCount;

		[global::MessagePack.KeyAttribute("playStartAt")]
		public long playStartAt;

		[global::MessagePack.KeyAttribute("playEndAt")]
		public long playEndAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public LiveStatus LiveStatus => global::CP.TextUtility.StringToEnum(liveStatus, LiveStatus.cleared);

		public UserChallengeLivePlayStatus()
		{
		}

		public UserChallengeLivePlayStatus(int characterId)
		{
			this.characterId = characterId;
			userChallengeLiveId = string.Empty;
			playCount = 0;
		}
	}
}
