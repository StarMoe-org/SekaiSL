using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AnotherUserMusicDifficultyClearCount
	{
		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("liveClear")]
		public int liveClear;

		[global::MessagePack.KeyAttribute("fullCombo")]
		public int fullCombo;

		[global::MessagePack.KeyAttribute("allPerfect")]
		public int allPerfect;
	}
}
