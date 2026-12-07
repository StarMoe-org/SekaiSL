using CP;
using Sekai.Extensions;

namespace Sekai
{
	public static class UserStoryLogSettingExtensions
	{
		public static void RegisterPlayedEpisodeBackgroundMusicMasters(this UserStoryLogSetting self, int episodeId, StoryType storyType)
		{
			self.playedBackgroundMusicIds.Clear();
			MasterEpisodeBackgroundMusic[] masterEpisodeBackgroundMusics = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeBackgroundMusics(episodeId, storyType);
			if (masterEpisodeBackgroundMusics.IsNullOrEmpty() || masterEpisodeBackgroundMusics.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterEpisodeBackgroundMusic masterEpisodeBackgroundMusic = masterEpisodeBackgroundMusics[(nint)num];
				self.playedBackgroundMusicIds.Add(masterEpisodeBackgroundMusic.backgroundMusicId);
				if (num2 + 1 >= masterEpisodeBackgroundMusics.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
