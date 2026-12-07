namespace Sekai
{
	public class OptionSystemSettingModel
	{
		public MusicCacheSettingDataModel MusicCacheSetting { get; private set; }

		public ClientConfigMusicCacheNumModel ClientConfigMusicCacheNumModel { get; }

		public OptionSystemSettingModel()
		{
			ClientConfigMusicCacheNumModel = new ClientConfigMusicCacheNumModel();
			MusicCacheSetting = new MusicCacheSettingDataModel();
		}

		public void SaveMusicCacheSettingData(MusicCacheNumType musicCacheNumType, int[] musicIds)
		{
			MusicCacheSettingData.SaveToStorage(musicCacheNumType, musicIds);
			MusicCacheSetting = new MusicCacheSettingDataModel();
		}
	}
}
