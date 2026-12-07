using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiBlueprintTerm : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintId")]
		public int mysekaiBlueprintId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTermTabType")]
		public string mysekaiBlueprintTermTabType;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTermMysekaiMaterialCostGroupId")]
		public int mysekaiBlueprintTermMysekaiMaterialCostGroupId;

		[global::MessagePack.KeyAttribute("craftLimit")]
		public int craftLimit;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			if (!string.IsNullOrEmpty(mysekaiBlueprintTermTabType))
			{
				
			}
		}
	}
}
