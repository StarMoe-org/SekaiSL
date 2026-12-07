using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SystemFullResponse
	{
		[global::MessagePack.KeyAttribute("serverDate")]
		public long serverDate;

		[global::MessagePack.KeyAttribute("profile")]
		public string profile;

		[global::MessagePack.KeyAttribute("fixedFlg")]
		public bool fixedFlg;

		[global::MessagePack.KeyAttribute("timezone")]
		public string timezone;

		[global::MessagePack.KeyAttribute("appVersions")]
		public SystemAppVersion[] appVersions;
	}
}
