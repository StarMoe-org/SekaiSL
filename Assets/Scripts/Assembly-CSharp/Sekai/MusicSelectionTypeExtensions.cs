namespace Sekai
{
	public static class MusicSelectionTypeExtensions
	{
		public static bool IsEach(this MusicSelectionType t)
		{
			return t == MusicSelectionType.each;
		}

		public static bool IsHost(this MusicSelectionType t)
		{
			return t == MusicSelectionType.host;
		}

		public static bool IsRandom(this MusicSelectionType t)
		{
			return t == MusicSelectionType.random;
		}
	}
}
