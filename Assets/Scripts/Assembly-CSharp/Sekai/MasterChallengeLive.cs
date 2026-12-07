using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterChallengeLive
	{
		public const string CHALLNE_LIVE_TYPE_SOLO = "solo";

		public const string CHALLNE_LIVE_TYPE_DUO = "duo";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("playableCount")]
		public int playableCount;

		[global::MessagePack.KeyAttribute("challengeLiveDetails")]
		public ChallengeLiveDetail[] challengeLiveDetails;
	}
}
