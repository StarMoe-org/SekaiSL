using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SideStoryListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.ListView sideStoryListView;

		

		private global::System.Action onFinishedSideStory;

		private global::System.Action onPlaySideStory;

		public void Setup(global::System.Action finishedSideStoryCallback, global::System.Action onPlaySideStory)
		{
			
			onFinishedSideStory = finishedSideStoryCallback;
			this.onPlaySideStory = onPlaySideStory;
		}

		public void Setup(int eventId, global::System.Action finishedSideStoryCallback, global::System.Action onPlaySideStory)
		{
			
			onFinishedSideStory = finishedSideStoryCallback;
			this.onPlaySideStory = onPlaySideStory;
		}

		public void CreateStoryList()
		{
			
			sideStoryListView.OnCreateCell = OnCreateCell;
			
			
			sideStoryListView.SetContentPosition(global::UnityEngine.Vector2.up, snapSkip: true);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem cell, int index)
		{
			SideStoryCell sideStoryCell = ((cell is not null) ? (cell as SideStoryCell) : null);
			if (!(sideStoryCell == null))
			{
				
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void OnFinishedSideStoryCallback()
		{
			onFinishedSideStory?.Invoke();
		}
	}
}
