namespace Sekai
{
	public abstract class MusicSelectLastConfigBase
	{
		protected MusicSelectLastSettingData settingData;

		protected ApplicationLocalSettings applicationLocalSettings;

		public MusicSelectLastSettingData SettingDataConfig
		{
			get
			{
				return settingData;
			}
			set
			{
				settingData = value;
			}
		}

		protected void Setup()
		{
			settingData = new MusicSelectLastSettingData();
		}

		public abstract void Load();

		public abstract void Save();
	}
}
