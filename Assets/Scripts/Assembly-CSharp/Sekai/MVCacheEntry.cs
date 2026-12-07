using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MVCacheEntry
	{
		[global::MessagePack.KeyAttribute("MusicId")]
		public int MusicId { get; set; }

		[global::MessagePack.KeyAttribute("VariantId")]
		public int VariantId { get; set; }
	}
}
