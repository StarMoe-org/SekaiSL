using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiRankObtainedExp : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiRankObtainedExpType")]
		public string mysekaiRankObtainedExpType;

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
