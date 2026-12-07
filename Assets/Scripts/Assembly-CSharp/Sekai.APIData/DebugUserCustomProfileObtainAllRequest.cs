using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserCustomProfileObtainAllRequest
	{
		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
