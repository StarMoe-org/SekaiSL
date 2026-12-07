using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EditorAssetBundleInfo
	{
		[global::MessagePack.KeyAttribute("bundles")]
		public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>> bundles;

		[global::MessagePack.KeyAttribute("version")]
		public string version { get; set; }

		public EditorAssetBundleInfo()
		{
			bundles = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>>();
		}
	}
}
