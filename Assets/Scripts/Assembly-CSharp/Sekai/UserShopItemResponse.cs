using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserShopItemResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("userBillingShopItems")]
		public global::System.Collections.Generic.List<global::Sekai.UserShopItemData> userBillingShopItems;

		[global::MessagePack.KeyAttribute("now")]
		public long now;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ServerDateTime { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			ServerDateTime = TimeUtility.TimestampToDateTime(now);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
