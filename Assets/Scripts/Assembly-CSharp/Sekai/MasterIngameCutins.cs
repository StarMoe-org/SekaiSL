using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameCutins
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicDifficulty")]
		public string musicDifficulty;

		[global::MessagePack.KeyAttribute("combo")]
		public int combo;
	}
}
