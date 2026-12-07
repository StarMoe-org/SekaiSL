using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;

namespace Sekai
{
	public class BookMarkService
	{
		private const int BookMarkMaxCount = 20;

		private UserStoryEpisodeBookmark[] userStoryEpisodeBookmarkList;

		private StoryType storyType;

		private int storyId;

		public UserStoryEpisodeBookmark[] UserStoryEpisodeBookmarkList => userStoryEpisodeBookmarkList;

		public StoryType SelectStoryType => storyType;

		public BookMarkService(StoryType storyType, int storyId)
		{
			this.storyType = ((storyType != StoryType.archive_event_story) ? storyType : StoryType.event_story);
			this.storyId = storyId;
		}

		public async global::Cysharp.Threading.Tasks.UniTaskVoid PostBookMarkLinkClickLogAsync(int storyEpisodeId, int talkId)
		{
			
			
			
		}

		public bool HasLimitCreatedNum()
		{
			if (userStoryEpisodeBookmarkList.IsNullOrEmpty())
			{
				return false;
			}
			return userStoryEpisodeBookmarkList.Length == 20;
		}

		public bool CreatedBookMark(int talkId, int storyEpisodeId)
		{
			return userStoryEpisodeBookmarkList?.Any((UserStoryEpisodeBookmark bookMark) => bookMark.talkId == talkId && bookMark.storyEpisodeId == storyEpisodeId) ?? true;
		}

		public void ExecuteCreateBookMark(int storyEpisodeId, int talkId, string name, string thumbnail, BookmarkNameEditStatusType type, global::System.Action<global::Sekai.APICore<global::Sekai.PostStoryEpisodeBookmarkRequest, global::Sekai.PostStoryEpisodeBookmarkResponse>> onFinish)
		{
			PostStoryEpisodeBookmarkRequest postStoryEpisodeBookmarkRequest = new PostStoryEpisodeBookmarkRequest();
			postStoryEpisodeBookmarkRequest.name = name;
			postStoryEpisodeBookmarkRequest.thumbnail = thumbnail;
			postStoryEpisodeBookmarkRequest.bookmarkNameEditStatus = type.ToString();
			
			
		}

		public void ExecuteRenameBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, global::System.Action<global::Sekai.APICore<global::Sekai.PatchStoryEpisodeBookmarkRequest, global::Sekai.UserStoryEpisodeBookmark>> onFinish)
		{
			PatchStoryEpisodeBookmarkRequest patchStoryEpisodeBookmarkRequest = new PatchStoryEpisodeBookmarkRequest();
			patchStoryEpisodeBookmarkRequest.name = name;
			patchStoryEpisodeBookmarkRequest.bookmarkNameEditStatus = type.ToString();
			
			
		}

		public void ExecuteDeleteBookMark(int storyEpisodeId, int talkId, global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryEpisodeBookmarkResponse>> onFinish)
		{
			
			
		}

		public void ExecuteGetBookMark(global::System.Action<global::Sekai.APIState> onFinish, bool showsErrorDialog = false)
		{
			
			
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteGetBookMarkAsync()
		{
			
			
			
		}
	}
}
