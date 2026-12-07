using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class StoryDataService : ServiceBase
	{
		public bool IsFinishedAPI => (uint)status >> 1 << 1 == 2;

		public async global::Cysharp.Threading.Tasks.UniTask SendLog(global::Sekai.UserStoryLogSetting setting, global::System.Action<global::Sekai.APICore<global::Sekai.UserStoryLogRequest, global::Sekai.UserStoryLogResponse>> onFinish = null, global::System.Action onInterruption = null)
		{
			status = Status.None;
			global::Sekai.UserStoryLogRequest userStoryLogRequest = new global::Sekai.UserStoryLogRequest();
			bool useSkip = setting.UseSkip;
			userStoryLogRequest.noSkip = (byte)((!useSkip) ? ((sbyte)((setting.UseFastRead ? 1u : 0u) ^ 1u)) : 0) != 0;
			bool voice = setting.Voice;
			userStoryLogRequest.useSkip = useSkip;
			userStoryLogRequest.voice = voice;
			userStoryLogRequest.autoFinish = setting.AutoFinish;
			userStoryLogRequest.fastForward = setting.FastForward;
			userStoryLogRequest.numPages = setting.NumPages;
			userStoryLogRequest.useAuto = setting.UseAuto;
			userStoryLogRequest.playMusicVideo = setting.playMusicVideo;
			userStoryLogRequest.musicVocalId = setting.musicVocalId;
			userStoryLogRequest.musicCategoryName = setting.musicCategoryName.ToString();
			userStoryLogRequest.musicVideoNoSkip = setting.musicVideoNoSkip;
			userStoryLogRequest.continuousPlayStart = setting.ContinuousPlayStart;
			userStoryLogRequest.userStoryMusicPlays = setting.playedBackgroundMusicIds.Select((int x) => new global::Sekai.UserStoryMusicPlay
			{
				musicId = x,
				musicTrackType = "bgm"
			}).ToArray();
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			try
			{
				Check();
			}
			catch (global::System.Exception ex)
			{
				if (ex is ServiceException)
				{
					return;
				}
				throw ex;
			}
		}

		

		private void OnFinishSendLogAPI(global::Sekai.APICore<global::Sekai.UserStoryLogRequest, global::Sekai.UserStoryLogResponse> apiCore, global::System.Action<global::Sekai.APICore<global::Sekai.UserStoryLogRequest, global::Sekai.UserStoryLogResponse>> onFinish)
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
			onFinish?.Invoke(apiCore);
		}
	}
}
