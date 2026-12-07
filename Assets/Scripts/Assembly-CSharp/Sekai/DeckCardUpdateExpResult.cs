using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DeckCardUpdateExpResult
	{
		[global::MessagePack.KeyAttribute("index")]
		public int index;

		[global::MessagePack.KeyAttribute("expResult")]
		public UpdateExpResult expResult;
	}
}
