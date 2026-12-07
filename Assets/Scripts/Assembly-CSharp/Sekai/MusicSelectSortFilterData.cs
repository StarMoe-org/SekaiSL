namespace Sekai
{
	public class MusicSelectSortFilterData
	{
		internal MusicSelectSortFilterConfigBase _config;

		private bool _enableExistCustomMusicScoreFilter;

		public MusicSelectClearFilterType ClearFilterType => _config.SettingDataConfig.ClearFilterType;

		public MusicSelectMusicFilterType MusicFilterType => _config.SettingDataConfig.MusicFilterType;

		public MusicSelectMVFilterType[] UnCheckedFilterMVTypes => _config.SettingDataConfig.UnCheckedFilterMVTypes;

		public string FreeWordFilterSetting { get; private set; } = string.Empty;

		public bool IsFilteredFreeWord => !string.IsNullOrEmpty(FreeWordFilterSetting);

		public MusicSelectSortType SortType => _config.SettingDataConfig.SortType;

		public bool EnableExistCustomMusicScoreFilter => _enableExistCustomMusicScoreFilter;

		public MusicSelectSortFilterData(MusicSelectSortFilterConfigBase config)
		{
			_config = config;
		}

		public bool IsFiltered()
		{
			if (_config.IsFiltered())
			{
				return true;
			}
			return !string.IsNullOrEmpty(FreeWordFilterSetting);
		}

		public void SetFilterType(MusicSelectClearFilterType clearFilterType, MusicSelectMusicFilterType musicFilterType, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
		{
			_config.SetFilterType(clearFilterType, musicFilterType, unCheckedFilterMVTypes);
		}

		public void SetFilterType(MusicSelectFilterSortDialogBase.SettingData settingData)
		{
			_config.SetFilterType(settingData.ClearFilterType, settingData.MusicFilterType, settingData.UnCheckedFilterMVTypes);
		}

		public void SetSortType(MusicSelectSortType sortType)
		{
			_config.SetSortType(sortType);
		}

		public void SetFreeWordFilterSetting(string freeWord)
		{
			FreeWordFilterSetting = freeWord;
		}

		public void SetEnableExistCustomMusicScore(bool enable)
		{
			_enableExistCustomMusicScoreFilter = enable;
			if (!enable && MusicFilterType == MusicSelectMusicFilterType.ExistCustomScore)
			{
				MusicSelectClearFilterType clearFilterType = ClearFilterType;
				MusicSelectMVFilterType[] unCheckedFilterMVTypes = UnCheckedFilterMVTypes;
				_config.SetFilterType(clearFilterType, MusicSelectMusicFilterType.None, unCheckedFilterMVTypes);
			}
		}

		public void Save()
		{
			_config.Save();
		}
	}
}
