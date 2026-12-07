using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterChallengeLiveStageEx : IMasterChallengeLiveStage
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("fromRank")]
		public int fromRank;

		[global::MessagePack.KeyAttribute("toRank")]
		public int toRank;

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
			return toRank;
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
