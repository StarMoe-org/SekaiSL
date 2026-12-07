using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;

namespace Sekai.Service
{
	public sealed class ReadCustomMusicScoreBanInfoService : ServiceBase
	{
		private readonly string _userCustomMusicScoreId;

		public ReadCustomMusicScoreBanInfoService(string userCustomMusicScoreId)
		{
			_userCustomMusicScoreId = userCustomMusicScoreId;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteAsync()
		{
			status = Status.None;
			global::Sekai.Api.PatchUserCustomMusicScorePublishedBanMessageApi caller = new global::Sekai.Api.PatchUserCustomMusicScorePublishedBanMessageApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, _userCustomMusicScoreId);
			try
			{
				global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				status = Status.Error;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			bool result;
			try
			{
				Check();
			}
			catch (global::System.Exception exception2)
			{
				global::CP.LogUtility.LogException(exception2);
				result = false;
				return result;
			}
			result = true;
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			status = Status.Error;
		}
	}
}
