using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiTutorialTalk
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("lua")]
		public string lua;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetId")]
		public int mysekaiCharacterTalkTweetId;
	}
}
