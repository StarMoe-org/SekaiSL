using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterialExchangeRelationParent
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("materialExchangeRelationChildren")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationChild> materialExchangeRelationChildren;
	}
}
