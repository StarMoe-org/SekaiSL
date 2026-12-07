using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillableLimitAgeAPIRequest
	{
		[global::MessagePack.KeyAttribute("userRegistration")]
		public UserRegistration userRegistration;
	}
}
