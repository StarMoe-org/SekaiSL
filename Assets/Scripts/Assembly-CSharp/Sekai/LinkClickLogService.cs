using CP;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public sealed class LinkClickLogService
	{
		private enum MusicVideoLinkMusicType
		{
			original
		}

		public global::Cysharp.Threading.Tasks.UniTask PostOriginalMusicLinkClickLogAsync(int musicId)
		{
			return PostMusicLinkClickLogInternalAsync(musicId, MusicVideoLinkMusicType.original);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PostMusicLinkClickLogInternalAsync(int musicId, MusicVideoLinkMusicType musicType)
		{
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			PostLinkClickLogAPIRequest postLinkClickLogAPIRequest = new PostLinkClickLogAPIRequest();
			postLinkClickLogAPIRequest.musicVideoLinkMusicType = musicType.ToString();
			
			
			
		}

		public void PostRecommendStoryLinkClickLog(StoryType storyType, int storyId)
		{
			PostRecommendStoryLinkClickLogInternalAsync(storyType, storyId).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid PostRecommendStoryLinkClickLogInternalAsync(StoryType storyType, int storyId)
		{
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			PostRecommendStoryClickLogAPIRequest postRecommendStoryClickLogAPIRequest = new PostRecommendStoryClickLogAPIRequest();
			postRecommendStoryClickLogAPIRequest.storyType = storyType.ToString();
			postRecommendStoryClickLogAPIRequest.storyId = storyId;
			
			
			
		}
	}
}
