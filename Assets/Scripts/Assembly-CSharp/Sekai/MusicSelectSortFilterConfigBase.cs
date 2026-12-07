using System;

namespace Sekai
{
	public abstract class MusicSelectSortFilterConfigBase
	{
		protected MusicSelectSortFilterSettingData settingData;

		public MusicSelectSortFilterSettingData SettingDataConfig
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

		protected MusicSelectSortFilterConfigBase()
		{
			Setup();
			Load();
			OnLoaded();
		}

		private void Setup()
		{
			settingData = new MusicSelectSortFilterSettingData();
		}

		public bool IsFiltered()
		{
			MusicSelectSortFilterSettingData musicSelectSortFilterSettingData = settingData;
			if (musicSelectSortFilterSettingData.ClearFilterType == MusicSelectClearFilterType.None)
			{
				if (musicSelectSortFilterSettingData.MusicFilterType != MusicSelectMusicFilterType.None)
				{
					return true;
				}
				return musicSelectSortFilterSettingData.UnCheckedFilterMVTypes.Length != 0;
			}
			return true;
		}

		public void SetFilterType(MusicSelectClearFilterType clearFilterType, MusicSelectMusicFilterType musicFilterType, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
		{
			MusicSelectSortFilterSettingData musicSelectSortFilterSettingData = settingData;
			musicSelectSortFilterSettingData.UnCheckedFilterMVTypes = unCheckedFilterMVTypes;
			musicSelectSortFilterSettingData.ClearFilterType = clearFilterType;
			musicSelectSortFilterSettingData.MusicFilterType = musicFilterType;
		}

		public void SetSortType(MusicSelectSortType sortType)
		{
			settingData.SortType = sortType;
		}

		protected abstract void Load();

		private void OnLoaded()
		{
			MusicSelectSortFilterSettingData musicSelectSortFilterSettingData = settingData;
			if (musicSelectSortFilterSettingData.UnCheckedFilterMVTypes == null)
			{
				musicSelectSortFilterSettingData.UnCheckedFilterMVTypes = global::System.Array.Empty<MusicSelectMVFilterType>();
			}
		}

		public abstract void Save();
	}
}
