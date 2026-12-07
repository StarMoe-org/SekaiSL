using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiRefreshRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestRefreshTypes")]
		public global::System.Collections.Generic.List<string> mysekaiSiteHarvestRefreshTypes;
	}
}
