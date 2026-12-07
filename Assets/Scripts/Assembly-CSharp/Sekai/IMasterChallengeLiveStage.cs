namespace Sekai
{
	public interface IMasterChallengeLiveStage
	{
		int GetId();

		int GetRank();

		int GetNextStageChallengePoint();

		int GetCompleteStageResourceBoxId();

		int GetCompleteStageCharacterExp();
	}
}
