using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiNormalMissionRewardRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiNormalMissionIds")]
		public global::System.Collections.Generic.List<int> mysekaiNormalMissionIds;
	}
}
