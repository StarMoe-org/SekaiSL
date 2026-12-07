using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class EventBreakTimeDataService : ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask LoadEventBreakTimeData(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
		}

		private void OnFinishedAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
		}
	}
}
