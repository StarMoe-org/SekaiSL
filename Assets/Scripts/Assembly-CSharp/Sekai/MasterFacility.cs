using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterFacility
	{
		public const string FACILITY_TYPE_SKILL_PRACTICE = "skill_practice";

		public const string FACILITY_TYPE_CHALLENGE_LIVE = "challenge_live";

		public const string FACILITY_TYPE_RANK_MATCH = "rank_match";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("facilityType")]
		public string facilityType;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("andReleaseConditionId")]
		public int andReleaseConditionId;
	}
}
