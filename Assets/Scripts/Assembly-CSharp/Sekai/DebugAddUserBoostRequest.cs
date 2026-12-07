using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugAddUserBoostRequest
	{
		[global::MessagePack.KeyAttribute("current")]
		public int current;

		[global::MessagePack.KeyAttribute("recoveryAt")]
		public long recoveryAt;
	}
}
