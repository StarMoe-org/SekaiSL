using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomMusicScoreDifficultyPlayLevel
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("minPlayLevel")]
		public int minPlayLevel;

		[global::MessagePack.KeyAttribute("maxPlayLevel")]
		public int maxPlayLevel;
	}
}
