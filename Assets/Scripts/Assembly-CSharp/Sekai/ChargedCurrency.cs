using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ChargedCurrency
	{
		[global::MessagePack.KeyAttribute("paid")]
		public int paid;

		[global::MessagePack.KeyAttribute("free")]
		public int free;

		[global::MessagePack.KeyAttribute("paidUnitPrices")]
		public global::System.Collections.Generic.List<global::Sekai.UserGamedata.PaidUnitPrice> paidUnitPrices;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Total => paid + free;
	}
}
