using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;


namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedSearchByIdService : ServiceBase
	{
		private readonly string _userCustomMusicScoreId;

		private bool _isNotFound;

		private bool _isDeleted;

		private bool _isBanned;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.ApiData.UserCustomMusicScorePublishedResponse _result;

		public CustomMusicScorePublishedSearchByIdService(string userCustomMusicScoreId)
		{
			_userCustomMusicScoreId = userCustomMusicScoreId;
			_result = null;
			_isNotFound = false;
			_isDeleted = false;
			_isBanned = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> ExecuteAsync(bool showLoadingIndicator = false)
		{
			status = Status.None;
			global::Sekai.Api.GetUserCustomMusicScorePublishedSearchIdApi caller = new global::Sekai.Api.GetUserCustomMusicScorePublishedSearchIdApi(_userCustomMusicScoreId);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator), OverrideAPIErrorChangeHandler);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			if (!_isNotFound)
			{
				if (!_isDeleted)
				{
					if (!_isBanned)
					{
						Check();
						return _result;
					}
					
					
				}
				
				
			}
			
			
		 return default; }

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse response = apiCore.Response;
				if (response != null)
				{
					global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScoreInfoJson = response.userCustomMusicScoreInfoJson;
					if (userCustomMusicScoreInfoJson != null)
					{
						_result = userCustomMusicScoreInfoJson;
						return;
					}
					global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublishedResponseJson = response.customMusicScoreOfficialCreatorPublishedResponseJson;
					if (customMusicScoreOfficialCreatorPublishedResponseJson == null)
					{
						_result = null;
					}
					else
					{
						_result = CustomMusicScorePublishedListResult.ConvertOfficialToUserResponse(customMusicScoreOfficialCreatorPublishedResponseJson);
					}
				}
				else
				{
					_result = null;
				}
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private void OnInterruption()
		{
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
