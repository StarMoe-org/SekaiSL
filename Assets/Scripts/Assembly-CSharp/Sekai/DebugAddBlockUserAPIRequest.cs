using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugAddBlockUserAPIRequest
	{
		[global::MessagePack.KeyAttribute("createBlockNum")]
		public int createBlockNum;
	}
}
