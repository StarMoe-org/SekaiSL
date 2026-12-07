using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AppInfoResponse
	{
		[global::MessagePack.KeyAttribute("domain")]
		public string domain;

		[global::MessagePack.KeyAttribute("profile")]
		public string profile;

		[global::MessagePack.KeyAttribute("assetbundleHostHash")]
		public string assetbundleHostHash;
	}
}
