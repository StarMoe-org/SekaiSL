using System.Collections.Generic;
using CP.Extensions;
using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterialExchangeSummary
	{
		public enum Category
		{
			None,
			master_crystal,
			master_piece,
			card_ticket,
			vocal_card_ticket,
			gacha_seal,
			common_ticket,
			home_exchange,
			mysekai_material_game_character
		}

		[global::MessagePack.KeyAttribute("id")]
		public int Id;

		[global::MessagePack.KeyAttribute("startAt")]
		public long StartAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long EndAt;

		[global::MessagePack.KeyAttribute("materialExchanges")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange> MaterialExchanges;

		[global::MessagePack.KeyAttribute("name")]
		public string Name;

		[global::MessagePack.KeyAttribute("exchangeCategory")]
		public string ExchangeCategory;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("materialExchangeType")]
		public string materialExchangeType = string.Empty;

		[global::MessagePack.KeyAttribute("notificationRemainHour")]
		public int notificationRemainHour;

		[global::MessagePack.KeyAttribute("materialExchangeDisplayResourceGroupId")]
		public int materialExchangeDisplayResourceGroupId;

		

		

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public Category ExchangeCategoryType => ExchangeCategory.TryGetEnum(Category.None);
	}
}
