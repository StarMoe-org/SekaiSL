namespace Sekai
{
	public abstract class SortFilterConfigBase
	{
		protected SortFilterSettingData settingData;

		protected ApplicationLocalSettings applicationLocalSettings;

		public SortFilterSettingData SettingDataConfig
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
			settingData = new SortFilterSettingData();
		}

		public abstract void Load();

		public abstract void Save();
	}
}
