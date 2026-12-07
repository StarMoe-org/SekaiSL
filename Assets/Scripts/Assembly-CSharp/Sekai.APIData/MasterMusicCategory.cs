using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicCategory
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicAssetVariantId")]
		public int musicAssetVariantId;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName;

		[global::MessagePack.KeyAttribute("publishedAt")]
		public long publishedAt;
	}
}
