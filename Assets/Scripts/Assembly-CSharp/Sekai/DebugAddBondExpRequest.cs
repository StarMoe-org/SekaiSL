using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugAddBondExpRequest
	{
		[global::MessagePack.KeyAttribute("bondsGroupId")]
		public int bondsGroupId;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;
	}
}
