using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPresentAPIRequest
	{
		[global::MessagePack.KeyAttribute("presentIds")]
		public global::System.Collections.Generic.List<string> presentIds;
	}
}
