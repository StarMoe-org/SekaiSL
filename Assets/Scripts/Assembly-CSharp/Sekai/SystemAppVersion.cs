using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class SystemAppVersion
	{
		[global::MessagePack.KeyAttribute("systemProfile")]
		public string systemProfile;

		[global::MessagePack.KeyAttribute("appVersion")]
		public string appVersion;

		[global::MessagePack.KeyAttribute("multiPlayVersion")]
		public string multiPlayVersion;

		[global::MessagePack.KeyAttribute("assetVersion")]
		public string assetVersion;

		[global::MessagePack.KeyAttribute("appVersionStatus")]
		public string appVersionStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSnapshot => appVersionStatus == "snapshot";
	}
}
