using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicSelectLastSettingData
	{
		[global::MessagePack.KeyAttribute("MusicId")]
		public int MusicId { get; set; }

		[global::MessagePack.KeyAttribute("DifficultyType")]
		public MusicDifficulty DifficultyType { get; set; }

		[global::MessagePack.KeyAttribute("CategoryTabType")]
		public CategoryTabType CategoryTabType { get; set; }

		[global::MessagePack.KeyAttribute("MusicSelectViewMode")]
		public MusicListViewMode MusicSelectViewMode { get; set; }
	}
}
