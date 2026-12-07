using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class EventRankingDataService : ServiceBase
	{
		

		private global::Sekai.UserEventRankingResponse response;

		private global::Sekai.UserEventRankingBorderResponse _borderResponse;

		public EventRankingDataService(int eventId)
		{
			
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserEventRankingResponse> Connect(int eventId, global::Sekai.EventRankingAPIType type, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
			return response;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserEventRankingBorderResponse> GetEventRankingBorder(global::System.Threading.CancellationToken ct)
		{
			status = Status.None;
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
			return _borderResponse;
		}

		private void OnFinishedAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserEventRankingResponse> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				response = apiCore.Response;
			}
		}

		private void OnFinishedEventRankingBorderAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserEventRankingBorderResponse> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_borderResponse = apiCore.Response;
			}
		}
	}
}
