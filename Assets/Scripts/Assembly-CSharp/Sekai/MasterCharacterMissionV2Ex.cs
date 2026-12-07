using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterCharacterMissionV2Ex : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterMissionExType")]
		public string characterMissionExType;

		[global::MessagePack.KeyAttribute("characterMissionType")]
		public string characterMissionType;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			
		}
	}
}
