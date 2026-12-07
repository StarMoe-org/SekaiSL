using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillingRefundReceiveResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		

		[global::MessagePack.KeyAttribute("beforeRefundedRemaining")]
		public int beforeRefundedRemaining;

		[global::MessagePack.KeyAttribute("afterRefundedRemaining")]
		public int afterRefundedRemaining;

		[global::MessagePack.KeyAttribute("refundPaidJewelResult")]
		public string refundPaidJewelResult;

		

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
