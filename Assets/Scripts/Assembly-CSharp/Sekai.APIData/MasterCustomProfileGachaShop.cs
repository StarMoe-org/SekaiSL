using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomProfileGachaShop
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("customProfileGachaTabParentId")]
		public int customProfileGachaTabParentId;

		[global::MessagePack.KeyAttribute("releasedYear")]
		public int releasedYear;

		[global::MessagePack.KeyAttribute("customProfileGachaShopGameCharacters")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCustomProfileGachaShopGameCharacter> customProfileGachaShopGameCharacters;
	}
}
