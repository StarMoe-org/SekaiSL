using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameNoteJudgeTechnicalScore
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("liveType")]
		public string liveType;

		[global::MessagePack.KeyAttribute("ingameNoteJadgeType")]
		public string ingameNoteJadgeType;

		[global::MessagePack.KeyAttribute("score")]
		public int score;
	}
}
