using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AssetBundleInfo
	{
		[global::MessagePack.KeyAttribute("version")]
		public string version;

		[global::MessagePack.KeyAttribute("bundles")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement> bundles;

		public AssetBundleInfo()
		{
			bundles = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>();
		}
	}
}
