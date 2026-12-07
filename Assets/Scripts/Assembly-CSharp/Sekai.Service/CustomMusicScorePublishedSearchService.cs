using System;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedSearchService : ServiceBase
	{
		private readonly global::Sekai.Api.MusicScoreSearchConditionRequest _request;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private CustomMusicScorePublishedListResult _result;

		private global::System.Action _onInterruption;

		public CustomMusicScorePublishedSearchService(global::Sekai.Api.MusicScoreSearchConditionRequest request)
		{
			_request = request;
			_result = null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Service.CustomMusicScorePublishedListResult> ExecuteAsync(bool showLoadingIndicator = false, global::System.Action onInterruption = null)
		{
			status = Status.None;
			_onInterruption = onInterruption;
			global::Sekai.Api.GetUserCustomMusicScorePublishedSearchApi caller = new global::Sekai.Api.GetUserCustomMusicScorePublishedSearchApi(_request);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			CustomMusicScorePublishedListResult result;
			try
			{
				Check();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = null;
				return result;
			}
			result = _result;
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_result = new CustomMusicScorePublishedListResult(apiCore.Response);
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private void OnInterruption()
		{
			_onInterruption?.Invoke();
			_onInterruption = null;
		}
	}
}
