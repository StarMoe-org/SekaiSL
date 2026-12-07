using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public static class MusicCollaborationUtility
	{
		public static LiveMusicData.CollaborationModeState GetMusicCollaborationModeState(MasterMusicAllModel musicAll)
		{
			if (musicAll.ExistsCollaborationMode)
			{
				return (LiveMusicData.CollaborationModeState)(((MusicCollaborationModeCacheData.LoadFromStorage().collaborationModeState == LiveMusicData.CollaborationModeState.On) ? 1 : 0) & 1);
			}
			return LiveMusicData.CollaborationModeState.Off;
		}

		public static void DownloadCollaborationToggleAssetBundleAsync(AssetBundleManager.DownloadEventHandler onFinished, AssetBundleManager.DownloadEventHandler onError)
		{
			long currentTime = TimeUtility.GetCurrentTimestamp();
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterLimitedTimeMusic> enumerable = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterLimitedTimeMusics()?.Where((global::Sekai.ApiData.MasterLimitedTimeMusic limitedTimeMusic) => limitedTimeMusic.collaborationModeId != 0 && TimeUtility.IsWithinTime(currentTime, limitedTimeMusic.startAt, limitedTimeMusic.endAt));
			if (enumerable == null)
			{
				enumerable = (global::Sekai.ApiData.MasterLimitedTimeMusic[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.MasterLimitedTimeMusic>();
			}
			global::System.Collections.Generic.List<string> bundleNames = (from musicId in enumerable.Select((global::Sekai.ApiData.MasterLimitedTimeMusic limitedMusic) => limitedMusic.musicId).Distinct()
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId) into musicAll
				where musicAll != null
				select new MasterMusicAllModel(musicAll) into musicAllModel
				select musicAllModel.CollaborationMode.OutGameAssetBundleName).ToList();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(bundleNames, (AssetBundleManager.DownloadInfo _) =>
			{
			}, (AssetBundleManager.DownloadInfo downloadInfo) =>
			{
				onFinished?.Invoke(downloadInfo);
			}, (AssetBundleManager.DownloadInfo downloadInfo) =>
			{
				onError?.Invoke(downloadInfo);
			});
		}

		public static APICoreParam.ApiErrorHandlingMessageChangeHandler CreateCollaborationMusicOutOfTermErrorHandler()
		{
			return (global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo) => IsCollaborationMusicOutOfTermError(clientErrorInfo) ? CreateCollaborationMusicOutOfTermErrorHandlerActionAssign() : null;
		}

		public static bool IsCollaborationMusicOutOfTermError(ClientErrorInfomation clientErrorInfo)
		{
			if (clientErrorInfo != null)
			{
				ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return false;
				}
				if (response.HttpStatus != 400)
				{
					return false;
				}
				return response.ErrorCode.Equals("limited_time_music_out_of_term", global::System.StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		public static APIErrorHandleActionAssign CreateCollaborationMusicOutOfTermErrorHandlerActionAssign()
		{
			return new APIErrorHandleActionAssign(WordingManager.Get("MSG_COLLABORATION_MUSIC_OUT_OF_TERM"), APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Stay);
		}
	}
}
