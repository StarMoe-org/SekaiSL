using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveCharacter : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("virtualLivePerformanceType")]
		public string virtualLivePerformanceType;

		[global::MessagePack.KeyAttribute("subGameCharacter2dId")]
		public int subGameCharacter2dId;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsRelateSubGameCharacter { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			IsRelateSubGameCharacter = subGameCharacter2dId != 0;
		}
	}
}
