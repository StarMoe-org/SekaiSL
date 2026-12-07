using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class RankLiveRankingDataService : ServiceBase
	{
		private global::Sekai.UserRankMatchRankingResponse response;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserRankMatchRankingResponse> Connect(int seasonId, global::Sekai.EventRankingAPIType type)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return response;
		}

		private void OnFinishedAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserRankMatchRankingResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				response = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}
	}
}
