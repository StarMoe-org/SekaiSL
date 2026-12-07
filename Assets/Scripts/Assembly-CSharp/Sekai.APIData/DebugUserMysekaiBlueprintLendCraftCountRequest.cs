using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiBlueprintLendCraftCountRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiBlueprintTermId")]
		public int mysekaiBlueprintTermId;

		[global::MessagePack.KeyAttribute("craftCount")]
		public int craftCount;
	}
}
