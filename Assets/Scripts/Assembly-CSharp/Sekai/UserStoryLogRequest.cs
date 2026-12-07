using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryLogRequest
	{
		[global::MessagePack.KeyAttribute("noSkip")]
		public bool noSkip;

		[global::MessagePack.KeyAttribute("useSkip")]
		public bool useSkip;

		[global::MessagePack.KeyAttribute("autoFinish")]
		public bool autoFinish;

		[global::MessagePack.KeyAttribute("useAuto")]
		public bool useAuto;

		[global::MessagePack.KeyAttribute("fastForward")]
		public bool fastForward;

		[global::MessagePack.KeyAttribute("voice")]
		public bool voice;

		[global::MessagePack.KeyAttribute("numPages")]
		public int numPages;

		[global::MessagePack.KeyAttribute("continuousPlayStart")]
		public bool continuousPlayStart;

		[global::MessagePack.KeyAttribute("playMusicVideo")]
		public bool playMusicVideo;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName;

		[global::MessagePack.KeyAttribute("musicVideoNoSkip")]
		public bool musicVideoNoSkip;

		[global::MessagePack.KeyAttribute("userStoryMusicPlays")]
		public UserStoryMusicPlay[] userStoryMusicPlays;
	}
}
