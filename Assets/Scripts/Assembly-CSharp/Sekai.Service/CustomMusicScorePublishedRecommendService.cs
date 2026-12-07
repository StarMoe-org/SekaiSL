using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedRecommendService : ServiceBase
	{
		[global::JetBrains.Annotations.NotNullAttribute]
		private readonly global::System.Collections.Generic.IEnumerable<int> _recentPlayedMusicIds;

		[global::JetBrains.Annotations.NotNullAttribute]
		private readonly global::System.Collections.Generic.IEnumerable<int> _totalPlayedMusicIds;

		[global::JetBrains.Annotations.NotNullAttribute]
		private readonly global::System.Collections.Generic.IEnumerable<int> _randomMusicIdsExcludingPlayHistory;

		private readonly global::Sekai.MusicDifficulty _musicDifficulty;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private CustomMusicScorePublishedListResult _result;

		public CustomMusicScorePublishedRecommendService([global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<int> recentPlayedMusicIds, [global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<int> totalPlayedMusicIds, [global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<int> randomMusicIdsExcludingPlayHistory, global::Sekai.MusicDifficulty musicDifficulty)
		{
			_recentPlayedMusicIds = recentPlayedMusicIds;
			_totalPlayedMusicIds = totalPlayedMusicIds;
			_randomMusicIdsExcludingPlayHistory = randomMusicIdsExcludingPlayHistory;
			_musicDifficulty = musicDifficulty;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Service.CustomMusicScorePublishedListResult> ExecuteAsync(bool showLoadingIndicator = false)
		{
			status = Status.None;
			global::Sekai.Api.GetUserCustomMusicScorePublishedRecommendApi caller = new global::Sekai.Api.GetUserCustomMusicScorePublishedRecommendApi(_recentPlayedMusicIds, _totalPlayedMusicIds, _randomMusicIdsExcludingPlayHistory, _musicDifficulty);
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
		}
	}
}
