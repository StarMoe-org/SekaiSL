using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCollectionShopTab
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("collectionShopTabType")]
		public string collectionShopTabType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		
	}
}
