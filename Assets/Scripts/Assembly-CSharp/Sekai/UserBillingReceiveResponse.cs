using System.Collections.Generic;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillingReceiveResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("billingShopItemId")]
		public int billingShopItemId;

		[global::MessagePack.KeyAttribute("billingStatus")]
		public string billingStatus;

		[global::MessagePack.KeyAttribute("obtainUserResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainUserResources;

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public int HttpStatusCode { get; set; }

		public void SetErrorCode(string errorCode)
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
