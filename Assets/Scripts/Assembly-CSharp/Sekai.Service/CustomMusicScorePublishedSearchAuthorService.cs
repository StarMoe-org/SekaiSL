using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;


namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedSearchAuthorService : ServiceBase
	{
		private readonly long _authorId;

		private bool _isAuthorNotFound;

		[global::JetBrains.Annotations.NotNullAttribute]
		private global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> _result;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.UserFriendProfile _authorProfile;

		public CustomMusicScorePublishedSearchAuthorService(long authorId)
		{
			_authorId = authorId;
			_isAuthorNotFound = false;
			_result = (global::Sekai.ApiData.UserCustomMusicScorePublishedResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<(global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> musicScores, global::Sekai.UserFriendProfile authorProfile)> ExecuteAsync(bool showLoadingIndicator = false)
		{
			status = Status.None;
			_isAuthorNotFound = false;
			global::Sekai.Api.GetUserCustomMusicScorePublishedSearchAuthorApi caller = new global::Sekai.Api.GetUserCustomMusicScorePublishedSearchAuthorApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, _authorId);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator), OverrideAPIErrorChangeHandler);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			if (!_isAuthorNotFound)
			{
				(global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>, global::Sekai.UserFriendProfile) result;
				try
				{
					Check();
					result = (_result, _authorProfile);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					result = ((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>(), null);
				}
				return result;
			}
			
		 return default; }

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_result = apiCore.Response.userCustomMusicScorePublishedList;
				_authorProfile = apiCore.Response.userCustomMusicScoreAuthorProfile;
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
			if (clientErrorInfo.Response.ErrorCode == "user_not_found")
			{
				_isAuthorNotFound = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}
	}
}
