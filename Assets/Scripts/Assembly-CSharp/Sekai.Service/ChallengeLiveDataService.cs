using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class ChallengeLiveDataService : ServiceBase
	{
		public global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserChallengeLiveReceiveSelectRewardResponse> Param { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask SelectReward(int selectRewardId)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishedAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserChallengeLiveReceiveSelectRewardResponse> param)
		{
			Param = param;
			Status status;
			if (param.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = param.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}
	}
}
