using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInfoBillingReceiveResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("billingShopItemId")]
		public int billingShopItemId;

		[global::MessagePack.KeyAttribute("billingStatus")]
		public string billingStatus;

		

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
