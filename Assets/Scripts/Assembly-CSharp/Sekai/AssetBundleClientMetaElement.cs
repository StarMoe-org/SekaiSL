using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AssetBundleClientMetaElement
	{
		[global::MessagePack.KeyAttribute("lastAccess")]
		public long lastAccess;
	}
}
