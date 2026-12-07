using System;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBillingShopItem : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("billingShopItemType")]
		public string billingShopItemType;

		[global::MessagePack.KeyAttribute("billingProductGroupId")]
		public int billingProductGroupId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("bonusResourceBoxId")]
		public int? bonusResourceBoxId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("billableLimitType")]
		public string billableLimitType;

		[global::MessagePack.KeyAttribute("billableLimitValue")]
		public int billableLimitValue;

		[global::MessagePack.KeyAttribute("billableLimitResetIntervalType")]
		public string billableLimitResetIntervalType;

		[global::MessagePack.KeyAttribute("billableLimitResetIntervalValue")]
		public int billableLimitResetIntervalValue;

		[global::MessagePack.KeyAttribute("label")]
		public string label;

		[global::MessagePack.KeyAttribute("livePoint")]
		public int livePoint;

		[global::MessagePack.KeyAttribute("purchaseOption")]
		public string purchaseOption;

		[global::MessagePack.KeyAttribute("saleType")]
		public string saleType;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartDateTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndDateTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public SaleType SaleType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public BillableLimitType LimitType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public BillableLimitResetIntervalType ResetIntervalType { get; private set; }

		

		public bool IsWithinTime(long currentTime)
		{
			long num = startAt;
			long num2 = endAt;
			if (num != 0L || num2 != 0L)
			{
				return TimeUtility.IsWithinTime(currentTime, num, num2);
			}
			return true;
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(startAt);
			long timestamp = endAt;
			StartDateTime = dateTime;
			EndDateTime = TimeUtility.TimestampToDateTime(timestamp);
			LimitType = billableLimitType.TryGetEnum<BillableLimitType>();
			ResetIntervalType = billableLimitResetIntervalType.TryGetEnum<BillableLimitResetIntervalType>();
			
			SaleType = saleType.TryGetEnum<SaleType>();
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
