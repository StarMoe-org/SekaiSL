using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicSelectSortFilterSettingData
	{
		[global::MessagePack.KeyAttribute("ClearFilterType")]
		public MusicSelectClearFilterType ClearFilterType { get; set; }

		[global::MessagePack.KeyAttribute("SortType")]
		public MusicSelectSortType SortType { get; set; }

		[global::MessagePack.KeyAttribute("UnCheckedFilterMVTypes")]
		public MusicSelectMVFilterType[] UnCheckedFilterMVTypes { get; set; }

		[global::MessagePack.KeyAttribute("MusicFilterType")]
		public MusicSelectMusicFilterType MusicFilterType { get; set; }
	}
}
