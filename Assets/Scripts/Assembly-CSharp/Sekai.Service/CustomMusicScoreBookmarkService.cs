using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;


namespace Sekai.Service
{
	public sealed class CustomMusicScoreBookmarkService : ServiceBase
	{
		private bool _isNotFound;

		private bool _isDeleted;

		private bool _isBanned;

		private string _userCustomMusicScoreId;

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteAsync(string userCustomMusicScoreId)
		{
			_userCustomMusicScoreId = userCustomMusicScoreId;
			_isNotFound = false;
			_isDeleted = false;
			_isBanned = false;
			status = Status.None;
			global::Sekai.Api.PostUserCustomMusicScoreBookmarkApi caller = new global::Sekai.Api.PostUserCustomMusicScoreBookmarkApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, userCustomMusicScoreId);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay), OverrideAPIErrorChangeHandler);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			if (!_isNotFound)
			{
				if (!_isDeleted)
				{
					if (!_isBanned)
					{
						Check();
						return;
					}
					
					
				}
				
				
			}
			
			
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private void OnInterruption()
		{
			status = Status.Error;
		}

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			switch (clientErrorInfo.Response.ErrorCode)
			{
			case "custom_music_score_not_found":
				_isNotFound = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			case "custom_music_score_deleted":
				_isDeleted = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			case "custom_music_score_banned":
				_isBanned = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			default:
				return null;
			}
		}
	}
}
