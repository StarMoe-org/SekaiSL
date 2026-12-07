using Cysharp.Threading.Tasks;
using Sekai.Extensions;

namespace Sekai.Service
{
	public class HonorMissionDataService : ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask StampUseHistory(bool isClear = false)
		{
			status = Status.None;
			if (!global::Sekai.StampUtility.GetUserStampUseHistory().IsNullOrEmpty())
			{
				
				
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
				Check();
				if (isClear)
				{
					global::Sekai.StampUtility.ClearUserStampUseHistory();
				}
			}
		}

		private void OnFinishStampUseAPI(global::Sekai.APICore<global::Sekai.UserStampUseHistoryRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}
	}
}
