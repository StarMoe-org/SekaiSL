using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardMasterLessonResponse
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class UserMasterLessonReward
		{
			[global::MessagePack.KeyAttribute("masterLessonRewardId")]
			public int masterLessonRewardId;

			[global::MessagePack.KeyAttribute("obtainRewards")]
			public UserResource[] obtainRewards;
		}

		[global::MessagePack.KeyAttribute("obtainedRewards")]
		public UserMasterLessonReward[] obtainedRewards;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
