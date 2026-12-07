using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugClearMusicsRequest
	{
		[global::MessagePack.KeyAttribute("musicFrom")]
		public int musicFrom;

		[global::MessagePack.KeyAttribute("musicTo")]
		public int musicTo;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("isFullCombo")]
		public bool isFullCombo;

		[global::MessagePack.KeyAttribute("isFullPerfect")]
		public bool isFullPerfect;
	}
}
