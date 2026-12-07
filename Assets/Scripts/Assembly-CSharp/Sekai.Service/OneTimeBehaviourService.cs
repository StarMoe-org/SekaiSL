using System;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public sealed class OneTimeBehaviourService : ServiceBase
	{
		private readonly global::Sekai.OneTimeBehaviorType _oneTimeBehaviorType;

		public OneTimeBehaviourService(global::Sekai.OneTimeBehaviorType oneTimeBehaviorType)
		{
			status = Status.None;
			_oneTimeBehaviorType = oneTimeBehaviorType;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteAsync()
		{
			global::Sekai.PostUserOneTimeBehaviorApi caller = new global::Sekai.PostUserOneTimeBehaviorApi(_oneTimeBehaviorType);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruptionAPI, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			bool result;
			try
			{
				Check();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = false;
				return result;
			}
			result = true;
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				status = Status.Success;
			}
		}

		private void OnInterruptionAPI()
		{
			status = Status.Error;
		}
	}
}
