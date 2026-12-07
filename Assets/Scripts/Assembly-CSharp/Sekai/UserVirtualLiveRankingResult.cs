using System.Collections.Generic;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveRankingResult : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLiveRankingStatus")]
		public string virtualLiveRankingStatus;

		[global::MessagePack.KeyAttribute("ownRanking")]
		public UserRanking ownRanking;

		[global::MessagePack.KeyAttribute("higherRankings")]
		public global::System.Collections.Generic.List<global::Sekai.UserRanking> higherRankings;

		[global::MessagePack.KeyAttribute("lowerRankings")]
		public global::System.Collections.Generic.List<global::Sekai.UserRanking> lowerRankings;

		[global::MessagePack.KeyAttribute("topRankings")]
		public global::System.Collections.Generic.List<global::Sekai.UserRanking> topRankings;

		[global::MessagePack.IgnoreMemberAttribute]
		public RankingStatus RankingStatus { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			RankingStatus = virtualLiveRankingStatus.TryGetEnum<RankingStatus>();
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
