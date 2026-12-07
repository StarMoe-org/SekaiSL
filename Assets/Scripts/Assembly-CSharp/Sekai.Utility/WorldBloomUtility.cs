namespace Sekai.Utility
{
	public static class WorldBloomUtility
	{
		public static string GetRankingValueText(long rank)
		{
			if (rank != 0L)
			{
				object[] array = new object[1];
				object obj = rank;
				if (obj != null)
				{
					array[0] = obj;
					return global::Sekai.WordingManager.GetFormat("FMT_RANKING", array);
				}
				array[0] = obj;
				return global::Sekai.WordingManager.GetFormat("FMT_RANKING", array);
			}
			return global::Sekai.WordingManager.Get("WORD_NONPARTICIPATION");
		}
	}
}
