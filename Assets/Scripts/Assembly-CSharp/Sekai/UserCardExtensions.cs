namespace Sekai
{
	public static class UserCardExtensions
	{
		public static UserCardEpisode UserCardEpisodeFirst(this UserCard self)
		{
			if (self != null)
			{
				UserCardEpisode[] episodes = self.episodes;
				if (episodes == null)
				{
					return new UserCardEpisode();
				}
				int value = episodes.Length;
				int? num = null;
				if (new int?(value).GetValueOrDefault() <= 0)
				{
					return new UserCardEpisode();
				}
				return self.episodes[0];
			}
			return new UserCardEpisode();
		}

		public static UserCardEpisode UserCardEpisodeSecond(this UserCard self)
		{
			if (self != null)
			{
				UserCardEpisode[] episodes = self.episodes;
				if (episodes == null)
				{
					return new UserCardEpisode();
				}
				int value = episodes.Length;
				int? num = null;
				if (new int?(value).GetValueOrDefault() <= 1)
				{
					return new UserCardEpisode();
				}
				return self.episodes[1];
			}
			return new UserCardEpisode();
		}

		public static bool IsSkipOrFast(this UserCard self)
		{
			
			
		 return default; }

		
	}
}
