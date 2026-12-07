using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterialExchangeRelationChild
	{
		[global::MessagePack.KeyAttribute("materialExchangeId")]
		public int materialExchangeId;

		[global::MessagePack.KeyAttribute("materialExchangeCostGroupId")]
		public int materialExchangeCostGroupId;
	}
}
