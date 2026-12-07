using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventMission
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("eventMissionSelectableRewardGroupId")]
		public int eventMissionSelectableRewardGroupId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("eventMissionType")]
		public string eventMissionType;

		[global::MessagePack.KeyAttribute("eventMissionCategory")]
		public string eventMissionCategory;

		[global::MessagePack.KeyAttribute("requirement1")]
		public int requirement1;

		[global::MessagePack.KeyAttribute("requirement2")]
		public int requirement2;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("rewards")]
		public MasterMissionReward[] rewards;

		
	}
}
