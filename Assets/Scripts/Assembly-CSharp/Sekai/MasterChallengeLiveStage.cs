using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterChallengeLiveStage : IMasterChallengeLiveStage
	{
		public const int EX_STAGE_RANK = 101;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("nextStageChallengePoint")]
		public int nextStageChallengePoint;

		[global::MessagePack.KeyAttribute("completeStageResourceBoxId")]
		public int completeStageResourceBoxId;

		[global::MessagePack.KeyAttribute("completeStageCharacterExp")]
		public int completeStageCharacterExp;

		public int GetId()
		{
			return id;
		}

		public int GetRank()
		{
			return rank;
		}

		public int GetNextStageChallengePoint()
		{
			return nextStageChallengePoint;
		}

		public int GetCompleteStageResourceBoxId()
		{
			return completeStageResourceBoxId;
		}

		public int GetCompleteStageCharacterExp()
		{
			return completeStageCharacterExp;
		}
	}
}
