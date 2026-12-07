using System.Linq;
using CP;

namespace Sekai
{
	public class ChallengeLiveUtility
	{
		public static int GetRemainingCount()
		{
			MasterChallengeLive masterChallengeLive = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveMap().Values.FirstOrDefault();
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userChallengeLivePlayStatusMap.Values.Sum((UserChallengeLivePlayStatus x) => x.playCount);
			return global::CP.MathUtility.ClampMin(masterChallengeLive.playableCount - num, 0);
		}

		public static IMasterChallengeLiveStage GetMasterChallengeLiveStage(int characterId, int rank)
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CheckChallengeLivExStage(characterId, rank);
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (flag)
			{
				return instance.GetMasterChallengeLiveStageEx(characterId, rank);
			}
			return instance.GetMasterChallengeLiveStage(characterId, rank);
		}

		public static int GetChallengeLiveStageTotalPoint(int characterId, int rank, int currentStagePoint)
		{
			int num3;
			if (rank >= 2)
			{
				int num = 1;
				int num2 = 0;
				int nextStageChallengePoint;
				while (true)
				{
					nextStageChallengePoint = GetMasterChallengeLiveStage(characterId, num).GetNextStageChallengePoint();
					if (num + 1 == rank)
					{
						break;
					}
					num++;
					num2 = nextStageChallengePoint + num2;
				}
				num3 = nextStageChallengePoint + num2;
			}
			else
			{
				num3 = 0;
			}
			return num3 + currentStagePoint;
		}

		public static (int rank, int currentStagePoint) GetChallengeLiveStageRandAndCurrentPoint(int characterId, int totalStagePoint)
		{
			IMasterChallengeLiveStage masterChallengeLiveStage = GetMasterChallengeLiveStage(characterId, 1);
			int num = 0;
			int num2 = 1;
			while (true)
			{
				int nextStageChallengePoint = masterChallengeLiveStage.GetNextStageChallengePoint();
				if (nextStageChallengePoint + num > totalStagePoint)
				{
					break;
				}
				bool flag = masterChallengeLiveStage is MasterChallengeLiveStageEx;
				if (!flag || !flag)
				{
					num2++;
				}
				masterChallengeLiveStage = GetMasterChallengeLiveStage(characterId, num2);
				num = nextStageChallengePoint + num;
			}
			(int, int) tuple = default;
			return (rank: num2, currentStagePoint: totalStagePoint - num);
		}
	}
}
