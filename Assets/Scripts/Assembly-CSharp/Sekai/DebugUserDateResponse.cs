using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserDateResponse
	{
		[global::MessagePack.KeyAttribute("debugDate")]
		public long debugDate;

		[global::MessagePack.KeyAttribute("fixedFlg")]
		public bool fixedFlg;
	}
}
