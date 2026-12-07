using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkCondition : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionType")]
		public string mysekaiCharacterTalkConditionType;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionTypeValue")]
		public int mysekaiCharacterTalkConditionTypeValue;

		

		public MasterMysekaiFixture GetMasterFixture()
		{
			
			
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
