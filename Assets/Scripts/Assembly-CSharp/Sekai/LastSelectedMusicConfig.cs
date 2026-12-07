namespace Sekai
{
	public class LastSelectedMusicConfig : MusicSelectLastConfigBase
	{
		public LastSelectedMusicConfig()
		{
			Setup();
			Load();
		}

		public sealed override void Load()
		{
			applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			settingData = applicationLocalSettings.MusicSelectLastFreeLiveSettingConfig;
		}

		public override void Save()
		{
			applicationLocalSettings.MusicSelectLastFreeLiveSettingConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
