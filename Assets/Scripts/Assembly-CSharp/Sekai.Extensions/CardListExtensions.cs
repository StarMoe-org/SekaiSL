namespace Sekai.Extensions
{
	public static class CardListExtensions
	{
		public static int GetDisplayIndex(this global::Sekai.CardList.FilterEpisode filterEpisode)
		{
			if ((uint)filterEpisode > 5u)
			{
				return (int)filterEpisode;
			}
			return filterEpisode switch
			{
				global::Sekai.CardList.FilterEpisode.All => 0, 
				global::Sekai.CardList.FilterEpisode.Unread => 1, 
				global::Sekai.CardList.FilterEpisode.FirstUnread => 1, 
				global::Sekai.CardList.FilterEpisode.LastUnread => 2, 
				global::Sekai.CardList.FilterEpisode.AlreadyRead => 3, 
				_ => 4, 
			};
		}
	}
}
