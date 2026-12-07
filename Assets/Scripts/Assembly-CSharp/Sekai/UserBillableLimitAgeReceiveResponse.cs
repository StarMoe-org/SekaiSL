using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillableLimitAgeReceiveResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("billableLimitAgeType")]
		public string billableLimitAgeType;

		[global::MessagePack.IgnoreMemberAttribute]
		public BillableLimitAgeType AgeStatus { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			AgeStatus = billableLimitAgeType.TryGetEnum(BillableLimitAgeType.undefined);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
