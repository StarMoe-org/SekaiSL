using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AssetBundleClientMetaInfo
	{
		[global::MessagePack.KeyAttribute("lastAccess")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement> metaMap;

		[global::MessagePack.KeyAttribute("lastCheckDate")]
		public long lastCheckDate;
	}
}
