using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBondsUpdateExpResult
	{
		[global::MessagePack.KeyAttribute("bondsGroupId")]
		public int bondsGroupId;

		[global::MessagePack.KeyAttribute("expResult")]
		public UpdateExpResult expResult;

		[global::MessagePack.KeyAttribute("grantedBondsRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> grantedBondsRewards;
	}
}
