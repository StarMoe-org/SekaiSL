using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCharacterLiveUsageCount : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("characterLiveUsageType")]
		public string characterLiveUsageType;

		[global::MessagePack.KeyAttribute("usageCount")]
		public int usageCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public CharacterLiveUsageType CharacterLiveUsageType { get; private set; }

		public UserCharacterLiveUsageCount()
		{
		}

		public UserCharacterLiveUsageCount(int characterId, CharacterLiveUsageType characterLiveUsageType)
		{
			this.characterId = characterId;
			usageCount = 0;
			CharacterLiveUsageType = characterLiveUsageType;
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			CharacterLiveUsageType = global::CP.TextUtility.StringToEnum(characterLiveUsageType, CharacterLiveUsageType.leader);
		}
	}
}
