using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BookMarkListItem : global::UnityEngine.MonoBehaviour
	{
		private const float IMAGE_SCALE = 1.875f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh episodeNumText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh bookMarkTitle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedFrameObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage image;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee marquee;

		public void Setup(UserStoryEpisodeBookmark userStoryEpisodeBookmark, StoryType storyType, bool showsSelectedFrame, global::System.Action onClick)
		{
			SetEpisodeTitle(storyType, userStoryEpisodeBookmark);
			bookMarkTitle.SetText(userStoryEpisodeBookmark.name);
			button.RemoveAllAndAddListener(() =>
			{
				onClick?.Invoke();
			});
			selectedFrameObj.SetActive(showsSelectedFrame);
			global::UnityEngine.Coroutine coroutine = StartCoroutine(BookMarkUtility.GetCacheOrDownloadThumbnailTexture(userStoryEpisodeBookmark.thumbnailPath, (global::UnityEngine.Texture2D tex) =>
			{
				int width = tex.width;
				int height = tex.height;
				image.rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = (float)width / 1.875f,
					y = (float)height / 1.875f
				};
				image.texture = tex;
			}));
			SetMarqueeWaitForReady().Forget();
		}

		private void SetEpisodeTitle(StoryType storyType, UserStoryEpisodeBookmark userStoryEpisodeBookmark)
		{
			string value;
			switch (storyType)
			{
			case StoryType.event_story:
			{
				MasterEventStory masterEventStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(userStoryEpisodeBookmark.storyId);
				
				
				break;
			}
			default:
				value = string.Empty;
				break;
			case StoryType.unit_story:
				value = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(userStoryEpisodeBookmark.storyEpisodeId).episodeNoLabel;
				break;
			}
			
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetMarqueeWaitForReady()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => gameObject.activeInHierarchy);
			marquee.Init();
		}
	}
}
