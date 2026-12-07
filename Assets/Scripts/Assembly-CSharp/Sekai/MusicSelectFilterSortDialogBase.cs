namespace Sekai
{
	public class MusicSelectFilterSortDialogBase : Common2ButtonDialog
	{
		public struct SettingData
		{
			public MusicSelectClearFilterType ClearFilterType { get; set; }

			public MusicSelectSortType SortType { get; set; }

			public MusicSelectMVFilterType[] UnCheckedFilterMVTypes { get; set; }

			public MusicSelectMusicFilterType MusicFilterType { get; set; }
		}

		protected SettingData data;

		public SettingData SettingResult => data;
	}
}
