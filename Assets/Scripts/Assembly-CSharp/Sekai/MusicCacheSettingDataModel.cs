namespace Sekai
{
	public class MusicCacheSettingDataModel
	{
		private const MusicCacheNumType DEFAULT_MUSIC_CACHE_NUM_TYPE = MusicCacheNumType.CacheNum2;

		private MusicCacheSettingData _settingData;

		public MusicCacheNumType CacheNumType => _settingData?.CacheNumType ?? MusicCacheNumType.CacheNum2;

		public bool Exists => _settingData != null;

		public int[] CachedMusicIds
		{
			get
			{
				MusicCacheSettingData settingData = _settingData;
				if (settingData != null)
				{
					int[] cachedMusicIds = settingData.CachedMusicIds;
					if (cachedMusicIds == null)
					{
						return new int[0];
					}
					return cachedMusicIds;
				}
				return new int[0];
			}
		}

		public MusicCacheSettingDataModel()
		{
			_settingData = MusicCacheSettingData.LoadFromStorage();
		}
	}
}
