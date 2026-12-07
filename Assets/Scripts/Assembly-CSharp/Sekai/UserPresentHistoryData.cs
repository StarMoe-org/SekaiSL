using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPresentHistoryData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("presentId")]
		public string presentId;

		[global::MessagePack.KeyAttribute("seq")]
		public long seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("resourceLevel")]
		public int resourceLevel;

		[global::MessagePack.KeyAttribute("resourceQuantity")]
		public int resourceQuantity;

		[global::MessagePack.KeyAttribute("receivedAt")]
		public long receivedAt;

		[global::MessagePack.KeyAttribute("reason")]
		public string reason;

		[global::MessagePack.IgnoreMemberAttribute]
		public UserResource UserResource { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ReceiveDate { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			int num = resourceId;
			string text = resourceType;
			int num2 = resourceLevel;
			int quantity = resourceQuantity;
			UserResource userResource = new UserResource();
			userResource.resourceId = num;
			userResource.resourceType = text;
			userResource.resourceLevel = num2;
			userResource.quantity = quantity;
			UserResource = userResource;
			ReceiveDate = TimeUtility.TimestampToDateTime(receivedAt);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
