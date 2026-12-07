using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchSeasonTierMusic
	{
		public class EqualityComparerByMusic : global::System.Collections.Generic.IEqualityComparer<global::Sekai.MasterRankMatchSeasonTierMusic>
		{
			public bool Equals(MasterRankMatchSeasonTierMusic x, MasterRankMatchSeasonTierMusic y)
			{
				if (x != y)
				{
					if (x == null)
					{
						return false;
					}
					if (y == null)
					{
						return false;
					}
					if (x.GetType() != y.GetType())
					{
						return false;
					}
					return x.musicDifficultyId == y.musicDifficultyId;
				}
				return true;
			}

			public int GetHashCode(MasterRankMatchSeasonTierMusic obj)
			{
				return obj.musicDifficultyId;
			}
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchSeasonId")]
		public int rankMatchSeasonId;

		[global::MessagePack.KeyAttribute("rankMatchTierId")]
		public int rankMatchTierId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartTime => TimeUtility.TimestampToDateTime(startAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime => TimeUtility.TimestampToDateTime(endAt);
	}
}
