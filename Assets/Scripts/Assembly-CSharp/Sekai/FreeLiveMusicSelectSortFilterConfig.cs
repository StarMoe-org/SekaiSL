namespace Sekai
{
	public class FreeLiveMusicSelectSortFilterConfig : MusicSelectSortFilterConfigBase
	{
		protected sealed override void Load()
		{
			settingData = ApplicationLocalSettings.LoadFromStorage().FreeLiveMusicSelectSortFilterConfig;
			MusicSelectSortFilterSettingData musicSelectSortFilterSettingData = settingData;
			if (musicSelectSortFilterSettingData == null)
			{
				settingData = ((ApplicationLocalSettings)null).SetupMusicSelectSortFilterSettingData();
				musicSelectSortFilterSettingData = settingData;
			}
			MusicSelectClearFilterType clearFilterType = musicSelectSortFilterSettingData.ClearFilterType;
			musicSelectSortFilterSettingData.ClearFilterType = ((clearFilterType != MusicSelectClearFilterType.NotReleaseMaster) ? clearFilterType : MusicSelectClearFilterType.None);
		}

		public override void Save()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.FreeLiveMusicSelectSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
