using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBirthdayPartyGatherRequest
	{
		[global::MessagePack.KeyAttribute("contents")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserBirthdayPartyGatherRequestContent> contents;
	}
}
