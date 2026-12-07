using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAdRewardReceiveResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("userAdReward")]
		public UserAdReward userAdReward;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
