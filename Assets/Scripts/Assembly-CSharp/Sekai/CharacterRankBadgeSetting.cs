using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CharacterRankBadgeSetting
	{
		[global::MessagePack.KeyAttribute("BadgeSum")]
		public int BadgeSum { get; set; }

		[global::MessagePack.KeyAttribute("IsDisplay")]
		public bool IsDisplay { get; set; }
	}
}
