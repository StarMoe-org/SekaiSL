using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai.Service
{
	public abstract class MusicScoreSaveDraftServiceBase<TRequest> : ServiceBase
	{
		protected readonly int _slotNo;

		protected readonly TRequest _request;

		protected global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse _response;

		private global::Sekai.APICoreParam.AfterErrorDetectionType _afterErrorDetectionType;

		public bool IsError => status == Status.Error;

		public bool IsBanned { get; private set; }

		public void SetAfterErrorDetectionType(global::Sekai.APICoreParam.AfterErrorDetectionType type)
		{
			_afterErrorDetectionType = type;
		}

		protected MusicScoreSaveDraftServiceBase(int slotNo, TRequest request)
		{
			_request = request;
			_slotNo = slotNo;
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> ExecuteAsync()
		{
			status = Status.None;
			global::Sekai.APICaller<TRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> caller = CreateApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, _slotNo);
			global::Sekai.APICoreParam apiCoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, _afterErrorDetectionType, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(apiCoreParam, OverrideAPIErrorChangeHandler);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse result;
			try
			{
				Check();
			}
			catch (global::System.Exception exception)
			{
				global::Sekai.APICoreParam aPICoreParam = apiCoreParam;
				string text;
				if (aPICoreParam != null)
				{
					global::Sekai.ClientErrorResponse convertedErrorResponse = aPICoreParam.ConvertedErrorResponse;
					if (convertedErrorResponse != null)
					{
						text = convertedErrorResponse.ErrorCode;
						goto IL_0263;
					}
				}
				text = null;
				IL_0263:
				if (text == "custom_music_score_banned")
				{
					IsBanned = true;
					result = null;
				}
				else
				{
					global::CP.LogUtility.LogException(exception);
					result = null;
				}
				return result;
			}
			result = _response;
			return result;
		}

		protected abstract global::Sekai.APICaller<TRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo);

		protected virtual void OnFinishAPI(global::Sekai.APICore<TRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_response = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		protected virtual void OnInterruption()
		{
		}

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if (clientErrorInfo != null)
			{
				global::Sekai.ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return null;
				}
				if (!(response.ErrorCode == "custom_music_score_banned"))
				{
					return null;
				}
				IsBanned = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}
	}
}
