using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertItemObtainMysekaiBlueprint : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiBlueprintType")]
		public string mysekaiConvertItemObtainMysekaiBlueprintType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
