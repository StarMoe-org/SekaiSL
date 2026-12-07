using CP;

namespace Sekai
{
	public sealed class UserEpisodeStatusModel
	{
		private readonly UserEpisodeStatus _userEpisodeStatus;

		public StoryType StoryType { get; }

		public int EpisodeId => _userEpisodeStatus?.episodeId ?? 0;

		

		public bool IsNotSkipped
		{
			get
			{
				UserEpisodeStatus userEpisodeStatus = _userEpisodeStatus;
				if (userEpisodeStatus != null)
				{
					return userEpisodeStatus.isNotSkipped;
				}
				return false;
			}
		}

		public UserEpisodeStatusModel(int episodeId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetSpecialEpisodeStatus(episodeId))
		{
		}

		public UserEpisodeStatusModel(UserEpisodeStatus userEpisodeStatus)
		{
			_userEpisodeStatus = userEpisodeStatus;
			UserEpisodeStatus userEpisodeStatus2 = _userEpisodeStatus;
			
			if (userEpisodeStatus2 != null)
			{
				StoryType storyType = userEpisodeStatus2.StoryType;
				UserEpisodeStatus userEpisodeStatus3 = _userEpisodeStatus;
				StoryType = storyType;
				
			}
			else
			{
				StoryType = StoryType.unit_story;
				
			}
			
		}
	}
}
