using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHomeCardRequest
	{
		[global::MessagePack.KeyAttribute("slots")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserHomeCardSlotRequest> slots;

		[global::MessagePack.KeyAttribute("isDefaultDisplay")]
		public bool isDefaultDisplay;
	}
}
