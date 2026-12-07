using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveHighScoreReward : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("challengeLiveHighScoreRewardId")]
		public int challengeLiveHighScoreRewardId;

		[global::MessagePack.KeyAttribute("challengeLiveHighScoreStatus")]
		public string challengeLiveHighScoreStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		public ChallengeLiveStageStatus ChallengeLiveHighStageStatus { get; private set; }

		public UserChallengeLiveHighScoreReward()
		{
		}

		public UserChallengeLiveHighScoreReward(int characterId)
		{
			this.characterId = characterId;
			challengeLiveHighScoreStatus = ChallengeLiveStageStatus.in_progress.ToString();
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			ChallengeLiveHighStageStatus = global::CP.TextUtility.StringToEnum(challengeLiveHighScoreStatus, ChallengeLiveStageStatus.in_progress);
		}
	}
}
