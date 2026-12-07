using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserOneTimeBehavior : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("oneTimeBehaviorType")]
		public string oneTimeBehaviorType;

		[global::MessagePack.IgnoreMemberAttribute]
		public OneTimeBehaviorType OneTimeBehaviorType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			OneTimeBehaviorType = global::CP.TextUtility.StringToEnum(oneTimeBehaviorType, OneTimeBehaviorType.challenge_live_character_force_release);
		}
	}
}
