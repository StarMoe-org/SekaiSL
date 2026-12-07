using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameNoteJudges
	{
		public const string INGAME_NOTE_JADGE_TYPE_PERFECT = "perfect";

		public const string INGAME_NOTE_JADGE_TYPE_GREAT = "great";

		public const string INGAME_NOTE_JADGE_TYPE_GOOD = "good";

		public const string INGAME_NOTE_JADGE_TYPE_BAD = "bad";

		public const string INGAME_NOTE_JADGE_TYPE_MISS = "miss";

		public const string INGAME_NOTE_JADGE_TYPE_DEAD = "dead";

		public const string INGAME_NOTE_JADGE_TYPE_AUTO = "auto";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("ingameNoteJadgeType")]
		public string ingameNoteJadgeType;

		[global::MessagePack.KeyAttribute("scoreCoefficient")]
		public float scoreCoefficient;

		[global::MessagePack.KeyAttribute("damage")]
		public int damage;
	}
}
