namespace Sekai
{
	public class ChallengeLiveMusicSelectSortFilterConfig : MusicSelectSortFilterConfigBase
	{
		protected sealed override void Load()
		{
			settingData = ApplicationLocalSettings.LoadFromStorage().ChallengeLiveMusicSelectSortFilterConfig;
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
			applicationLocalSettings.ChallengeLiveMusicSelectSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
