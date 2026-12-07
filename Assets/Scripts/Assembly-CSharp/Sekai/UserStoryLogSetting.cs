using System.Collections.Generic;

namespace Sekai
{
	public sealed class UserStoryLogSetting
	{
		public int EpisodeId { get; set; }

		public StoryType Type { get; set; }

		public bool UseSkip { get; set; }

		public bool UseFastRead { get; set; }

		public bool AutoFinish { get; set; }

		public bool UseAuto { get; set; }

		public bool FastForward { get; set; }

		public bool Voice { get; set; }

		public int NumPages { get; set; }

		public bool playMusicVideo { get; set; }

		public int musicVocalId { get; set; }

		public MusicCategory musicCategoryName { get; set; }

		public bool musicVideoNoSkip { get; set; }

		public global::System.Collections.Generic.List<int> playedBackgroundMusicIds { get; set; }

		public bool ContinuousPlayStart { get; set; }
	}
}
