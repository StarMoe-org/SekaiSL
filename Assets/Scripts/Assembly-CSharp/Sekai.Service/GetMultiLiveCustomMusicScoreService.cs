using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class GetMultiLiveCustomMusicScoreService : ServiceBase
	{
		private readonly int _musicId;

		private readonly global::System.Collections.Generic.List<string> _playerIds;

		private global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse _response;

		public GetMultiLiveCustomMusicScoreService(int musicId, global::System.Collections.Generic.List<string> playerIds)
		{
			_playerIds = playerIds;
			_musicId = musicId;
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse> ExecuteAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			status = Status.None;
			global::Sekai.Api.GetMultiLiveCustomMusicScoreApi caller = new global::Sekai.Api.GetMultiLiveCustomMusicScoreApi(_musicId, _playerIds);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse result;
			try
			{
				Check();
			}
			catch (global::System.Exception ex)
			{
				switch ((ex is ServiceException) ? 6 : ((!(ex is global::System.OperationCanceledException)) ? 8 : 7))
				{
				default:
					global::CP.LogUtility.LogException(ex);
					break;
				case 7:
					global::CP.LogUtility.LogException(ex);
					break;
				case 6:
					global::CP.LogUtility.LogException(ex);
					break;
				}
				result = null;
				return result;
			}
			result = _response;
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse> apiCore)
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

		private void OnInterruption()
		{
			status = Status.Error;
		}
	}
}
