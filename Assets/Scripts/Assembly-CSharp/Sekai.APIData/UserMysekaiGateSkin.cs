using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGateSkin
	{
		[global::MessagePack.KeyAttribute("mysekaiGateSkinIds")]
		public global::System.Collections.Generic.List<int> mysekaiGateSkinIds;
	}
}
