using System;
using System.Linq;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BookMarkListDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton deleteBookMarkButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton renameBookMarkButton;

		[global::UnityEngine.SerializeField]
		private FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject noneTextObj;

		private int selectedBookMarkDataIdIndex;

		private int itemCount;

		public override bool EnableBlur => false;

		public void Setup(UserStoryEpisodeBookmark[] userStoryEpisodeBookmarkList, StoryType storyType, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onDeleteBookMark, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onRenameBookMark, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, int? selectTalkId = null)
		{
			noneTextObj.SetActive(value: false);
			if (userStoryEpisodeBookmarkList.IsNullOrEmpty())
			{
				noneTextObj.SetActive(value: true);
				deleteBookMarkButton.enabled = false;
				positiveButton.enabled = false;
				renameBookMarkButton.enabled = false;
			}
			if (((int?)selectTalkId).HasValue)
			{
				selectedBookMarkDataIdIndex = userStoryEpisodeBookmarkList.ToList().FindIndex((UserStoryEpisodeBookmark item) =>
				{
					if (item == null)
					{
						throw new global::System.NullReferenceException();
					}
					bool hasValue = ((int?)selectTalkId).HasValue;
					int valueOrDefault = ((int?)selectTalkId).GetValueOrDefault();
					int talkId = item.talkId;
					return hasValue && talkId == valueOrDefault;
				});
			}
			int allDataCount = ((!userStoryEpisodeBookmarkList.IsNullOrEmpty()) ? userStoryEpisodeBookmarkList.Length : 0);
			FixedSizeReuseScroller fixedSizeReuseScroller = scroller;
			itemCount = allDataCount;
			fixedSizeReuseScroller.Refresh(allDataCount);
			scroller.onUpdateItem.AddListener((int dataIndex, int itemIndex, global::UnityEngine.GameObject instance) =>
			{
				int dataIndex2 = dataIndex;
				UserStoryEpisodeBookmark[] array = userStoryEpisodeBookmarkList;
				if ((uint)dataIndex >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				UserStoryEpisodeBookmark userStoryEpisodeBookmark = array[dataIndex];
				instance.GetComponent<BookMarkListItem>().Setup(onClick: () =>
				{
					SetSelectItem(dataIndex2);
				}, userStoryEpisodeBookmark: userStoryEpisodeBookmark, storyType: storyType, showsSelectedFrame: selectedBookMarkDataIdIndex == dataIndex2);
			});
			scroller.Refresh(itemCount);
			deleteBookMarkButton.RemoveAllAndAddListener(() =>
			{
				Close();
				global::System.Action<global::Sekai.UserStoryEpisodeBookmark> action = onDeleteBookMark;
				if (action != null)
				{
					BookMarkListDialog bookMarkListDialog = this;
					action(userStoryEpisodeBookmarkList[bookMarkListDialog.selectedBookMarkDataIdIndex]);
				}
			});
			renameBookMarkButton.RemoveAllAndAddListener(() =>
			{
				Close();
				global::System.Action<global::Sekai.UserStoryEpisodeBookmark> action = onRenameBookMark;
				if (action != null)
				{
					BookMarkListDialog bookMarkListDialog = this;
					action(userStoryEpisodeBookmarkList[bookMarkListDialog.selectedBookMarkDataIdIndex]);
				}
			});
			positiveButton.RemoveAllAndAddListener(() =>
			{
				Close();
				global::System.Action<global::Sekai.UserStoryEpisodeBookmark> action = onPlayBookMark;
				if (action != null)
				{
					BookMarkListDialog bookMarkListDialog = this;
					action(userStoryEpisodeBookmarkList[bookMarkListDialog.selectedBookMarkDataIdIndex]);
				}
			});
		}

		private void SetSelectItem(int index)
		{
			FixedSizeReuseScroller fixedSizeReuseScroller = scroller;
			selectedBookMarkDataIdIndex = index;
			fixedSizeReuseScroller.Refresh(itemCount, resetContentPosition: false);
		}
	}
}
