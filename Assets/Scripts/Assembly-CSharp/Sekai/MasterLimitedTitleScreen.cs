using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLimitedTitleScreen
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("priority")]
		public int priority;

		[global::MessagePack.KeyAttribute("downloadStartAt")]
		public long downloadStartAt;

		[global::MessagePack.KeyAttribute("downloadEndAt")]
		public long downloadEndAt;

		[global::MessagePack.KeyAttribute("displayStartAt")]
		public long displayStartAt;

		[global::MessagePack.KeyAttribute("displayEndAt")]
		public long displayEndAt;

		[global::MessagePack.KeyAttribute("bgAssetbundleName")]
		public string bgAssetbundleName;

		[global::MessagePack.KeyAttribute("logoAssetbundleName")]
		public string logoAssetbundleName;

		[global::MessagePack.KeyAttribute("bgmAssetbundleName")]
		public string bgmAssetbundleName;

		[global::MessagePack.KeyAttribute("startEffectAssetbundleName")]
		public string startEffectAssetbundleName;
	}
}
