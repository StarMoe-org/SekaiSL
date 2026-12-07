using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;

namespace Sekai.Service
{
	public sealed class MusicScorePublishedDeleteService : ServiceBase
	{
		private readonly string _userCustomMusicScoreId;

		public MusicScorePublishedDeleteService(string userCustomMusicScoreId)
		{
			_userCustomMusicScoreId = userCustomMusicScoreId;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteAsync()
		{
			status = Status.None;
			global::Sekai.Api.DeleteUserCustomMusicScorePublishedApi caller = new global::Sekai.Api.DeleteUserCustomMusicScorePublishedApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, _userCustomMusicScoreId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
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

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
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

		private void OnInterruption()
		{
		}
	}
}
