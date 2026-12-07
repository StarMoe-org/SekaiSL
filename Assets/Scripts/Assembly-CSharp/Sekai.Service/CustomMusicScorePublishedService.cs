using System;
using System.Linq;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;



namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedService : ServiceBase
	{
		public const string ERROR_CODE_DERIVATION_WORK_NOT_UPDATED = "custom_music_score_derivation_work_not_updated";

		private readonly global::Sekai.ApiData.UserCustomMusicScorePublishRequest _request;

		public CustomMusicScorePublishedService(global::Sekai.ApiData.UserCustomMusicScorePublishRequest request)
		{
			_request = request;
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> ExecuteAsync()
		{
			status = Status.None;
			global::Sekai.Api.PostUserCustomMusicScorePublishedApi caller = new global::Sekai.Api.PostUserCustomMusicScorePublishedApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, _request);
			global::Sekai.APICoreParam apiCoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(apiCoreParam, OverrideAPIErrorChangeHandler);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			global::Sekai.ApiData.UserCustomMusicScorePublishedResponse result;
			try
			{
				Check();
				result = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomMusicScorePublisheds.OrderByDescending((global::Sekai.ApiData.UserCustomMusicScorePublishedResponse x) => x.publishedAt).FirstOrDefault();
			}
			catch (global::System.Exception ex)
			{
				global::Sekai.APICoreParam aPICoreParam = apiCoreParam;
				string text;
				if (aPICoreParam != null)
				{
					global::Sekai.ClientErrorResponse convertedErrorResponse = aPICoreParam.ConvertedErrorResponse;
					if (convertedErrorResponse != null)
					{
						text = convertedErrorResponse.ErrorCode;
						goto IL_02d4;
					}
				}
				text = null;
				IL_02d4:
				bool flag = text == "custom_music_score_banned";
				if (flag)
				{
					
				}
				global::Sekai.APICoreParam aPICoreParam2 = apiCoreParam;
				string text2;
				if (aPICoreParam2 != null)
				{
					global::Sekai.ClientErrorResponse convertedErrorResponse2 = aPICoreParam2.ConvertedErrorResponse;
					if (convertedErrorResponse2 != null)
					{
						text2 = convertedErrorResponse2.ErrorCode;
						ex = ((!flag) ? ex : null);
					}
					else
					{
						ex = ((!flag) ? ex : null);
						text2 = null;
					}
				}
				else
				{
					text2 = null;
				}
				bool flag2 = text2 == "custom_music_score_derivation_work_not_updated";
				if (flag2)
				{
					
				}
				global::Sekai.APICoreParam aPICoreParam3 = apiCoreParam;
				string text3;
				if (aPICoreParam3 != null)
				{
					text3 = aPICoreParam3.ConvertedErrorResponse?.ErrorCode;
					ex = ((!flag2) ? ex : null);
				}
				else
				{
					text3 = null;
				}
				bool flag3 = text3 == "custom_music_score_invalid_json_size";
				if (flag3)
				{
					
				}
				global::CP.LogUtility.LogException((!flag3) ? ex : null);
				result = null;
			}
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScorePublishRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddCustomMusicScorePublished(apiCore.Response);
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			status = Status.Error;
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
				switch (response.ErrorCode)
				{
				case "custom_music_score_derivation_work_not_updated":
					status = Status.Error;
					return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				case "custom_music_score_invalid_json_size":
					status = Status.Error;
					return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				default:
					return null;
				case "custom_music_score_banned":
					status = Status.Error;
					return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				}
			}
			return null;
		}
	}
}
