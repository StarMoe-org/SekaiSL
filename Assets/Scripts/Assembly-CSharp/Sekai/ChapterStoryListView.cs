using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ChapterStoryListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect _scrollRect;

		

		private StorySelectableChapterEventStory _storySelectable;

		public global::System.Action<global::Sekai.StorySelectCell.ViewData> OnClickCell { get; set; }

		public void Setup(int eventId, bool isMemorialStory)
		{
			_storySelectable = new StorySelectableChapterEventStory(eventId, isMemorialStory);
			CreateStoryList();
		}

		public void CreateStoryList()
		{
			foreach (global::UnityEngine.Transform item in _scrollRect.content)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			StorySelectableChapterEventStory storySelectable = _storySelectable;
			int num = 0;
			while (true)
			{
				
				
				
				
				
				
				
				
				storySelectable = _storySelectable;
				num++;
			}
			_scrollRect.verticalNormalizedPosition = 1f;
		}

		

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
