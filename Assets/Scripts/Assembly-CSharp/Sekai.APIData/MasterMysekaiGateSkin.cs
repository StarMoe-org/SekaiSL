using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateSkin : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinType")]
		public string mysekaiGateSkinType;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinTypeId")]
		public int mysekaiGateSkinTypeId;

		[global::MessagePack.KeyAttribute("mysekaiGateMaterialGroupId")]
		public int mysekaiGateMaterialGroupId;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
