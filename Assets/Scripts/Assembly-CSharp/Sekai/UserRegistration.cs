using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRegistration : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("signature")]
		public string signature;

		[global::MessagePack.KeyAttribute("platform")]
		public string platform;

		[global::MessagePack.KeyAttribute("deviceModel")]
		public string deviceModel;

		[global::MessagePack.KeyAttribute("operatingSystem")]
		public string operatingSystem;

		[global::MessagePack.KeyAttribute("registeredAt")]
		public ulong registeredAt;

		[global::MessagePack.KeyAttribute("yearOfBirth")]
		public int yearOfBirth;

		[global::MessagePack.KeyAttribute("monthOfBirth")]
		public int monthOfBirth;

		[global::MessagePack.KeyAttribute("dayOfBirth")]
		public int dayOfBirth;

		[global::MessagePack.KeyAttribute("age")]
		public int age;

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
